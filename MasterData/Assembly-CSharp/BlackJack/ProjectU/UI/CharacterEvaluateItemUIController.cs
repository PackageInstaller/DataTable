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

	public void ShowView(IStaticActor p1, bool p2)
	{
		m_panelState.SetToUIStateExtra("Show");
		m_growupBtn.SetActiveSafely(p2: false);
		if (CharacterUtil.GetCharacterEvaluateInfoById(p1._0024IJC()) == null)
		{
			Debug.LogError("in CharacterEvaluateItemUIController, get confEvaluateInfo error!");
			return;
		}
		ConfigDataCharacterShowInfo characterShowInfo = p1._0024Qmd().GetCharacterShowInfo(p1._0024JJC());
		m_imgChar.SetSpriteSafely(AssetUtility.GetSprite(characterShowInfo.EyesImage));
		ActorSignCareerCtrl.SetInfo(p1 as StaticActor, m_propertyDummy);
		switch (p1._0024Qmd().ActorSign)
		{
		case ActorSign.ActorSign_Electricity:
			m_propState.SetToUIStateExtra("Electricty", p2: true);
			break;
		case ActorSign.ActorSign_Fire:
			m_propState.SetToUIStateExtra("Fire", p2: true);
			break;
		case ActorSign.ActorSign_Ice:
			m_propState.SetToUIStateExtra("Ice", p2: true);
			break;
		case ActorSign.ActorSign_Light:
			m_propState.SetToUIStateExtra("Light", p2: true);
			break;
		case ActorSign.ActorSign_Shadow:
			m_propState.SetToUIStateExtra("Shadow", p2: true);
			break;
		case ActorSign.ActorSign_Dusk:
			m_propState.SetToUIStateExtra("You", p2: true);
			break;
		default:
			m_propState.SetToUIStateExtra("Light", p2: true);
			break;
		}
		m_txtLevel.SetTextSafely(p1._0024WgC().ToString());
		m_txtName.SetTextSafely(ConfigDataUtils._0024Shb(p1._0024Qmd().NameStrKey));
		for (int i = 0; i < m_goStarRoot.transform.childCount; i++)
		{
			m_goStarRoot.transform.GetChild(i).SetActiveSafely(i < p1._0024xgC());
		}
		m_txtPower.SetTextSafely(p1._0024AKC().ToString());
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(p1._0024IJC());
		int p3 = 0;
		int p4 = 0;
		CharacterUtil.EvaluateLv characterPowerLevel = CharacterUtil.GetCharacterPowerLevel(p1._0024IJC(), characterEvaluateInfoById, ref p3, ref p4);
		if (p3 < p4)
		{
			m_powerState.SetToUIStateExtra("Down", p2: true);
		}
		else
		{
			m_powerState.SetToUIStateExtra("Normal", p2: true);
		}
		characterPowerLevel = CharacterUtil.GetCharacterEvaluateWeaponEnhance(p1._0024IJC(), characterEvaluateInfoById, ref p3);
		CharacterEvaluateTipUIController.SetELvState(m_WpLv, characterPowerLevel);
		characterPowerLevel = CharacterUtil.GetCharacterEvaluateEquipLv(p1._0024IJC(), characterEvaluateInfoById, ref p3);
		CharacterEvaluateTipUIController.SetELvState(m_EquipLv, characterPowerLevel);
		characterPowerLevel = CharacterUtil.GetCharacterEvaluateSoulLevel(p1._0024IJC(), characterEvaluateInfoById, ref p3);
		CharacterEvaluateTipUIController.SetELvState(m_SoulLv, characterPowerLevel);
		if (GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out var _))
		{
			characterPowerLevel = CharacterUtil.GetCharacterEvaluateDestinyLevel(p1._0024IJC(), characterEvaluateInfoById, ref p3);
			CharacterEvaluateTipUIController.SetELvState(m_DestinyLv, characterPowerLevel);
		}
		else
		{
			m_DestinyLv.SetToUIStateExtra("NotOpen", p2: true);
		}
		m_growupBtn.SetActiveSafely(p2);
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
