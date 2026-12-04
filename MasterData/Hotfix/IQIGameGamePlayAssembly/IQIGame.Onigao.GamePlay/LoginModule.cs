using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.USDK;
using NetProtocol.POD;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace IQIGame.Onigao.GamePlay;

public class LoginModule : Singleton<LoginModule>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadLoginBulletinsAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<LoginResponseGetBulletins> _003C_003Et__builder;

		public LoginModule _003C_003E4__this;

		private int _003CloadVersion_003E5__2;

		private UniTask<LoginResponseGetBulletins>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LoginModule loginModule = _003C_003E4__this;
			LoginResponseGetBulletins result2;
			try
			{
				UniTask<LoginResponseGetBulletins>.Awaiter awaiter;
				if (num != 0)
				{
					_003CloadVersion_003E5__2 = ++loginModule._bulletinLoadVersion;
					LoginRequesGetBulletinsData data = new LoginRequesGetBulletinsData();
					awaiter = new LoginWebRequest<LoginResponseGetBulletins>().SendRequest(data).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				LoginResponseGetBulletins result = awaiter.GetResult();
				if (_003CloadVersion_003E5__2 != loginModule._bulletinLoadVersion)
				{
					result2 = result;
				}
				else if (result == null)
				{
					LogGame.LogWarning("登录公告请求失败，继续登录流程.");
					result2 = null;
				}
				else if (result.code != 0)
				{
					LogGame.LogWarning($"Login bulletin request returned code {result.code}, continue login flow.");
					result2 = result;
				}
				else if ((result.data?.bulletins?.Count).GetValueOrDefault() == 0)
				{
					loginModule.CurrentLoginBulletins = result;
					result2 = result;
				}
				else
				{
					result.data.bulletins.Sort((BulletinInfo a, BulletinInfo b) => b.sort.CompareTo(a.sort));
					loginModule.CurrentLoginBulletins = result;
					result2 = result;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private bool logging;

	private int _bulletinLoadVersion;

	private GameObject _mainCamera;

	private bool _inLoginScene;

	private LoginSceneLoader _sceneLoader;

	public LoginResponseGetBulletins CurrentLoginBulletins { get; private set; }

	public bool inLoginScene => _inLoginScene;

	private LoginModule()
	{
	}

	public async UniTaskVoid LoginGameAsync(LoginResponseServerInfo selectServer, LoginResponseUserLogin userLoginResponse)
	{
		if (logging)
		{
			return;
		}
		logging = true;
		Dictionary<string, object> eventData = new Dictionary<string, object>
		{
			{ "event_id", "20004" },
			{ "sl_server_id", selectServer.serverId }
		};
		try
		{
			NetSession netSession = await Singleton<NetManager>.Instance.ConnectToChannel("Game", CGameNetHandler.Instance, Singleton<GameServerModule>.Instance, selectServer.serverIp, selectServer.port);
			if (netSession == null)
			{
				NoticeModule.ShowNoticeNoCall(NoticeConstant.ID_NET_ERROR_ON_CONNECT_GAME_SERVER);
				eventData.Add("service_state", "2");
				Singleton<SDKModule>.Instance.Track(eventData);
				return;
			}
			if (!(await netSession.ConnectServer(userLoginResponse.data.token, selectServer.serverId, userLoginResponse.data.accountServerId)))
			{
				eventData.Add("service_state", "2");
				Singleton<SDKModule>.Instance.Track(eventData);
				return;
			}
		}
		finally
		{
			logging = false;
		}
		eventData.Add("service_state", "1");
		Singleton<SDKModule>.Instance.Track(eventData);
		GameDataCenter.CurrGameServerInfo = selectServer;
		if (Singleton<SDKModule>.Instance.IsSDKMode())
		{
			IQIUSDK.Instance.roleSelectServer(Singleton<SDKModule>.Instance.CreateDefaultRole());
		}
		Singleton<LoadPlayerModule>.Instance.RequestRoleList(userLoginResponse.data.uid, selectServer.serverId).Forget();
	}

	public UniTask<LoginResponseUserLogin> LoginUserAsync(LoginRequestBaseData loginRequestBaseData)
	{
		return new LoginWebRequest<LoginResponseUserLogin>().SendRequest(loginRequestBaseData);
	}

	[AsyncStateMachine(typeof(_003CLoadLoginBulletinsAsync_003Ed__9))]
	public UniTask<LoginResponseGetBulletins> LoadLoginBulletinsAsync()
	{
		_003CLoadLoginBulletinsAsync_003Ed__9 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<LoginResponseGetBulletins>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void ClearLoginBulletins()
	{
		_bulletinLoadVersion++;
		CurrentLoginBulletins = null;
	}

	public async UniTask ShowLoginView()
	{
		_sceneLoader = new LoginSceneLoader();
		_sceneLoader.AddAsyncPreloadFinal(() => ManagerCenter.UI.ShowWindowAsync<UILogin>());
		await ManagerCenter.Scene.LoadAbSceneAsync("Login", LoadSceneMode.Single, _sceneLoader);
		_mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
		_inLoginScene = true;
		MsgDispatcher.AddListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnBattleStart);
		MsgDispatcher.AddListener<int>(MsgEventType.BattleView_Exit, OnBattleExit);
		MsgDispatcher.AddListener(MsgEventType.Story_EnterScene, OnStoryStart);
		MsgDispatcher.AddListener(MsgEventType.Story_ExitScene, OnStoryExit);
	}

	public void HideUILogin()
	{
		ManagerCenter.UI.CloseWindow<UILogin>();
	}

	public void ExitLoginView()
	{
		if (!_inLoginScene)
		{
			LogGame.LogError("当前不在登录场景，不要重复调用。");
			return;
		}
		MsgDispatcher.RemoveListener<BattleEnterPOD>(MsgEventType.BattleView_Start, OnBattleStart);
		MsgDispatcher.RemoveListener<int>(MsgEventType.BattleView_Exit, OnBattleExit);
		MsgDispatcher.RemoveListener(MsgEventType.Story_EnterScene, OnStoryStart);
		MsgDispatcher.RemoveListener(MsgEventType.Story_ExitScene, OnStoryExit);
		ManagerCenter.UI.CloseWindow<UILogin>();
		_mainCamera = null;
		_sceneLoader = null;
		_inLoginScene = false;
	}

	private void OnBattleStart(BattleEnterPOD battleEnterPOD)
	{
		HideView();
		ManagerCenter.UI.CloseAllWindow();
	}

	private void OnBattleExit(int nMonsterGroup)
	{
		ShowView();
	}

	private void OnStoryStart()
	{
		HideView();
	}

	private void OnStoryExit()
	{
		ShowView();
	}

	private void HideView()
	{
		_mainCamera.SetActive(value: false);
	}

	private void ShowView()
	{
		_mainCamera.SetActive(value: true);
	}
}
