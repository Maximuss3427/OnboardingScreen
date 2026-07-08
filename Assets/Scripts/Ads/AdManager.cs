using System.Collections;
using UnityEngine;

namespace MaximGolikov.Ads
{
    public class AdManager : MonoBehaviour
    {
        public float loadDelay;
        
        [field: SerializeField] public bool IsLoaded { get; private set; }

        private void Awake()
        {
            StartCoroutine(LoadAd());
        }

        public void ShowAd()
        {
            Debug.Log(IsLoaded ? "Реклама успешно показана" : "Реклама еще загружается...");
        }

        private IEnumerator LoadAd()
        {
            yield return new WaitForSecondsRealtime(loadDelay);
            IsLoaded = true;
        }
    }
}
