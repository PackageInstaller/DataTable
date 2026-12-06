using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

internal class HotApp : HotBehaviour
{
	private static HotApp _inst;

	public static IAPHelper IAPHelper;

	private bool _IsEditor;

	private float _time = 60f;

	private string _timeStart = string.Empty;

	private string _timeEnd = string.Empty;

	public static AndroidJavaObject jo;

	private static bool _created;

	private Coroutine _timerHeatBeat;

	private const int _intervalTime = 10;

	public bool isEnterGame;

	private float _lastTestDelay;

	private bool _inExiting;

	private float _fpsInterval = 0.5f;

	private float _timePassed;

	private int _frameCount;

	private float _fps;

	private bool _start;

	private bool _stop;

	public static bool DelayShowHotFix;

	private Coroutine _asynStrengthAddCoroutine;

	public static HotApp inst
	{
		[CompilerGenerated]
		get
		{
			return _inst;
		}
	}

	public bool IsEditor
	{
		[CompilerGenerated]
		get
		{
			return _IsEditor;
		}
	}

	public bool IsInGame => WMSceneManager.inst.CurSceneData.cmd != Scenes.LoginScene;

	public static void Init(CallbackVoid callback)
	{
		if (_inst == null)
		{
			GameObject gameObject = new GameObject("HotApp");
			Object.DontDestroyOnLoad(gameObject);
			HotApp hotApp = gameObject.AddHotComponent<HotApp>();
			_inst = hotApp;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			jo = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			IAPHelper = IAPHelper.Instance;
			if (!LoginHelper.IsApple())
			{
			}
		}
		_inst.StartCoroutine(BeginInit(callback));
	}

	private static IEnumerator BeginInit(CallbackVoid callback)
	{
		GotoGameScene(LoadSceneMode.Additive);
		yield return 0;
		SceneManager.UnloadSceneAsync("Startup");
		yield return 0;
		UIRootCtrl.Init();
		AlertManager.DefaultCanvas = UIRootCtrl.inst.canvas_top.GetComponent<Canvas>();
		WMUIAnimation.InitUIRoot(UIRootCtrl.inst.defaultPanel.transform, UIRootCtrl.inst.canvasSize);
		if (!_created)
		{
			_created = true;
			_inst.OnCreate();
		}
		_inst.OnInit();
		callback();
	}

	private void OnCreate()
	{
		_IsEditor = WMUtilPlatform.IsEditor;
		UIRootCtrl.inst.InitDefaultPanelHorizontalOffset();
		RpcClient.inst.OnSpecialError += (string code, string defaultMsg) =>
		{
			Debug.LogError("current recieve code:" + code);
			if (code == RpcClient.SESSION_EXPIRED)
			{
				LocalPlayer.inst.ReEnterGame();
			}
			else
			{
				GotoLoginView();
				AlertManager.Show(HotBehaviour.LANG("530"));
			}
		};
		RpcClient.inst.OnRpcBackWithObjData += ClientCache.ProcessDefaultRespond;
		RpcClient.inst.OnDisconnected += (string realIp, object realPortObj) =>
		{
			Debug.LogError("OnDisconnected");
		};
		RpcClient.inst.OnReconnected += () =>
		{
			if (isEnterGame)
			{
				Debug.LogError("OnReconnected ReEnterGame");
				LocalPlayer.inst.ReEnterGame();
			}
		};
		RegisterBroadcast();
		HotQualitySetting.InitQualityLevelSetting();
		Time.fixedDeltaTime = 1f / 30f;
		ABTestUrl.Show();
		if (AppOptions.inst.testSmallRange)
		{
			Define.CreateRange = 3f;
			Define.IndicatorRange = 6f;
		}
		WMUtils.Assert(Define.CreateRange <= Define.IndicatorRange);
		WMAntiCheat.InitCallbackOnCheated((string errmsg) =>
		{
			GotoLoginView();
			AlertManager.Show(errmsg);
		});
		if (!_IsEditor && WMUtilPlatform.OSPlatform == WMOSPlatform.IOS)
		{
			InvokeRepeating("CheckNetWorkStatus", 0f, 1f);
		}
		if (!_IsEditor && WMUtilPlatform.OSPlatform == WMOSPlatform.WIN)
		{
			GameSettingHelper.InitPCResolutionSetting();
		}
	}

