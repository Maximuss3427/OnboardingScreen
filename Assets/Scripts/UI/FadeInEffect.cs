using System.Collections;
using UnityEngine;

namespace MaximGolikov.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public class FadeInEffect : MonoBehaviour
    {
        public float startDelay;
        public float duration;
    
        private void Awake()
        {
            var canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0;
            canvasGroup.blocksRaycasts = false;
            StartCoroutine(FadeIn(canvasGroup));
        }

        private IEnumerator FadeIn(CanvasGroup canvasGroup)
        {
            yield return new WaitForSeconds(startDelay);

            for (var t = 0f; t < duration; t += Time.deltaTime)
            {
                canvasGroup.alpha = t / duration;
                yield return null;
            }
            
            canvasGroup.alpha = 1;
            canvasGroup.blocksRaycasts = true;
            
            Destroy(this);
        }
    }
}
