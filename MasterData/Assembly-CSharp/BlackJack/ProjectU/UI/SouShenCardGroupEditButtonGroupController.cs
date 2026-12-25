using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardGroupEditButtonGroupController : UIControllerBase
{
	private PointDescComponent m_descComponent;

	public Action EventOnEdit1BtnClick;

	public Action EventOnEdit2BtnClick;

	public Action EventOnEdit3BtnClick;

	public Action EventOnEdit4BtnClick;

	public Action EventOnCloseBtnClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeBtn;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_detailTran;

	[AutoBind("./Detail/ButtonGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_btnParentTran;

	[AutoBind("./Detail/ButtonGroup/Button1", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_edit1Btn;

	[AutoBind("./Detail/ButtonGroup/Button1 (1)", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_edit2Btn;

	[AutoBind("./Detail/ButtonGroup/Button1 (2)", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_edit3Btn;

	[AutoBind("./Detail/ButtonGroup/Button1 (3)", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_edit4Btn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClick);
		if (null != m_edit1Btn)
		{
			m_edit1Btn.OnClick.AddListener(OnEdit1BtnClick);
		}
		if (null != m_edit2Btn)
		{
			m_edit2Btn.OnClick.AddListener(OnEdit2BtnClick);
		}
		if (null != m_edit3Btn)
		{
			m_edit3Btn.OnClick.AddListener(OnEdit3BtnClick);
		}
		if (null != m_edit4Btn)
		{
			m_edit4Btn.OnClick.AddListener(OnEdit4BtnClick);
		}
	}

	public void Show(Vector2 p1)
	{
		m_stateCtrl.SetToUIStateExtra("Show");
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_detailTran);
		RectTransform component = gameObject.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
		float num = (0f - component.rect.width) / 2f + m_detailTran.pivot.x * m_detailTran.rect.width;
		float num2 = component.rect.width / 2f - (1f - m_detailTran.pivot.x) * m_detailTran.rect.width;
		float num3 = component.rect.height / 2f - (1f - m_detailTran.pivot.y) * m_detailTran.rect.height;
		float num4 = (0f - component.rect.height) / 2f + m_detailTran.pivot.y * m_detailTran.rect.height;
		if (p1.x < num)
		{
			p1.x = num;
		}
		if (p1.x > num2)
		{
			p1.x = num2;
		}
		if (p1.y < num4)
		{
			p1.y = num4;
		}
		if (p1.y > num3)
		{
			p1.y = num3;
		}
		m_detailTran.anchoredPosition = p1;
	}

	public void Show()
	{
		m_stateCtrl.SetToUIStateExtra("Show");
	}

	public void Close()
	{
		OnCloseBtnClick();
	}

	public void ShowAllButton()
	{
		int num = ((null != m_btnParentTran) ? m_btnParentTran.childCount : 0);
		for (int i = 0; i < num; i++)
		{
			m_btnParentTran.GetChild(i).SetActiveSafely(p2: true);
		}
	}

	public void HideButton(int p1)
	{
		int num = ((null != m_btnParentTran) ? m_btnParentTran.childCount : 0);
		((p1 >= 0 && p1 < num) ? m_btnParentTran.GetChild(p1) : null).SetActiveSafely(p2: false);
	}

	private void OnCloseBtnClick()
	{
		m_stateCtrl.SetToUIStateExtra("Out");
		if (EventOnCloseBtnClick != null)
		{
			EventOnCloseBtnClick();
		}
	}

	private void OnEdit1BtnClick()
	{
		if (EventOnEdit1BtnClick != null)
		{
			EventOnEdit1BtnClick();
		}
	}

	private void OnEdit2BtnClick()
	{
		if (EventOnEdit2BtnClick != null)
		{
			EventOnEdit2BtnClick();
		}
	}

	private void OnEdit3BtnClick()
	{
		if (EventOnEdit3BtnClick != null)
		{
			EventOnEdit3BtnClick();
		}
	}

	private void OnEdit4BtnClick()
	{
		if (EventOnEdit4BtnClick != null)
		{
			EventOnEdit4BtnClick();
		}
	}
}
