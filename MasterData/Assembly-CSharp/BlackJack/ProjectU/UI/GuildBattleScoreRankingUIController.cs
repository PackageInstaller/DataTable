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

	public void InitItemPool(GameObject _1)
	{
		GameObjectUtility.AddControllerToGameObject<GuildBattleScoreRankingItemUIController>(_1);
		m_itemPool.Setup(_1, m_rankItemRoot);
	}

	public void UpdatePanel(List<GuildBattleEntityGroupInfo.EntitySummary> _1)
	{
		GuildBattleStage stage = GuildBattleMainUIUtil.GetStage();
		bool _2 = false;
		TimeSpan _3 = TimeSpan.MinValue;
		string _4 = string.Empty;
		float _5 = 1f;
		GuildBattleUtil.GetStageInfo(stage, out _4, out _3, out _2, out _5);
		m_battleStateText.text = _4;
		m_progressSlider.value = _5;
		m_leftTimeText.text = GetRemainTimeTip(_3);
		m_leftTimeText.SetActiveSafely(_2);
		foreach (GuildBattleStageProcessItemUIController processItem in m_processItemList)
		{
			processItem.UpdateItem();
		}
		m_itemPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			bool _6 = false;
			GuildBattleScoreRankingItemUIController guildBattleScoreRankingItemUIController = m_itemPool.Allocate(out _6);
			if (_6)
			{
				guildBattleScoreRankingItemUIController.Init();
				guildBattleScoreRankingItemUIController.EventOnShowPlayerSummaryButtonClick += OnPlayerSimpleInfoButtonClick;
			}
			guildBattleScoreRankingItemUIController.UpdateItem(i, _1);
		}
	}

	private void OnPlayerSimpleInfoButtonClick(UserSummary _1)
	{
		if (EventOnShowPlayerSummaryButtonClick != null)
		{
			EventOnShowPlayerSummaryButtonClick(_1);
		}
	}

	private string GetRemainTimeTip(TimeSpan _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(ConfigDataUtils._0024KGb(StringTableId.StringTableId_Common_Remain));
		if (_1.Days > 0)
		{
			string value = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Day);
			stringBuilder.Append(_1.Days.ToString());
			stringBuilder.Append(value);
		}
		string value2 = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Time_Hour);
		stringBuilder.Append(_1.Hours.ToString());
		stringBuilder.Append(value2);
		return stringBuilder.ToString();
	}
}
