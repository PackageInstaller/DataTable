using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HotSpringMainUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIStateController;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/GameStartButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_gameStartButton;

	[AutoBind("./Root/ButtonButtonGroup/PoolButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_levelButton;

	[AutoBind("./Root/MainTitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./Root/ButtonButtonGroup/PoolButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelUIStateCtrl;

	[AutoBind("./Root/ButtonButtonGroup/PoolButton/Text/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level1Text;

	[AutoBind("./Root/ButtonButtonGroup/PoolButton/Text/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level2Text;

	[AutoBind("./Root/ButtonButtonGroup/PoolButton/Text/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level3Text;

	[AutoBind("./Root/ButtonButtonGroup/PoolButton/Text/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_level4Text;

	[AutoBind("./Root/ButtonButtonGroup/RightBottomGroup/FriendnessButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_likabilityButton;

	[AutoBind("./Root/ButtonButtonGroup/RightBottomGroup/RewardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achievementButton;

	[AutoBind("./Root/PlayerScorePanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scoreTipUICtrl;

	[AutoBind("./Root/PlayerScorePanel/TextMask/TextGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerNameText;

	[AutoBind("./Root/PlayerScorePanel/TextMask/TextGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_playerScoreText;

	protected override void OnBindFiledsCompleted()
	{
		m_scoreTipUICtrl.SetActiveSafely(_1: false);
	}

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIStateController, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView()
	{
		int startLevelId = HotSpringGameUtil.HardestLevelIdCanPlay();
		int num = ConfigDataLoader.Instance.GetAllConfigDataHotSpringLevelInfo().Values.ToList().FindIndex((ConfigDataHotSpringLevelInfo configDataHotSpringLevelInfo) => configDataHotSpringLevelInfo.ID == startLevelId) + 1;
		if (num <= 0)
		{
			num = 1;
		}
		m_levelUIStateCtrl.SetToUIStateExtra(num.ToString(), true);
		UpdateLevelName();
	}

	public void UpdateBroadcast()
	{
		StopGetBroadcastInfo();
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (gamePlayer == null)
		{
			return;
		}
		if (!gamePlayer._0024etd())
		{
			HotSpringGetBroadcastInfoNetwork hotSpringGetBroadcastInfoNetwork = new HotSpringGetBroadcastInfoNetwork();
			hotSpringGetBroadcastInfoNetwork.Start();
			hotSpringGetBroadcastInfoNetwork.EventOnStop += (Task task) =>
			{
				if (task is HotSpringGetBroadcastInfoNetwork { Result: 0 })
				{
					InvokeRepeating("ShowBroadcastScore", 0f, 5f);
				}
			};
		}
		else
		{
			InvokeRepeating("ShowBroadcastScore", 0f, 5f);
		}
	}

	public void StopGetBroadcastInfo()
	{
		CancelInvoke("ShowBroadcastScore");
	}

	private void ShowBroadcastScore()
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		if (!gamePlayer._0024etd())
		{
			m_scoreTipUICtrl.SetToUIStateExtra("Close", true, false);
			return;
		}
		HotSpringBroadcastInfo hotSpringBroadcastInfo = gamePlayer._0024Etd();
		int score = hotSpringBroadcastInfo.Score;
		ConfigDataHotSpringGameInfo configDataHotSpringGameInfo = GameStaticVar.gamePlayer._0024BxD();
		if (configDataHotSpringGameInfo != null && score >= configDataHotSpringGameInfo.ShowMinScore && score <= configDataHotSpringGameInfo.ShowMaxScore)
		{
			m_playerNameText.text = hotSpringBroadcastInfo.Name;
			string format = ConfigDataUtils._0024KGb(StringTableId.StringTableId_HotSpringBroadcastTipFormat);
			m_playerScoreText.text = string.Format(format, m_level4Text.text, score.ToString());
			m_scoreTipUICtrl.SetToUIStateExtra("Show");
		}
	}

	private void UpdateLevelName()
	{
		Text[] array = new Text[4] { m_level1Text, m_level2Text, m_level3Text, m_level4Text };
		List<ConfigDataHotSpringLevelInfo> list = ConfigDataLoader.Instance.GetAllConfigDataHotSpringLevelInfo().Values.ToList();
		for (int i = 0; i < list.Count; i++)
		{
			array[i].text = ConfigDataUtils._0024kGb(list.get_Item(i).NameStrKey);
		}
	}
}
