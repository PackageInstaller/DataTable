using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

public abstract class UserGuideUIControllerBase : UIControllerBase
{
	protected UserGuideStepInfo m_stepInfo;

	protected bool m_isEnableOperationArea;

	protected bool m_isEndStepByOperatorAreaClick;

	protected bool m_isPassEventSetting = true;

	protected Rect m_operationAreaRect;

	protected Rect m_npcDialogRect;

	protected string m_operationAreaEffectMode;

	protected List<GameObject> m_npcDialogDummyPositionList = new List<GameObject>();

	protected abstract RectTransform OperationAreaButtonRect { get; }

	protected abstract RectTransform MaskPanelLeft { get; }

	protected abstract RectTransform MaskPanelRight { get; }

	protected abstract RectTransform MaskPanelTop { get; }

	protected abstract RectTransform MaskPanelBottom { get; }

	protected abstract GameObject OperationNoticeGoCenter { get; }

	protected abstract GameObject OperationNoticeGoLeft { get; }

	protected abstract GameObject OperationNoticeGoRight { get; }

	protected abstract GameObject OperationNoticeGoTop { get; }

	protected abstract GameObject OperationNoticeGoBottom { get; }

	public event Action EventOnNextPageClicked;

	public event Action<bool> EventOnOperationAreaClicked;

	public virtual void UpdateView(UserGuideStepInfo p1, int p2, bool p3, Dictionary<string, UnityEngine.Object> p4)
	{
		bool flag = false;
		m_isEnableOperationArea = p3;
		if (m_stepInfo != p1)
		{
			flag = true;
			m_stepInfo = p1;
			m_isEndStepByOperatorAreaClick = p1.isStepEndByOpreatorAreaClick;
			m_operationAreaEffectMode = p1.OpreationAreaEffectMode;
			m_isPassEventSetting = p1.isPassEventOnStepEnd;
			m_operationAreaRect = CreateRect(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize);
			UpdateOpreationArea(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize);
			SetOperationAreaButtonEnable(p1: false);
		}
		UserGuideStepInfo.IPageInfo p5 = null;
		if (p1.m_pageList.Count != 0 && p2 < p1.m_pageList.Count)
		{
			p5 = p1.m_pageList.get_Item(p2);
		}
		UpdateNpcDialog(p5, p1.m_useNPCChat, p1.m_npcChatDummyIndex, p1.m_npcChatOffset, p4);
		if (flag)
		{
			HideOperationNotice();
			UpdateMaskPanel(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize, m_stepInfo.isShowMaskPanel);
			if (p1.isShowOperationAreaEffect)
			{
				ShowOperationAreaEffect(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize);
			}
			else
			{
				HideOperationAreaEffect();
			}
		}
		if (p3)
		{
			SetOperationAreaButtonEnable(p1: true);
			if (p1.isShowOperationNotice)
			{
				ShowOperationNotice(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize);
			}
			else
			{
				HideOperationNotice();
			}
		}
		else
		{
			SetOperationAreaButtonEnable(p1: false);
			HideOperationNotice();
		}
	}

	protected void UpdateOpreationArea(Vector2 p1, Vector2 p2)
	{
		OperationAreaButtonRect.anchoredPosition = p1;
		SetRectTransformSize(OperationAreaButtonRect, p2 * 0.8f);
	}

	protected void UpdateMaskPanel(Vector2 p1, Vector2 p2, bool p3)
	{
		SetMaskPanelEnable(p1: true);
		MaskPanelLeft.offsetMin = new Vector2(0f, OperationAreaButtonRect.offsetMin.y - 1f);
		MaskPanelLeft.offsetMax = new Vector2(OperationAreaButtonRect.offsetMax.x - OperationAreaButtonRect.rect.width - 1f, OperationAreaButtonRect.offsetMax.y + 1f);
		MaskPanelRight.offsetMin = new Vector2(OperationAreaButtonRect.offsetMax.x + 1f, OperationAreaButtonRect.offsetMin.y - 1f);
		MaskPanelRight.offsetMax = new Vector2(0f, OperationAreaButtonRect.offsetMax.y + 1f);
		MaskPanelTop.offsetMin = new Vector2(0f, OperationAreaButtonRect.offsetMax.y + 1f);
		MaskPanelTop.offsetMax = new Vector2(0f, 0f);
		MaskPanelBottom.offsetMin = new Vector2(0f, 0f);
		MaskPanelBottom.offsetMax = new Vector2(0f, OperationAreaButtonRect.offsetMin.y - 1f);
		ShowMaskPanel(p3);
	}

