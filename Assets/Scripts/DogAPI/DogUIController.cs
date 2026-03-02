using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

namespace DogAPI
{
    [RequireComponent(typeof(DogAPIController))]
    public class DogUIController : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("The parent transform for the left column (first 5 dogs).")]
        public Transform leftDogListContainer;
        [Tooltip("The parent transform for the right column (last 5 dogs).")]
        public Transform rightDogListContainer;
        [Tooltip("Prefab containing a single TextMeshProUGUI component for a dog breed entry.")]
        public GameObject dogTextPrefab;
        [Tooltip("Text element to display current page and total pages.")]
        public TextMeshProUGUI paginationText;
        [Tooltip("Button to fetch the previous page.")]
        public Button previousButton;
        [Tooltip("Button to fetch the next page.")]
        public Button nextButton;
        [Tooltip("Optional text element to show loading/error states.")]
        public TextMeshProUGUI statusText;

        [Header("Pagination Settings")]
        public int pageSize = 10;
        private int currentPage = 1;
        private int totalPages = 1;
        private bool isLoading = false;

        private DogAPIController apiController;
        private List<GameObject> activeDogEntries = new List<GameObject>();

        private void Awake()
        {
            apiController = GetComponent<DogAPIController>();
        }

        private void OnEnable()
        {
            apiController.OnDogsFetched += HandleDogsFetched;
            apiController.OnError += HandleError;

            // Setup button listeners
            if (previousButton != null)
                previousButton.onClick.AddListener(OnPreviousClicked);
            
            if (nextButton != null)
                nextButton.onClick.AddListener(OnNextClicked);
        }

        private void OnDisable()
        {
            apiController.OnDogsFetched -= HandleDogsFetched;
            apiController.OnError -= HandleError;

            if (previousButton != null)
                previousButton.onClick.RemoveListener(OnPreviousClicked);
            
            if (nextButton != null)
                nextButton.onClick.RemoveListener(OnNextClicked);
        }

        private void Start()
        {
            // Fetch the first page when the script starts
            LoadPage(1);
        }

        private void LoadPage(int page)
        {
            if (isLoading) return; // Prevent multiple simultaneous calls
            
            isLoading = true;
            UpdateStatusUI("Loading dogs...");
            SetButtonsInteractable(false); // Disable buttons while loading
            
            // Initiate the API request
            apiController.FetchDogBreeds(page, pageSize);
        }

        private void HandleDogsFetched(DogApiResponse response)
        {
            isLoading = false;
            UpdateStatusUI(""); // Clear loading text

            if (response == null || response.Data == null)
            {
                UpdateStatusUI("Error: Received null data");
                return;
            }

            // Update pagination state
            currentPage = response.Meta.Pagination.Current;
            totalPages = response.Meta.Pagination.Last;

            // Display the fetched dog breeds
            DisplayDogBreeds(response.Data);

            // Update Pagination UI
            UpdatePaginationUI();
        }

        private void HandleError(string errorMessage)
        {
            isLoading = false;
            UpdateStatusUI($"Error: {errorMessage}");
            SetButtonsInteractable(true); // Re-enable to allow retrying
        }

        private void DisplayDogBreeds(List<DogBreed> breeds)
        {
            // Clear existing UI entries
            foreach (GameObject entry in activeDogEntries)
            {
                Destroy(entry);
            }
            activeDogEntries.Clear();

            // Instantiate a new UI text entry for each dog breed
            for (int i = 0; i < breeds.Count; i++)
            {
                var breed = breeds[i];
                Transform targetContainer = (i < 5) ? leftDogListContainer : rightDogListContainer;

                if (dogTextPrefab == null || targetContainer == null) continue;

                GameObject newEntry = Instantiate(dogTextPrefab, targetContainer);
                TextMeshProUGUI textComponent = newEntry.GetComponent<TextMeshProUGUI>();
                if (textComponent == null)
                {
                   textComponent = newEntry.GetComponentInChildren<TextMeshProUGUI>(); 
                }

                if (textComponent != null)
                {
                    // Format the display string. You can modify this to show more attributes
                    string displayName = $"<size=120%><b>{breed.Attributes.Name}</b></size>\n";
                    displayName += $"<size=90%>Life Span: {breed.Attributes.Life.Min}-{breed.Attributes.Life.Max} yrs | Weight: {breed.Attributes.RangeMaleWeight.Min}-{breed.Attributes.RangeMaleWeight.Max} lbs | Hypoallergenic: {(breed.Attributes.Hypoallergenic ? "Yes" : "No")}</size>";
                    textComponent.text = displayName;
                }

                activeDogEntries.Add(newEntry);
            }
        }

        private void UpdatePaginationUI()
        {
            if (paginationText != null)
            {
                int pagesLeft = totalPages - currentPage;
                paginationText.text = $"Page {currentPage} of {totalPages} (Pages left: {pagesLeft})";
            }

            // Enable/Disable buttons based on pagination boundaries
            SetButtonsInteractable(!isLoading);
        }

        private void SetButtonsInteractable(bool interactable)
        {
             if (previousButton != null)
             {
                  // Disable 'Previous' if we are on the first page or loading
                  previousButton.interactable = interactable && (currentPage > 1);
             }

             if (nextButton != null)
             {
                  // Disable 'Next' if we are on the last page or loading
                  nextButton.interactable = interactable && (currentPage < totalPages);
             }
        }

        private void OnPreviousClicked()
        {
            if (currentPage > 1)
            {
                LoadPage(currentPage - 1);
            }
        }

        private void OnNextClicked()
        {
            if (currentPage < totalPages)
            {
                LoadPage(currentPage + 1);
            }
        }
        
        private void UpdateStatusUI(string message)
        {
             if (statusText != null)
             {
                  statusText.text = message;
             }
        }
    }
}
