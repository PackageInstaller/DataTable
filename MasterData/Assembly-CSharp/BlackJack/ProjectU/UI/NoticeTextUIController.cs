using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NoticeTextUIController : UIControllerBase
{
	public Action EventOnStart;

	public Action EventOnFinished;

	public bool m_isTotalEnd;

	private float ShowNoticeInterval = 2f;

	private const float NoticeTweenSpeed = 100f;

	private bool m_isShowingNotice;

	private Vector3 m_noticeTextInitPos;

	private Vector3 m_noticeTextInitShowPos;

	private float m_noticeTextInitWidth;

	private Coroutine m_delayHideNoticeCoroutine;

	private TweenPos m_noticeShowTween;

	private TweenPos m_noticeMoveTween;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noticeObj;

	[AutoBind("./Mask/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noticeText;

	public bool IsShowNotice => m_isShowingNotice;

	public void ShowNoticeText(string p1)
	{
		m_noticeObj.SetActiveSafely(p2: true);
		if (m_delayHideNoticeCoroutine != null)
		{
			StopCoroutine(m_delayHideNoticeCoroutine);
			m_delayHideNoticeCoroutine = null;
		}
		if (EventOnStart != null)
		{
			EventOnStart();
		}
		m_noticeText.text = p1;
		m_noticeText.lineSpacing = 0f;
		RectTransform rectTransform = m_noticeText.transform as RectTransform;
		m_noticeTextInitShowPos = m_noticeTextInitPos;
		if ((bool)rectTransform)
		{
			if (m_noticeText.preferredWidth > m_noticeTextInitWidth)
			{
				rectTransform.sizeDelta = new Vector2(m_noticeText.preferredWidth, rectTransform.sizeDelta.y);
				m_noticeTextInitShowPos = new Vector3(m_noticeTextInitShowPos.x + (m_noticeText.preferredWidth - m_noticeTextInitWidth) / 2f, m_noticeTextInitPos.y, m_noticeTextInitPos.z);
			}
			else
			{
				rectTransform.sizeDelta = new Vector2(m_noticeTextInitWidth, rectTransform.sizeDelta.y);
			}
		}
		m_noticeShowTween.AddFinishAction(OnNoticeShowTweenFinished);
		m_noticeMoveTween.AddFinishAction(OnNoticeMoveTweenFinished);
		m_noticeShowTween.from = (m_noticeShowTween.to = m_noticeTextInitShowPos);
		float height = m_noticeText.rectTransform.rect.height;
		m_noticeShowTween.from.y -= height;
		m_noticeShowTween.duration = height / 100f;
		m_noticeShowTween.ResetToBeginning();
		m_noticeMoveTween.ResetToBeginning();
		m_noticeMoveTween.enabled = false;
		m_noticeShowTween.Play();
		m_isShowingNotice = true;
		m_isTotalEnd = false;
	}

	public void ClearText()
	{
		m_noticeText.text = "";
	}

	protected override void OnBindFiledsCompleted()
	{
		TweenPos[] components = m_noticeText.GetComponents<TweenPos>();
		m_noticeShowTween = components[0];
		m_noticeMoveTween = components[1];
		m_noticeTextInitPos = m_noticeText.rectTransform.localPosition;
		m_noticeTextInitShowPos = m_noticeTextInitPos;
		m_noticeTextInitWidth = (m_noticeText.transform.parent as RectTransform).rect.width;
	}

	private void OnNoticeShowTweenFinished()
	{
		float num = m_noticeText.preferredWidth - m_noticeTextInitWidth;
		if (num <= 0f)
		{
			m_delayHideNoticeCoroutine = StartCoroutine(DelayHideNotice(ShowNoticeInterval));
			return;
		}
		m_noticeMoveTween.delay = 1f;
		m_noticeMoveTween.duration = num / 100f;
		m_noticeMoveTween.from = (m_noticeMoveTween.to = m_noticeTextInitShowPos);
		m_noticeMoveTween.to.x -= num;
		m_noticeMoveTween.ResetToBeginning();
		m_noticeMoveTween.Play();
	}

	private void OnNoticeMoveTweenFinished()
	{
		m_delayHideNoticeCoroutine = StartCoroutine(DelayHideNotice(ShowNoticeInterval));
	}

	private IEnumerator DelayHideNotice(float p1)
	{
		yield return new WaitForSeconds(p1);
		m_isShowingNotice = false;
		if (!m_isTotalEnd && EventOnFinished != null)
		{
			EventOnFinished();
		}
	}

	public void SetNoticeInterVal(float p1 = 2f)
	{
		ShowNoticeInterval = p1;
	}
}
