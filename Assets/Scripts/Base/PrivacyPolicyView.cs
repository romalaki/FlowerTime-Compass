using UnityEngine;
using UnityEngine.UI;

namespace _Game.Core.PrivacyPoliciModule.Scripts
{
    public class PrivacyPolicyView : MonoBehaviour
    {
        [SerializeField] private UniWebView webViewPrefab;
        private UniWebView webViewInstance;

        [SerializeField] private string privacyPolicyUrl;
        [SerializeField] private RectTransform containerUnderStatusBar;
        [SerializeField] private GameObject _retryParent;
        [SerializeField] private Button _retryButton;
        
        private bool _isHaveInternetConnection;
        
        private void Start()
        {
            _retryButton.onClick.AddListener(RetryView);
        }
        

        private void OnEnable()
        {
            _isHaveInternetConnection = Application.internetReachability != NetworkReachability.NotReachable;
            CreateAndShowWebView();
        }

        private void RetryView()
        {
            _retryParent.gameObject.SetActive(false);
            _isHaveInternetConnection = Application.internetReachability != NetworkReachability.NotReachable;
            CreateAndShowWebView();
        }
        

        
        public void CreateAndShowWebView()
        {
            if (!_isHaveInternetConnection)
            {
                _retryParent.gameObject.SetActive(true);
                return;
            }
            
            if (webViewInstance != null)
            {
                Destroy(webViewInstance.gameObject);
            }

            ApplySafeArea(containerUnderStatusBar);
            webViewInstance = Instantiate(webViewPrefab);
            webViewInstance.ReferenceRectTransform = containerUnderStatusBar;

            webViewInstance.Load(privacyPolicyUrl);
            webViewInstance.Reload();
            webViewInstance.Show();
            
        }

        private void ApplySafeArea(RectTransform target)
        {
            if (Screen.orientation == ScreenOrientation.Portrait ||
                Screen.orientation == ScreenOrientation.PortraitUpsideDown)
            {
                Rect safeArea = Screen.safeArea;

                Vector2 anchorMin = safeArea.position;
                Vector2 anchorMax = safeArea.position + safeArea.size;

                anchorMin.x /= Screen.width;
                anchorMin.y /= Screen.height;
                anchorMax.x /= Screen.width;
                anchorMax.y /= Screen.height;

                float originalTopOffset = target.offsetMax.y;

                target.anchorMin = anchorMin;
                target.anchorMax = anchorMax;

                target.offsetMin = new Vector2(0, 0);
                target.offsetMax = new Vector2(0, originalTopOffset);
            }
            else if (Screen.orientation == ScreenOrientation.LandscapeLeft ||
                     Screen.orientation == ScreenOrientation.LandscapeRight)
            {
                Rect safeArea = Screen.safeArea;

                float leftPadding = safeArea.x;
                float rightPadding = leftPadding;
                float topPadding = Screen.height - safeArea.y - safeArea.height;
                float bottomPadding = safeArea.y;

                float initialTopOffset = target.offsetMax.y;

                target.anchorMin = new Vector2(0, 0);
                target.anchorMax = new Vector2(1, 1);

                target.offsetMin = new Vector2(leftPadding, bottomPadding);
                target.offsetMax = new Vector2(-rightPadding, -topPadding + initialTopOffset);
            }
        }

        private void OnDestroy()
        {
            _retryButton.onClick.RemoveListener(RetryView);

            if (webViewInstance != null)
            {
                webViewInstance.Hide();
                Destroy(webViewInstance.gameObject);
            }
        }

        private void OnDisable()
        {
            if (webViewInstance != null)
            {
                Screen.fullScreen = true;
                webViewInstance.Hide();
                Destroy(webViewInstance.gameObject);
            }
        }
    }
}