using UnityEngine;

public class FadeRemove : StateMachineBehaviour
{

    public float fadeDuration = 1.0f; // Duration of the fade-out effect

    private float timeElapsed = 0.0f;
    SpriteRenderer spriteRenderer;
    GameObject objToRemove;
    Color startColor;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
       timeElapsed = 0.0f;
       spriteRenderer = animator.GetComponent<SpriteRenderer>();
       startColor = spriteRenderer.color;
       objToRemove = animator.gameObject;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
       timeElapsed += Time.deltaTime;

       float newAlpha = startColor.a * (1 - timeElapsed / fadeDuration);

       spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);

       if (timeElapsed > fadeDuration)
       {
           Destroy(objToRemove);
       }
    }
}
