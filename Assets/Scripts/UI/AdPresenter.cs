using MaximGolikov.Ads;
using UnityEngine;
using UnityEngine.UI;

namespace MaximGolikov.UI
{
    [RequireComponent(typeof(Button))]
    public class AdPresenter : MonoBehaviour
    {
        public AdManager adManager;

        private void Awake()
        {
            var showAdButton = GetComponent<Button>();
            showAdButton.onClick.AddListener(() => adManager.ShowAd());
        }
    }
}
