using System.Collections;
using UnityEngine;

namespace MaximGolikov.UI
{
    public class PulseEffect : MonoBehaviour
    {
        public float startDelay;
        public float speed;
        public Vector3 delta;

        private Vector3 _previousDelta;
    
        private void OnEnable()
        {
            StartCoroutine(Pulse());
        }

        private IEnumerator Pulse()
        {
            yield return new WaitForSeconds(startDelay);

            var t = 0f;
            while (isActiveAndEnabled)
            {
                t += Time.deltaTime;
                var currentDelta = (1 - Mathf.Cos(t * speed * Mathf.PI)) * 0.5f * delta;
                transform.localScale += currentDelta - _previousDelta;
                _previousDelta = currentDelta;
                yield return null;
            }
        }
    }
}
