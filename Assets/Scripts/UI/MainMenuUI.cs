using UnityEngine;
using UnityEngine.UIElements;
using PartyMiniGames.Core;

namespace PartyMiniGames.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        private UIDocument _document;
        private VisualElement _root;

        private void OnEnable()
        {
            _document = GetComponent<UIDocument>();
            if (_document == null) return;
            _root = _document.rootVisualElement;

            var btnCrocodile = _root.Q<Button>("btn-crocodile");
            var btnTower = _root.Q<Button>("btn-tower");
            var btnMemory = _root.Q<Button>("btn-memory");

            btnCrocodile?.RegisterCallback<ClickEvent>(evt => OnGameSelected("Crocodile"));
            btnTower?.RegisterCallback<ClickEvent>(evt => OnGameSelected("TowerBuilder"));
            btnMemory?.RegisterCallback<ClickEvent>(evt => OnGameSelected("Memory"));
        }

        private void OnGameSelected(string sceneName)
        {
            if (GameManager.Instance == null) return;

            if (GameManager.Instance.GetPlayer(0) != null)
            {
                GameManager.Instance.StartMiniGame(sceneName);
            }
            else
            {
                GameManager.Instance.ShowNameEntry(sceneName);
                ShowNameEntry();
            }
        }

        private void ShowNameEntry()
        {
            var nameEntryUI = FindAnyObjectByType<NameEntryUI>();
            if (nameEntryUI != null)
            {
                nameEntryUI.Show();
                Hide();
            }
        }

        public void Show()
        {
            if (_root != null)
                _root.style.display = DisplayStyle.Flex;
        }

        public void Hide()
        {
            if (_root != null)
                _root.style.display = DisplayStyle.None;
        }
    }
}