using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class LFishWave : MonoBehaviour
{
	public LButton button1;

	public LButton button2;

	public Animator anim;

	public string animName1 = "";

	public string animName2 = "";

	public Transform[] rings;

	public float[] offset;

	private Vector2 pos;

	private Vector3 v;

	public float[] time;

	private void OnEnable()
	{
		button1.onPointerEnter.AddListener(PlayAnim1);
		button2.onPointerEnter.AddListener(PlayAnim2);
	}

	private void OnDisable()
	{
		button1.onPointerEnter.RemoveAllListeners();
		button2.onPointerEnter.RemoveAllListeners();
	}

	private void PlayAnim1()
	{
		anim.Play(animName1);
	}

	private void PlayAnim2()
	{
		anim.Play(animName2);
	}

	private void Update()
	{
		Canvas componentInParent = GetComponentInParent<Canvas>();
		RectTransformUtility.ScreenPointToLocalPointInRectangle(componentInParent.transform as RectTransform, Input.mousePosition, componentInParent.worldCamera, out pos);
		float num = Mathf.Clamp(Vector2.Distance(pos, Vector2.zero), -500f, 500f) / 1000f + 0.5f;
		Vector2 normalized = pos.normalized;
		for (int i = 0; i < rings.Length; i++)
		{
			float num2 = (0f - offset[i]) * num;
			Vector3 target = normalized * num2;
			target = Vector3.SmoothDamp(rings[i].localPosition, target, ref v, time[i]);
			rings[i].localPosition = target;
		}
	}
}
