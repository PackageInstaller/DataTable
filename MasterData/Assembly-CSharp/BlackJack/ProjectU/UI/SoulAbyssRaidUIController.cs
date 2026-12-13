using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssRaidUIController : UIControllerBase
{
	private UIItemList<CommonItemIconUIController> m_rewardItems = new UIItemList<CommonItemIconUIController>();

	public Action<bool> ActionOnConfirmResult;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainState;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_confirmBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_confirmBtnState;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_cancelBtn;

	[AutoBind("./Detail/DamageValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_damageValueText;

	[AutoBind("./Detail/ScrollView/Viewport/ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardItemsRoot;

	[AutoBind("./Detail/ConfirmButton/Engry/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_energyTxt;

	public void Show(long _1, int _1, List<BagItem> _1, bool _1)
	{
		m_mainState.SetToUIStateExtra("Show");
		m_rewardItems.ClearItem();
		foreach (BagItem item in _1)
		{
			CommonItemIconUIController commonItemIconUIController = m_rewardItems.CreateItem();
			commonItemIconUIController.SetItemInfo(item);
			commonItemIconUIController.ShowNorState();
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		string formatDamageNum = SoulAbyssUtility.GetFormatDamageNum(_1);
		m_damageValueText.SetTextSafely(formatDamageNum);
		m_energyTxt.SetTextSafely(_1);
		m_confirmBtnState.SetToUIStateExtra(_1 ? "Normal" : "Gray");
	}

	public void Close(Action _1)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_rewardItems.Create(m_rewardItemsRoot, m_rewardItemsRoot.transform, asset, 5, true);
		m_confirmBtn.AddClickListener(OnConfirmBtnClick);
		m_backBtn.AddClickListener(OnCancelBtnClick);
		m_cancelBtn.AddClickListener(OnCancelBtnClick);
	}

	private void OnConfirmBtnClick()
	{
		if (ActionOnConfirmResult != null)
		{
			ActionOnConfirmResult(obj: true);
		}
	}

	private void OnCancelBtnClick()
	{
		if (ActionOnConfirmResult != null)
		{
			ActionOnConfirmResult(obj: false);
		}
	}
}
