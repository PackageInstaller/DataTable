using UnityEngine;

public class TestCharacterAnimatorAdapter : MonoBehaviour
{
	public Rigidbody rigid;

	public Animator characterAnimator;

	private static readonly int IsMove = Animator.StringToHash("IsMove");

	private void OnEnable()
	{
		if (GameObject.Find("GameFramework") != null)
		{
			Debug.LogError("3C Low EditorOnly 不应该出现在正常流程中！");
			gameObject.SetActive(value: false);
		}
	}

	private void Update()
	{
		if (characterAnimator != null && rigid != null)
		{
			characterAnimator.SetBool(IsMove, rigid.velocity != Vector3.zero);
		}
	}
}