	private void ShowAchieve2(int name, object obj)
	{
	}

	private void CheckNetWorkStatus()
	{
		if (Application.internetReachability == NetworkReachability.NotReachable)
		{
			RpcClient.inst.Disconnect();
		}
	}

	public void OnInit()
	{
	}

	public void StopHeartBeats()
	{
		LoginBase.inst.StopHeartBeats();
		StopCoroutine(_timerHeatBeat);
		_timerHeatBeat = null;
	}

	public void StartHeartBeats()
	{
		if (_timerHeatBeat != null)
		{
			StopCoroutine(_timerHeatBeat);
			_timerHeatBeat = null;
		}
		_timerHeatBeat = StartCoroutine(YieldHeartBeats());
	}

	private IEnumerator YieldHeartBeats()
	{
		while (true)
		{
			yield return new WaitForSecondsRealtime(10f);
			LoopHeatBeat();
		}
	}

	private void LoopHeatBeat()
	{
		if (!isEnterGame)
		{
			Debug.LogError("Not yet enter the game");
			return;
		}
		if (!inst.IsInGame)
		{
			Debug.LogError("Not yet in the game");
			return;
		}
		try
		{
			int count = LoginNeteaseNoHot.HeartBeatInfoList.Count;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("count", (object)count);
			dictionary.set_Item("lastInfo", (object)((count != 0) ? LoginNeteaseNoHot.HeartBeatInfoList.get_Item(count - 1) : string.Empty));
			_timeStart = WMUtilTime.TickMS().ToString();
			RpcClient.inst.Rpc("main.logic_player.on_recvPlayerHeart", dictionary, (object rst) =>
			{
				if (WMUtilPlatform.IsEditor)
				{
					Debug.Log("heart beats succes");
				}
				_timeEnd = WMUtilTime.TickMS().ToString();
				Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
				if (!(dictionary2.get_Item("checkSuccess").ToString() == "1"))
				{
					LoginNetease.UploadNHPCollectData();
				}
				LoginNeteaseNoHot.HeartBeatInfoList.Clear();
			}, (string err) =>
			{
				Debug.LogWarning("on_recvPlayerHeart error: " + err);
			});
		}
		catch
		{
			Debug.LogError("尝试：on_recvPlayerHeart：错误");
		}
	}

	private void GotoStartupWithAlert(string tips)
	{
		if (Startup.isInStartupScene)
		{
			Debug.LogError("启动场景不能跳转到启动场景！");
			return;
		}
		AlertManager.ShowModalWithOnlyOk(tips, () =>
		{
			GotoStartup();
		}, string.Empty);
	}

	public void GotoStartup()
	{
		if (Startup.isInStartupScene)
		{
			Debug.LogError("启动场景不能跳转到启动场景！");
			return;
		}
		ClearClient();
		if (UIRootCtrl.inst != null)
		{
			HotBehaviour.Destroy(UIRootCtrl.inst.gameObject);
		}
		HotBehaviour.Destroy(GameAudioManger.Inst.gameObject);
		HotBehaviour.Destroy(WMSceneManager.inst.gameObject);
		WMTimer.DestroyManager();
		DOTween.Clear();
		HotHelper.UnloadAllHotObjects();
		Startup.ChangeToStartupScene();
	}

	private void GotoLoginWithAlert(string tips)
	{
		if (Startup.isInStartupScene)
		{
			Debug.LogError("启动场景不能跳转到登陆界面！");
			return;
		}
		AlertManager.ShowModalWithOnlyOk(tips, () =>
		{
			LoginBase.inst.LogOut3rd();
		}, string.Empty);
	}