	protected virtual void ShowMaskPanel(bool p1)
	{
	}

	protected virtual void SetOperationAreaButtonEnable(bool p1)
	{
		OperationAreaButtonRect.gameObject.SetActive(p1);
	}

	protected void SetMaskPanelEnable(bool p1)
	{
		MaskPanelLeft.gameObject.SetActive(p1);
		MaskPanelRight.gameObject.SetActive(p1);
		MaskPanelTop.gameObject.SetActive(p1);
		MaskPanelBottom.gameObject.SetActive(p1);
	}

	protected abstract void UpdateNpcDialog(UserGuideStepInfo.IPageInfo p1, bool p2, int p3, Vector2 p4, Dictionary<string, UnityEngine.Object> p5);

	protected void ShowOperationAreaEffect(Vector2 p1, Vector2 p2)
	{
		HideOperationAreaEffectImp();
		GameObject operationAreaEffectGo = GetOperationAreaEffectGo();
		if (operationAreaEffectGo != null)
		{
			operationAreaEffectGo.SetActive(value: true);
			RectTransform obj = operationAreaEffectGo.transform as RectTransform;
			obj.anchoredPosition = p1;
			obj.sizeDelta = p2;
		}
		OnShowOperationAreaEffect();
	}

	protected virtual void OnShowOperationAreaEffect()
	{
	}

	protected abstract void HideOperationAreaEffectImp();

	protected void HideOperationAreaEffect()
	{
		SetMaskPanelEnable(p1: false);
		HideOperationAreaEffectImp();
	}

	protected void ShowOperationNotice(Vector2 p1, Vector2 p2)
	{
		HideOperationNoticeImp();
		if (OperationNoticeGoCenter != null)
		{
			OperationNoticeGoCenter.SetActive(value: true);
			(OperationNoticeGoCenter.transform as RectTransform).anchoredPosition = p1;
		}
		OnShowOpreationNotice();
	}

	protected virtual void OnShowOpreationNotice()
	{
	}

	protected void HideOperationNotice()
	{
		HideOperationNoticeImp();
	}

	protected abstract void HideOperationNoticeImp();

	protected void OnMaskPanelClicked()
	{
		MaskPanelClickedImp(p1: false);
	}

	protected void MaskPanelClickedImp(bool p1)
	{
		if (m_isEnableOperationArea)
		{
			if (!m_isEndStepByOperatorAreaClick)
			{
				OperationAreaClickedImp(p1);
			}
		}
		else if (EventOnNextPageClicked != null)
		{
			EventOnNextPageClicked();
		}
	}

	protected void OnOperationAreaClicked()
	{
		OperationAreaClickedImp(p1: true);
	}

	protected void OperationAreaClickedImp(bool p1)
	{
		if (!m_isEnableOperationArea)
		{
			MaskPanelClickedImp(p1);
		}
		else if (EventOnOperationAreaClicked != null)
		{
			EventOnOperationAreaClicked(p1);
		}
	}

	protected void SetRectTransformSize(RectTransform p1, Vector2 p2)
	{
		Vector2 size = p1.rect.size;
		Vector2 vector = p2 - size;
		p1.offsetMin -= new Vector2(vector.x * p1.pivot.x, vector.y * p1.pivot.y);
		p1.offsetMax += new Vector2(vector.x * (1f - p1.pivot.x), vector.y * (1f - p1.pivot.y));
	}

	public virtual void Reset()
	{
	}

	protected Rect CreateRect(Vector2 p1, Vector2 p2)
	{
		return new Rect(p1 - p2 / 2f, p2);
	}

	protected virtual GameObject GetOperationAreaEffectGo()
	{
		return null;
	}

	protected abstract Vector2 GetNpcDialogSize();

	protected abstract Vector2 GetOperationNoticeSize(GameObject p1);
}
