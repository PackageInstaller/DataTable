#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Performance;
using CSnap.Setting;
using CSnap.UIFramework;
using CustomGamePlay;
using Main.Client;
using Model;
using Net;
using ProtoCsmsg;
using ProtoObject;
using TMPro;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CSnap.Client;

public class GMPanelController : APanelController
{
	private enum eGMFunc
	{
		OpenUI,
		CloseUI,
		AddItem,
		SendEmail,
		EnterLocalRoom,
		BattleSettleTest,
		BGMMute,
		VFXMute,
		LobbyRoleLabel3D,
		RoleTimelineTest,
		WaitPanelServerMsg,
		CreateRoom,
		EnterTeam,
		ChangeServerTime,
		OpenTestTower,
		TestOITRenderScene,
		EnterPrologue,
		EnterProfilerStandAlone,
		EnterTutorial,
		ChangePrologueKey,
		TestDrop,
		TestDS,
		ForceCrash,
		JumpGuide,
		FinishCurrentGuide,
		EnableGuide,
		EnableFovAdapt,
		ClearMapGuide,
		RoleGoRotation,
		GetNetworkStatus,
		OpenDialogue,
		TestPay,
		DisconnectTcp,
		Delivery,
		EnterFiringRange,
		CompleteActivityTask,
		CompleteActivityTaskGroup,
		AddRoleSkin,
		AddWeaponSkin,
		AddAllRoleSkin,
		AddAllWeaponSkin,
		AddAllRole,
		ResetLotteryTable,
		ShopDifferRefresh,
		UploadRankScore,
		PrintNowTime,
		ShowSafeArea,
		ShowFuncUnLock,
		GMETest,
		AntiCheatTest,
		SchemeTest,
		SwitchInGameInputType,
		SwitchRecordingMode,
		EnterReplayRoom,
		BanPickTest,
		ChangeRoleDownloadMat,
		ChatBroadcastTest,
		ChangeEncode,
		RoleLobbyAnim,
		AntiAddictionOut
	}

	private Dictionary<eGMFunc, string> ShowFuncTitle = new Dictionary<eGMFunc, string>
	{
		{
			eGMFunc.OpenUI,
			"打开界面"
		},
		{
			eGMFunc.CloseUI,
			"关闭界面"
		},
		{
			eGMFunc.AddItem,
			"发送道具"
		},
		{
			eGMFunc.SendEmail,
			"发送邮件"
		},
		{
			eGMFunc.EnterLocalRoom,
			"进入本地房间"
		},
		{
			eGMFunc.BattleSettleTest,
			"战斗结算测试"
		},
		{
			eGMFunc.LobbyRoleLabel3D,
			"大厅标签样式"
		},
		{
			eGMFunc.RoleTimelineTest,
			"角色Timeline"
		},
		{
			eGMFunc.WaitPanelServerMsg,
			"显示消息锁"
		},
		{
			eGMFunc.CreateRoom,
			"开房间"
		},
		{
			eGMFunc.EnterTeam,
			"进入战队"
		},
		{
			eGMFunc.ChangeServerTime,
			"修改时间"
		},
		{
			eGMFunc.OpenTestTower,
			"开启爬塔"
		},
		{
			eGMFunc.TestOITRenderScene,
			"测试OIT渲染场景"
		},
		{
			eGMFunc.EnterPrologue,
			"进入序章"
		},
		{
			eGMFunc.EnterProfilerStandAlone,
			"进入性能测试单机场景"
		},
		{
			eGMFunc.EnterTutorial,
			"进入训练关"
		},
		{
			eGMFunc.EnterFiringRange,
			"进入靶场"
		},
		{
			eGMFunc.ChangePrologueKey,
			"切换序章本地标记"
		},
		{
			eGMFunc.TestDS,
			"手动设置DS数据，再连接战斗"
		},
		{
			eGMFunc.ForceCrash,
			"强制崩溃"
		},
		{
			eGMFunc.JumpGuide,
			"跳到引导"
		},
		{
			eGMFunc.FinishCurrentGuide,
			"完成所有引导组"
		},
		{
			eGMFunc.EnableGuide,
			"开启或关闭引导"
		},
		{
			eGMFunc.EnableFovAdapt,
			"开启或关闭Fov适配"
		},
		{
			eGMFunc.ClearMapGuide,
			"清除指定引导标记"
		},
		{
			eGMFunc.RoleGoRotation,
			"人形模型自转"
		},
		{
			eGMFunc.GetNetworkStatus,
			"获取网络状态"
		},
		{
			eGMFunc.OpenDialogue,
			"打开对话"
		},
		{
			eGMFunc.TestPay,
			"测试支付"
		},
		{
			eGMFunc.DisconnectTcp,
			"TCP断线重连"
		},
		{
			eGMFunc.Delivery,
			"商品发货"
		},
		{
			eGMFunc.CompleteActivityTask,
			"完成任务"
		},
		{
			eGMFunc.CompleteActivityTaskGroup,
			"完成任务组"
		},
		{
			eGMFunc.AddRoleSkin,
			"添加角色皮肤"
		},
		{
			eGMFunc.AddWeaponSkin,
			"添加武器皮肤"
		},
		{
			eGMFunc.AddAllRoleSkin,
			"添加所有角色皮肤"
		},
		{
			eGMFunc.AddAllWeaponSkin,
			"添加所有武器皮肤"
		},
		{
			eGMFunc.AddAllRole,
			"添加所有角色"
		},
		{
			eGMFunc.ResetLotteryTable,
			"重置转盘"
		},
		{
			eGMFunc.ShopDifferRefresh,
			"触发一次商店每日刷新"
		},
		{
			eGMFunc.UploadRankScore,
			"功能排行榜"
		},
		{
			eGMFunc.PrintNowTime,
			"查看服务器当前时间"
		},
		{
			eGMFunc.ShowSafeArea,
			"显示安全区"
		},
		{
			eGMFunc.ShowFuncUnLock,
			"功能解锁UI展示"
		},
		{
			eGMFunc.GMETest,
			"语音测试"
		},
		{
			eGMFunc.AntiCheatTest,
			"反作弊测试"
		},
		{
			eGMFunc.SchemeTest,
			"跳转测试"
		},
		{
			eGMFunc.SwitchInGameInputType,
			"切换局内操作模式"
		},
		{
			eGMFunc.SwitchRecordingMode,
			"开启对局录像"
		},
		{
			eGMFunc.EnterReplayRoom,
			"回放对局"
		},
		{
			eGMFunc.BanPickTest,
			"BanPick流程"
		},
		{
			eGMFunc.ChangeRoleDownloadMat,
			"切换角色下载材质"
		},
		{
			eGMFunc.ChatBroadcastTest,
			"系统广播测试"
		},
		{
			eGMFunc.ChangeEncode,
			"切换加密方式"
		},
		{
			eGMFunc.RoleLobbyAnim,
			"触发角色动作播放"
		},
		{
			eGMFunc.AntiAddictionOut,
			"防沉迷踢出测试"
		}
	};

