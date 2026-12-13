using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class MiniFishGameAtlasUIController : UIControllerBase
{
	private GameObjectPoolIns m_fishPool = new GameObjectPoolIns();

	private MiniFishGameAtlasPoolUIController m_recordCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Root/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/BGGroup/InactivateFishTuJianButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_tujianBtn;

	[AutoBind("./Root/BGGroup/InactivateFishRecordButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_recordBtn;

	[AutoBind("./Root/ScrollViewSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchStateCtrl;

	[AutoBind("./Root/BGGroup/FishTuJianButtonStateChange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tujianStateCtrl;

	[AutoBind("./Root/BGGroup/FishRecordButtonStateChange", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_recordStateCtrl;

	[AutoBind("./Root/ScrollView1/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_poolParent;

	[AutoBind("./Root/ScrollView1/Viewport/Content/LayoutGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_poolPrefab;

	[AutoBind("./Root/ScrollView2/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_recordParent;

	[AutoBind("./Root/ScrollView2/Viewport/Content/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_recordPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fishPool.Setup(m_poolPrefab.gameObject, m_poolParent.gameObject);
		m_recordCtrl = m_recordPrefab.gameObject.AddComponent<MiniFishGameAtlasPoolUIController>();
	}

	public void UpdateView(int _1)
	{
		if (_1 == 1)
		{
			m_fishPool.Deactive();
			ConfigDataFishGameInfo configDataFishGameInfo = ConfigDataLoader.Instance.GetConfigDataFishGameInfo(FishGameUtils.GetCurrentGameId());
			int num = configDataFishGameInfo?.InitGroupInfoId.Count ?? 0;
			bool _2 = false;
			MiniFishGameAtlasPoolUIController miniFishGameAtlasPoolUIController = null;
			for (int i = 0; i < num; i++)
			{
				GameObject gameObject = m_fishPool.Allocate(out _2);
				miniFishGameAtlasPoolUIController = ((!_2) ? gameObject.GetComponent<MiniFishGameAtlasPoolUIController>() : gameObject.AddComponent<MiniFishGameAtlasPoolUIController>());
				miniFishGameAtlasPoolUIController.UpdateView(configDataFishGameInfo.InitGroupInfoId.get_Item(i));
			}
		}
		else if (GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext)
		{
			m_recordCtrl.UpdateView(projectUPlayerContext.GamePlayer._0024MOD());
		}
	}

	public UIProcess CreateProcess(string _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_stateCtrl, _1));
	}

	public UIProcess CreateProcess(int _1)
	{
		if (_1 == 1)
		{
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_switchStateCtrl, "ScrollView1"), new UIPlayingEffectInfo(m_tujianStateCtrl, "Activate"), new UIPlayingEffectInfo(m_recordStateCtrl, "Inactivate"));
		}
		string text = ((((GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext && projectUPlayerContext.GamePlayer._0024MOD().Count != 0) ? 1 : 0) <= (false ? 1 : 0)) ? "None" : "ScrollView2");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_switchStateCtrl, text), new UIPlayingEffectInfo(m_tujianStateCtrl, "Inactivate"), new UIPlayingEffectInfo(m_recordStateCtrl, "Activate"));
	}
}
