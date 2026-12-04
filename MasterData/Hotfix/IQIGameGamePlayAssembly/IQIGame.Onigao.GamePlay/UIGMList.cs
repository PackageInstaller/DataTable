using System;
using System.Collections.Generic;
using System.Linq;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIGMList : UIBaseWindow
{
	protected class UIB_UIGMList
	{
		public ExButton btnClose { get; protected set; }

		public ExButton btnExcuteAll { get; protected set; }

		public ExButton btnSearch { get; protected set; }

		public ExButton btnRest { get; protected set; }

		public ExInputField inputCmd { get; protected set; }

		public ExInputField inputCmdArgs { get; protected set; }

		public ExInputField inputSearch { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollSubType { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollCmdCells { get; protected set; }

		public GameObject toggleType { get; protected set; }

		public ExButton btnExcuteCmd { get; protected set; }

		public ExButton btnHitory { get; protected set; }

		public GameObject uIGmHistory { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExButton>("btnExcuteAll", out var value2);
			btnExcuteAll = value2;
			__binding.TryGetVariableValue<ExButton>("btnSearch", out var value3);
			btnSearch = value3;
			__binding.TryGetVariableValue<ExButton>("btnRest", out var value4);
			btnRest = value4;
			__binding.TryGetVariableValue<ExInputField>("inputCmd", out var value5);
			inputCmd = value5;
			__binding.TryGetVariableValue<ExInputField>("inputCmdArgs", out var value6);
			inputCmdArgs = value6;
			__binding.TryGetVariableValue<ExInputField>("inputSearch", out var value7);
			inputSearch = value7;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollSubType", out var value8);
			loopVerticalScrollSubType = value8;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollCmdCells", out var value9);
			loopVerticalScrollCmdCells = value9;
			__binding.TryGetVariableValue<GameObject>("toggleType", out var value10);
			toggleType = value10;
			__binding.TryGetVariableValue<ExButton>("btnExcuteCmd", out var value11);
			btnExcuteCmd = value11;
			__binding.TryGetVariableValue<ExButton>("btnHitory", out var value12);
			btnHitory = value12;
			__binding.TryGetVariableValue<GameObject>("uIGmHistory", out var value13);
			uIGmHistory = value13;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIGMList",
		layer = EUILayer.Notify
	};

	private UIN_GmHistory uIGmHistory;

	private LoopScrollAdapter<UIN_GMMould> cmdCells;

	private ListScrollAdapter<UIN_GMType> gmTypes;

	private LoopScrollAdapter<UIN_GMSubType> gmSubTypes;

	private const int MaxHistoryEntries = 30;

	private int selectedIndexMainType = -1;

	private GmType gmTypeMain;

	private UIN_GMSubType gmSubTypeCell;

	private List<UD_GMCmd> dataList = new List<UD_GMCmd>(8);

	private List<UD_GMCmd> dataCurrList = new List<UD_GMCmd>(8);

	private PlayerPreferenceString cacheGMCmd = new PlayerPreferenceString("Game_CacheGMCmd", string.Empty);

	private PlayerPreferenceString cacheGMCmdArgs = new PlayerPreferenceString("Game_CacheGMCmdArgs", string.Empty);

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIGMList ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIGMList();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		cmdCells = InitLoopScroll<UIN_GMMould>(ui.loopVerticalScrollCmdCells, OnLoopNodeChanged);
		gmTypes = InitListScroll<UIN_GMType>(ui.toggleType, OnTypeChanged);
		gmTypes.InitSelector(UnitSelectType.ByExToggle, OnTypeSelected);
		gmSubTypes = InitLoopScroll<UIN_GMSubType>(ui.loopVerticalScrollSubType, OnSubTypeChanged);
		gmSubTypes.InitSelector(UnitSelectType.ByExToggle, OnSubTypeSelected);
		uIGmHistory = InitChildNode<UIN_GmHistory>(ui.uIGmHistory);
		ui.btnClose.onClick.AddListener(Close);
		ui.btnRest.onClick.AddListener(OnClickReset);
		ui.btnSearch.onClick.AddListener(OnClickSearch);
		ui.btnExcuteCmd.onClick.AddListener(OnClickExcCmd);
		ui.btnExcuteAll.onClick.AddListener(OnClickExcAll);
		ui.btnHitory.onClick.AddListener(OnClickHistory);
		ui.btnExcuteAll.SetActive(isActive: false);
		ui.inputCmd.text = cacheGMCmd;
		ui.inputCmdArgs.text = cacheGMCmdArgs;
	}

	protected override void OnShow(UIBaseData data)
	{
		List<int> mainTypes = Singleton<GameCmdModule>.Instance.MainTypes;
		gmTypes.RefillCells(mainTypes.Count);
		GM.CloseGM();
	}

	protected override void OnHide()
	{
		ClearDataList();
		GM.ShowGm();
	}

	protected override void OnDispose()
	{
	}

	private void OnClickReset()
	{
		ViewSubType(gmSubTypeCell);
	}

	private void OnClickSearch()
	{
		string text = ui.inputSearch.text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			ViewSubType(gmSubTypeCell);
		}
		else
		{
			if (dataList.Count == 0)
			{
				return;
			}
			dataCurrList.Clear();
			foreach (UD_GMCmd data in dataList)
			{
				if (data.IsContains(text))
				{
					dataCurrList.Add(data);
				}
			}
			cmdCells.RefillCells(dataCurrList.Count);
		}
	}

	private void OnClickExcCmd()
	{
		string text = ui.inputCmd.text.Trim();
		string text2 = ui.inputCmdArgs.text.Trim();
		cacheGMCmd.Value = text;
		cacheGMCmdArgs.Value = text2;
		SendCmd(text, text2);
		AddHistory(text, text2);
	}

	private void AddHistory(string cmd, string cmdArgs)
	{
		PlayerPreferenceString playerPreferenceString = new PlayerPreferenceString("Game_GMHistory", string.Empty);
		string text = playerPreferenceString.Value;
		string[] array = (from s in text.Split('\n')
			where !string.IsNullOrEmpty(s)
			select s).ToArray();
		if (array.Length == 30)
		{
			array[array.Length - 1] = "";
			text = string.Join("\n", array);
		}
		text = cmd + "|" + DateTime.Now.ToString() + "|指令输入|" + cmdArgs + "\n" + text;
		playerPreferenceString.Value = text;
	}

	private void OnClickExcAll()
	{
	}

	private void OnClickHistory()
	{
		uIGmHistory.Show();
	}

	private async UniTask SendGMCmd(string cmd, string cmdArgs)
	{
		switch (cmd)
		{
		case "exec":
		{
			TableCenter.gmBatchCmd.DataMap.TryGetValue(int.Parse(cmdArgs), out var value);
			List<string> list = value.Cmds.Split("|").ToList();
			foreach (string item in list)
			{
				int num = item.IndexOf(' ');
				string cmd2 = item.Substring(0, num);
				string args = item.Substring(num + 1);
				if (!(await GameCmdModule.NetCore.CS_exec(cmd2, args)).IsSuccess)
				{
					NoticeModule.ShowDebugFloat("执行失败：GM命令执行命令：[$" + cmd + " " + cmdArgs + "]");
					break;
				}
			}
			NoticeModule.ShowDebugFloat("成功执行：GM命令执行命令：[$" + cmd + " " + cmdArgs + "]");
			break;
		}
		case "exit_level":
			GameScenePlayUtil.LeaveLevel(0, 0, 0).Forget();
			Close();
			break;
		case "exit_battle":
			CBattleLogicModule.NetCore.CS_RequestLeave();
			Close();
			break;
		case "reset_msg_awaiter":
			if (string.IsNullOrWhiteSpace(cmdArgs))
			{
				MsgAsyncAwaiterAll.ClearAllMsgAwait();
			}
			else
			{
				MsgAsyncAwaiterAll.ClearMsgAwait(int.Parse(cmdArgs), int.Parse(cmdArgs));
			}
			break;
		case "set_fog":
			LogGame.LogError("地图改版后该功能暂不支持，若有需要额外安排开发。");
			break;
		case "level_tele":
		{
			string[] array2 = cmdArgs.Split(' ');
			if (int.TryParse(array2[0], out var result5) && float.TryParse(array2[1], out var result6) && float.TryParse(array2[2], out var result7) && float.TryParse(array2[3], out var result8))
			{
				if (!Singleton<LevelPlayModule>.Instance.inLevelPlay)
				{
					LogGame.LogError("玩家不在关卡内。");
				}
				else
				{
					CLevelLogicModule.NetCore.CS_GmTeleport(result5, result6, result7, result8);
				}
			}
			break;
		}
		case "level_params":
		{
			string[] array = cmdArgs.Split(' ');
			if ((array.Length == 2 || array.Length == 3) && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
			{
				if (!Singleton<LevelPlayModule>.Instance.inLevelPlay)
				{
					LogGame.LogError("玩家不在关卡内。");
					break;
				}
				int type = ((array.Length == 3 && int.TryParse(array[2], out var result3)) ? result3 : 0);
				CLevelLogicModule.NetCore.CS_GmSetLevelParam(result, result2, type);
			}
			break;
		}
		case "openGuide":
			if (!string.IsNullOrWhiteSpace(cmdArgs))
			{
				int guideCid = int.Parse(cmdArgs);
				Singleton<GuideModule>.Instance.OpenGuideByGM(guideCid);
				Close();
			}
			break;
		case "quest_status":
		{
			if (int.TryParse(cmdArgs, out var result4))
			{
				if (result4 == 0 || TableCenter.quest.GetWithoutError(result4) == null)
				{
					NoticeModule.ShowDebugFloat("不存在此任务");
				}
				else
				{
					Singleton<QuestModule>.Instance.GetQuestStatus(result4);
				}
			}
			else
			{
				NoticeModule.ShowDebugFloat("参数非法");
			}
			break;
		}
		default:
			if ((await GameCmdModule.NetCore.CS_exec(cmd, cmdArgs)).IsSuccess)
			{
				NoticeModule.ShowDebugFloat("成功执行：GM命令执行命令：[$" + cmd + " " + cmdArgs + "]");
			}
			break;
		}
	}

	private void OnTypeChanged(UIN_GMType item, int index)
	{
		List<int> mainTypes = Singleton<GameCmdModule>.Instance.MainTypes;
		GmType mainGmType = Singleton<GameCmdModule>.Instance.GetMainGmType(mainTypes.get_Item(index));
		item.Show(mainGmType);
	}

	private void OnTypeSelected(int index, UIN_GMType item, bool isOn)
	{
		if (isOn)
		{
			selectedIndexMainType = index;
			ViewMainType(item);
		}
	}

	private void ViewMainType(UIN_GMType item)
	{
		gmTypeMain = item.gmType;
		int totalCount = gmTypeMain.subTypes?.Count ?? 0;
		gmSubTypes.RefillCells(totalCount);
	}

	private void OnSubTypeChanged(UIN_GMSubType item, int index)
	{
		GmType data = gmTypeMain.subTypes.get_Item(index);
		item.Show(data);
	}

	private void OnSubTypeSelected(int index, UIN_GMSubType item, bool isOn)
	{
		if (isOn)
		{
			gmSubTypeCell = item;
			ViewSubType(item);
		}
	}

	private void ClearDataList()
	{
		foreach (UD_GMCmd data in dataList)
		{
			data.Put2Pool();
		}
		dataList.Clear();
		dataCurrList.Clear();
	}

	private void InitDataList(GmType subType)
	{
		foreach (CfgGmCmd data in TableCenter.gmCmd.DataList)
		{
			if (data.Type == subType.parentType && data.SubType == subType.type)
			{
				switch (data.Type)
				{
				case 1:
					InitItemInDataList(subType, data);
					break;
				case 2:
					InitType2InDataList(subType, data);
					break;
				default:
					AddDataInDataList(data);
					break;
				}
			}
		}
		dataCurrList.AddRange(dataList);
	}

	private void AddDataInDataList(CfgGmCmd cfg, string cmdValue = null, string name = null, int cid = 0)
	{
		UD_GMCmd item = UD_GMCmd.NewFromPool().Sync(cfg, cmdValue, name, cid);
		dataList.Add(item);
	}

	private void InitItemInDataList(GmType subType, CfgGmCmd cfg)
	{
		if (subType.type == 0)
		{
			AddDataInDataList(cfg);
			return;
		}
		foreach (CfgItem data in TableCenter.item.DataList)
		{
			if (data.Type == (ItemType)subType.type)
			{
				AddDataInDataList(cfg, $"{data.Id} {cfg.DefaultParam}", data.Name, data.Id);
			}
		}
	}

	private void InitType2InDataList(GmType subType, CfgGmCmd cfg)
	{
		switch (subType.type)
		{
		case 1:
			InitHeroInDataList(subType, cfg);
			break;
		case 2:
			InitPetInDataList(subType, cfg);
			break;
		case 3:
			InitFunctionTypeInDataList(subType, cfg);
			break;
		case 4:
			InitOpenOpEventInDataList(subType, cfg);
			break;
		case 5:
			InitCloseOpEventInDataList(subType, cfg);
			break;
		default:
			AddDataInDataList(cfg);
			break;
		}
	}

	private void InitHeroInDataList(GmType subType, CfgGmCmd cfg)
	{
		foreach (CfgHero data in TableCenter.hero.DataList)
		{
			AddDataInDataList(cfg, $"{data.Id}", data.Name, data.Id);
		}
	}

	private void InitPetInDataList(GmType subType, CfgGmCmd cfg)
	{
		foreach (CfgPet data in TableCenter.pet.DataList)
		{
			AddDataInDataList(cfg, $"{data.Id}", data.Name, data.Id);
		}
	}

	private void InitFunctionTypeInDataList(GmType subType, CfgGmCmd cfg)
	{
		foreach (CfgFunctionType data in TableCenter.functionType.DataList)
		{
			AddDataInDataList(cfg, $"{data.Id}", data.Name, data.Id);
		}
	}

	private void InitOpenOpEventInDataList(GmType subType, CfgGmCmd cfg)
	{
		foreach (CfgOperateEvents data in TableCenter.operateEvents.DataList)
		{
			AddDataInDataList(cfg, $"{data.Id} {cfg.DefaultParam}", data.Name, data.Id);
		}
	}

	private void InitCloseOpEventInDataList(GmType subType, CfgGmCmd cfg)
	{
		foreach (CfgOperateEvents data in TableCenter.operateEvents.DataList)
		{
			AddDataInDataList(cfg, $"{data.Id}", data.Name, data.Id);
		}
	}

	private void ViewSubType(UIN_GMSubType item)
	{
		ClearDataList();
		if (item != null)
		{
			GmType gmType = item.gmType;
			InitDataList(gmType);
			cmdCells.RefillCells(dataCurrList.Count);
		}
	}

	private void OnLoopNodeChanged(UIN_GMMould item, int index)
	{
		UD_GMCmd data = dataCurrList.get_Item(index);
		item.Show(data);
	}

	public void SendCmd(string cmd, string cmdArgs)
	{
		if (string.IsNullOrEmpty(cmd))
		{
			NoticeModule.ShowDebugFloat("GM命令的CMD不能为空");
		}
		else
		{
			SendGMCmd(cmd, cmdArgs).Forget();
		}
	}
}