	private MonoGMPanelController monoData;

	private ModelGM _modelGM;

	private Button _panelBtn;

	private Button _boxBtn;

	private bool isGM;

	private string _curCammond;

	private Action<string, string, string> DoAction;

	private List<eGMFunc> btnDataList;

	private bool _showGMEDebugGUI;

	private string _namePostfix = string.Empty;

	private int[] _broadcastItemList = new int[2] { 111000009, 2001001003 };

	private Rect windowRect = new Rect(0f, 0f, 300f, 200f);

	public static bool s_lobbyRoleLabel3D => PlayerPrefs.GetInt("rolelabel3d", 0) == 1;

	public static bool s_showServerMsgKey => PlayerPrefs.GetInt("servermsgkey", 0) == 1;

	protected override void OnOpen()
	{
		btnDataList = ShowFuncTitle.Keys.ToList();
		ResetGMPanel();
		_modelGM = ModelFacade4All.GetModel<ModelGM>();
		monoData.scrollView.SetUpdateFunc(UpdateBtn);
		monoData.scrollView.UpdateScrollView(btnDataList);
	}

	protected override void OnClose()
	{
		btnDataList.Clear();
	}

	private void UpdateBtn(int arg1, AUILoopCell arg2)
	{
		eGMFunc key = btnDataList.get_Item(arg1);
		GMButton gMButton = (GMButton)arg2;
		gMButton.txt.enableAutoSizing = true;
		gMButton.txt.fontSizeMax = 36f;
		gMButton.txt.fontSizeMin = 28f;
		gMButton.txt.text = ShowFuncTitle.get_Item(key);
		switch (btnDataList.get_Item(arg1))
		{
		case eGMFunc.OpenUI:
			gMButton.SetCallBack(OnClickBtnOpenUI);
			break;
		case eGMFunc.CloseUI:
			gMButton.SetCallBack(OnClickBtnCloseUI);
			break;
		case eGMFunc.AddItem:
			gMButton.SetCallBack(OnClickBtnAddItem);
			break;
		case eGMFunc.SendEmail:
			gMButton.SetCallBack(OnClickBtnSendEmail);
			break;
		case eGMFunc.EnterLocalRoom:
			gMButton.SetCallBack(OnClickBtnEnterLocalRoom);
			break;
		case eGMFunc.BattleSettleTest:
			gMButton.SetCallBack(OnClickBtnBattleSettle);
			break;
		case eGMFunc.BGMMute:
			gMButton.SetCallBack(OnClickBtnMuteBgm);
			gMButton.txt.SetText(GameSettingManager.GetBGMSoundMuteState() ? "恢复bgm声音" : "bgm静音");
			break;
		case eGMFunc.VFXMute:
			gMButton.SetCallBack(OnClickBtnMuteVfx);
			gMButton.txt.SetText(GameSettingManager.GetVfxSoundMuteState() ? "恢复音效声音" : "音效静音");
			break;
		case eGMFunc.LobbyRoleLabel3D:
			gMButton.SetCallBack(OnButtonRoleLabel3DClick);
			break;
		case eGMFunc.RoleTimelineTest:
			gMButton.SetCallBack(OnButtonRoleTimelineTestClick);
			break;
		case eGMFunc.WaitPanelServerMsg:
			gMButton.SetCallBack(OnButtonServerMsgKeyClick);
			break;
		case eGMFunc.CreateRoom:
			gMButton.SetCallBack(OnButtonCreatRoomClick);
			break;
		case eGMFunc.EnterTeam:
			gMButton.SetCallBack(OnButtonEnterTeamClick);
			break;
		case eGMFunc.ChangeServerTime:
			gMButton.SetCallBack(OnButtonChangeServerTimeClick);
			break;
		case eGMFunc.OpenTestTower:
			gMButton.SetCallBack(OnButtonTestTowerClick);
			break;
		case eGMFunc.TestOITRenderScene:
			gMButton.SetCallBack(OnButtonTestOITScene);
			break;
		case eGMFunc.EnterPrologue:
			gMButton.SetCallBack(OnButtonEnterPrologueClick);
			break;
		case eGMFunc.EnterProfilerStandAlone:
			gMButton.SetCallBack(OnButtonEnterProfilerStandAloneClick);
			break;
		case eGMFunc.EnterTutorial:
			gMButton.SetCallBack(OnButtonEnterTutorialClick);
			break;
		case eGMFunc.EnterFiringRange:
			gMButton.SetCallBack(OnButtonEnterFiringRangeClick);
			break;
		case eGMFunc.ChangePrologueKey:
			gMButton.txt.SetText(IsPrologueClose() ? "<color=#00A603>开启</color>序章" : "<color=#A60900>关闭</color>序章");
			gMButton.SetCallBack(OnButtonChangePrologueClick);
			break;
		case eGMFunc.TestDS:
			gMButton.SetCallBack(OnButtonTestDSScene);
			break;
		case eGMFunc.ForceCrash:
			gMButton.SetCallBack(OnButtonForceCrash);
			break;
		case eGMFunc.JumpGuide:
			gMButton.SetCallBack(OnButtonJumpGuide);
			break;
		case eGMFunc.FinishCurrentGuide:
			gMButton.SetCallBack(OnButtonFinishAllGuide);
			break;
		case eGMFunc.EnableGuide:
			gMButton.txt.SetText(RuntimeSetting<GameSetting>.inst.enableGuide ? "<color=#A60900>关闭</color>引导" : "<color=#00A603>开启</color>引导");
			gMButton.SetCallBack(OnButtonEnableGuide);
			break;
		case eGMFunc.EnableFovAdapt:
			gMButton.txt.SetText(RuntimeSetting<GameSetting>.inst.enableFovAdapt ? "<b><color=#A60900>关闭</color>FOV适配</b>" : "<b><color=#00A603>开启</color>FOV适配</b>");
			gMButton.SetCallBack(OnButtonEnableFovAdapt);
			break;
		case eGMFunc.ClearMapGuide:
			gMButton.SetCallBack(OnButtonClearTargetGuideRecord);
			break;
		case eGMFunc.RoleGoRotation:
			gMButton.SetCallBack(OnClickBtnRoleGoRotation);
			break;
		case eGMFunc.GetNetworkStatus:
			gMButton.SetCallBack(OnClickBtnGetNetworkStatus);
			break;
		case eGMFunc.OpenDialogue:
			gMButton.SetCallBack(OnClickBtnOpenDialogue);
			break;
		case eGMFunc.TestPay:
			gMButton.SetCallBack(OnClickBtnTestPay);
			break;
		case eGMFunc.DisconnectTcp:
			gMButton.SetCallBack(OnClickBtnDisconnectTcp);
			break;
		case eGMFunc.Delivery:
			gMButton.SetCallBack(OnClickBtnDelivery);
			break;
		case eGMFunc.CompleteActivityTask:
			gMButton.SetCallBack(OnClickBtnCompleteActivityTask);
			break;
		case eGMFunc.CompleteActivityTaskGroup:
			gMButton.SetCallBack(OnClickBtnCompleteActivityTaskGroup);
			break;
		case eGMFunc.AddRoleSkin:
			gMButton.SetCallBack(OnClickBtnAddRoleSkin);
			break;
		case eGMFunc.AddWeaponSkin:
			gMButton.SetCallBack(OnClickBtnAddWeaponSkin);
			break;
		case eGMFunc.AddAllRoleSkin:
			gMButton.SetCallBack(OnClickBtnAddAllRoleSkin);
			break;
		case eGMFunc.AddAllWeaponSkin:
			gMButton.SetCallBack(OnClickBtnAddAllWeaponSkin);
			break;
		case eGMFunc.AddAllRole:
			gMButton.SetCallBack(OnClickBtnAddAllRole);
			break;
		case eGMFunc.ResetLotteryTable:
			gMButton.SetCallBack(OnClickBtnResetLotteryTable);
			break;
		case eGMFunc.ShopDifferRefresh:
			gMButton.SetCallBack(OnClickBtnShopDifferRefresh);
			break;
		case eGMFunc.UploadRankScore:
			gMButton.SetCallBack(OnClickBtnUploadRankScore);
			break;
		case eGMFunc.PrintNowTime:
			gMButton.SetCallBack(OnClickBtnPrintNowTime);
			break;
		case eGMFunc.ShowSafeArea:
			gMButton.SetCallBack(OnShowSafeArea);
			break;
		case eGMFunc.ShowFuncUnLock:
			gMButton.SetCallBack(OnShowFuncUnLock);
			break;
		case eGMFunc.GMETest:
			gMButton.SetCallBack(OnGMETest);
			break;
		case eGMFunc.AntiCheatTest:
			gMButton.SetCallBack(OnAntiCheatTest);
			break;
		case eGMFunc.SchemeTest:
			gMButton.SetCallBack(OnSchemeTest);
			break;
		case eGMFunc.SwitchInGameInputType:
			gMButton.SetCallBack(OnSwitchInGameInputType);
			break;
		case eGMFunc.SwitchRecordingMode:
			gMButton.txt.SetText(GameRecordUtil.ClientRecordEnabled ? "录像状态为<color=#00A603>开启</color>" : "录像状态为<color=#A60900>关闭</color>");
			gMButton.SetCallBack(OnSwitchRecordingMode);
			break;
		case eGMFunc.EnterReplayRoom:
			gMButton.SetCallBack(OnButtonEnterReplayClick);
			break;
		case eGMFunc.BanPickTest:
			gMButton.SetCallBack(OnBanPickTestButtonClick);
			break;
		case eGMFunc.ChangeRoleDownloadMat:
			gMButton.SetCallBack(OnRoleMaterialChange);
			break;
		case eGMFunc.ChatBroadcastTest:
			gMButton.SetCallBack(OnChatBroadcastTest);
			break;
		case eGMFunc.ChangeEncode:
			gMButton.txt.SetText(RuntimeSetting<GameSetting>.inst.enableEncodeBattleID ? "<color=#A60900>加密</color>UID" : "<color=#00A603>正常</color>UID");
			gMButton.SetCallBack(OnChangeEncodeTest);
			break;
		case eGMFunc.RoleLobbyAnim:
			gMButton.SetCallBack(OnClickBtnRoleLobbyAnim);
			break;
		case eGMFunc.AntiAddictionOut:
			gMButton.SetCallBack(OnClickAntiAddictionOutTest);
			break;
		case eGMFunc.TestDrop:
			break;
		}
	}

