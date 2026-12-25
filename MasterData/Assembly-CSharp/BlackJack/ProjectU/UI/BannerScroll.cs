using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BannerScroll : ScrollRect
{
	private float m_curInitWidth;

	private static float m_fDefBias = 0.35f;

	private bool m_bInit;

	private float m_lastNormalizeValue = -1f;

	public BaseBannerUICtrl m_curCtrl;

	public bool m_bWaitFocus;

	public BaseBannerUICtrl m_nextCtrl;

	public List<BaseBannerUICtrl> m_ctrlList;

	public Action onBeginDrag;

	public Action onEndDrag;

	public Action<BaseBannerUICtrl> onFocusBanner;

	protected override void Start()
	{
	}

	public override void OnDrag(PointerEventData p1)
	{
		base.OnDrag(p1);
		UpdateAllBannerCtrlUpdate((horizontalNormalizedPosition > m_lastNormalizeValue) ? m_fDefBias : (0f - m_fDefBias));
	}

	public override void OnBeginDrag(PointerEventData p1)
	{
		base.OnBeginDrag(p1);
		if (onBeginDrag != null)
		{
			onBeginDrag();
		}
	}

	public override void OnEndDrag(PointerEventData p1)
	{
		base.OnEndDrag(p1);
		if (onEndDrag != null)
		{
			onEndDrag();
		}
		float num = p1.delta.x / Time.deltaTime;
		Debug.Log("DragE Spd" + num);
		if (Mathf.Abs((0f - num) * 0.005f) > m_fDefBias)
		{
			UpdateAllBannerCtrlUpdate((0f - num) * 0.005f);
		}
		MoveCurBannerToCenter();
	}

	public void InitializeBanner(List<BaseBannerUICtrl> p1)
	{
		m_ctrlList = p1;
		if (m_ctrlList.Count > 0)
		{
			m_curCtrl = m_ctrlList.get_Item(0);
		}
		else
		{
			m_curCtrl = null;
		}
		horizontal = p1.Count > 1;
		gameObject.SetActiveSafely(p2: true);
		for (int i = 0; i < m_ctrlList.Count; i++)
		{
			m_ctrlList.get_Item(i).Init(i);
		}
		UpdateBannerCtrlSize();
		StartCoroutine(StartInitialize());
	}

	private void UpdateBannerCtrlSize()
	{
		for (int i = 0; i < m_ctrlList.Count; i++)
		{
			m_ctrlList.get_Item(i).transform.SetParent(content);
			m_ctrlList.get_Item(i).transform.localScale = Vector3.one;
			m_ctrlList.get_Item(i).OnAdd(viewRect);
		}
		m_curInitWidth = viewRect.rect.width;
	}

	private IEnumerator StartInitialize()
	{
		yield return 1;
		for (int i = 0; i < m_ctrlList.Count; i++)
		{
			m_ctrlList.get_Item(i).transform.localPosition = new Vector3(m_ctrlList.get_Item(i).transform.localPosition.x, m_ctrlList.get_Item(i).transform.localPosition.y, 0f);
			m_ctrlList.get_Item(i).OnStart();
		}
		BannerScroll bannerScroll = this;
		float lastNormalizeValue = (horizontalNormalizedPosition = 0f);
		bannerScroll.m_lastNormalizeValue = lastNormalizeValue;
		yield return 1;
		UpdateAllBannerCtrl(0f, p2: true);
		MoveCurBannerToCenter();
		yield return 1;
		m_bInit = true;
	}

	public void FocusToBanner(BaseBannerUICtrl p1)
	{
		float value = BannerPos(p1);
		m_curCtrl = p1;
		DOTween.To(() => horizontalNormalizedPosition, (float num) =>
		{
			horizontalNormalizedPosition = num;
		}, Mathf.Clamp01(value), 0.4f).OnComplete(() =>
		{
			m_bWaitFocus = true;
		});
	}

	private float BannerPos(BaseBannerUICtrl p1)
	{
		int num = Mathf.Max(0, m_ctrlList.IndexOf(p1));
		if (m_ctrlList.Count <= 1)
		{
			return 0f;
		}
		return (float)num / (float)(m_ctrlList.Count - 1);
	}

	public void MoveCurBannerToCenter()
	{
		float value = BannerPos(m_nextCtrl);
		if (m_curCtrl != m_nextCtrl && m_curCtrl != null)
		{
			m_curCtrl.OnLostFocus();
		}
		m_curCtrl = m_nextCtrl;
		DOTween.To(() => horizontalNormalizedPosition, (float p1) =>
		{
			horizontalNormalizedPosition = p1;
		}, Mathf.Clamp01(value), 0.4f).OnComplete(() =>
		{
			m_bWaitFocus = true;
		});
	}

	public void Update()
	{
		if (!m_bInit)
		{
			return;
		}
		if (m_curInitWidth > 0f)
		{
			float width = viewRect.rect.width;
			if (Math.Abs(m_curInitWidth - width) > 1f)
			{
				UpdateBannerCtrlSize();
				MoveCurBannerToCenter();
			}
		}
		UpdateAllBannerCtrlUpdate((horizontalNormalizedPosition > m_lastNormalizeValue) ? m_fDefBias : (0f - m_fDefBias));
		if (Mathf.Abs(m_lastNormalizeValue - horizontalNormalizedPosition) < 0.01f && m_bWaitFocus)
		{
			m_curCtrl.OnFocus();
			m_bWaitFocus = false;
		}
	}

	private void UpdateAllBannerCtrlUpdate(float p1)
	{
		UpdateAllBannerCtrl(p1);
		m_lastNormalizeValue = horizontalNormalizedPosition;
	}

	public void UpdateAllBannerCtrl(float p1 = 0f, bool p2 = false)
	{
		if (m_ctrlList == null)
		{
			return;
		}
		p1 = Mathf.Clamp(p1, -0.5f, 0.5f);
		BaseBannerUICtrl baseBannerUICtrl = null;
		RectTransform obj = content.transform as RectTransform;
		float width = (transform as RectTransform).rect.width;
		float num = obj.rect.width - width;
		float num2 = horizontalNormalizedPosition * num;
		float num3 = 0f;
		float num4 = float.MaxValue;
		float num5 = width * (0.5f + p1) + num2;
		for (int i = 0; i < m_ctrlList.Count; i++)
		{
			float num6 = num3;
			float num7 = num6 + m_ctrlList.get_Item(i).Width;
			_ = m_ctrlList.get_Item(i).Width;
			float num8 = num2 + width;
			float num9 = num2;
			float p3 = ((num6 + num7) * 0.5f - num9) / (num8 - num9);
			m_ctrlList.get_Item(i).SetAnimationFactor(p3, p2);
			float value = (num6 + num7) * 0.5f - num5;
			num3 += m_ctrlList.get_Item(i).Width;
			if (Math.Abs(value) < num4)
			{
				num4 = Math.Abs(value);
				baseBannerUICtrl = m_ctrlList.get_Item(i);
			}
		}
		if (!(m_nextCtrl != baseBannerUICtrl))
		{
			return;
		}
		if (m_nextCtrl != null)
		{
			m_nextCtrl.OnPreLostFocus();
		}
		m_nextCtrl = baseBannerUICtrl;
		if (m_nextCtrl != null)
		{
			m_nextCtrl.OnPreFocus();
			if (onFocusBanner != null)
			{
				onFocusBanner(m_nextCtrl);
			}
		}
	}

	public void Release()
	{
		for (int i = 0; i < m_ctrlList.Count; i++)
		{
			BaseBannerUICtrl baseBannerUICtrl = m_ctrlList.get_Item(i);
			baseBannerUICtrl.OnPause();
			UnityEngine.Object.DestroyImmediate(baseBannerUICtrl.gameObject);
		}
		m_ctrlList.Clear();
		m_bInit = false;
	}

	public void StopAllVideo()
	{
		for (int i = 0; i < m_ctrlList.Count; i++)
		{
			m_ctrlList.get_Item(i).OnPause();
		}
	}
}
