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

	public UIProcess CreateShowPanelState(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(int _1)
	{
		StaticActor staticActor = m_playerContext.GamePlayer._0024ahD(_1) as StaticActor;
		GameObject gameObject = m_goName.FindChild("NamePrefab");
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(staticActor._0024mGd().GetCharacterNameImgPath());
		if ((bool)asset)
		{
			GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset);
			gameObject2.transform.SetParent(m_goName.transform, worldPositionStays: false);
			gameObject2.name = "NamePrefab";
		}
		m_txtLevel.text = staticActor._0024fbC().ToString();
		ConfigDataCharacterShowInfo characterShowInfo = staticActor._0024mGd().GetCharacterShowInfo(staticActor._0024ReC());
		m_imgChar.SetSpriteSafely(AssetUtility.GetAsset<Sprite>(characterShowInfo.Head));
		ActorSignCareerCtrl.SetInfo(staticActor, m_propertyDummy);
		ConfigDataCharacterEvaluateInfo characterEvaluateInfoById = CharacterUtil.GetCharacterEvaluateInfoById(_1);
		int _2 = 0;
		m_StarItemCtrl.Show(CharacterUtil.GetCharacterEvaluateStarLevel(_1, characterEvaluateInfoById, ref _2), _2, characterEvaluateInfoById);
		Rarity _3 = Rarity.Rarity_R;
		m_WeaponItemCtrl.Show(CharacterUtil.GetCharacterEvaluateWeaponQuality(_1, characterEvaluateInfoById, ref _3, ref _2), _3, _2, characterEvaluateInfoById, staticActor);
		m_WeaponLvItemCtrl.Show(CharacterUtil.GetCharacterEvaluateWeaponEnhance(_1, characterEvaluateInfoById, ref _2), _2, (characterEvaluateInfoById != null && characterEvaluateInfoById.WeaponEnhanceList.Count > 0) ? characterEvaluateInfoById.WeaponEnhanceList.get_Item(0) : 0);
		m_EquipLvItemCtrl.Show(CharacterUtil.GetCharacterEvaluateEquipLv(_1, characterEvaluateInfoById, ref _2), _2, (characterEvaluateInfoById != null && characterEvaluateInfoById.EquipLevel.Count > 0) ? characterEvaluateInfoById.EquipLevel.get_Item(0) : 0);
		m_SoulLvItemCtrl.Show(CharacterUtil.GetCharacterEvaluateSoulLevel(_1, characterEvaluateInfoById, ref _2), _2, (characterEvaluateInfoById != null && characterEvaluateInfoById.SoulLevel.Count > 0) ? characterEvaluateInfoById.SoulLevel.get_Item(0) : 0);
		if (m_playerContext.GamePlayer._0024lpD(GameFunctionType.GameFunctionType_CharacterStargazingUI, out var _))
		{
			m_DestinyLvItemCtrl.Show(CharacterUtil.GetCharacterEvaluateDestinyLevel(_1, characterEvaluateInfoById, ref _2), _2, (characterEvaluateInfoById != null && characterEvaluateInfoById.DestinyLevel.Count > 0) ? characterEvaluateInfoById.DestinyLevel.get_Item(0) : 0);
			m_destinyState.SetToUIStateExtra("Normal");
		}
		else
		{
			m_destinyState.SetToUIStateExtra("NotOpen");
		}
		int _5 = 0;
		CharacterUtil.GetCharacterPowerLevel(_1, characterEvaluateInfoById, ref _2, ref _5);
		m_txtCurPower.text = _2.ToString();
		m_txtRecPower.text = _5.ToString();
		if (_2 < _5)
		{
			m_statePower.SetToUIStateExtra("Down", true);
		}
		else
		{
			m_statePower.SetToUIStateExtra("Normal", true);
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

	public static void SetELvState(CommonUIStateController _1, CharacterUtil.EvaluateLv _1)
	{
		switch (_1)
		{
		case CharacterUtil.EvaluateLv.A:
			_1.SetToUIStateExtra("JiaLevel", true);
			break;
		case CharacterUtil.EvaluateLv.B:
			_1.SetToUIStateExtra("YiLevel", true);
			break;
		case CharacterUtil.EvaluateLv.C:
			_1.SetToUIStateExtra("BingLevel", true);
			break;
		default:
			_1.SetToUIStateExtra("DingLevel", true);
			break;
		}
		Transform transform = ((_1 != null) ? _1.transform.Find("LowImage") : null);
		if ((bool)transform)
		{
			transform.gameObject.SetActive(_1 > CharacterUtil.EvaluateLv.B);
		}
	}
}