	private void OnClickBtnGetNetworkStatus()
	{
		switch (Application.internetReachability)
		{
		case NetworkReachability.NotReachable:
			Debug.Log("没有网络连接");
			break;
		case NetworkReachability.ReachableViaCarrierDataNetwork:
			Debug.Log("通过移动数据网络连接");
			break;
		case NetworkReachability.ReachableViaLocalAreaNetwork:
			Debug.Log("通过WiFi或有线网络连接");
			break;
		}
	}

	private void ResetGMPanel()
	{
		UIUtils.SetActive(monoData.transGmPanel.gameObject, flag: false);
		UIUtils.SetActive(monoData.tranGmBox.gameObject, flag: false);
		UIUtils.SetActive(monoData.txtGMERoomId.gameObject, flag: false);
	}

	private void ShowGMBox(string btnStr, string gmStr, string arg1Str = "", string arg2Str = "", string arg3Str = "")
	{
		monoData.txtFunc.text = btnStr;
		if (string.IsNullOrEmpty(arg1Str))
		{
			monoData.inputArg1.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.inputArg1.gameObject.SetActive(value: true);
			monoData.inputArg1.placeholder.GetComponent<TextMeshProUGUI>().text = arg1Str;
			monoData.inputArg1.text = string.Empty;
		}
		if (string.IsNullOrEmpty(arg2Str))
		{
			monoData.inputArg2.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.inputArg2.gameObject.SetActive(value: true);
			monoData.inputArg2.placeholder.GetComponent<TextMeshProUGUI>().text = arg2Str;
			monoData.inputArg2.text = string.Empty;
		}
		if (string.IsNullOrEmpty(arg3Str))
		{
			monoData.inputArg3.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.inputArg3.gameObject.SetActive(value: true);
			monoData.inputArg3.placeholder.GetComponent<TextMeshProUGUI>().text = arg3Str;
			monoData.inputArg3.text = string.Empty;
		}
		isGM = true;
		_curCammond = gmStr;
		monoData.tranGmBox.gameObject.SetActive(value: true);
	}

