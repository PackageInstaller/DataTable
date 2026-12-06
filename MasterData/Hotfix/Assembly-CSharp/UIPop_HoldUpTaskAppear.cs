using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIPop_HoldUpTaskAppear : UIBase
{
	private static readonly string COLOR_NORMAL = "#AB66FF";

	private static readonly string COLOR_SPECIAL = "#FF9E02";

	public GameObject uiObj_normal;

	public GameObject uiObj_special;

	public UILabel label_title;

	public UILabel label_name;

	public UILabel label_desc;

	public UILabel label_content;

	public UI2DSprite sprite_icon;

	public UILabel label_leftBtnText;

	private List<ProtoData_HoldUp_task> _taskInfos = new List<ProtoData_HoldUp_task>();

	private int _dungeonId;

	private int _totalTaskCount;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_HoldUpTaskAppear_RefreshPanel>(CallBack_RefreshPanel);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_HoldUpTaskAppear_RefreshPanel>(CallBack_RefreshPanel);
	}

	private void CallBack_RefreshPanel(List<ProtoData_HoldUp_task> taskList)
	{
		_taskInfos = taskList;
		if (_taskInfos != null)
		{
			_totalTaskCount = taskList.Count;
			ShowHoldUpTaskInfo();
		}
	}

	private void ShowHoldUpTaskInfo()
	{
		if (_taskInfos.Count != 0)
		{
			ProtoData_HoldUp_task protoData_HoldUp_task = _taskInfos.get_Item(0);
			_dungeonId = protoData_HoldUp_task.dungeonId;
			RefreshPanel(protoData_HoldUp_task);
			_taskInfos.RemoveAt(0);
			RefreshLeftBtn();
		}
	}

	private void RefreshPanel(ProtoData_HoldUp_task taskInfo)
	{
		GameData_HoldUpEvent data = Singleton<DataHub>.Get().GetData<GameData_HoldUpEvent>(taskInfo.dungeonId);
		if (data != null)
		{
			if (taskInfo.isSpecial)
			{
				RefreshSpecial(data);
			}
			else
			{
				RefreshNormal(data);
			}
		}
	}

	private void RefreshNormal(GameData_HoldUpEvent eventData)
	{
		GLMisc.SetActive(uiObj_normal, in_enable: true);
		GLMisc.SetActive(uiObj_special, in_enable: false);
		GLMisc.SetText(label_content, eventData.DescNormal);
		string dungeonNum = GetDungeonNum(eventData.ID);
		GLMisc.SetText(label_name, eventData.TitleNormal + dungeonNum);
		GLMisc.SetColor(label_title, COLOR_NORMAL);
		GLMisc.SetColor(label_desc, COLOR_NORMAL);
		GLMisc.SetText(label_desc, GLMisc.StringText("UIPop_HoldUpTaskAppearText3"));
		GLMisc.SetText(label_title, GLMisc.StringText("UIPop_HoldUpTaskAppearText1", (_totalTaskCount - _taskInfos.Count + 1).ToString(), _totalTaskCount.ToString()));
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(eventData.CharacterId);
		if (data != null)
		{
			string icon = data.icon;
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().HoldUpEnemy.GetSprite(icon));
		}
	}

	private void RefreshSpecial(GameData_HoldUpEvent eventData)
	{
		GLMisc.SetActive(uiObj_normal, in_enable: false);
		GLMisc.SetActive(uiObj_special, in_enable: true);
		GLMisc.SetText(label_content, eventData.DescSpecial);
		string dungeonNum = GetDungeonNum(eventData.ID);
		GLMisc.SetText(label_name, eventData.TitleSpecial + dungeonNum);
		GLMisc.SetColor(label_title, COLOR_SPECIAL);
		GLMisc.SetColor(label_desc, COLOR_SPECIAL);
		GLMisc.SetText(label_desc, GLMisc.StringText("UIPop_HoldUpTaskAppearText4"));
		GLMisc.SetText(label_title, GLMisc.StringText("UIPop_HoldUpTaskAppearText2", (_totalTaskCount - _taskInfos.Count + 1).ToString(), _totalTaskCount.ToString()));
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(eventData.CharacterId);
		if (data != null)
		{
			string in_spriteName = data.icon + "_RARE";
			GLMisc.SetUI2DSprite(sprite_icon, MonoSingleton<UIAtlasMgr>.Get().HoldUpEnemy.GetSprite(in_spriteName));
		}
	}

	private void RefreshLeftBtn()
	{
		if (_taskInfos.Count > 0)
		{
			GLMisc.SetText(label_leftBtnText, GLMisc.StringText("CS_AutoExportText_1013"));
		}
		else
		{
			GLMisc.SetText(label_leftBtnText, GLMisc.StringText("CS_AutoExportText_1014"));
		}
	}

	public void CB_ClickSureBtn()
	{
		PlayAnim("UIPop_HoldUpTaskAppear_Close", 2);
	}

	public void CallBack_HoldUpTaskClose()
	{
		if (_taskInfos.Count > 0)
		{
			ShowHoldUpTaskInfo();
			PlayAnim("UIPop_HoldUpTaskAppear_Open", 2);
		}
		else
		{
			closeMe();
		}
	}

	public void CallBack_HoldUpTaskOpen()
	{
		PlayAnim("UIPop_HoldUpTaskAppear_Loop", 1);
	}

	public void CB_ClickGoto()
	{
		closeMe();
		GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(_dungeonId);
		if (data != null)
		{
			GameData_DungeonChapter data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapter>(data.chapterId);
			if (data2 != null)
			{
				HelperGotoUI.Go(12 + ";" + data2.chapterId + ";0;" + _dungeonId);
			}
		}
	}

	private string GetDungeonNum(int dungeonId)
	{
		string result = string.Empty;
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
		if (data == null)
		{
			return result;
		}
		string[] array = data.name.Split('|');
		if (array.Length != 0)
		{
			result = "(" + array[0] + ")";
		}
		return result;
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
