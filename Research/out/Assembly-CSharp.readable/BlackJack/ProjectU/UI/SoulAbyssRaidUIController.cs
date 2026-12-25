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

	public void Show(long p1, int p2, List<BagItem> p3, bool p4)
	{
		m_mainState.SetToUIStateExtra("Show");
		m_rewardItems.ClearItem();
		foreach (BagItem item in p3)
		{
			CommonItemIconUIController commonItemIconUIController = m_rewardItems.CreateItem();
			commonItemIconUIController.SetItemInfo(item);
			commonItemIconUIController.ShowNorState();
			commonItemIconUIController.RegisterDefaultItemClick();
		}
		string formatDamageNum = SoulAbyssUtility.GetFormatDamageNum(p1);
		m_damageValueText.SetTextSafely(formatDamageNum);
		m_energyTxt.SetTextSafely(p2);
		m_confirmBtnState.SetToUIStateExtra(p4 ? "Normal" : "Gray");
	}

	public void Close(Action p1)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (p1 != null)
			{
				p1();
			}
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_rewardItems.Create(m_rewardItemsRoot, m_rewardItemsRoot.transform, asset, 5, p5: true);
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