	private void ShowBox(string btnStr, Action<string, string, string> onSend, string arg1Str = "", string arg2Str = "", string arg3Str = "")
	{
		monoData.txtFunc.text = btnStr;
		if (string.IsNullOrEmpty(arg1Str))
		{
			monoData.inputArg1.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.inputArg1.gameObject.SetActive(value: true);
			monoData.inputArg1.placeholder.GetComponent<TextMeshProUGUI>().text = arg1Str;
			monoData.inputArg1.text = string.Empty;
		}
		if (string.IsNullOrEmpty(arg2Str))
		{
			monoData.inputArg2.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.inputArg2.gameObject.SetActive(value: true);
			monoData.inputArg2.placeholder.GetComponent<TextMeshProUGUI>().text = arg2Str;
			monoData.inputArg2.text = string.Empty;
		}
		if (string.IsNullOrEmpty(arg3Str))
		{
			monoData.inputArg3.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.inputArg3.gameObject.SetActive(value: true);
			monoData.inputArg3.placeholder.GetComponent<TextMeshProUGUI>().text = arg3Str;
			monoData.inputArg3.text = string.Empty;
		}
		isGM = false;
		DoAction = onSend;
		monoData.tranGmBox.gameObject.SetActive(value: true);
	}

	private bool IsPrologueClose()
	{
		return ModelFacade4All.GetModel<ModelLogin>().IsFinishedPrologue;
	}

	private void OnClickBtnGm()
	{
		monoData.inputGm.text = string.Empty;
		monoData.transGmPanel.gameObject.SetActive(value: true);
	}

	private void OnClickBtnSend()
	{
		if (!string.IsNullOrEmpty(monoData.inputGm.text))
		{
			_modelGM.CS_GMCommand(monoData.inputGm.text);
			ResetGMPanel();
		}
	}

	private void OnClickBtnAddItem()
	{
		ShowGMBox("发送道具", "additem {0}:{1}", "道具Id", "道具数量");
	}

	private void OnClickBtnSendEmail()
	{
		ShowGMBox("发送邮件", "sendemail {0}", "邮件Id");
	}

	private void OnClickBtnCompleteActivityTask()
	{
		ShowGMBox("完成任务", "completeActivityTask {0} {1}", "活动id", "活动任务Id列表");
	}

	private void OnClickBtnCompleteActivityTaskGroup()
	{
		ShowGMBox("完成任务组", "completeActivityTaskGroup {0} {1}", "活动", "活动任务组id");
	}

	private void OnClickBtnAddRoleSkin()
	{
		ShowGMBox("添加角色皮肤", "addRoleSkin {0}", "角色皮肤id");
	}

	private void OnClickBtnAddWeaponSkin()
	{
		ShowGMBox("添加武器皮肤", "addWeaponSkin {0}", "武器皮肤id");
	}

	private void OnClickBtnAddAllRoleSkin()
	{
		_modelGM.CS_GMCommand("addAllRoleSkin");
		ResetGMPanel();
	}

	private void OnClickBtnAddAllWeaponSkin()
	{
		_modelGM.CS_GMCommand("addAllWeaponSkin");
		ResetGMPanel();
	}

	private void OnClickBtnAddAllRole()
	{
		_modelGM.CS_GMCommand("addAllRole");
		ResetGMPanel();
	}

	private void OnClickBtnResetLotteryTable()
	{
		_modelGM.CS_GMCommand("resetLotteryTable");
		ResetGMPanel();
	}

	private void OnClickBtnShopDifferRefresh()
	{
		_modelGM.CS_GMCommand("shopDifferRefresh");
		ResetGMPanel();
	}

	private void OnClickBtnUploadRankScore()
	{
		ShowGMBox("功能排行榜", "uploadRankScore {0} {1}", "排行榜id", "分数");
	}

	private void OnClickBtnPrintNowTime()
	{
		_modelGM.CS_GMCommand("printNowTime");
		ResetGMPanel();
	}

