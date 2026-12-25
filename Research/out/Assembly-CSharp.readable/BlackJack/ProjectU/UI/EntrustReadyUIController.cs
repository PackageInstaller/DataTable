using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EntrustReadyUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_returnBtn;

	[AutoBind("./Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_startBtn;

	[AutoBind("./Detail/Enegry/EnegryValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_enegryValueText;

	[AutoBind("./Detail/TargetGroup/Target/LevelTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_targetText;

	[AutoBind("./Detail/TargetGroup/TargetPlace/LevelTitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelNameText;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_titleText;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_descText;

	[AutoBind("./Detail/ItemGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy1;

	[AutoBind("./Detail/ItemGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy2;

	[AutoBind("./Detail/ItemGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy3;

	[AutoBind("./Detail/ItemGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy4;

	[AutoBind("./Detail/ItemGroup/ItemDummy5", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy5;

	public Action actionOnCloseEnd;

	public Action actionOnStartBtnClicked;

	private List<CommonItemIconUIController> m_itemCtrlList = new List<CommonItemIconUIController>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_returnBtn.onClick.AddListener(OnReturnBtnClicked);
		m_startBtn.onClick.AddListener(OnStartBtnClicked);
		InitItemSlot(m_itemDummy1);
		InitItemSlot(m_itemDummy2);
		InitItemSlot(m_itemDummy3);
		InitItemSlot(m_itemDummy4);
		InitItemSlot(m_itemDummy5);
	}

	public void UpdateView(EntrustInfo p1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		m_enegryValueText.text = p1.groupItemInfo.energyCost.ToString();
		m_titleText.text = p1.nameStr;
		m_descText.text = p1.descStr;
		m_targetText.text = ((p1.targetStrList != null && p1.targetStrList.Count > 0) ? p1.targetStrList.get_Item(0) : string.Empty);
		m_levelNameText.text = $"{p1.groupItemInfo.groupInfo.name}-{string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelFormat), p1.groupItemInfo.level)}";
		UIUtility.RefreshItemCtrlList(m_itemCtrlList, p1.itemList, p3: true);
	}

	private void OnReturnBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}

	private void OnStartBtnClicked()
	{
		if (actionOnStartBtnClicked != null)
		{
			actionOnStartBtnClicked();
		}
	}

	private void InitItemSlot(GameObject p1)
	{
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(p1.transform, p2: true, p3: false);
		m_itemCtrlList.Add(item);
	}
}
