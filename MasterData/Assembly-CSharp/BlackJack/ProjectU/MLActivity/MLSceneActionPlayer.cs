using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.MLActivity;

public class MLSceneActionPlayer
{
	public float mMaxActionElapseTime;

	public float mActionElapseTime;

	public List<ConfigDataActivitySceneAction> mActionList = new List<ConfigDataActivitySceneAction>();

	public int mCurActionIdx = -1;

	public Action mOnEnd;

	public MultiplexLinearActivityMapTask mTask;

	public void PlayActionList(List<int> _1, Action _1)
	{
		Stop();
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataActivitySceneAction configDataActivitySceneAction = ConfigDataLoader.Instance.GetConfigDataActivitySceneAction(_1.get_Item(i));
			if (configDataActivitySceneAction != null)
			{
				mActionList.Add(configDataActivitySceneAction);
			}
		}
		if (mActionList.Count == 0)
		{
			_1?.Invoke();
			return;
		}
		mOnEnd = _1;
		mActionElapseTime = 0f;
		mMaxActionElapseTime = 0f;
	}

	public void OnActionEnd()
	{
		if (mOnEnd != null)
		{
			mOnEnd();
		}
		Stop();
	}

	public void Stop(bool _1 = false)
	{
		mActionList.Clear();
		mCurActionIdx = -1;
		if (_1)
		{
			OnActionEnd();
		}
		mOnEnd = null;
	}

	public bool IsActionFinish()
	{
		return mActionList.Count == 0;
	}

	public void Update(float _1)
	{
		if (mCurActionIdx >= 0 && mCurActionIdx < mActionList.Count)
		{
			mActionElapseTime += _1;
			if (mMaxActionElapseTime >= 0f && mActionElapseTime >= mMaxActionElapseTime)
			{
				mCurActionIdx++;
				if (mCurActionIdx >= mActionList.Count)
				{
					OnActionEnd();
				}
				else
				{
					ExeAction(mActionList.get_Item(mCurActionIdx));
				}
			}
		}
		else if (mCurActionIdx < 0 && mActionList.Count > 0)
		{
			mCurActionIdx = 0;
			ExeAction(mActionList.get_Item(0));
		}
	}

	public void ExeAction(ConfigDataActivitySceneAction _1)
	{
		mMaxActionElapseTime = 0f;
		switch (_1.ActionType)
		{
		case ActivitySceneActionType.ActivitySceneActionType_CameraFocus:
			if (_1.Param1.Count > 0)
			{
				mTask.FocusToNode(_1.Param1.get_Item(0));
				if (_1.TimeElapse >= 0)
				{
					mMaxActionElapseTime = (float)_1.TimeElapse / 1000f;
				}
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_Dialogue:
			if (_1.Param1.Count <= 0)
			{
				break;
			}
			if (_1.TimeElapse < 0)
			{
				mMaxActionElapseTime = -1f;
				DialogUITask.StartDialogUITask(_1.Param1.get_Item(0), DialogCallType.Normal, delegate
				{
					mMaxActionElapseTime = 0f;
				});
			}
			else
			{
				mMaxActionElapseTime = (float)_1.TimeElapse / 1000f;
				DialogUITask.StartDialogUITask(_1.Param1.get_Item(0));
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_Music:
			if (_1.Param2.Count > 0)
			{
				if (_1.TimeElapse >= 0)
				{
					mMaxActionElapseTime = (float)_1.TimeElapse / 1000f;
				}
				if (!string.IsNullOrEmpty(_1.Param2.get_Item(0)))
				{
					AudioPlayUtility.PlayBackGroundMusic(_1.Param2.get_Item(0));
				}
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_PlayAnimation:
		{
			if (_1.Param1.Count <= 0 || _1.Param2.Count <= 0)
			{
				break;
			}
			float num = 0f;
			int num2 = _1.Param1.get_Item(0);
			if (num2 < 0)
			{
				num = mTask.mMoveSetting.mMoveCharacter.AniPlayer._0024kNb(_1.Param2.get_Item(0));
			}
			else
			{
				MLCharacter nodeCharacter = mTask.GetNodeCharacter(num2);
				if (nodeCharacter != null)
				{
					num = nodeCharacter.AniPlayer._0024kNb(_1.Param2.get_Item(0));
				}
			}
			if (num > 0f)
			{
				if (_1.TimeElapse >= 0)
				{
					mMaxActionElapseTime = (float)_1.TimeElapse / 1000f;
				}
				else
				{
					mMaxActionElapseTime = num;
				}
			}
			else if (_1.TimeElapse >= 0)
			{
				mMaxActionElapseTime = (float)_1.TimeElapse / 1000f;
			}
			break;
		}
		case ActivitySceneActionType.ActivitySceneActionType_ActiveSceneObj:
			if (_1.Param1.Count > 0)
			{
				for (int k = 0; k < _1.Param1.Count; k++)
				{
					mTask.ActivateSceneNodeByIdx(_1.Param1.get_Item(k), _1: true);
				}
			}
			else if (_1.Param2.Count > 0)
			{
				for (int l = 0; l < _1.Param2.Count; l++)
				{
					mTask.ActivateSceneNodeByName(_1.Param2.get_Item(0), _1: true);
				}
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_DeactiveSceneObj:
			if (_1.Param1.Count > 0)
			{
				for (int i = 0; i < _1.Param1.Count; i++)
				{
					mTask.ActivateSceneNodeByIdx(_1.Param1.get_Item(0), _1: false);
				}
			}
			else if (_1.Param2.Count > 0)
			{
				for (int j = 0; j < _1.Param2.Count; j++)
				{
					mTask.ActivateSceneNodeByName(_1.Param2.get_Item(0), _1: false);
				}
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_PlaySceneObjAnimation:
			break;
		}
	}
}
