using System;
using ProximaWebSocketSharp;
using UnityEngine;

[RequireComponent(typeof(Animation))]
public class LScrollListItemView : MonoBehaviour
{
	public Animation anim;

	public string aniName = "";

	private AnimationState aniState;

	public bool ignoreCenterFade;

	public float frequency;

	public float waveLength;

	public float amplitude;

	public RectTransform waveTarget;

	private float waveCenterFade;

	private Vector3 targetPos;

	private float curY;

	private void Start()
	{
		anim = GetComponent<Animation>();
		if (anim != null && !aniName.IsNullOrEmpty())
		{
			aniState = anim.get_Item(aniName);
			if (!(aniState == null))
			{
				aniState.enabled = true;
				aniState.speed = 1f;
				aniState.weight = 1f;
				aniState.normalizedTime = 0f;
			}
		}
	}

	public void Set(float index)
	{
		if (aniState != null)
		{
			index = Mathf.Clamp01(Mathf.Abs(index));
			aniState.enabled = true;
			aniState.normalizedTime = index;
			anim.Sample();
			aniState.enabled = false;
			waveCenterFade = index;
		}
	}

	public void Init(bool isBig)
	{
		Set((!isBig) ? 1 : 0);
	}

	private void Update()
	{
		if (waveTarget != null)
		{
			targetPos = waveTarget.anchoredPosition;
			curY = amplitude * Mathf.Sin((Time.time * frequency + transform.localPosition.x / waveLength) % 1f * 2f * MathF.PI);
			targetPos.y = (ignoreCenterFade ? curY : (curY * waveCenterFade));
			waveTarget.anchoredPosition = targetPos;
		}
	}
}
