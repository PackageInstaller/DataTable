using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulTemplateRecommendMainUIController : UIControllerBase
{
	public Action ActionOnCloseBtnClick;

	public Action ActionOnNextRecBatchClick;

	public Action<IEnumerable<int>> ActionOnImportBtnClick;

	private SoulTemplateListPanelUIController m_recListPanelCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/LeftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recListPanelRoot;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_templateDetailPanelRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_recListPanelCtrl = GameObjectUtility.AddControllerToGameObject<SoulTemplateListPanelUIController>(m_recListPanelRoot);
		if (m_recListPanelCtrl != null)
		{
			m_recListPanelCtrl.ActionOnNextBatchBtnClick = () =>
			{
				if (ActionOnNextRecBatchClick != null)
				{
					ActionOnNextRecBatchClick();
				}
			};
			m_recListPanelCtrl.ActionOnPreviewTemplateChange = OnPreviewTemplateChange;
		}
		m_closeBtn.AddClickListener(OnCloseBtnClick);
	}

	public void ShowUI()
	{
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnCloseBtnClick != null)
		{
			ActionOnCloseBtnClick();
		}
	}

	private void OnPreviewTemplateChange(int _1)
	{
	}
}
