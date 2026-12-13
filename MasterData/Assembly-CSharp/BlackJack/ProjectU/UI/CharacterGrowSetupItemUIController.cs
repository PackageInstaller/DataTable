using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterGrowSetupItemUIController : UIControllerBase
{
	public StaticActor m_staticActor;

	public GameFunctionType m_gameFunctionType;

	public bool m_isSelect;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_toggle;

	[AutoBind("./Toggle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_toggleUIStateCtrl;

	[AutoBind("./Toggle/SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	public event Action<StaticActor, GameFunctionType, bool> EventOnItemClick;

	public void ShowItem(StaticActor _1, GameFunctionType _1)
	{
		m_staticActor = _1;
		m_gameFunctionType = _1;
		string text = string.Empty;
		bool flag = CharacterUtil.IsCharGameFuncSel(_1, _1, _1: true);
		bool flag2 = UIUtility.CheckFunctionOpen(_1, _1: false);
		bool flag3 = CharacterUtil.IsCharRedPointCloseByAllBtn(_1._0024QeC());
		bool flag4 = _1 == GameFunctionType.GameFunctionType_CharacterCompose;
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_CharacterCompose:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterGrowSetupTip1);
			break;
		case GameFunctionType.GameFunctionType_InnerPower:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterGrowSetupTip2);
			break;
		case GameFunctionType.GameFunctionType_WeaponEnhance:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterGrowSetupTip3);
			break;
		case GameFunctionType.GameFunctionType_EquipEnhance:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterGrowSetupTip4);
			break;
		case GameFunctionType.GameFunctionType_SoulStarUp:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterGrowSetupTip5);
			break;
		case GameFunctionType.GameFunctionType_EquipEnhantment:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterGrowSetupTip6);
			break;
		case GameFunctionType.GameFunctionType_DivineWeapon:
			text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_CharacterGrowSetupTip7);
			break;
		}
		m_isSelect = false;
		m_nameText.text = text;
		bool flag5 = !flag2 || (flag3 && !flag4);
		m_toggle.interactable = !flag5;
		m_selectObj.SetActiveSafely(flag & flag2);
		m_stateCtrl.SetToUIStateExtra((_1 == GameFunctionType.GameFunctionType_CharacterCompose) ? "Special" : "Normal");
		if (flag5)
		{
			m_toggleUIStateCtrl.SetToUIStateExtra("Grey");
			return;
		}
		m_toggleUIStateCtrl.SetToUIStateExtra(flag ? "Select" : "Unselect");
		m_isSelect = flag;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggle.onClick.AddListener(OnItemClick);
	}

	private void OnItemClick()
	{
		if (EventOnItemClick != null)
		{
			EventOnItemClick(m_staticActor, m_gameFunctionType, m_isSelect);
		}
	}
}
