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

public class CharacterEvaluateItemUIController : UIControllerBase
{
	public Action EventOnClick;

	public Action EventOnGrowup;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BgColorState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClick;

	[AutoBind("./GrowUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_growupBtn;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgChar;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./CharNameGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./CharNameGroup/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStarRoot;

	[AutoBind("./CombatPowerGroup/CombatPowerText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPower;

	[AutoBind("./CombatPowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_powerState;

	[AutoBind("./CuiHuoLevel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_WpLv;

	[AutoBind("./JiShenLevel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_EquipLv;

	[AutoBind("./SoulLevel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_SoulLv;

	[AutoBind("./AstrolabeLevel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_DestinyLv;

	public void ShowView(IStaticActor _1, bool _1)
	{
		m_panelState.SetToUIStateExtra("Show");
		m_growupBtn.SetActiveSafely(_1: false);
		if (CharacterUtil.GetCharacterEvaluateInfoById(_1._0024MIC()) == null)
		{
			Debug.LogError("in CharacterEvaluateItemUIController, get confEvaluateInfo error!");
			return;
		}
		ConfigDataCharacterShowInfo characterShowInfo = _1._0024Old().GetCharacterShowInfo(_1._0024NIC());
		m_imgChar.SetSpriteSafely(AssetUtility.GetSprite(characterShowInfo.EyesImage));
		ActorSignCareerCtrl.SetInfo(_1 as StaticActor, m_propertyDummy);
		switch (_1._0024Old().ActorSign)
		{
		case ActorSign.ActorSign_Electricity:
			m_propState.SetToUIStateExtra("Electricty", true);
			break;
		case ActorSign.ActorSign_Fire:
			m_propState.SetToUIStateExtra("Fire", true);
			break;
		case ActorSign.ActorSign_Ice:
			m_propState.SetToUIStateExtra("Ice", true);
			break;
		case ActorSign.ActorSign_Light:
			m_propState.SetToUIStateExtra("Light", true);
			break;
		case ActorSign.ActorSign_Shadow:
			m_propState.SetToUIStateExtra("Shadow", true);
			break;
		case ActorSign.ActorSign_Dusk:
			m_propState.SetToUIStateExtra("You", true);
			break;
		default:
			m_propState.SetToUIStateExtra("Light", true);
			break;
		}
		m_txtLevel.SetTextSafely(_1._0024bFC().ToString());
		m_txtName.SetTextSafely(ConfigDataUtils._0024MGb(_1._0024Old().NameStrKey));
		for (int i = 0; i < m_goStarRoot.transform.childCount; i++)
		{
			m_goStarRoot.transform.GetChild(i).SetActiveSafely(i < _1._0024BFC());
		}
		m_txtPower.SetTextSafely(_1._0024dJC().ToString());
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(_1._0024MIC());
		int _2 = 0;
		int _3 = 0;
		CharacterUtil.EvaluateLv characterPowerLevel = CharacterUtil.GetCharacterPowerLevel(_1._0024MIC(), characterEvaluateInfoById, ref _2, ref _3);
		if (_2 < _3)
		{
			m_powerState.SetToUIStateExtra("Down", true);
		}
		else
		{
			m_powerState.SetToUIStateExtra("Normal", true);
		}
		characterPowerLevel = CharacterUtil.GetCharacterEvaluateWeaponEnhance(_1._0024MIC(), characterEvaluateInfoById, ref _2);
		CharacterEvaluateTipUIController.SetELvState(m_WpLv, characterPowerLevel);
		characterPowerLevel = CharacterUtil.GetCharacterEvaluateEquipLv(_1._0024MIC(), characterEvaluateInfoById, ref _2);
		CharacterEvaluateTipUIController.SetELvState(m_EquipLv, characterPowerLevel);
		characterPowerLevel = CharacterUtil.GetCharacterEvaluateSoulLevel(_1._0024MIC(), characterEvaluateInfoById, ref _2);
		CharacterEvaluateTipUIController.SetELvState(m_SoulLv, characterPowerLevel);
		if (GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out var _))
		{
			characterPowerLevel = CharacterUtil.GetCharacterEvaluateDestinyLevel(_1._0024MIC(), characterEvaluateInfoById, ref _2);
			CharacterEvaluateTipUIController.SetELvState(m_DestinyLv, characterPowerLevel);
		}
		else
		{
			m_DestinyLv.SetToUIStateExtra("NotOpen", true);
		}
		m_growupBtn.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnClick.AddClickListener(OnClick);
		m_growupBtn.AddClickListener(OnGrowupClick);
	}

	public void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick();
		}
	}

	private void OnGrowupClick()
	{
		if (EventOnGrowup != null)
		{
			EventOnGrowup();
		}
	}
}
