using UnityEngine;

public class AnimationViewer : MonoBehaviour
{
	public GameObject mAttacker;

	private Animator mAttackAnim;

	private float mfScaleTime = 1f;

	private void Start()
	{
		if (mAttacker != null)
		{
			mAttackAnim = mAttacker.GetComponentInChildren<Animator>();
			mAttacker.transform.position = new Vector3(0f, 0f, 1f);
			mAttacker.transform.rotation = Quaternion.identity;
		}
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect(30f, 30f, 100f, 40f), "NormalAttack"))
		{
			mAttackAnim.Play("NormalAttack");
		}
		if (GUI.Button(new Rect(30f, 70f, 100f, 40f), "NormalDoubleHit"))
		{
			mAttackAnim.Play("NormalDoubleHit");
		}
		if (GUI.Button(new Rect(30f, 110f, 100f, 40f), "NormalChasingStrike"))
		{
			mAttackAnim.Play("NormalChasingStrike");
		}
		if (GUI.Button(new Rect(30f, 150f, 100f, 40f), "NormalFightBack"))
		{
			mAttackAnim.Play("NormalFightBack");
		}
		if (GUI.Button(new Rect(30f, 190f, 100f, 40f), "CastSkill01"))
		{
			mAttackAnim.Play("CastSkill01");
		}
		if (GUI.Button(new Rect(30f, 230f, 100f, 40f), "OnHit"))
		{
			mAttackAnim.Play("Hit");
		}
		if (GUI.Button(new Rect(30f, 270f, 100f, 40f), "Dead"))
		{
			mAttackAnim.Play("Dead");
		}
		if (GUI.Button(new Rect(30f, 310f, 100f, 40f), "Run"))
		{
			mAttackAnim.Play("Run");
		}
		if (GUI.Button(new Rect(30f, 350f, 100f, 40f), "Protect"))
		{
			mAttackAnim.Play("Protect");
		}
		if (GUI.Button(new Rect(30f, 390f, 100f, 40f), "Dodge"))
		{
			mAttackAnim.Play("Dodge");
		}
		if (GUI.Button(new Rect(30f, 430f, 100f, 40f), "Backward"))
		{
			mAttackAnim.Play("Backward");
		}
		mfScaleTime = GUI.HorizontalSlider(new Rect((float)Screen.width - 200f, 20f, 100f, 20f), mfScaleTime, 0f, 1f);
		Time.timeScale = mfScaleTime;
	}
}
