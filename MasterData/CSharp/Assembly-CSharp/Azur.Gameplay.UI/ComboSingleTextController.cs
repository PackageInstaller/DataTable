using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ComboSingleTextController : MonoBehaviour
{
	[Serializable]
	private class NumberSprite
	{
		public Sprite sprite;

		public Sprite shadowSprite;
	}

	[SerializeField]
	private Animation m_Anim;

	[SerializeField]
	private string m_AnimChange;

	[SerializeField]
	private string m_AnimStay;

	[SerializeField]
	private LImage m_PreNumber;

	[SerializeField]
	private LImage m_PreNumberShadow;

	[SerializeField]
	private LImage m_NextNumber;

	[SerializeField]
	private LImage m_NextNumberShadow;

	[SerializeField]
	private CanvasGroup m_MainCanvasGroup;

	[SerializeField]
	private CanvasGroup m_ChangeCanvasGroup;

	[SerializeField]
	private RectTransform m_MainRoot;

	[SerializeField]
	private RectTransform m_ChangeRoot;

	[SerializeField]
	private List<NumberSprite> m_NumberSprites;

	private int m_CurrentNumber;

	private RectTransform m_RectTransform;

	public void InitNumber(int number)
	{
		m_RectTransform = GetComponent<RectTransform>();
		if (m_Anim == null)
		{
			m_Anim = transform.GetComponent<Animation>();
		}
		m_CurrentNumber = number;
		SetNumberInternal(number, number, needAnim: false);
	}

	public void SetNumber(int number, bool needAnim = true)
	{
		int currentNumber = m_CurrentNumber;
		m_CurrentNumber = number;
		SetNumberInternal(currentNumber, number, needAnim);
	}

	public void SetNumberImmediately(int number)
	{
		if (m_Anim != null)
		{
			m_Anim.Stop();
			AnimationState animationState = ((!string.IsNullOrEmpty(m_AnimStay)) ? m_Anim.get_Item(m_AnimStay) : null);
			if (animationState == null && !string.IsNullOrEmpty(m_AnimChange))
			{
				animationState = m_Anim.get_Item(m_AnimChange);
			}
			if (animationState != null)
			{
				animationState.clip.SampleAnimation(gameObject, animationState.length);
			}
		}
		m_CurrentNumber = number;
		SetNumberInternal(number, number, needAnim: false);
	}

	public void SetRandomAngle(Vector2 angleRange)
	{
		float num = angleRange.x;
		float num2 = angleRange.y;
		if (num > num2)
		{
			float num3 = num2;
			float num4 = num;
			num = num3;
			num2 = num4;
		}
		m_RectTransform.localRotation = Quaternion.Euler(0f, 0f, UnityEngine.Random.Range(num, num2));
	}

	private void SetNumberInternal(int preNumber, int nextNumber, bool needAnim)
	{
		NumberSprite sprite = GetSprite(preNumber);
		NumberSprite sprite2 = GetSprite(nextNumber);
		m_PreNumber.sprite = sprite.sprite;
		m_PreNumberShadow.sprite = sprite.shadowSprite;
		m_NextNumber.sprite = sprite2.sprite;
		m_NextNumberShadow.sprite = sprite2.shadowSprite;
		if (!needAnim || m_Anim == null)
		{
			return;
		}
		m_Anim.Stop();
		if (preNumber == nextNumber)
		{
			if (!string.IsNullOrEmpty(m_AnimStay))
			{
				ResetChangeRootForStay();
				m_Anim.Play(m_AnimStay);
			}
		}
		else
		{
			ResetCanvasGroupAlpha();
			m_Anim.Play(m_AnimChange);
		}
	}

	private void ResetCanvasGroupAlpha()
	{
		if (m_MainCanvasGroup != null)
		{
			m_MainCanvasGroup.alpha = 1f;
		}
		if (m_ChangeCanvasGroup != null)
		{
			m_ChangeCanvasGroup.alpha = 0f;
		}
	}

	private void ResetChangeRootForStay()
	{
		if (m_ChangeRoot != null && m_MainRoot != null)
		{
			Vector3 localEulerAngles = m_MainRoot.localEulerAngles;
			m_ChangeRoot.localRotation = Quaternion.Euler(localEulerAngles.x, localEulerAngles.y, localEulerAngles.z);
		}
	}

	private NumberSprite GetSprite(int number)
	{
		if (number < 0 || number >= m_NumberSprites.Count)
		{
			MJLog.LogError("ComboSingleTextController: GetSprite Failed, number out of range, {0}", number, ELogModule.Playable);
			return null;
		}
		return m_NumberSprites.get_Item(number);
	}
}
