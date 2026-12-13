using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameBossDetailUICtrl : UIControllerBase
{
	private SkillDescUIController m_skillDescUICtrl;

	private List<GameObject> m_strategyGoList = new List<GameObject>();

	private StaticActor m_bossActor;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_bGButton;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_closeButton;

	[AutoBind("./Root/TransformParent/Viewport/Content/StrategyGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_strategyGroup;

	[AutoBind("./SkillDescList", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_skillDescListGo;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_skillDescUICtrl = GameObjectUtility.AddControllerToGameObject<SkillDescUIController>(m_skillDescListGo);
	}

	public override void Clear()
	{
		base.Clear();
		if (m_skillDescUICtrl != null)
		{
			m_skillDescUICtrl.Clear();
		}
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		int num = GameStaticVar.gamePlayer._0024RkD();
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(num);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataBotGameEntryInfo.BattleSceneId);
		RepeatedField<int> strategies = ConfigDataLoader.Instance.GetConfigDataStrategyInfo(configDataBattleSceneInfo.Strategy).Strategies;
		int i;
		for (i = 0; i < strategies.Count; i++)
		{
			if (i >= m_strategyGoList.Count)
			{
				GameObject item = GameObjectUtility.CloneGameObject(m_strategyGroup, m_strategyGroup.transform.parent);
				m_strategyGoList.Add(item);
			}
			GameObject gameObject = m_strategyGoList.get_Item(i);
			gameObject.SetActiveSafely(_1: true);
			ConfigDataStrategyContent configDataStrategyContent = ConfigDataLoader.Instance.GetConfigDataStrategyContent(strategies.get_Item(i));
			gameObject.FindChild("TopicText").GetComponent<Text>().SetTextSafely(configDataStrategyContent.Title);
			gameObject.FindChild("Text").GetComponent<Text>().SetTextSafely(configDataStrategyContent.Desc);
		}
		for (; i < m_strategyGoList.Count; i++)
		{
			m_strategyGoList.get_Item(i).SetActiveSafely(_1: false);
		}
		if (m_bossActor == null)
		{
			m_bossActor = StaticActor.Builder._0024OoB(configDataBotGameEntryInfo.OutBattleBossId, ConfigDataCharacterLevelInfo.CharLevelMax) as StaticActor;
		}
		m_skillDescUICtrl.SkillDescUpdateAndShow(m_bossActor, false, false);
	}
}
