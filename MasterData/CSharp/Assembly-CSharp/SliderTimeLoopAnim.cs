using UnityEngine;

public class SliderTimeLoopAnim : MonoBehaviour
{
	public RectTransform rect;

	public string aniName = "anim_timeloop_dayicon_move";

	private AnimationState aniState;

	private Animation anim;

	private void Start()
	{
		anim = GetComponent<Animation>();
		aniState = anim.get_Item(aniName);
		aniState.enabled = true;
		aniState.speed = 1f;
		aniState.weight = 1f;
		aniState.normalizedTime = 0f;
	}

	private void Update()
	{
		aniState.enabled = true;
		aniState.normalizedTime = rect.sizeDelta.x / 360f;
		anim.Sample();
		aniState.enabled = false;
	}
}
