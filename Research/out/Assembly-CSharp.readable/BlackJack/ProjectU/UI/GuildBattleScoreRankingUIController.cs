using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildBattleScoreRankingUIController : UIControllerBase
{
	private List<GuildBattleStageProcessItemUIController> m_processItemList = new List<GuildBattleStageProcessItemUIController>();

	private GameObjectPool<GuildBattleScoreRankingItemUIController> m_itemPool = new GameObjectPool<GuildBattleScoreRankingItemUIController>();

	[AutoBind("./ProcessGroup/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_applyButton;

	[AutoBind("./ProcessGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_battleStateText;

	[AutoBind("./ProcessGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeText;

	[AutoBind("./ProcessGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_progressSlider;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rankItemRoot;

	[AutoBind("./ProcessGroup/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_processItemObj1;

	[AutoBind("./ProcessGroup/ItemGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_processItemObj2;

	[AutoBind("./ProcessGroup/ItemGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_processItemObj3;

	[AutoBind("./ProcessGroup/ItemGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_processItemObj4;

	[AutoBind("./ProcessGroup/ItemGroup5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_processItemObj5;

	public event Action<UserSummary> EventOnShowPlayerSummaryButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_processItemList.Clear();
		List<GameObject> list = new List<GameObject> { m_processItemObj1, m_processItemObj2, m_processItemObj3, m_processItemObj4, m_processItemObj5 };
		for (int i = 0; i < list.Count; i++)
		{
			GuildBattleStageProcessItemUIController guildBattleStageProcessItemUIController = GameObjectUtility.AddControllerToGameObject<GuildBattleStageProcessItemUIController>(list.get_Item(i));
			guildBattleStageProcessItemUIController.Init(i);
			m_processItemList.Add(guildBattleStageProcessItemUIController);
		}
	}

	public void InitItemPool(GameObject p1)
	{
		GameObjectUtility.AddControllerToGameObject<GuildBattleScoreRankingItemUIController>(p1);
		m_itemPool.Setup(p1, m_rankItemRoot);
	}

	public void UpdatePanel(List<GuildBattleEntityGroupInfo.EntitySummary> p1)
	{
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		bool p2 = false;
		TimeSpan p3 = TimeSpan.MinValue;
		string p4 = string.Empty;
		float p5 = 1f;
		GuildBattleUtil.GetStageInfo(stage, out p4, out p3, out p2, out p5);
		m_battleStateText.text = p4;
		m_progressSlider.value = p5;
		m_leftTimeText.text = GetRemainTimeTip(p3);
		m_leftTimeText.SetActiveSafely(p2);
		foreach (GuildBattleStageProcessItemUIController processItem in m_processItemList)
		{
			processItem.UpdateItem();
		}
		m_itemPool.Deactive();
		for (int i = 0; i < p1.Count; i++)
		{
			bool p6 = false;
			GuildBattleScoreRankingItemUIController guildBattleScoreRankingItemUIController = m_itemPool.Allocate(out p6);
			if (p6)
			{
				guildBattleScoreRankingItemUIController.Init();
				guildBattleScoreRankingItemUIController.EventOnShowPlayerSummaryButtonClick += OnPlayerSimpleInfoButtonClick;
			}
			guildBattleScoreRankingItemUIController.UpdateItem(i, p1);
		}
	}

	private void OnPlayerSimpleInfoButtonClick(UserSummary p1)
	{
		if (EventOnShowPlayerSummaryButtonClick != null)
		{
			EventOnShowPlayerSummaryButtonClick(p1);
		}
	}

	private string GetRemainTimeTip(TimeSpan p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024thb(StringTableId.StringTableId_Common_Remain));
		if (p1.Days > 0)
		{
			string value = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
			stringBuilder.Append(p1.Days.ToString());
			stringBuilder.Append(value);
		}
		string value2 = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		stringBuilder.Append(p1.Hours.ToString());
		stringBuilder.Append(value2);
		return stringBuilder.ToString();
	}
}
