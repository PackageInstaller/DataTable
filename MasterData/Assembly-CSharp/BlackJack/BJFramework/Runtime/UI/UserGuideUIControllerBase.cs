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

	public virtual void UpdateView(UserGuideStepInfo _1, int _1, bool _1, Dictionary<string, UnityEngine.Object> _1)
	{
		bool flag = false;
		m_isEnableOperationArea = _1;
		if (m_stepInfo != _1)
		{
			flag = true;
			m_stepInfo = _1;
			m_isEndStepByOperatorAreaClick = _1.isStepEndByOpreatorAreaClick;
			m_operationAreaEffectMode = _1.OpreationAreaEffectMode;
			m_isPassEventSetting = _1.isPassEventOnStepEnd;
			m_operationAreaRect = CreateRect(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize);
			UpdateOpreationArea(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize);
			SetOperationAreaButtonEnable(_1: false);
		}
		UserGuideStepInfo.IPageInfo pageInfo = null;
		if (_1.m_pageList.Count != 0 && _1 < _1.m_pageList.Count)
		{
			pageInfo = _1.m_pageList.get_Item(_1);
		}
		UpdateNpcDialog(pageInfo, _1.m_useNPCChat, _1.m_npcChatDummyIndex, _1.m_npcChatOffset, _1);
		if (flag)
		{
			HideOperationNotice();
			UpdateMaskPanel(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize, m_stepInfo.isShowMaskPanel);
			if (_1.isShowOperationAreaEffect)
			{
				ShowOperationAreaEffect(m_stepInfo.OperationAreaCenter, m_stepInfo.OperationAreaSize);
			}
			else
			{
				HideOperationAreaEffect();
			}
		}
		if (_1)
		{
			SetOperationAreaButtonEnable(_1: true);
			if (_1.isShowOperationNotice)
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
			SetOperationAreaButtonEnable(_1: false);
			HideOperationNotice();
		}
	}

	protected void UpdateOpreationArea(Vector2 _1, Vector2 _1)
	{
		OperationAreaButtonRect.anchoredPosition = _1;
		SetRectTransformSize(OperationAreaButtonRect, _1 * 0.8f);
	}

	protected void UpdateMaskPanel(Vector2 _1, Vector2 _1, bool _1)
	{
		SetMaskPanelEnable(_1: true);
		MaskPanelLeft.offsetMin = new Vector2(0f, OperationAreaButtonRect.offsetMin.y - 1f);
		MaskPanelLeft.offsetMax = new Vector2(OperationAreaButtonRect.offsetMax.x - OperationAreaButtonRect.rect.width - 1f, OperationAreaButtonRect.offsetMax.y + 1f);
		MaskPanelRight.offsetMin = new Vector2(OperationAreaButtonRect.offsetMax.x + 1f, OperationAreaButtonRect.offsetMin.y - 1f);
		MaskPanelRight.offsetMax = new Vector2(0f, OperationAreaButtonRect.offsetMax.y + 1f);
		MaskPanelTop.offsetMin = new Vector2(0f, OperationAreaButtonRect.offsetMax.y + 1f);
		MaskPanelTop.offsetMax = new Vector2(0f, 0f);
		MaskPanelBottom.offsetMin = new Vector2(0f, 0f);
		MaskPanelBottom.offsetMax = new Vector2(0f, OperationAreaButtonRect.offsetMin.y - 1f);
		ShowMaskPanel(_1);
	}

	protected virtual void ShowMaskPanel(bool _1)
	{
	}

	protected virtual void SetOperationAreaButtonEnable(bool _1)
	{
		OperationAreaButtonRect.gameObject.SetActive(_1);
	}

	protected void SetMaskPanelEnable(bool _1)
	{
		MaskPanelLeft.gameObject.SetActive(_1);
		MaskPanelRight.gameObject.SetActive(_1);
		MaskPanelTop.gameObject.SetActive(_1);
		MaskPanelBottom.gameObject.SetActive(_1);
	}

	protected abstract void UpdateNpcDialog(UserGuideStepInfo.IPageInfo _1, bool _1, int _1, Vector2 _1, Dictionary<string, UnityEngine.Object> _1);

	protected void ShowOperationAreaEffect(Vector2 _1, Vector2 _1)
	{
		HideOperationAreaEffectImp();
		GameObject operationAreaEffectGo = GetOperationAreaEffectGo();
		if (operationAreaEffectGo != null)
		{
			operationAreaEffectGo.SetActive(value: true);
			RectTransform obj = operationAreaEffectGo.transform as RectTransform;
			obj.anchoredPosition = _1;
			obj.sizeDelta = _1;
		}
		OnShowOperationAreaEffect();
	}

	protected virtual void OnShowOperationAreaEffect()
	{
	}

	protected abstract void HideOperationAreaEffectImp();

	protected void HideOperationAreaEffect()
	{
		SetMaskPanelEnable(_1: false);
		HideOperationAreaEffectImp();
	}

	protected void ShowOperationNotice(Vector2 _1, Vector2 _1)
	{
		HideOperationNoticeImp();
		if (OperationNoticeGoCenter != null)
		{
			OperationNoticeGoCenter.SetActive(value: true);
			(OperationNoticeGoCenter.transform as RectTransform).anchoredPosition = _1;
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
		MaskPanelClickedImp(_1: false);
	}

	protected void MaskPanelClickedImp(bool _1)
	{
		if (m_isEnableOperationArea)
		{
			if (!m_isEndStepByOperatorAreaClick)
			{
				OperationAreaClickedImp(_1);
			}
		}
		else if (EventOnNextPageClicked != null)
		{
			EventOnNextPageClicked();
		}
	}

	protected void OnOperationAreaClicked()
	{
		OperationAreaClickedImp(_1: true);
	}

	protected void OperationAreaClickedImp(bool _1)
	{
		if (!m_isEnableOperationArea)
		{
			MaskPanelClickedImp(_1);
		}
		else if (EventOnOperationAreaClicked != null)
		{
			EventOnOperationAreaClicked(_1);
		}
	}

	protected void SetRectTransformSize(RectTransform _1, Vector2 _1)
	{
		Vector2 size = _1.rect.size;
		Vector2 vector = _1 - size;
		_1.offsetMin -= new Vector2(vector.x * _1.pivot.x, vector.y * _1.pivot.y);
		_1.offsetMax += new Vector2(vector.x * (1f - _1.pivot.x), vector.y * (1f - _1.pivot.y));
	}

	public virtual void Reset()
	{
	}

	protected Rect CreateRect(Vector2 _1, Vector2 _1)
	{
		return new Rect(_1 - _1 / 2f, _1);
	}

	protected virtual GameObject GetOperationAreaEffectGo()
	{
		return null;
	}

	protected abstract Vector2 GetNpcDialogSize();

	protected abstract Vector2 GetOperationNoticeSize(GameObject _1);
}
