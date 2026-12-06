using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

public class ActivityProgButton : MonoBehaviour
{
	public static readonly string ANIMATION_CLIP_NORMAL = "UI_Task_Activition_NormalNode";

	public static readonly string ANIMATION_CLIP_APPEAR = "UI_Task_Activition_Appear";

	public static readonly string ANIMATION_CLIP_SUSTAIN = "UI_Task_Activition_sustain";

	public static readonly string ANIMATION_CLIP_DISAPPEAR = "UI_Task_Activition_disappear";

	public static readonly string ANIMATION_CLIP_LOCKNODE = "UI_Task_Activition_LockNode";

	public Animation anim;

	private GameData_ActivityTaskScore _data;

	private int _state;

	public int Score
	{
		get
		{
			if (_data == null)
			{
				return 0;
			}
			return _data.value;
		}
	}

	public int ID
	{
		get
		{
			if (_data == null)
			{
				return 0;
			}
			return _data.ID;
		}
	}

	public void Init(GameData_ActivityTaskScore data)
	{
		_data = data;
	}

	public void ChangeState(int state)
	{
		switch (state)
		{
		case 0:
			anim.Play(ANIMATION_CLIP_NORMAL);
			break;
		case 1:
			if (_state == 0)
			{
				anim.Play(ANIMATION_CLIP_APPEAR);
				anim.PlayQueued(ANIMATION_CLIP_SUSTAIN).wrapMode = WrapMode.Loop;
			}
			else
			{
				anim.PlayQueued(ANIMATION_CLIP_SUSTAIN).wrapMode = WrapMode.Loop;
			}
			break;
		default:
			if (_state == 1)
			{
				anim.Play(ANIMATION_CLIP_DISAPPEAR);
			}
			else
			{
				anim.Play(ANIMATION_CLIP_LOCKNODE);
			}
			break;
		}
		_state = state;
	}

	public void CB_Reward()
	{
		if (_state != 1)
		{
			if (_data != null && !string.IsNullOrEmpty(_data.rewardItems))
			{
				CommonUI.ShowMultiCommonItemTips(_data.rewardItems);
			}
		}
		else if (_data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_ActivityCharacterSup_Task_GetDailyProgReward>()?.Invoke(_data.ID, () =>
			{
				ChangeState(2);
			});
		}
	}
}
