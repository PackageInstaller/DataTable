using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CharacterEvaluateTipUIController : UIControllerBase
{
	public CharacterEvaluateStarTipItem m_StarItemCtrl;

	public CharacterEvaluateWeaponTipItem m_WeaponItemCtrl;

	public CharacterEvaluateCommonTipItem m_WeaponLvItemCtrl;

	public CharacterEvaluateCommonTipItem m_EquipLvItemCtrl;

	public CharacterEvaluateCommonTipItem m_SoulLvItemCtrl;

	public CharacterEvaluateCommonTipItem m_DestinyLvItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/PropertyPanel/GoToGrowUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goGrowupBtn;

	[AutoBind("./Detail/HeroInfoPanel/InfoGroup/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goName;

	[AutoBind("./Detail/PropertyPanel/InfoGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./Detail/PropertyPanel/InfoGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./Detail/HeroInfoPanel/HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgChar;

	[AutoBind("./Detail/PropertyPanel/HeroLevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goStarItem;

	[AutoBind("./Detail/PropertyPanel/WeaponGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goWeaponItem;

	[AutoBind("./Detail/PropertyPanel/CuiHuoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goWeaponLvItem;

	[AutoBind("./Detail/PropertyPanel/JiShenGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goEquipLvItem;

	[AutoBind("./Detail/PropertyPanel/SoulGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSoulLvItem;

	[AutoBind("./Detail/PropertyPanel/AstrolabeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDestinyLvItem;

	[AutoBind("./Detail/PropertyPanel/AstrolabeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_destinyState;

	[AutoBind("./Detail/PropertyPanel/PowerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_statePower;

	[AutoBind("./Detail/PropertyPanel/PowerGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCurPower;

	[AutoBind("./Detail/PropertyPanel/PowerGroup/RecommendValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRecPower;

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action EventOnGoGrowup;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1)
	{
		StaticActor staticActor = m_playerContext.GamePlayer._0024snD(p1) as StaticActor;
		GameObject gameObject = m_goName.FindChild("NamePrefab");
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(staticActor._0024Qmd().GetCharacterNameImgPath());
		if ((bool)asset)
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset);
			gameObject2.transform.SetParent(m_goName.transform, worldPositionStays: false);
			gameObject2.name = "NamePrefab";
		}
		m_txtLevel.text = staticActor._0024WgC().ToString();
		ConfigDataCharacterShowInfo characterShowInfo = staticActor._0024Qmd().GetCharacterShowInfo(staticActor._0024JJC());
		m_imgChar.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(characterShowInfo.Head));
		ActorSignCareerCtrl.SetInfo(staticActor, m_propertyDummy);
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(p1);
		int p2 = 0;
		m_StarItemCtrl.Show(CharacterUtil.GetCharacterEvaluateStarLevel(p1, characterEvaluateInfoById, ref p2), p2, characterEvaluateInfoById);
		Rarity p3 = Rarity.Rarity_R;
		m_WeaponItemCtrl.Show(CharacterUtil.GetCharacterEvaluateWeaponQuality(p1, characterEvaluateInfoById, ref p3, ref p2), p3, p2, characterEvaluateInfoById, staticActor);
		m_WeaponLvItemCtrl.Show(CharacterUtil.GetCharacterEvaluateWeaponEnhance(p1, characterEvaluateInfoById, ref p2), p2, (characterEvaluateInfoById != null && characterEvaluateInfoById.WeaponEnhanceList.Count > 0) ? characterEvaluateInfoById.WeaponEnhanceList.get_Item(0) : 0);
		m_EquipLvItemCtrl.Show(CharacterUtil.GetCharacterEvaluateEquipLv(p1, characterEvaluateInfoById, ref p2), p2, (characterEvaluateInfoById != null && characterEvaluateInfoById.EquipLevel.Count > 0) ? characterEvaluateInfoById.EquipLevel.get_Item(0) : 0);
		m_SoulLvItemCtrl.Show(CharacterUtil.GetCharacterEvaluateSoulLevel(p1, characterEvaluateInfoById, ref p2), p2, (characterEvaluateInfoById != null && characterEvaluateInfoById.SoulLevel.Count > 0) ? characterEvaluateInfoById.SoulLevel.get_Item(0) : 0);
		if (m_playerContext.GamePlayer._0024dVD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out var _))
		{
			m_DestinyLvItemCtrl.Show(CharacterUtil.GetCharacterEvaluateDestinyLevel(p1, characterEvaluateInfoById, ref p2), p2, (characterEvaluateInfoById != null && characterEvaluateInfoById.DestinyLevel.Count > 0) ? characterEvaluateInfoById.DestinyLevel.get_Item(0) : 0);
			m_destinyState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_destinyState.SetToUIStateExtra("NotOpen");
		}
		int p5 = 0;
		CharacterUtil.GetCharacterPowerLevel(p1, characterEvaluateInfoById, ref p2, ref p5);
		m_txtCurPower.text = p2.ToString();
		m_txtRecPower.text = p5.ToString();
		if (p2 < p5)
		{
			m_statePower.SetToUIStateExtra("Down", p2: true);
		}
		else
		{
			m_statePower.SetToUIStateExtra("Normal", p2: true);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnBack.AddClickListener(OnCloseCb);
		m_goGrowupBtn.AddClickListener(OnGoGrowupClick);
		m_StarItemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEvaluateStarTipItem>(m_goStarItem);
		m_WeaponItemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEvaluateWeaponTipItem>(m_goWeaponItem);
		m_WeaponLvItemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEvaluateCommonTipItem>(m_goWeaponLvItem);
		m_EquipLvItemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEvaluateCommonTipItem>(m_goEquipLvItem);
		m_SoulLvItemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEvaluateCommonTipItem>(m_goSoulLvItem);
		m_DestinyLvItemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEvaluateCommonTipItem>(m_goDestinyLvItem);
	}

	private void OnCloseCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnGoGrowupClick()
	{
		if (EventOnGoGrowup != null)
		{
			EventOnGoGrowup();
		}
	}

	public static void SetELvState(CommonUIStateController p1, CharacterUtil.EvaluateLv p2)
	{
		switch (p2)
		{
		case CharacterUtil.EvaluateLv.A:
			p1.SetToUIStateExtra("JiaLevel", p2: true);
			break;
		case CharacterUtil.EvaluateLv.B:
			p1.SetToUIStateExtra("YiLevel", p2: true);
			break;
		case CharacterUtil.EvaluateLv.C:
			p1.SetToUIStateExtra("BingLevel", p2: true);
			break;
		default:
			p1.SetToUIStateExtra("DingLevel", p2: true);
			break;
		}
		Transform transform = ((p1 != null) ? p1.transform.Find("LowImage") : null);
		if ((bool)transform)
		{
			transform.gameObject.SetActive(p2 > CharacterUtil.EvaluateLv.B);
		}
	}
}