	public void GotoLoginView()
	{
		if (Startup.isInStartupScene)
		{
			Debug.LogError("启动场景不能跳转到登陆界面！");
			return;
		}
		ClearClient();
		WMSceneManager.inst.Forward(Scenes.LoginScene);
	}

	public static void GotoGameScene(LoadSceneMode mode = LoadSceneMode.Single)
	{
		WMResources.LoadSceneAB("Scenes/Game.unity");
		if (mode == LoadSceneMode.Additive)
		{
			SceneManager.LoadScene("Game", mode);
		}
		else
		{
			SceneManager.LoadScene("Game");
		}
	}

	public void ClearClient()
	{
		if (GameCtrl.IsTestModel())
		{
			Define.EntryTestMap = false;
		}
		if (!Startup.isInStartupScene && WMSceneManager.inst.CurSceneData.cmd != Scenes.LoginScene)
		{
			ConfigSystem.Reset();
			RpcClient.inst.Reset();
			RpcHttpClient.inst.ClearUid();
			LocalPlayer.inst.Clear();
			ClientCache.Clear();
			StopAsynStrengthAddTick();
		}
		isEnterGame = false;
		NetworkStatusManager.inst.Reset();
		inst.StopHeartBeats();
		if (BaseBattleScene.IsInBattle && GameCtrl.inst != null)
		{
			GameCtrl.inst.ForceBattleComplete(string.Empty);
		}
		if (BattleEditScene.inst != null)
		{
			BattleEditScene.inst.BeginUnloadBattle();
		}
		PlayerGuideCtrl.Reset();
		LoginBase.inst.lastLoginRst = null;
		GameAudioManger.Inst.ClearAll();
		StoryManager.Inst.ForceClose();
		GuidePointerCtrl.Inst.Reset();
		UnitAnimCtrl.ClearClipCache();
		RollNotice.ClearRollNotice();
		if (GuideScriptManager.Inst != null)
		{
			GuideScriptManager.Inst.Clear();
			GuideScriptManager.Inst.DestorySelf();
		}
	}

	public override void Update()
	{
		if (Input.GetKey(KeyCode.Escape) && !_inExiting)
		{
			_inExiting = true;
			LoginBase.inst.Exit(() =>
			{
				_inExiting = false;
			});
		}
		if (AppOptions.inst.testBackToLogin)
		{
			AppOptions.inst.testBackToLogin = false;
			GotoLoginWithAlert("Test Back To Loading");
		}
		if (AppOptions.inst.testBackToStartup)
		{
			AppOptions.inst.testBackToStartup = false;
			GotoStartupWithAlert("Test Back To Startup");
		}
		if (_lastTestDelay != AppOptions.inst.testNetDelay)
		{
			_lastTestDelay = AppOptions.inst.testNetDelay;
			RpcClient.inst.TestDelay = AppOptions.inst.testNetDelay;
		}
	}

