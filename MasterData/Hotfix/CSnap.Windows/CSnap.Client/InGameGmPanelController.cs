using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Main.Client;
using Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class InGameGmPanelController : APanelController
{
	private bool isInit;

	private uint _idMode;

	private List<string> gmCommands;

	private List<Command> baseGmCommands;

	private MonoInGameGmPanelController monoData;

	private StaticLayoutGroup staticLayoutGroup;

	private string lastSelectedCommand;

	private const string LastGMCommandKey = "GM_LastSelectedCommand";

	private const string LastGMParamsKey = "GM_LastSelectedParameters";

	protected override void OnOpen()
	{
		_idMode = LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId);
		monoData.dropdownGm.onValueChanged.AddListener(OnSelectGMChanged);
		monoData.txtGm.text = $"GM\n{DSConnectionBlackBoard.GameMapId}";
	}

	protected override void OnClose()
	{
		monoData.dropdownGm.onValueChanged.RemoveAllListeners();
		_idMode = 0u;
		gmCommands = null;
		baseGmCommands = null;
	}

	private void ShowContent()
	{
		UIUtils.SetActive(monoData.goBtnGrp, flag: false);
		UIUtils.SetActive(monoData.goMask, flag: true);
		UIUtils.SetActive(monoData.goContent, flag: true);
		InitializeGMCommandWindow();
	}

	private void HideContent()
	{
		UIUtils.SetActive(monoData.goBtnGrp, flag: true);
		UIUtils.SetActive(monoData.goMask, flag: false);
		UIUtils.SetActive(monoData.goContent, flag: false);
	}

	private void InitializeGMCommandWindow()
	{
		if (!isInit)
		{
			isInit = true;
			LoadGMCommands();
			PopulateGMList();
			PopulateGMGrid();
			LoadLastGMCommand();
			staticLayoutGroup.RefreshLayout();
		}
	}

	private void LoadGMCommands()
	{
		gmCommands = new List<string>();
		baseGmCommands = new List<Command>();
		List<string> list = new List<string>();
		foreach (GMConfig data in PbConfigManager.GetTables().TbGMConfig.DataList)
		{
			if (!string.IsNullOrEmpty(data.Handler) && !list.Contains(data.Handler))
			{
				list.Add(data.Handler);
				string text = ((data.GrayUseable == 1) ? ("<color=blue>" + data.HandlerDes + "</color>") : data.HandlerDes);
				gmCommands.Add("【" + text + "】|" + data.Handler);
			}
			if (data.ShowCustomize)
			{
				baseGmCommands.Add(new Command
				{
					gridName = ((data.GrayUseable == 1) ? ("<color=blue>" + data.Name + "</color>") : data.Name),
					name = data.Handler,
					paramList = data.ParamList
				});
			}
		}
		baseGmCommands.Add(new Command
		{
			gridName = "Buff设置",
			name = "OpenBuffSetPanel",
			paramList = new List<string> { "BuffSetPanel" }
		});
		baseGmCommands.Add(new Command
		{
			gridName = "打开伤害数字",
			name = "OpenObsoleteDamageText",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "角色状态Debug面板",
			name = "SetDebugUIPanelState",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "伤害记录",
			name = "DamageDebugPanelController",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "触屏输入debug",
			name = "MobileInputDebugPanelController",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "Hp 99999999",
			name = "Hp99999999",
			paramList = new List<string> { "99999999" }
		});
		baseGmCommands.Add(new Command
		{
			gridName = "属性面板",
			name = "OpenPropertySetController",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "挂机时间显示/关闭",
			name = "AFKTimeDebug",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "角色血量调试面板",
			name = "RoleHpDebugPanelController",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "强制同步属性与技能信息",
			name = "ForceAskSkillRebuild",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "关闭丢包时请求主动同步",
			name = "CloseAskSkillRebuildWhenPkgLoss",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "主动10%概率丢属性同步包",
			name = "DropKeyBattleInfoPkg",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "ID显示/隐藏",
			name = "EntityInfoDebug",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "打开敌人XRay常显",
			name = "EnemyXRayDebugOn",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "关闭敌人XRay常显",
			name = "EnemyXRayDebugOff",
			paramList = new List<string>()
		});
		baseGmCommands.Add(new Command
		{
			gridName = "反cheat测试",
			name = "AntiCheatTestPanel",
			paramList = new List<string> { "AntiCheatTestPanel" }
		});
		baseGmCommands.Add(new Command
		{
			gridName = "子弹设置",
			name = "OpenBulletSetPanel",
			paramList = new List<string> { "BulletSetPanel" }
		});
	}

	private void PopulateGMList()
	{
		monoData.dropdownGm.ClearOptions();
		monoData.dropdownGm.AddOptions(gmCommands);
	}

	private void OnSelectGMChanged(int _index)
	{
		string text = monoData.dropdownGm.options.get_Item(monoData.dropdownGm.value).text;
		string[] array = text.Split('|');
		if (array.Length < 2)
		{
			Debug.LogError("Not a valid GM Command: " + text + ",split by |");
			return;
		}
		foreach (KeyValuePair<string, GMConfig> item in PbConfigManager.GetTables().TbGMConfig.DataMap)
		{
			if (item.Value.Handler == array[1])
			{
				monoData.txtGmDesc.SetText(item.Value.Desc);
				break;
			}
		}
	}

	private void PopulateGMGrid()
	{
		if (!monoData.scrollView.gameObject.activeSelf)
		{
			monoData.scrollView.gameObject.SetActive(value: true);
		}
		foreach (Transform item in monoData.content.transform)
		{
			Object.Destroy(item.gameObject);
		}
		foreach (Command command in baseGmCommands)
		{
			GameObject gmItem = Object.Instantiate(monoData.transItem.gameObject, monoData.content);
			gmItem.GetComponentInChildren<TMP_Text>().text = command.gridName;
			gmItem.GetComponent<Button>().onClick.AddListener(() =>
			{
				OnGMItemClicked(command, gmItem);
			});
			gmItem.SetActive(value: true);
		}
	}

	private void OnGMItemClicked(Command command, GameObject gmItem)
	{
		if (command.name.EndsWith("Panel") && command.paramList.Count > 0)
		{
			string text = command.paramList.get_Item(0);
			if (text.Equals("BuffSetPanel") && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BuffSetPanel"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BuffSetPanel", "InGameGmPanelController");
			}
			else if (text.Equals("BulletSetPanel") && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BulletSetPanel"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BulletSetPanel", "InGameGmPanelController");
			}
			else if (text.Equals("AntiCheatTestPanel") && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("AntiCheatTestPanel"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("AntiCheatTestPanel", "InGameGmPanelController");
			}
			monoData.scrollView.gameObject.SetActive(value: false);
			return;
		}
		if (command.name.Equals("SetDebugUIPanelState"))
		{
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("PropertyDebugPanel"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("PropertyDebugPanel", "InGameGmPanelController");
			}
			return;
		}
		if (command.name.Equals("OpenStoreWindow"))
		{
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BattleStoreMainPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleStoreMainPanelController");
			}
			return;
		}
		if (command.name.EndsWith("TestConnectionLost"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService").DoBroadCast(10000u);
			return;
		}
		if (command.name.Equals("OpenPropertySetController"))
		{
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("PropertySetController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("PropertySetController", "InGameGmPanelController");
				monoData.scrollView.gameObject.SetActive(value: false);
			}
			return;
		}
		if (command.name.Equals("OpenObsoleteDamageText"))
		{
			InGameWindowController panelInstanceByScreenId = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPanelInstanceByScreenId<InGameWindowController>("InGameWindowController");
			if (!(panelInstanceByScreenId != null))
			{
				return;
			}
			{
				foreach (APanelController childPanel in panelInstanceByScreenId.ChildPanels)
				{
					if (childPanel.ScreenId == "DamageTextPanelController")
					{
						DamageTextPanelController damageTextPanelController = childPanel as DamageTextPanelController;
						if (damageTextPanelController != null)
						{
							damageTextPanelController.ObsoleteDamageText = !damageTextPanelController.ObsoleteDamageText;
							Debug.LogFormat("伤害数字 : {0}", damageTextPanelController.ObsoleteDamageText ? "开" : "关");
						}
					}
				}
				return;
			}
		}
		if (command.name.Equals("DamageDebugPanelController"))
		{
			Debug.Log("click DamageDebugPanelController");
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("DamageDebugPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("DamageDebugPanelController");
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("DamageDebugPanelController");
			}
			return;
		}
		if (command.name.Equals("RoleHpDebugPanelController"))
		{
			Debug.Log("click RoleHpDebugPanelController");
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoleHpDebugPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("RoleHpDebugPanelController");
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("RoleHpDebugPanelController");
			}
			return;
		}
		if (command.name.Equals("MobileInputDebugPanelController"))
		{
			Debug.Log("click MobileInputDebugPanelController");
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MobileInputDebugPanelController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MobileInputDebugPanelController");
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("MobileInputDebugPanelController");
			}
			return;
		}
		if (command.name.Equals("EntityInfoDebug"))
		{
			if (CSnap.Core.MonoSingleton<EntityInfoDebug>.HasInstance())
			{
				Object.Destroy(CSnap.Core.MonoSingleton<EntityInfoDebug>.Instance.gameObject);
			}
			else
			{
				_ = CSnap.Core.MonoSingleton<EntityInfoDebug>.Instance;
			}
			return;
		}
		if (command.name.Equals("EnemyXRayDebugOn"))
		{
			CSnap.Core.MonoSingleton<OutLineManager>.Instance.EnemyXRayDebug = true;
		}
		else if (command.name.Equals("EnemyXRayDebugOff"))
		{
			CSnap.Core.MonoSingleton<OutLineManager>.Instance.EnemyXRayDebug = false;
		}
		else
		{
			if (command.name.Equals("AFKTimeDebug"))
			{
				if (CSnap.Core.MonoSingleton<AFKDebug>.HasInstance())
				{
					Object.Destroy(CSnap.Core.MonoSingleton<AFKDebug>.Instance.gameObject);
				}
				else
				{
					_ = CSnap.Core.MonoSingleton<AFKDebug>.Instance;
				}
				return;
			}
			command.name.Equals("StopAFK");
		}
		if (command.name.Equals("Hp99999999"))
		{
			SendGMCommand(BuildCommandString(new Command
			{
				name = "SetMaxHp",
				paramList = new List<string> { "99999999" }
			}));
			SendGMCommand(BuildCommandString(new Command
			{
				name = "SetHp",
				paramList = new List<string> { "99999999" }
			}));
		}
		else if (command.name.Equals("DropKeyBattleInfoPkg"))
		{
			OnClickDropKeyBattleInfoPkg(command, gmItem);
		}
		else if (command.name.Equals("CloseAskSkillRebuildWhenPkgLoss"))
		{
			OnCloseAskSkillRebuildWhenPkgLoss(command, gmItem);
		}
		else if (command.name.Equals("ForceAskSkillRebuild"))
		{
			OnForceAskSkillRebuild();
		}
		else if (!IsValidGMCommand(command.name))
		{
			Debug.LogError("Not a valid GM Command: " + command.name);
		}
		else
		{
			SendGMCommand(BuildCommandString(command));
		}
	}

	public static string BuildCommandString(Command command)
	{
		if (command.paramList.Count != 0)
		{
			return command.name + " " + string.Join(" ", command.paramList);
		}
		return command.name;
	}

	public static void SendGMCommand(string commandString)
	{
		Debug.Log("Sending GM Command: " + commandString);
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<GMInstructionReliableMsg>.Index) is GMInstructionReliableMsg gMInstructionReliableMsg)
		{
			gMInstructionReliableMsg.RequestFrame = world.CommandFrame;
			gMInstructionReliableMsg.Instruction = commandString;
			ReliableEventUtil.ClientSendReliableEvent(world, gMInstructionReliableMsg);
		}
	}

	private string FormatGMCommand(string command, string parameters)
	{
		if (!string.IsNullOrEmpty(parameters))
		{
			return command + " " + parameters;
		}
		return command;
	}

	private bool IsValidGMCommand(string command)
	{
		_ = PbConfigManager.GetTables().TbGMConfig.DataMap;
		foreach (KeyValuePair<string, GMConfig> item in PbConfigManager.GetTables().TbGMConfig.DataMap)
		{
			if (item.Value.Handler == command)
			{
				return true;
			}
		}
		return false;
	}

	private void OnClickBtnGm()
	{
		ShowContent();
	}

	private void OnClickBtnQuit()
	{
		string message = "不打完就退出不会记录序章进度，是否需要记录序章进度？";
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(message, LocalizationManager.Instance.GetLanguage(104uL), 0, OnQuitBattleAndSave, OnQuitBattle);
	}

	private void OnQuitBattleAndSave()
	{
		if (_idMode == 1004)
		{
			ModelFacade4All.GetModel<ModelLogin>().IsFinishedPrologue = true;
		}
		else if (_idMode == 1002)
		{
			ModelFacade4All.GetModel<ModelPlayer>().CS_SaveSetting(SETTING_TYPE.SETTING_TUTORIAL, "1");
		}
		OnQuitBattle();
	}

	private void OnQuitBattle()
	{
		CommonClientEntryBase.QuitGame();
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
	}

	private void OnClickDropKeyBattleInfoPkg(Command command, GameObject gmItem)
	{
		ClientSkillRebuildMonitorSingletonComponent singletonComponent = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<ClientSkillRebuildMonitorSingletonComponent>();
		if (singletonComponent != null)
		{
			singletonComponent.IsGmTestLossKeyBattleInfoPkg = !singletonComponent.IsGmTestLossKeyBattleInfoPkg;
			if (singletonComponent.IsGmTestLossKeyBattleInfoPkg)
			{
				gmItem.GetComponentInChildren<TMP_Text>().text = command.gridName + "(已开启)";
			}
			else
			{
				gmItem.GetComponentInChildren<TMP_Text>().text = command.gridName;
			}
		}
	}

	private void OnCloseAskSkillRebuildWhenPkgLoss(Command command, GameObject gmItem)
	{
		ClientSkillRebuildMonitorSingletonComponent singletonComponent = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<ClientSkillRebuildMonitorSingletonComponent>();
		if (singletonComponent != null)
		{
			singletonComponent.IsGmTestCloseAskRebuildWhenPkgLoss = !singletonComponent.IsGmTestCloseAskRebuildWhenPkgLoss;
			if (singletonComponent.IsGmTestCloseAskRebuildWhenPkgLoss)
			{
				gmItem.GetComponentInChildren<TMP_Text>().text = command.gridName + "(已开启)";
			}
			else
			{
				gmItem.GetComponentInChildren<TMP_Text>().text = command.gridName;
			}
		}
	}

	private void OnForceAskSkillRebuild()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (ReliableMsgManager.Alloc(ReliableEventIndex<C2SAskSkillRebuildReliableMsg>.Index) is C2SAskSkillRebuildReliableMsg eventObj)
		{
			ReliableEventUtil.ClientSendReliableEvent(world, eventObj);
		}
	}

	private void OnClickTimeScale(string parameters)
	{
		if (float.TryParse(parameters, out var result))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<TimeScaleComponent>()?.SetTimeScale(result);
		}
	}

	private void CloseWindow()
	{
		ClearAllChildPanel();
		UIUtils.SetActive(monoData.scrollView.gameObject, flag: true);
		HideContent();
	}

	private void OnConfirm()
	{
		string text = monoData.dropdownGm.options.get_Item(monoData.dropdownGm.value).text;
		string[] array = text.Split('|');
		if (array.Length < 2)
		{
			Debug.LogError("Not a valid GM Command: " + text + ",split by |");
			return;
		}
		string text2 = array[1];
		lastSelectedCommand = text;
		string text3 = monoData.inputGm.text;
		SaveLastGMCommand(text, text3);
		if (!IsValidGMCommand(text2))
		{
			Debug.LogError("Not a valid GM Command: " + text2);
			return;
		}
		string commandString = FormatGMCommand(text2, text3);
		ClientProcessSwitchRole(text2, text3);
		if (text2.Contains("OpenScreen"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen(text3);
		}
		else if (text2.Equals("TimeScale"))
		{
			OnClickTimeScale(text3);
		}
		else
		{
			SendGMCommand(commandString);
		}
	}

	private void ClientProcessSwitchRole(string selectedCommand, string parameters)
	{
		if (selectedCommand.Contains("switchRole"))
		{
			uint result = 0u;
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (world.GetEntity(world.GetSingletonComponent<FastToolComponent>().LocalPlayerEntityId).GetComponent<BaseCombatActorComponent>().BaseCombatActor is CombatActorPlayer combatActorPlayer && uint.TryParse(parameters, out result))
			{
				combatActorPlayer.PrepareRoleInfo(result);
			}
		}
	}

	private void SaveLastGMCommand(string command, string parameters)
	{
		PlayerPrefs.SetString("GM_LastSelectedCommand", command);
		PlayerPrefs.SetString("GM_LastSelectedParameters", parameters);
		PlayerPrefs.Save();
		Debug.Log("GM命令已保存: " + command + " | " + parameters);
	}

	private void LoadLastGMCommand()
	{
		if (PlayerPrefs.HasKey("GM_LastSelectedCommand"))
		{
			lastSelectedCommand = PlayerPrefs.GetString("GM_LastSelectedCommand");
			string text = PlayerPrefs.GetString("GM_LastSelectedParameters", "");
			int num = monoData.dropdownGm.options.FindIndex((UIDropDown.OptionData opt) => opt.text == lastSelectedCommand);
			if (num > -1)
			{
				monoData.dropdownGm.SetValueWithoutNotify(num);
				OnSelectGMChanged(num);
			}
			else
			{
				OnSelectGMChanged(0);
			}
			monoData.inputGm.text = text;
			Debug.Log("已加载上次GM命令: " + lastSelectedCommand + " | " + text);
		}
		else
		{
			OnSelectGMChanged(0);
		}
	}

	private void ClearMainInputCommandCache()
	{
		monoData.inputGm.text = "";
		PlayerPrefs.SetString("GM_LastSelectedCommand", "");
		PlayerPrefs.SetString("GM_LastSelectedParameters", "");
		PlayerPrefs.Save();
		Debug.Log("主输入框和GM命令缓存已清理。");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoInGameGmPanelController>();
			staticLayoutGroup = monoData.content.GetComponent<StaticLayoutGroup>();
		}
	}

	protected override void AddListeners()
	{
		UIUtils.SetActive(monoData.btnGm.gameObject, flag: true);
		monoData.btnGm.onClick.AddListener(OnClickBtnGm);
		monoData.btnClose.onClick.AddListener(CloseWindow);
		monoData.btnConfirm.onClick.AddListener(OnConfirm);
		_idMode = LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId);
		if (_idMode == 1004 || _idMode == 1002 || _idMode == 1005)
		{
			UIUtils.SetActive(monoData.btnQuit.gameObject, flag: true);
			monoData.btnQuit.onClick.AddListener(OnClickBtnQuit);
		}
		else
		{
			UIUtils.SetActive(monoData.btnQuit.gameObject, flag: false);
		}
	}

	protected override void RemoveListeners()
	{
		monoData.btnClose.onClick.RemoveListener(CloseWindow);
		monoData.btnConfirm.onClick.RemoveListener(OnConfirm);
		monoData.btnGm.onClick.RemoveListener(OnClickBtnGm);
		monoData.btnQuit.onClick.RemoveListener(OnClickBtnQuit);
	}
}
