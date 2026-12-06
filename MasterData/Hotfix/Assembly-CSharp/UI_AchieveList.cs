using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_AchieveList : UIBase
{
	private static readonly float DELAY_TIME = 0.05f;

	private static readonly float START_TIME = 0.1f;

	public DEffect_ToggleExt toggleGroup;

	public UILabel label_total;

	public NewCommonLoopScrollList achieveLoopList;

	public GameObject uiObj_getAllBtn;

	private AchieveType _currType;

	private List<int> pageList = new List<int>();

	private List<TaskData> _showAchieveDataList;

	public override void Init()
	{
		base.Init();
		achieveLoopList.refreshFunc = RefreshAchieveItem;
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Achieve_RewardGet>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Subscribe<Signal_AchieveList_SwitchPage>(CallBack_SwitchPage);
	}

	public override void ParseOptions(string[] options)
	{
		base.ParseOptions(options);
		if (int.TryParse(options[0], out var result))
		{
			_currType = (AchieveType)result;
		}
		Dictionary<int, List<TaskData>> pageDic = Singleton<AchieveManager>.Get().GetPageDic(_currType);
		pageList.Clear();
		foreach (KeyValuePair<int, List<TaskData>> item in pageDic)
		{
			pageList.Add(item.Key);
		}
		pageList.Sort();
		string[] array = new string[pageList.Count];
		for (int i = 0; i < pageList.Count; i++)
		{
			array[i] = Localization.Get($"UI_AchieveList_Type{result}_Page{pageList.get_Item(i)}");
		}
		toggleGroup.Init(array, CB_OnToggleClick);
		RefreshRed();
		RefreshAchieveList();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Achieve_RewardGet>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_AchieveList_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Find<Signal_Achieve_RefreshProgresss>()?.Invoke();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_AchieveList", PrefabName);
	}

	private int GetStatueSortOrder(int status)
	{
		int result = 4;
		switch (status)
		{
		case -1:
			result = 1;
			break;
		case 0:
			result = 2;
			break;
		case 10:
			result = 0;
			break;
		case 30:
			result = 4;
			break;
		}
		return result;
	}

	private void RefreshAchieveList()
	{
		_showAchieveDataList = Singleton<AchieveManager>.Get().GetAchieveDataList(_currType, toggleGroup.Index);
		DataHub dataHub = Singleton<DataHub>.Get();
		_showAchieveDataList.Sort((TaskData x, TaskData y) =>
		{
			if (x.Status != y.Status)
			{
				return GetStatueSortOrder(x.Status).CompareTo(GetStatueSortOrder(y.Status));
			}
			int rare = dataHub.GetData<GameData_TaskAchieve>(x.TaskId).rare;
			int rare2 = dataHub.GetData<GameData_TaskAchieve>(y.TaskId).rare;
			return (rare != rare2) ? rare2.CompareTo(rare) : x.TaskId.CompareTo(y.TaskId);
		});
		achieveLoopList.RefreshList(_showAchieveDataList.Count);
		int num = 0;
		int num2 = 10;
		bool flag = false;
		for (int num3 = 0; num3 < _showAchieveDataList.Count; num3++)
		{
			if (_showAchieveDataList.get_Item(num3).Status >= num2)
			{
				num++;
			}
			if (_showAchieveDataList.get_Item(num3).Status == num2)
			{
				flag = true;
			}
		}
		GLMisc.SetText(label_total, $"{num}/{_showAchieveDataList.Count}");
		GLMisc.AddButtonListener(uiObj_getAllBtn.transform, (!flag) ? new EventDelegate.Callback(GetAllTip) : new EventDelegate.Callback(CB_ClickGetAllReward));
		GLMisc.SetSpriteGray(uiObj_getAllBtn, !flag);
	}

	private void RefreshAchieveItem(int dataIndex, Transform trans)
	{
		if (dataIndex < _showAchieveDataList.Count)
		{
			TaskData taskData = _showAchieveDataList.get_Item(dataIndex);
			UIComponent_Achieve component = trans.GetComponent<UIComponent_Achieve>();
			if (component != null)
			{
				component.RefreshItem(taskData);
			}
		}
	}

	private void PlayShowAnim(int dataIndex, Transform trans)
	{
		if (dataIndex >= _showAchieveDataList.Count)
		{
			return;
		}
		Animation animAchieve = trans.GetComponent<Animation>();
		if (animAchieve != null)
		{
			DelayInvoke(START_TIME + (float)dataIndex * DELAY_TIME, () =>
			{
				animAchieve.Play("UI_AchieveList_Appear");
			});
		}
	}

	public void CB_OnToggleClick(int index)
	{
		toggleGroup.SwitchTo(index, RefreshAchieveList);
	}

	private void CallBack_RefreshList()
	{
		RefreshRed();
		RefreshAchieveList();
	}

	private void CallBack_SwitchPage(int index)
	{
		index--;
		toggleGroup.SwitchTo(index, RefreshAchieveList);
	}

	private void RefreshRed()
	{
		int num = 10;
		for (int i = 0; i < pageList.Count; i++)
		{
			List<TaskData> achieveDataList = Singleton<AchieveManager>.Get().GetAchieveDataList(_currType, pageList.get_Item(i));
			bool active = false;
			foreach (TaskData item in achieveDataList)
			{
				if (item.Status == num)
				{
					active = true;
					break;
				}
			}
			if (toggleGroup.swithes != null && toggleGroup.swithes.Length > pageList.get_Item(i))
			{
				GLMisc.SetRedPoint(toggleGroup.swithes[pageList.get_Item(i)].transform, active);
			}
		}
	}

	public void CB_ClickGetAllReward()
	{
		List<int> list = new List<int>();
		int num = 10;
		foreach (TaskData showAchieveData in _showAchieveDataList)
		{
			if (showAchieveData.Status == num)
			{
				list.Add(showAchieveData.TaskId);
			}
		}
		Singleton<TaskManager>.Get().Proto_task_completeTask(list, EnumTaskType.Achieve, (ProtoData_Item[] rewards) =>
		{
			CommonUI.ShowRewardList(new List<ProtoData_Item>(rewards));
			Singleton<RedManager>.Get().UpdateAchieveRewardRed();
		});
	}

	private void GetAllTip()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Localization.Get("UI_Achieve_Tip1"),
			string.Empty
		});
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
