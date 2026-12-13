using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardSpellInfoUI : BattleCardDetailInfoUIBase
{
	public BattleSkillDescItemUIController m_skillDetailUIController;

	public BuffDescItemUIController m_buffDetailUIController;

	[AutoBind("./MainRoot/CenterBasicInfo/Movement", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_durationRoot;

	[AutoBind("./MainRoot/CenterBasicInfo/AttackRange", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_AttackRangeRoot;

	[AutoBind("./MainRoot/CenterBasicInfo/Category", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_CategoryRoot;

	[AutoBind("./MainRoot/CenterBasicInfo/Range", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillRangeRoot;

	[AutoBind("./MainRoot/CenterBasicInfo/Category/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_CategoryValue;

	[AutoBind("./MainRoot/CenterBasicInfo/Movement/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_durationValue;

	[AutoBind("./MainRoot/CenterBasicInfo/Range/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillRangeValue;

	[AutoBind("./MainRoot/CenterBasicInfo/AttackRange/Value", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_AttackRangeValue;

	[AutoBind("./MainRoot/BottomSkillInfo/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_skillDesScrollView;

	[AutoBind("./MainRoot/BottomSkillInfo/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_skillNameText;

	[AutoBind("./MainRoot/BottomSkillInfo/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDesText;

	[AutoBind("./Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy1;

	[AutoBind("./Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy2;

	[AutoBind("./MainRoot/TopActorInfo/PassiveTag", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_passiveTag;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampBattleCommon_ABS/SearchGodFormationActorInfoPrefab_03.prefab";

	public static BattleCardSpellInfoUI Create(Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleCardSpellInfoUI>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CampBattleCommon_ABS/SearchGodFormationActorInfoPrefab_03.prefab"), _1));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillDesText.OnLinkClick.RemoveAllListeners();
		m_skillDesText.OnLinkClick.AddListener(OnClickLinkText);
		m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_dummy1.transform);
		m_skillDetailUIController.SetActiveSafely(_1: false);
		m_buffDetailUIController = BuffDescItemUIController.Create(m_dummy1.transform);
		m_buffDetailUIController.SetActiveSafely(_1: false);
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDetailUIController.gameObject);
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_buffDetailUIController.gameObject);
	}

	public override void RefreshUI(BattleCardInstanceInfo _1, bool _1)
	{
		base.RefreshUI(_1, _1);
		m_skillDesScrollView.ScrollToTop();
		m_skillNameText.text = _1.SpellCardConfig.EffectName;
		m_skillDesText.text = _1.SpellCardConfig.EffectDesc;
		SouShenUIUtility.ShowSkillDescByInfoTool(_1.CardConfigId, m_durationValue, m_CategoryValue, m_skillRangeValue, m_AttackRangeValue, m_durationRoot, m_CategoryRoot, m_skillRangeRoot, m_AttackRangeRoot);
		if (SouShenUIUtility.IsCastSkillSpellCard(_1.CardConfigId))
		{
			m_durationRoot.SetActiveSafely(_1: true);
			m_AttackRangeRoot.SetActiveSafely(_1: true);
		}
		else
		{
			m_durationRoot.SetActiveSafely(_1: false);
			m_AttackRangeRoot.SetActiveSafely(_1: false);
		}
		UpdateLinkUIDummy();
	}

	public void RefreshRefinerSkill(ControllerId _1)
	{
		m_selfIsRight = true;
		m_leftRightUiState.SetToUIStateExtra(m_selfIsRight ? "Right" : "Left", true);
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024BqC(_1);
		m_nameText.text = battleActorSouShenMonsterRefiner._0024bHA().SpellEffectName;
		m_skillDesText.text = battleActorSouShenMonsterRefiner._0024bHA().SpellEffectDesc;
		m_manaCostText.text = battleActorSouShenMonsterRefiner._0024BHA().ToString();
		bool flag = BattleCardGameHelper.GetPlayerRefiner()._0024bHA().SpellEffects.IsNullOrEmpty();
		m_manaCostText.SetActiveSafely(!flag);
		m_skillNameText.text = StringTableId.StringTableId_SouShenSkillTitle.GetString();
		m_cardIcon.sprite = AssetUtility.GetSprite(battleActorSouShenMonsterRefiner._0024bHA().SepllIcon);
		SouShenUIUtility.ShowRefinerSkillDescByInfoTool(_1, m_durationValue, m_CategoryValue, m_skillRangeValue, m_AttackRangeValue, m_durationRoot, m_CategoryRoot, m_skillRangeRoot, m_AttackRangeRoot);
		m_skillDesScrollView.ScrollToTop();
		m_passiveTag.SetActiveSafely(flag);
		UpdateLinkUIDummy();
	}

	private void OnClickLinkText(string _1, string _1)
	{
		if (int.TryParse(_1, out var result))
		{
			if (_1 == "skill")
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, _1: false);
			}
			else if (_1 == "buff")
			{
				m_buffDetailUIController.UpdateAndShow(result);
			}
		}
	}

	private void UpdateLinkUIDummy()
	{
		if (m_selfIsRight)
		{
			m_skillDetailUIController.m_parentRectTransform.gameObject.SetParent(m_dummy1);
			m_buffDetailUIController.gameObject.SetParent(m_dummy1);
		}
		else
		{
			m_skillDetailUIController.m_parentRectTransform.gameObject.SetParent(m_dummy2);
			m_buffDetailUIController.gameObject.SetParent(m_dummy2);
		}
		m_skillDetailUIController.m_parentRectTransform.localPosition = Vector3.zero;
		m_buffDetailUIController.transform.localPosition = Vector3.zero;
	}
}
