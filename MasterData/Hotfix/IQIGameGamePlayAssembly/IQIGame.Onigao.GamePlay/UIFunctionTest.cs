using System;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using IQIGame.USDK;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIFunctionTest : UIBaseWindow
{
	protected class UIB_UIFunctionTest
	{
		public ExButton btn_Pay { get; protected set; }

		public ExButton btn_UserCenter { get; protected set; }

		public ExButton btn_Level { get; protected set; }

		public ExButton btn_LocalLevel { get; protected set; }

		public ExButton btn_LocalBattle { get; protected set; }

		public ExButton btn_Battle { get; protected set; }

		public ExButton btn_Room { get; protected set; }

		public ExButtonBack btn_Close { get; protected set; }

		public ExButton btn_Logout { get; protected set; }

		public ExButton btn_Exit { get; protected set; }

		public ExInputField input_Text { get; protected set; }

		public ExButton btn_Switch { get; protected set; }

		public ExButton btn_LocalTestLevel { get; protected set; }

		public ExButton btn_TestWindow { get; protected set; }

		public ExButton btn_Story { get; protected set; }

		public ExButton btn_Live2D { get; protected set; }

		public ExButton btn_Puzzle { get; protected set; }

		public ExButton btn_Screen { get; protected set; }

		public ExButton btn_PrintAbHistory { get; protected set; }

		public ExButton btn_HomeLand { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btn_Pay", out var value);
			btn_Pay = value;
			__binding.TryGetVariableValue<ExButton>("btn_UserCenter", out var value2);
			btn_UserCenter = value2;
			__binding.TryGetVariableValue<ExButton>("btn_Level", out var value3);
			btn_Level = value3;
			__binding.TryGetVariableValue<ExButton>("btn_LocalLevel", out var value4);
			btn_LocalLevel = value4;
			__binding.TryGetVariableValue<ExButton>("btn_LocalBattle", out var value5);
			btn_LocalBattle = value5;
			__binding.TryGetVariableValue<ExButton>("btn_Battle", out var value6);
			btn_Battle = value6;
			__binding.TryGetVariableValue<ExButton>("btn_Room", out var value7);
			btn_Room = value7;
			__binding.TryGetVariableValue<ExButtonBack>("btn_Close", out var value8);
			btn_Close = value8;
			__binding.TryGetVariableValue<ExButton>("btn_Logout", out var value9);
			btn_Logout = value9;
			__binding.TryGetVariableValue<ExButton>("btn_Exit", out var value10);
			btn_Exit = value10;
			__binding.TryGetVariableValue<ExInputField>("input_Text", out var value11);
			input_Text = value11;
			__binding.TryGetVariableValue<ExButton>("btn_Switch", out var value12);
			btn_Switch = value12;
			__binding.TryGetVariableValue<ExButton>("btn_LocalTestLevel", out var value13);
			btn_LocalTestLevel = value13;
			__binding.TryGetVariableValue<ExButton>("btn_TestWindow", out var value14);
			btn_TestWindow = value14;
			__binding.TryGetVariableValue<ExButton>("btn_Story", out var value15);
			btn_Story = value15;
			__binding.TryGetVariableValue<ExButton>("btn_Live2D", out var value16);
			btn_Live2D = value16;
			__binding.TryGetVariableValue<ExButton>("btn_Puzzle", out var value17);
			btn_Puzzle = value17;
			__binding.TryGetVariableValue<ExButton>("btn_Screen", out var value18);
			btn_Screen = value18;
			__binding.TryGetVariableValue<ExButton>("btn_PrintAbHistory", out var value19);
			btn_PrintAbHistory = value19;
			__binding.TryGetVariableValue<ExButton>("btn_HomeLand", out var value20);
			btn_HomeLand = value20;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFunctionTest",
		layer = EUILayer.Normal
	};

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFunctionTest ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIFunctionTest();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		ui.btn_Close.AddClickEvent(() =>
		{
			Close();
		});
		if (Singleton<SDKModule>.Instance.IsSDKMode())
		{
			ui.btn_UserCenter.SetActive(isActive: true);
			ui.btn_Pay.SetActive(isActive: true);
			ui.btn_UserCenter.AddClickEvent(OnClickUserCenter);
			ui.btn_Pay.AddClickEvent(OnBtnPayClicked);
		}
		else
		{
			ui.btn_UserCenter.SetActive(isActive: false);
			ui.btn_Pay.SetActive(isActive: false);
		}
		ui.btn_Level.AddClickEvent(OnClickLevel);
		ui.btn_LocalLevel.AddClickEvent(OnClickLocalLevel);
		ui.btn_LocalTestLevel.AddClickEvent(OnClickLocalTestLevel);
		ui.btn_Battle.AddClickEvent(OnClickBattle);
		ui.btn_LocalBattle.AddClickEvent(OnClickLocalBattle);
		ui.btn_Logout.AddClickEvent(OnClickLogout);
		ui.btn_Switch.AddClickEvent(OnClickSwitch);
		ui.btn_Exit.AddClickEvent(OnClickExit);
		ui.btn_TestWindow.AddClickEvent(OnClickTestWindow);
		ui.btn_Story.AddClickEvent(OnClickStory);
		ui.btn_Puzzle.AddClickEvent(OnClickPuzzle);
		ui.btn_Screen.AddClickEvent(OnClickScreen);
		ui.btn_PrintAbHistory.AddClickEvent(OnClickPrintAbHistory);
		ui.btn_HomeLand.AddClickEvent(OnClickHomeLand);
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	private async void OnClickExit()
	{
		if (Singleton<SDKModule>.Instance.IsSDKMode())
		{
			IQIUSDK.Instance.exit();
			return;
		}
		await Singleton<GameServerModule>.Instance.Logout();
		await UniTask.Delay(500);
		Application.Quit();
	}

	private async void OnClickLogout()
	{
		if (Singleton<SDKModule>.Instance.IsSDKMode())
		{
			IQIUSDK.Instance.logout();
			return;
		}
		await Singleton<GameServerModule>.Instance.Logout();
		Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
	}

	private async void OnClickSwitch()
	{
		if (Singleton<SDKModule>.Instance.IsSDKMode())
		{
			IQIUSDK.Instance.switchAccount();
			return;
		}
		await Singleton<GameServerModule>.Instance.Logout();
		Singleton<ProcedureFSM>.Instance.ChangeState<ProcedureReset>();
	}

	private async void OnBtnPayClicked()
	{
		if (Singleton<SDKModule>.Instance.IsSDKMode())
		{
			LoginRequesCreateOrderData data = new LoginRequesCreateOrderData
			{
				serverId = GameDataCenter.CurrGameServerInfo.serverId,
				areaId = GameDataCenter.CurrGameServerInfo.areaId,
				uid = GameDataCenter.PlayerData.uid,
				pid = GameDataCenter.PlayerData.pid.ToString(),
				pname = GameDataCenter.PlayerData.playerName,
				goodsId = Convert.ToInt32(ui.input_Text.text),
				extraParams = "test extraParams"
			};
			LoginResponseCreateOrder loginResponseCreateOrder = await new LoginWebRequest<LoginResponseCreateOrder>().SendRequest(data);
			PaymentParameters orderInfo = new PaymentParameters
			{
				productId = loginResponseCreateOrder.data.goodsId.ToString(),
				cpOrderId = loginResponseCreateOrder.data.orderId,
				cpExtras = loginResponseCreateOrder.data.extraParams
			};
			IQIUSDK.Instance.pay(orderInfo, Singleton<SDKModule>.Instance.GetRoleInfo());
		}
	}

	private void OnClickLevel()
	{
		int levelCid = 101;
		if (ui.input_Text.text != "")
		{
			levelCid = Convert.ToInt32(ui.input_Text.text);
		}
		SendEnterLevel(levelCid, isLocal: false);
	}

	private async void SendEnterLevel(int levelCid, bool isLocal)
	{
		RequestEnterLevelPOD requestPOD = new RequestEnterLevelPOD
		{
			levelCid = levelCid,
			local = isLocal
		};
		await LevelModule.NetCore.CS_requestEnter(requestPOD);
	}

	private void OnClickLocalLevel()
	{
		int levelCid = 101;
		if (ui.input_Text.text != "")
		{
			levelCid = Convert.ToInt32(ui.input_Text.text);
		}
		SendEnterLevel(levelCid, isLocal: true);
	}

	private void OnClickLocalTestLevel()
	{
		SendEnterLevel(1, isLocal: true);
	}

	private async void OnClickBattle()
	{
		if ((await GameCmdModule.NetCore.CS_exec("start_battle", "1 -1 false")).IsSuccess)
		{
			Close();
		}
	}

	private async void OnClickLocalBattle()
	{
		int.TryParse(ui.input_Text.text, out var result);
		if (result <= 0)
		{
			result = 1;
		}
		await Singleton<BattleManager>.Instance.CreateLocalFakeBattle(result);
	}

	private void OnClickUserCenter()
	{
		IQIUSDK.Instance.extraFunc(ExtraFuncType.USER_CENTER);
	}

	private void OnClickTestWindow()
	{
		ManagerCenter.UI.ShowWindow<UITestWindow>();
	}

	private void OnClickStory()
	{
		string rStoryName = ui.input_Text.text;
		if (string.IsNullOrEmpty(rStoryName))
		{
			return;
		}
		if (int.TryParse(rStoryName, out var result))
		{
			StartByID(result);
			return;
		}
		if (rStoryName.IndexOf('/') == -1)
		{
			rStoryName = "default/" + rStoryName;
		}
		Start();
		void Start()
		{
			Close();
			Singleton<StoryManager>.Instance.StartStory(rStoryName, 0).Forget();
		}
		void StartByID(int storyID)
		{
			Close();
			Singleton<StoryManager>.Instance.StartPlayStoryById(storyID).Forget();
		}
	}

	private void OnClickPuzzle()
	{
		if (int.TryParse(ui.input_Text.text, out var nAdvID))
		{
			ShowPuzzle(nAdvID).Forget();
			Close();
		}
		async UniTaskVoid ShowPuzzle(int advId)
		{
			await Singleton<PuzzleAdvModule>.Instance.Show(nAdvID);
		}
	}

	private void OnClickScreen()
	{
		switch (ui.input_Text.text)
		{
		case "1":
			Screen.SetResolution(3840, 2160, FullScreenMode.Windowed);
			break;
		case "2":
			Screen.SetResolution(1024, 540, FullScreenMode.Windowed);
			break;
		case "11":
			Screen.SetResolution(3840, 2160, FullScreenMode.FullScreenWindow);
			break;
		case "22":
			Screen.SetResolution(1024, 540, FullScreenMode.FullScreenWindow);
			break;
		case "111":
			Screen.SetResolution(3840, 2160, FullScreenMode.MaximizedWindow);
			break;
		case "222":
			Screen.SetResolution(1024, 540, FullScreenMode.MaximizedWindow);
			break;
		case "1111":
			Screen.SetResolution(3840, 2160, FullScreenMode.ExclusiveFullScreen);
			break;
		case "2222":
			Screen.SetResolution(1024, 540, FullScreenMode.ExclusiveFullScreen);
			break;
		}
	}

	private void OnClickPrintAbHistory()
	{
		PrintAbHistory();
	}

	public static void PrintAbHistory()
	{
	}

	private void OnClickHomeLand()
	{
		Singleton<HomeLandModule>.Instance.EnterHomeLand().Forget();
	}

	protected override void OnDispose()
	{
	}
}