	private static int GetUseMemory()
	{
		int result = -1;
		if (WMUtilPlatform.OSPlatform == WMOSPlatform.ANDROID)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass(LoginNeteaseNoHot.MainJavaClass);
			result = (int)androidJavaClass2.CallStatic<float>("GetMemory", new object[1] { androidJavaObject });
		}
		else if (WMUtilPlatform.OSPlatform != WMOSPlatform.IOS)
		{
		}
		return result;
	}

	public void GetTotalUseMemory()
	{
		if (WMUtilPlatform.OSPlatform == WMOSPlatform.ANDROID)
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaClass androidJavaClass2 = new AndroidJavaClass(LoginNeteaseNoHot.MainJavaClass);
			string text = androidJavaClass2.Call<string>("GetPurchasesHistoryRecord", new object[1] { androidJavaObject });
		}
		else if (WMUtilPlatform.OSPlatform != WMOSPlatform.IOS)
		{
		}
	}

	private static int CheckMemory(string Str)
	{
		return 0;
	}

	public void DelayCall(float delaySeconds, CallBackVoid cb)
	{
		StartCoroutine(delayCall(delaySeconds, cb));
	}

	private IEnumerator delayCall(float delaySeconds, CallBackVoid cb)
	{
		yield return new WaitForSeconds(delaySeconds);
		cb();
	}

	private void RegisterBroadcast()
	{
		RpcClient.inst.On("UPDATE_HOT_RES", (object rst) =>
		{
			Debug.Log("收到热更新推送");
			if (BaseBattleScene.IsInBattle || BattleEditScene.inst != null)
			{
				DelayShowHotFix = true;
			}
			else if (UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CommonResScene") != null)
			{
				DelayShowHotFix = true;
			}
			else
			{
				ShowForceHotFixAlert();
			}
		}, this);
		RpcClient.inst.On("UPDATE_STATIC_RES", (object rst) =>
		{
			Debug.Log("收到静态库更新推送");
			if (BaseBattleScene.IsInBattle || BattleEditScene.inst != null)
			{
				DelayShowHotFix = true;
			}
			else if (UIRootCtrl.inst.defaultPanel.gameObject.FindChild("CommonResScene") != null)
			{
				DelayShowHotFix = true;
			}
			else
			{
				ShowForceHotFixAlert();
			}
		}, this);
		RpcClient.inst.On("KICKOUT_OFFLINE", (object rst) =>
		{
			Debug.Log("收到踢人推送，回到登陆界面并提示");
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string text = HotBehaviour.LANG("529");
			if (dictionary.ContainsKey("msg") && !string.IsNullOrEmpty(dictionary.get_Item("msg").ToString()))
			{
				text = dictionary.get_Item("msg").ToString();
				AlertManager.ShowModalWithOnlyOk(text, null, string.Empty);
			}
			else if (dictionary.ContainsKey("ANTIADDICTION") && !string.IsNullOrEmpty(dictionary.get_Item("ANTIADDICTION").ToString()))
			{
				text = dictionary.get_Item("ANTIADDICTION").ToString();
				AlertManager.ShowAntiAddiction(text);
			}
			GotoLoginView();
		}, this);
		RpcClient.inst.On("SERVER_MAINTANCE", (object rst) =>
		{
			Debug.Log("收到维护推送，回到登陆界面并提示");
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string content = WMLanguageBuiltin.GetLoadedString(WMLanguageBuiltin.serverMaintenance);
			if (dictionary.ContainsKey("msg") && !string.IsNullOrEmpty(dictionary.get_Item("msg").ToString()))
			{
				content = dictionary.get_Item("msg").ToString();
			}
			GotoLoginView();
			NoticeTipSceneCtrl.GetDialog(content);
		}, this);
		RpcClient.inst.On("rollNotice", (object rst) =>
		{
			Debug.Log("收到跑马灯公告推送" + WMJson.Serialize(rst));
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("content") as Dictionary<string, object>;
			string msg = dictionary2.get_Item("cn").ToString();
			RollNotice.AddMsg(msg);
		}, this);
		RpcClient.inst.On("LOGIN_AGAIN", (object rst) =>
		{
			Debug.Log("收到顶号推送，回到登陆界面并提示");
			GotoLoginView();
			AlertManager.ShowModalWithOnlyOk(HotBehaviour.LANG("530"), null, string.Empty);
		}, this);
		RpcClient.inst.On("rechargeCMD", (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			ClientCache.ProcessDefaultRespond(dictionary.get_Item("resource"), string.Empty);
			if (WMSceneManager.inst.CurSceneData.cmd == Scenes.ShopMainScene)
			{
				ShopMainSceneCtrl shopMainSceneCtrl = (ShopMainSceneCtrl)WMSceneManager.inst.CurScene;
				shopMainSceneCtrl.RefreshCoins();
			}
			if (dictionary.get_Item("activityId").ToString() != "-1" && dictionary.get_Item("goodsId").ToString() != string.Empty)
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicAdvMonthCardBaseConfig.get_Item(dictionary.get_Item("activityId").ToString());
				int stageId = 0;
				string text = dictionary.get_Item("goodsId").ToString();
				if (text == readOnlyDictionary.get_Item("goods_id_1").ToString())
				{
					stageId = 1;
				}
				else if (text == readOnlyDictionary.get_Item("goods_id_2").ToString())
				{
					stageId = 2;
				}
				else if (text == readOnlyDictionary.get_Item("goods_id_3").ToString())
				{
					stageId = 3;
				}
				if (WMSceneManager.inst.CurSceneData.cmd == Scenes.AdvancedMonthlyCardScene)
				{
					AdvMonthCardSceneCtrl advMonthCardSceneCtrl = (AdvMonthCardSceneCtrl)WMSceneManager.inst.CurScene;
					advMonthCardSceneCtrl.ReqAndRefresh();
					GameObject gameObject = UIRootCtrl.inst.defaultPanel.gameObject.FindChild("AdvMonthCardStageBuyDialog");
					if (gameObject != null)
					{
						AdvMonthCardStageBuyDialogCtrl hotComponent = gameObject.GetHotComponent<AdvMonthCardStageBuyDialogCtrl>();
						hotComponent.RefreshDialog(stageId);
					}
				}
				else
				{
					RpcClient.inst.RpcWait("main.logic_activity.on_getAllAdvMonthCardLvAwards", null, (object obj) =>
					{
						Dictionary<string, object> dictionary2 = obj as Dictionary<string, object>;
						CommonResSceneCtrl.inst.ShowItems(dictionary2.get_Item("awardsInfo").ToString(), null, isDrawCard: false);
					}, (string err) =>
					{
						AlertManager.ShowMini(err);
						Debug.LogError("AdvMonthCardSceneCtrl.OnClickGetAllAwards error: " + err.ToString());
					});
				}
			}
			if (dictionary.get_Item("getRes").ToString() != string.Empty)
			{
				CommonResSceneCtrl.inst.ShowRechargeDeliveryRes(dictionary.get_Item("getRes").ToString(), null);
			}
			string key = dictionary.get_Item("goodsId").ToString();
			if (LogicCache.DicGoodsConfig.ContainsKey(key))
			{
				IReadOnlyDictionary<string, string> readOnlyDictionary2 = LogicCache.DicGoodsConfig.get_Item(key);
				string text2 = LogicCache.DicGoodsConfig.get_Item(key).get_Item("real_money_discount_price");
				if (LoginHelper.IsAppsFlyer())
				{
					AppsFlyerManager.Instance.SendPurchaseEvent(text2);
				}
				if (Startup.buildConfig.productId == "wmsdk_cn_juliang")
				{
					float num = float.Parse(text2);
					WMUtils.AndroidCall("OnJuliangPay", readOnlyDictionary2.get_Item("goods_type"), readOnlyDictionary2.get_Item("name"), readOnlyDictionary2.get_Item("goods_id"), 1, "wx_ali", "rmb", true, (int)num);
				}
			}
		}, this);
		RpcClient.inst.On("ACHIEVEMENT_NAMW", (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			string msg = dictionary.get_Item("name").ToString();
			AlertManager.ShowAchievement(msg);
		}, this);
		RpcClient.inst.On("RFH_BIG_MON_CARD_DAY_MIS", (object rst) =>
		{
			AdvMonthCardSceneCtrl.ClearShowMissionRPCookie(MissionType.AdvMonCardDaily);
		}, this);
		RpcClient.inst.On("RFH_BIG_MON_CARD_WEEK_MIS", (object rst) =>
		{
			AdvMonthCardSceneCtrl.ClearShowMissionRPCookie(MissionType.AdvMonCardWeekly);
		}, this);
		RpcClient.inst.On("refreshGuideStepCMD", (object rst) =>
		{
			LocalPlayer.inst.model.InitFeatureInfo(rst as Dictionary<string, object>);
		}, this);
		RpcClient.inst.On("refreshUnlockFeatureCMD", (object rst) =>
		{
			LocalPlayer.inst.model.RefreshUnlockFeatrue(rst);
		}, this);
		RpcClient.inst.On("UPDATE_ONLINE_TIME", (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			if (dictionary.ContainsKey("today_online_time"))
			{
				LocalPlayer.inst.model.RefreshToDayOnlineTime(int.Parse(dictionary.get_Item("today_online_time").ToString()));
			}
			if (dictionary.ContainsKey("ANTIADDICTION") && !string.IsNullOrEmpty(dictionary.get_Item("ANTIADDICTION").ToString()))
			{
				AlertManager.ShowAntiAddiction(dictionary.get_Item("ANTIADDICTION").ToString());
			}
			LocalPlayer.inst.model.CheckOnLineBuryingPoint();
		}, this);
		RpcClient.inst.On("UPDATE_DRAWCARD_COUNT", (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			CheckSDKEventUploadDrawCard(int.Parse(dictionary.get_Item("DrawCardCount").ToString()));
		}, this);
		RpcClient.inst.On("UPDATE_DEFEAT_ENEMY_COUNT", (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			CheckSDKEventUploadDefeatCount(int.Parse(dictionary.get_Item("defeatEnemyConut").ToString()));
		}, this);
		RpcClient.inst.On("REFRESH_DAILY_FIVE_TIME", (object rst) =>
		{
			LocalPlayer.inst.model.need_sign_in = true;
			LocalPlayer.inst.model.ReshaDecisionList.Clear();
		}, this);
		RpcClient.inst.On("REFRESH_ACTIVITY_DOUBLE_TIMES", (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> doubleInfo = dictionary.get_Item("double_info") as Dictionary<string, object>;
			LocalPlayer.inst.model.RefreshActivityDoubleTimes(doubleInfo);
		}, this);
	}

	private void CheckSDKEventUploadDrawCard(int drawCardCount)
	{
		int draw_card_count = LocalPlayer.inst.model.draw_card_count;
		LocalPlayer.inst.model.draw_card_count = drawCardCount;
	}

	private void CheckSDKEventUploadDefeatCount(int enemyCount)
	{
		int defeat_enemy_count = LocalPlayer.inst.model.defeat_enemy_count;
		LocalPlayer.inst.model.defeat_enemy_count = enemyCount;
	}

	public static void ShowForceHotFixAlert()
	{
		DelayShowHotFix = false;
		if (WMHotAppDomain.HotType == WMHotType.ILRuntime)
		{
			inst.GotoStartupWithAlert(HotBehaviour.LANG("528"));
			return;
		}
		AlertManager.ShowModalWithOnlyOk(HotBehaviour.LANG("562"), () =>
		{
			LoginBase.inst.DoExit();
		}, string.Empty);
	}

	private void OnApplicationQuit()
	{
		if (!WMUtilPlatform.IsEditor && WMUtilPlatform.OSPlatform == WMOSPlatform.WIN)
		{
			WMHotAppDomain.inst?.Dispose();
		}
	}

	private void OnDestroy()
	{
		_inst = null;
	}

	public void StartAsynStrengthAddTick()
	{
		if (_asynStrengthAddCoroutine != null)
		{
			StopCoroutine(_asynStrengthAddCoroutine);
		}
		_asynStrengthAddCoroutine = StartCoroutine(AsynStrengthAddTick());
	}

	private void StopAsynStrengthAddTick()
	{
		if (_asynStrengthAddCoroutine != null)
		{
			StopCoroutine(_asynStrengthAddCoroutine);
			_asynStrengthAddCoroutine = null;
		}
	}

	private IEnumerator AsynStrengthAddTick()
	{
		while (true)
		{
			LocalPlayer.inst.model.RefreshSelfAsynStrength();
			yield return new WaitForSecondsRealtime(1f);
		}
	}
}
