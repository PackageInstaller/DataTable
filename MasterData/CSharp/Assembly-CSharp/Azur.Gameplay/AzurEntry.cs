using System;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Login;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay;

public class AzurEntry
{
	public static AzurEntry instance;

	private GameFlow m_GameFlow;

	private TagStateManager m_TagStateManager;

	private StoreManager m_StoreManager;

	private GameAudioManager m_GameAudioManager;

	private UIEntityRegistry m_UIEntityRegistry;

	private UIManager m_UIManager;

	private GameplayTagManager m_GameplayTagManager;

	private AzurWorld m_AzurWorld;

	private Action m_OnFlowEnd;

	public void Init1()
	{
		instance = this;
		GameEventCentre.RegisterAllGameEvents();
		m_GameFlow = Singleton<GameFlow>.GetInstance();
		m_GameFlow.Ctor();
		m_TagStateManager = Singleton<TagStateManager>.GetInstance();
		m_TagStateManager.Initialize();
		m_GameAudioManager = Singleton<GameAudioManager>.GetInstance();
		m_GameAudioManager.Initialize();
		m_StoreManager = Singleton<StoreManager>.GetInstance();
		m_StoreManager.Initialize();
		m_UIEntityRegistry = Singleton<UIEntityRegistry>.GetInstance();
		m_UIEntityRegistry.Initialize();
	}

	public void Init2()
	{
		m_UIManager = Singleton<UIManager>.GetInstance();
		m_UIManager.Initialize();
	}

	public void Init3()
	{
		m_GameplayTagManager = Singleton<GameplayTagManager>.GetInstance();
		m_GameplayTagManager.Initialize();
		m_AzurWorld = AzurWorld.Create();
		LoginManager.InitializeListener();
	}

	public void StartGame(Action onFlowEnd)
	{
		m_OnFlowEnd = onFlowEnd;
		BaseFlowArgs baseFlowArgs = GameFlow.pool.FetchFlowArgs<BaseFlowArgs>();
		baseFlowArgs.onFlowEnd = OnEnterGameFlowEnd;
		GameFlow.StartFlow(EFlowType.EnterGame, baseFlowArgs);
	}

	private void OnEnterGameFlowEnd()
	{
		NetManager.AddListener(CSProtoIDType.CSProtoEnterGameCallbackStart, OnEnterGame);
		m_OnFlowEnd?.Invoke();
	}

	private void OnEnterGame(int errorCode, object obj)
	{
		uint num = 0u;
		if (obj is SCEnterGameCallbackStart sCEnterGameCallbackStart)
		{
			num = sCEnterGameCallbackStart.playerId;
			TimeUtility.SyncServerTime(sCEnterGameCallbackStart.serverTime / 1000);
		}
		else if (obj is SCEnterGame sCEnterGame)
		{
			num = sCEnterGame.playerId;
		}
		Singleton<AzurCrashManager>.Instance.SetUserId(num.ToString());
		Singleton<AppMessageFeedManager>.GetInstance();
		Singleton<AppMessageFeedManager>.Instance.Initialize();
	}

	public void ExitGame()
	{
		m_StoreManager.Reset();
		CoroutineManager.Reset();
		AntiCheatManager.Logout();
		Singleton<AppMessageFeedManager>.Instance.Dispose();
		AzurWorld.Instance.Exit();
	}
}
