using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_file : UIComponentBase
{
	public UIWidget uiWidget;

	public GameObject uiObj_lock;

	public UILabel uiLabel_lock;

	public UILabel uiLabel_title;

	public UILabel uiLabel_context;

	public GameObject uiObj_btnReward;

	public GameObject uiObj_rewardLock;

	public GameObject uiObj_rewardCanGet;

	public Animation anim;

	public GameObject uiObj_rewardGot;

	private int _state;

	private GameData_CharacterArchiveLevel _data;

	private CompArchiveReward _reward;

	public override void Reset()
	{
		_state = 0;
		_data = null;
		_reward = CompArchiveReward.Default;
	}

	public void CB_ClickReward()
	{
		if (_state == 1)
		{
			Singleton<TaskManager>.Get().Proto_task_completeTask(new List<int> { _reward.taskId }, EnumTaskType.CharacterBreak, (ProtoData_Item[] items) =>
			{
				_state = 2;
				_reward.status = 30;
				RefreshState();
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(items);
			});
		}
		else if (_data != null)
		{
			CommonUI.ShowMultiCommonItemTips(_data.item);
		}
	}

	public void RefreshData(GameData_CharacterArchiveLevel data, CompArchiveReward rewardData, int breakLevel)
	{
		if (data != null)
		{
			_data = data;
			_reward = rewardData;
			uiLabel_title.text = _data.title;
			uiLabel_context.text = _data.file;
			uiLabel_lock.text = string.Format(Localization.Get("UI_Archive_Break_Unlock"), _data.breakLevel);
			if (_reward.status == 30)
			{
				_state = 2;
			}
			else if (_reward.status == 0)
			{
				_state = 0;
			}
			else if (_reward.status == 10)
			{
				_state = 1;
			}
			else
			{
				_state = -1;
			}
			if (_state == -1 || string.IsNullOrEmpty(data.item) || !_reward.Valid())
			{
				GLMisc.SetActive(uiObj_btnReward, in_enable: false);
			}
			else
			{
				GLMisc.SetActive(uiObj_btnReward, in_enable: true);
			}
			RefreshState();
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

	private void RefreshState()
	{
		if (_state == 0)
		{
			uiLabel_context.text = string.Empty;
			GLMisc.SetActive(uiObj_lock, in_enable: true);
			GLMisc.SetActive(uiObj_rewardLock, in_enable: true);
			GLMisc.SetActive(uiObj_rewardCanGet, in_enable: false);
			GLMisc.SetActive(uiObj_rewardGot, in_enable: false);
		}
		else if (_state == 1)
		{
			uiLabel_context.text = _data.file;
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			GLMisc.SetActive(uiObj_rewardLock, in_enable: false);
			GLMisc.SetActive(uiObj_rewardCanGet, in_enable: true);
			anim?.Play("UI_DungeonEntrance_AnchorBR_Sustain");
			GLMisc.SetActive(uiObj_rewardGot, in_enable: false);
		}
		else if (_state == 2)
		{
			uiLabel_context.text = _data.file;
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			GLMisc.SetActive(uiObj_rewardLock, in_enable: false);
			GLMisc.SetActive(uiObj_rewardCanGet, in_enable: false);
			GLMisc.SetActive(uiObj_rewardGot, in_enable: true);
		}
		else
		{
			uiLabel_context.text = _data.file;
			GLMisc.SetActive(uiObj_lock, in_enable: false);
			GLMisc.SetActive(uiObj_rewardLock, in_enable: true);
			GLMisc.SetActive(uiObj_rewardCanGet, in_enable: false);
			GLMisc.SetActive(uiObj_rewardGot, in_enable: false);
		}
	}
}