	private void OnShowSafeArea()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("ShowSafeAreaPanelController");
		ResetGMPanel();
	}

	private void OnShowFuncUnLock()
	{
		ShowBox("功能解锁UI展示", (string str, string str2, string str3) =>
		{
			int id = 1300;
			if (!string.IsNullOrEmpty(str) && int.TryParse(str, out var result))
			{
				id = result;
			}
			CSnap.Core.MonoSingleton<FunctionController>.Instance.ShowFunctionOpenEffect(id);
		}, "功能解锁id");
	}

	private void OnGMETest()
	{
		_showGMEDebugGUI = !_showGMEDebugGUI;
		ShowBox("确认", (string str, string str2, string str3) =>
		{
			if (string.IsNullOrEmpty(str))
			{
				CSnap.Core.MonoSingleton<GMESDKManager>.Instance.ShowLogText($"GetSpeakerEnabled={CSnap.Core.MonoSingleton<GMESDKManager>.Instance.GetSpeakerEnabled()} " + $"GetMicEnabled={CSnap.Core.MonoSingleton<GMESDKManager>.Instance.GetMicEnabled()}" + $"CheckInRoom={CSnap.Core.MonoSingleton<GMESDKManager>.Instance.CheckInRoom()}" + "RoomId=" + CSnap.Core.MonoSingleton<GMESDKManager>.Instance.GetRoomId());
			}
			else
			{
				string[] array = str.Split(',');
				if (array[0] == "l")
				{
					uint num = uint.Parse(array[1]);
					int recvStreamLevel = ModelFacade4All.GetModel<ModelGME>().GetRecvStreamLevel(num);
					Log.Publish($"[GM][GME]GetRecvStreamLevel,roleId={num},level={recvStreamLevel}");
				}
				else if (array[0] == "ss")
				{
					uint arg = uint.Parse(array[1]);
					Signals.Get<OnGMESDKPlayerAudioStatusChanged>().Dispatch(arg1: true, arg);
				}
				else if (array[0] == "se")
				{
					uint arg2 = uint.Parse(array[1]);
					Signals.Get<OnGMESDKPlayerAudioStatusChanged>().Dispatch(arg1: false, arg2);
				}
				else if (array[0] == "st")
				{
					int rangeAudioTeamID = int.Parse(array[1]);
					CSnap.Core.MonoSingleton<GMESDKManager>.Instance.SetRangeAudioTeamID(rangeAudioTeamID);
				}
				else
				{
					int speakerState = int.Parse(array[0]);
					int micState = int.Parse(array[1]);
					ModelFacade4All.GetModel<ModelGME>().SetAudioState((ModelGME.AudioState)speakerState, (ModelGME.AudioState)micState);
				}
			}
		}, "指令内容");
	}

	private void OnAntiCheatTest()
	{
		ShowBox("确认", (string str, string str2, string str3) =>
		{
			switch (str)
			{
			case "i":
			{
				uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
				string accountId = ModelFacade4All.GetModel<ModelPlayer>().UserData.accountId;
				CSnap.Core.MonoSingleton<YiDunSDKManager>.Instance.Login(roleId, accountId);
				break;
			}
			case "o":
				CSnap.Core.MonoSingleton<YiDunSDKManager>.Instance.Logout();
				break;
			case "g":
				CSnap.Core.MonoSingleton<YiDunSDKManager>.Instance.StartCoroutine(CSnap.Core.MonoSingleton<YiDunSDKManager>.Instance.GetTokenAsync((int code, string token, int osId) =>
				{
					if (code == 200)
					{
						CS_AntiCheatReq cS_AntiCheatReq = GenericPool<CS_AntiCheatReq>.Get();
						cS_AntiCheatReq.Ret = code;
						cS_AntiCheatReq.Token = token;
						cS_AntiCheatReq.OsId = osId;
						cS_AntiCheatReq.Ip = Util.GetLocalIPv4();
						NetManager.Instance.Send(cS_AntiCheatReq);
						GenericPool<CS_AntiCheatReq>.Release(cS_AntiCheatReq, collectionCheck: false);
					}
				}));
				break;
			}
		}, "指令内容");
	}

	private void OnSchemeTest()
	{
		ShowBox("确认", (string str, string str2, string str3) =>
		{
			if (string.IsNullOrEmpty(str))
			{
				ShareManager.OpenSharePanel(ShareDataAnalyticsType.SystemScreenCapture, "-1");
			}
			else
			{
				switch (str)
				{
				case "f":
				{
					string text = Path.Combine(Application.persistentDataPath, "TestSystemScreenCapture_" + DateTime.UtcNow.Ticks + ".png");
					Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
					File.WriteAllBytes(text, tex.EncodeToPNG());
					Debug.Log("[GM] simulate system capture, path=" + text);
					CSnap.Core.MonoSingleton<SystemScreenShotListener>.Instance.Debug(text);
					break;
				}
				case "0":
					Application.OpenURL("fb://page/61564391997100");
					break;
				case "1":
					Application.OpenURL("twitter://user?screen_name=Project NET");
					break;
				case "2":
					Application.OpenURL("vnd.youtube://channel/UCLqXiMRYr7NKlTmVg_lC3LQ");
					break;
				case "3":
					Application.OpenURL("discord://invite/PB538m63SD");
					break;
				default:
				{
					string[] array = str.Split(";");
					OpenURLTest(array[0], array[1]);
					break;
				}
				}
			}
		}, "指令内容");
		static void OpenURLTest(string packageName, string urlScheme)
		{
			using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			using AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getPackageManager", Array.Empty<object>());
			using AndroidJavaObject androidJavaObject3 = androidJavaObject2.Call<AndroidJavaObject>("getLaunchIntentForPackage", new object[1] { packageName });
			if (androidJavaObject3 != null)
			{
				AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("android.content.Intent");
				AndroidJavaObject androidJavaObject4 = new AndroidJavaObject("android.content.Intent");
				androidJavaObject4.Call<AndroidJavaObject>("setAction", new object[1] { androidJavaClass2.GetStatic<string>("ACTION_VIEW") });
				AndroidJavaObject androidJavaObject5 = new AndroidJavaClass("android.net.Uri").CallStatic<AndroidJavaObject>("parse", new object[1] { urlScheme });
				androidJavaObject4.Call<AndroidJavaObject>("setData", new object[1] { androidJavaObject5 });
				androidJavaObject4.Call<AndroidJavaObject>("setPackage", new object[1] { packageName });
				androidJavaObject.Call("startActivity", androidJavaObject4);
			}
		}
	}

	private void OnSwitchRecordingMode()
	{
		GameRecordUtil.ClientRecordEnabled = !GameRecordUtil.ClientRecordEnabled;
		int index = btnDataList.IndexOf(eGMFunc.SwitchRecordingMode);
		((GMButton)monoData.scrollView.GetItem(index)).txt.SetText(GameRecordUtil.ClientRecordEnabled ? "录像状态为<color=#00A603>开启</color>" : "录像状态为<color=#A60900>关闭</color>");
	}

	private void OnSwitchInGameInputType()
	{
		CSnapLogInstance.Error("[Editor] 不是编辑器不要切换输入！！！");
	}

	private void OnClickBtnEnterLocalRoom()
	{
		ResetGMPanel();
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGameLoading>();
		DSConnectionBlackBoard.PlayerId = (uint)UnityEngine.Random.Range(1, 1000000);
		DSConnectionBlackBoard.SetDsInformation(KGameEntryType.kMultiGame, "127.0.0.1", 60000, 1u, 10011001u);
	}

	private void OnClickBtnFunc()
	{
		if (isGM)
		{
			string[] array = new string[3]
			{
				monoData.inputArg1.text,
				monoData.inputArg2.text,
				monoData.inputArg3.text
			};
			ModelGM modelGM = _modelGM;
			string curCammond = _curCammond;
			object[] args = array;
			modelGM.CS_GMCommand(string.Format(curCammond, args));
			ResetGMPanel();
		}
		else
		{
			DoAction?.Invoke(monoData.inputArg1.text, monoData.inputArg2.text, monoData.inputArg3.text);
			ResetGMPanel();
		}
	}

	private void OnClickBtnPanel()
	{
		monoData.transGmPanel.gameObject.SetActive(value: false);
	}

	private void OnClickBtnBox()
	{
		monoData.tranGmBox.gameObject.SetActive(value: false);
	}

	private void OnClickBtnMuteBgm()
	{
		GameSettingManager.SetBGMSoundMuteState(!GameSettingManager.GetBGMSoundMuteState());
		int index = btnDataList.IndexOf(eGMFunc.VFXMute);
		((GMButton)monoData.scrollView.GetItem(index)).txt.SetText(GameSettingManager.GetVfxSoundMuteState() ? "恢复bgm声音" : "bgm静音");
	}

	private void OnClickBtnMuteVfx()
	{
		GameSettingManager.SetVFXSoundMuteState(!GameSettingManager.GetVfxSoundMuteState());
		int index = btnDataList.IndexOf(eGMFunc.VFXMute);
		((GMButton)monoData.scrollView.GetItem(index)).txt.SetText(GameSettingManager.GetVfxSoundMuteState() ? "恢复音效声音" : "音效静音");
	}

	private void OnClickBtnOpenUI()
	{
		ShowBox("OpenUI", (string str, string str2, string str3) =>
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen(str);
		}, "ScreenId");
	}

	private void OnClickBtnCloseUI()
	{
		ShowBox("CloseUI", (string str, string str2, string str3) =>
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen(str);
		}, "ScreenId");
	}

	private void OnClickBtnBattleSettle()
	{
		ShowBox("结算测试", (string str1, string str2, string str3) =>
		{
			RoleDetailsGoController.Instance.ClearAll();
			int result = 0;
			int result2 = 0;
			int result3 = 0;
			if (str1.Length > 0)
			{
				int.TryParse(str1, out result);
			}
			if (str2.Length > 1)
			{
				int.TryParse(str2, out result2);
			}
			if (str3.Length > 2)
			{
				int.TryParse(str3, out result3);
			}
			if (result == 0)
			{
				result = 1001;
			}
			if (result3 == 0)
			{
				result3 = 1;
			}
			ModelFacade4All.GetModel<ModelBattleSettle>().GenTempData(result, result2, result3);
			ModelFacade4All.GetModel<ModelBattleSettle>().OpenBattleSettleView();
		}, "{modeId}", "{0:胜利;1:失败;2:平局}", "{1:结算;2:历史;3:OB}");
	}

	private void OnClickBtnOpenDialogue()
	{
		ShowBox("打开对话", (string str, string str2, string str3) =>
		{
			int result = 0;
			int.TryParse(str, out result);
			Signals.Get<FlowDialogShowListenSignal>().Dispatch(result, -1);
		}, "对话id");
	}

	private void OnClickBtnTestPay()
	{
		ShowBox("测试支付", (string str, string str2, string str3) =>
		{
			int result = 0;
			if (int.TryParse(str, out result))
			{
				ModelFacade4All.GetModel<ModelPay>().Pay(result);
			}
			else
			{
				CSnapLogInstance.Error("输入错误！" + str);
			}
		}, "礼包id");
	}

	private void OnClickBtnDisconnectTcp()
	{
		NetManager.Instance.TcpDisconnect("GM测试 tcp断线重连！", TcpTransporter.EDisconnectReason.Exception);
	}

	private void OnClickBtnDelivery()
	{
		ShowBox("recharge商品发货", (string str, string str2, string str3) =>
		{
			if (int.TryParse(str, out var result))
			{
				_modelGM.On_CS_GMDelivery(result);
			}
			else
			{
				CSnapLogInstance.Error("输入错误！" + str);
			}
		}, "礼包id");
	}

	private void OnButtonRoleLabel3DClick()
	{
		int num = PlayerPrefs.GetInt("rolelabel3d", 0);
		PlayerPrefs.SetInt("rolelabel3d", (num + 1) % 2);
		Signals.Get<GMLobbyLabel3DSignal>().Dispatch();
	}

	private void OnButtonRoleTimelineTestClick()
	{
		CSnap.Core.MonoSingleton<TimelineManager>.Instance.bIsGM = true;
		RoleDetailsGoController.Instance.PlayRoleTimelineGM();
	}

	private void OnButtonServerMsgKeyClick()
	{
		int num = PlayerPrefs.GetInt("servermsgkey", 0);
		PlayerPrefs.SetInt("servermsgkey", (num + 1) % 2);
		Signals.Get<GMWaitPanelServerMsgSignal>().Dispatch();
	}

	private void OnButtonCreatRoomClick()
	{
		if (ModelFacade4Lobby.GetModel<ModelRoom>().GetBattleTeam().teamId != 0L)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(867uL);
			return;
		}
		if (ModelFacade4All.GetModel<ModelTroop>().GetCurTroop().aryTroopInfo[0].id == 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9048uL);
			return;
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("RoomListWindowController");
		ResetGMPanel();
	}

	private void OnButtonEnterTeamClick()
	{
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		ulong result = 0uL;
		ulong.TryParse(monoData.inputGm.text, out result);
		if (result != 0L)
		{
			model.CS_EnterMatchTeam(result);
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips("请输入正确的队伍号！！！！");
		}
	}

	private void OnButtonChangeServerTimeClick()
	{
		string command = string.Format("fakeTime " + monoData.inputGm.text);
		_modelGM.CS_GMCommand(command);
	}

	private void OnButtonTestTowerClick()
	{
		ResetGMPanel();
	}

	private void OnButtonEnterFiringRangeClick()
	{
		ResetGMPanel();
		ModelFacade4Lobby.GetModel<ModelRoom>().Req_EnterOfflineMode(50003);
	}

	private void OnButtonEnterReplayClick()
	{
		ResetGMPanel();
		EnterReplayScene();
	}

	private void EnterReplayScene()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() >= 2)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMotionBlur(OnShowMotionBlurEnterReplay);
		}
		else
		{
			OnShowMotionBlurEnterReplay();
		}
	}

	private void OnShowMotionBlurEnterReplay()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.StartMatchLoadingFadeIn(OnEnterReplay, 20021005);
	}

	private void OnEnterReplay()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseAll(animate: false, clearCache: true);
		AssetBundleManager.LoadScene("Assets/GameRes/Scenes/SimpleScene/03_GamePlay_Playback.unity", LoadSceneMode.Single);
	}

	private void OnButtonEnterPrologueClick()
	{
		ResetGMPanel();
		ModelFacade4Lobby.GetModel<ModelRoom>().Req_EnterOfflineMode(50002);
	}

	private void OnButtonEnterProfilerStandAloneClick()
	{
		ResetGMPanel();
		ModelFacade4Lobby.GetModel<ModelRoom>().EnterProfilerStandAlone();
	}

	private void OnButtonEnterTutorialClick()
	{
		ResetGMPanel();
		ModelFacade4Lobby.GetModel<ModelRoom>().Req_EnterOfflineMode(50001);
	}

	private void OnButtonChangePrologueClick()
	{
		ModelLogin model = ModelFacade4All.GetModel<ModelLogin>();
		model.IsFinishedPrologue = !model.IsFinishedPrologue;
		string message = (model.IsFinishedPrologue ? "序章已经<color=#A60900>关闭</color>！" : "再次进入游戏，序章将会<color=#00A603>开启</color>。");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(message);
		int index = btnDataList.IndexOf(eGMFunc.ChangePrologueKey);
		((GMButton)monoData.scrollView.GetItem(index)).txt.SetText(model.IsFinishedPrologue ? "<color=#00A603>开启</color>序章" : "<color=#A60900>关闭</color>序章");
	}

	private void OnButtonEnableGuide()
	{
		RuntimeSetting<GameSetting>.inst.enableGuide = !RuntimeSetting<GameSetting>.inst.enableGuide;
		string message = (RuntimeSetting<GameSetting>.inst.enableGuide ? "引导已经<color=#00A603>开启</color>。" : "引导已经<color=#A60900>关闭</color>！");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(message);
		int index = btnDataList.IndexOf(eGMFunc.EnableGuide);
		((GMButton)monoData.scrollView.GetItem(index)).txt.SetText(RuntimeSetting<GameSetting>.inst.enableGuide ? "<color=#A60900>关闭</color>引导" : "<color=#00A603>开启</color>引导");
	}

	private void OnButtonEnableFovAdapt()
	{
		RuntimeSetting<GameSetting>.inst.enableFovAdapt = !RuntimeSetting<GameSetting>.inst.enableFovAdapt;
		int index = btnDataList.IndexOf(eGMFunc.EnableFovAdapt);
		((GMButton)monoData.scrollView.GetItem(index)).txt.SetText(RuntimeSetting<GameSetting>.inst.enableFovAdapt ? "<b><color=#A60900>关闭</color>FOV适配</b>" : "<b><color=#00A603>开启</color>FOV适配</b>");
		if (RuntimeSetting<GameSetting>.inst.enableFovAdapt)
		{
			CameraUtility.Init(RuntimeSetting<GameSetting>.inst.enableFovAdapt);
		}
		else
		{
			CameraUtility.Clear();
		}
	}

	private void OnChangeEncodeTest()
	{
		RuntimeSetting<GameSetting>.inst.enableEncodeBattleID = !RuntimeSetting<GameSetting>.inst.enableEncodeBattleID;
		string message = (RuntimeSetting<GameSetting>.inst.enableEncodeBattleID ? "加密已经<color=#00A603>开启</color>。" : "加密已经<color=#A60900>关闭</color>！");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(message);
		int index = btnDataList.IndexOf(eGMFunc.ChangeEncode);
		((GMButton)monoData.scrollView.GetItem(index)).txt.SetText(RuntimeSetting<GameSetting>.inst.enableEncodeBattleID ? "<color=#A60900>关闭</color>加密" : "<color=#00A603>开启</color>加密");
	}

	private void OnButtonTestOITScene()
	{
		AssetBundleManager.LoadSceneAsync("Assets/GameRes/Scenes/BattleScene/XCTestScene.unity", LoadSceneMode.Single, null, null);
	}

	private void OnButtonTestDSScene()
	{
		AssetBundleManager.LoadSceneAsync("Assets/GameRes/Scenes/SimpleScene/03_GamePlay_TestDS.unity", LoadSceneMode.Single, null, null);
		CSnap.Core.MonoSingleton<QualityManager>.Instance.SetInGame(value: true);
	}

	private void OnButtonForceCrash()
	{
		ShowBox("输入崩溃类型", (string str, string str2, string str3) =>
		{
			ForcedCrashCategory type = (ForcedCrashCategory)int.Parse(str);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox($"点确定后将强制崩溃,type={type}", "手动引发崩溃测试", 9, () =>
			{
				Debug.LogError($"[GM]start force crash type={type}");
				Utils.ForceCrash(type);
			}, () =>
			{
				Debug.LogError("[GM]force crash cancelled");
			});
		}, "ForcedCrashCategory");
	}

	private IEnumerator DownloadTest()
	{
		SubpackageDownloadUnitManager.Instance.DownloadTag("avatar_AR_Ots14_002");
		SubpackageDownloadUnitManager.Instance.DownloadTag("avatar_AR_Ots14_003");
		SubpackageDownloadUnitManager.Instance.DownloadTag("avatar_AR_Ots14_009");
		SubpackageDownloadUnitManager.Instance.DownloadTag("avatar_MG_Pkp_003");
		SubpackageDownloadUnitManager.Instance.DownloadTag("avatar_MG_Pkp_004");
		yield return 0;
	}

	private void OnButtonJumpGuide()
	{
		ShowBox("跳转到引导", (string str, string str2, string str3) =>
		{
			if (int.TryParse(str, out var result) && result > 0)
			{
				CSnap.Core.MonoSingleton<GuideManager>.Instance.GMJumpLobbyGuideForce(result, 1);
				ResetGMPanel();
			}
		}, "GuideId");
	}

	private void OnButtonFinishAllGuide()
	{
		CSnap.Core.MonoSingleton<GuideManager>.Instance.FinishAllGuideGroup();
	}

	private void OnButtonClearTargetGuideRecord()
	{
		ShowBox("清除指定地图引导标记(重登恢复)", (string str, string str2, string str3) =>
		{
			if (int.TryParse(str, out var result) && result >= 0)
			{
				CSnap.Core.MonoSingleton<GuideManager>.Instance.GMRecordGuideDataClear(result);
				ResetGMPanel();
			}
		}, "GuideId");
	}

	private void OnClickBtnRoleGoRotation()
	{
		ShowBox("RoleGoRotation", (string str, string str2, string str3) =>
		{
			float result = 0f;
			float.TryParse(str, out result);
			Signals.Get<GMRoleGoRotationSignal>().Dispatch(result);
		}, "factor");
	}

	private void OnBanPickTestButtonClick()
	{
		ModelBanPick modelBanPick = ModelFacade4Lobby.GetModel<ModelBanPick>();
		if (modelBanPick.IsInBattleBanPick)
		{
			modelBanPick.InterruptBanPick();
			ResetGMPanel();
			return;
		}
		ShowBox("", (string str, string str2, string str3) =>
		{
			int.TryParse(str, out var result);
			result = Mathf.Clamp(result, 1, 5);
			int.TryParse(str2, out var result2);
			int banPickConfigId = (int.TryParse(str3, out banPickConfigId) ? banPickConfigId : 9999);
			modelBanPick.TestInitBanPickData(result2 == 1, result, banPickConfigId);
			ResetGMPanel();
		}, "人数1~5", "填1为最终阶段", "配置id");
	}

	private void OnRoleMaterialChange()
	{
		if (RoleDetailsGoController.Instance.GObjInfo != null && RoleDetailsGoController.Instance.GObjInfo.IsRoleLoaded())
		{
			RoleDetailsGoController.Instance.GObjInfo.role.ChangeMaterials(isDownloadMat: true);
		}
	}

	private void OnChatBroadcastTest()
	{
		ModelChat model = ModelFacade4All.GetModel<ModelChat>();
		PublicChatBox wordChatData = model.GetWordChatData();
		if (wordChatData != null)
		{
			_namePostfix += "A";
			ModelPlayer model2 = ModelFacade4All.GetModel<ModelPlayer>();
			UserChatMsg userChatMsg = new UserChatMsg
			{
				userData = new UserBaseSimpleShow
				{
					UserId = model2.UserData.userId,
					UserName = _namePostfix
				},
				msgType = 5,
				itemId = _broadcastItemList[UnityEngine.Random.Range(0, _broadcastItemList.Length)],
				navigateId = 37,
				timeStamp = Util.GetServerTimeStampMs()
			};
			wordChatData.EnqueueBroadcastMsg(userChatMsg);
			wordChatData.AddLog(userChatMsg);
			Signals.Get<NotifyBroadcastChatMsg>().Dispatch();
			model.TestRefreshLastBroadcastMsg(userChatMsg);
			Signals.Get<RefreshChatData>().Dispatch(1, (uint)wordChatData.chatRoomId);
		}
	}

	private void OnClickBtnRoleLobbyAnim()
	{
		ShowBox("角色动作", (string str, string str2, string str3) =>
		{
			if (RoleDetailsGoController.Instance.GObjInfo != null && RoleDetailsGoController.Instance.GObjInfo.IsRoleLoaded())
			{
				RoleDetailsGoController.Instance.GObjInfo.role.animatorState.TriggerAnimation(str);
			}
		}, "动作名");
	}

	private void OnClickAntiAddictionOutTest()
	{
		ModelFacade4All.GetModel<ModelLogin>().GMAntiAddictionOut();
	}

	private void OnGUI()
	{
		if (_showGMEDebugGUI)
		{
			windowRect = GUI.Window(0, windowRect, DrawGMEWindow, "GMEStatus");
		}
	}

	private void DrawGMEWindow(int windowId)
	{
		GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
		gUIStyle.fontSize = 30;
		GUILayout.Label($"LogicId={ModelFacade4All.GetModel<ModelGME>().CurrentLogicMediaRoomId}", gUIStyle);
		GUILayout.Label("RealId =" + CSnap.Core.MonoSingleton<GMESDKManager>.Instance.GetRoomId(), gUIStyle);
		GUI.DragWindow(new Rect(0f, 0f, windowRect.width, 20f));
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoGMPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnGm.onClick.AddListener(OnClickBtnGm);
		monoData.btnSend.onClick.AddListener(OnClickBtnSend);
		monoData.btnFunc.onClick.AddListener(OnClickBtnFunc);
		_panelBtn = monoData.transGmPanel.GetComponent<Button>();
		_boxBtn = monoData.tranGmBox.GetComponent<Button>();
		_panelBtn.onClick.AddListener(OnClickBtnPanel);
		_boxBtn.onClick.AddListener(OnClickBtnBox);
	}

	protected override void RemoveListeners()
	{
		monoData.btnGm.onClick.RemoveListener(OnClickBtnGm);
		monoData.btnSend.onClick.RemoveListener(OnClickBtnSend);
		monoData.btnFunc.onClick.RemoveListener(OnClickBtnFunc);
		_panelBtn.onClick.RemoveListener(OnClickBtnPanel);
		_boxBtn.onClick.RemoveListener(OnClickBtnBox);
	}
}
