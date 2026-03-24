using System.Collections;
using UnityEngine;

public class Pipe_Spawn : MonoBehaviour
{
    [SerializeField] GameObject pipe;
    [SerializeField] float secondsBetweenPipes = 1;

    private void Start() {
        StartCoroutine(SpawnPipe());
    }

    private IEnumerator SpawnPipe() {
        while(true) {
            float pipeOffset = Random.Range(-2, 2);
            GameObject pipeObject = Instantiate(pipe, transform);
            pipeObject.transform.Translate(0, pipeOffset, 0);
            
            yield return new WaitForSeconds(secondsBetweenPipes);
        }
    }
}