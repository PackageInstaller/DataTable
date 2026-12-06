using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIComponent_ActivityDailyTaskSup : UIComponentBase
{
	private static readonly int MAX_NODE_NUM = 3;

	private string _gotoPath;

	private TaskData _taskData;

	public UIWidget uiWidget;

	public GameObject[] arrObj_node = new GameObject[MAX_NODE_NUM];

	public UILabel uiLabel_taskName;

	public UILabel uiLabel_taskProg;

	public UI2DSprite uiSprite_prog;

	public UILabel uiLabel_score;

	public TaskData TaskData => _taskData;

	public override void Reset()
	{
	}

	public override void DoClick()
	{
		base.DoClick();
	}

	public void CB_ClickGotReward()
	{
		if (TaskData != null && TaskData.TaskId != 0)
		{
			Singleton<SignalManager>.Get().Find<Signal_Task_GetActDailyTaskReward>()?.Invoke(TaskData.TaskId);
		}
	}

	public void CB_ClickGoto()
	{
		if (!string.IsNullOrEmpty(_gotoPath))
		{
			HelperGotoUI.Go(_gotoPath);
		}
	}

	public void RefreshData(TaskData taskData)
	{
		_taskData = taskData;
		if (taskData != null)
		{
			_gotoPath = taskData.gotoUI;
			uiLabel_taskName.text = taskData.name;
			uiLabel_score.text = $"+{taskData.ext2}";
			SetPropNum(taskData);
		}
	}

	public void Play(float delay)
	{
		TweenAlpha.Begin(uiWidget.gameObject, 0.3f, 1f, delay);
	}

	public void Hide()
	{
		uiWidget.alpha = 0f;
	}

	private void SetPropNum(TaskData taskData)
	{
		if (taskData != null)
		{
			uiLabel_taskProg.text = "(" + GLMisc.GetTaskProgressText(taskData) + ")";
			if (taskData.Status == -1)
			{
				SetTaskNode(3);
				uiLabel_taskName.text = Localization.Get("CS_AutoExportText200");
				uiSprite_prog.fillAmount = 0f;
			}
			else if (taskData.Status == 0)
			{
				SetTaskNode(0);
				uiSprite_prog.fillAmount = ((taskData.Prog > 0f) ? taskData.Prog : 0f);
			}
			else if (taskData.Status == 10)
			{
				SetTaskNode(1);
				uiSprite_prog.fillAmount = 1f;
			}
			else if (taskData.Status == 30)
			{
				SetTaskNode(2);
				uiSprite_prog.fillAmount = 1f;
			}
		}
	}

	private void SetTaskNode(int index)
	{
		for (int i = 0; i < arrObj_node.Length; i++)
		{
			if (index == i)
			{
				GLMisc.SetActive(arrObj_node[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(arrObj_node[i], in_enable: false);
			}
		}
	}
}
