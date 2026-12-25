using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCardYokaiInfoUI : BattleCardCharDetailInfoUIBase
{
	public BattleSkillDescItemUIController m_skillDetailUIController;

	public BuffDescItemUIController m_buffDetailUIController;

	[AutoBind("./MainRoot/BottomSkillInfo2/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardEffectNameText;

	[AutoBind("./MainRoot/BottomSkillInfo2/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_cardEffectScrollRect;

	[AutoBind("./MainRoot/BottomSkillInfo2/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_cardEffectDescText;

	[AutoBind("./Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy1;

	[AutoBind("./Dummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy2;

	[AutoBind("./MainRoot/Background1/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage2;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodFormationActorInfoPrefab_02.prefab";

	public static BattleCardYokaiInfoUI Create(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<BattleCardYokaiInfoUI>(Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodFormationActorInfoPrefab_02.prefab"), p1));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardEffectDescText.OnLinkClick.RemoveAllListeners();
		m_cardEffectDescText.OnLinkClick.AddListener(OnClickLinkText);
		m_skillDetailUIController = BattleSkillDescItemUIController.Create(m_dummy1.transform);
		m_skillDetailUIController.SetActiveSafely(p2: false);
		m_buffDetailUIController = BuffDescItemUIController.Create(m_dummy1.transform);
		m_buffDetailUIController.SetActiveSafely(p2: false);
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_skillDetailUIController.gameObject);
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_buffDetailUIController.gameObject);
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_bGImage2.gameObject);
	}

	public override UIProcess ShowMainUI(bool p1)
	{
		if (p1)
		{
			m_closeSelfUIWhenClickOut.OpenUI();
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = null;
		uIPlayingEffectInfo = ((!string.IsNullOrEmpty(m_cardInstanceInfo.MonsterCardConfig.CardEffectDesc)) ? new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true) : new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show1" : "Close1", p3: false, p4: true));
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public override void RefreshUI(BattleCardInstanceInfo p1, bool p2)
	{
		base.RefreshUI(p1, p2);
		m_cardEffectNameText.text = p1.MonsterCardConfig.CardEffectName;
		m_cardEffectDescText.text = p1.MonsterCardConfig.CardEffectDesc;
		UpdateLinkUIDummy();
		m_cardEffectScrollRect.ScrollToTop();
	}

	private void OnClickLinkText(string p1, string p2)
	{
		if (int.TryParse(p2, out var result))
		{
			if (p1 == "skill")
			{
				m_skillDetailUIController.UpdateSkillInfoWithId(result, SkillTypeEnum.PositiveSkill, p3: false);
			}
			else if (p1 == "buff")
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
