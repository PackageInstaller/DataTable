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

	public void PlayActionList(List<int> p1, Action p2)
	{
		Stop();
		for (int i = 0; i < p1.Count; i++)
		{
			ConfigDataActivitySceneAction configDataActivitySceneAction = ConfigDataLoader.Instance.GetConfigDataActivitySceneAction(p1.get_Item(i));
			if (configDataActivitySceneAction != null)
			{
				mActionList.Add(configDataActivitySceneAction);
			}
		}
		if (mActionList.Count == 0)
		{
			p2?.Invoke();
			return;
		}
		mOnEnd = p2;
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

	public void Stop(bool p1 = false)
	{
		mActionList.Clear();
		mCurActionIdx = -1;
		if (p1)
		{
			OnActionEnd();
		}
		mOnEnd = null;
	}

	public bool IsActionFinish()
	{
		return mActionList.Count == 0;
	}

	public void Update(float p1)
	{
		if (mCurActionIdx >= 0 && mCurActionIdx < mActionList.Count)
		{
			mActionElapseTime += p1;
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

	public void ExeAction(ConfigDataActivitySceneAction p1)
	{
		mMaxActionElapseTime = 0f;
		switch (p1.ActionType)
		{
		case ActivitySceneActionType.ActivitySceneActionType_CameraFocus:
			if (p1.Param1.Count > 0)
			{
				mTask.FocusToNode(p1.Param1.get_Item(0));
				if (p1.TimeElapse >= 0)
				{
					mMaxActionElapseTime = (float)p1.TimeElapse / 1000f;
				}
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_Dialogue:
			if (p1.Param1.Count <= 0)
			{
				break;
			}
			if (p1.TimeElapse < 0)
			{
				mMaxActionElapseTime = -1f;
				DialogUITask.StartDialogUITask(p1.Param1.get_Item(0), DialogCallType.Normal, (int num3) =>
				{
					mMaxActionElapseTime = 0f;
				});
			}
			else
			{
				mMaxActionElapseTime = (float)p1.TimeElapse / 1000f;
				DialogUITask.StartDialogUITask(p1.Param1.get_Item(0));
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_Music:
			if (p1.Param2.Count > 0)
			{
				if (p1.TimeElapse >= 0)
				{
					mMaxActionElapseTime = (float)p1.TimeElapse / 1000f;
				}
				if (!string.IsNullOrEmpty(p1.Param2.get_Item(0)))
				{
					AudioPlayUtility.PlayBackGroundMusic(p1.Param2.get_Item(0));
				}
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_PlayAnimation:
		{
			if (p1.Param1.Count <= 0 || p1.Param2.Count <= 0)
			{
				break;
			}
			float num = 0f;
			int num2 = p1.Param1.get_Item(0);
			if (num2 < 0)
			{
				num = mTask.mMoveSetting.mMoveCharacter.AniPlayer._0024qob(p1.Param2.get_Item(0));
			}
			else
			{
				MLCharacter nodeCharacter = mTask.GetNodeCharacter(num2);
				if (nodeCharacter != null)
				{
					num = nodeCharacter.AniPlayer._0024qob(p1.Param2.get_Item(0));
				}
			}
			if (num > 0f)
			{
				if (p1.TimeElapse >= 0)
				{
					mMaxActionElapseTime = (float)p1.TimeElapse / 1000f;
				}
				else
				{
					mMaxActionElapseTime = num;
				}
			}
			else if (p1.TimeElapse >= 0)
			{
				mMaxActionElapseTime = (float)p1.TimeElapse / 1000f;
			}
			break;
		}
		case ActivitySceneActionType.ActivitySceneActionType_ActiveSceneObj:
			if (p1.Param1.Count > 0)
			{
				for (int k = 0; k < p1.Param1.Count; k++)
				{
					mTask.ActivateSceneNodeByIdx(p1.Param1.get_Item(k), p2: true);
				}
			}
			else if (p1.Param2.Count > 0)
			{
				for (int l = 0; l < p1.Param2.Count; l++)
				{
					mTask.ActivateSceneNodeByName(p1.Param2.get_Item(0), p2: true);
				}
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_DeactiveSceneObj:
			if (p1.Param1.Count > 0)
			{
				for (int i = 0; i < p1.Param1.Count; i++)
				{
					mTask.ActivateSceneNodeByIdx(p1.Param1.get_Item(0), p2: false);
				}
			}
			else if (p1.Param2.Count > 0)
			{
				for (int j = 0; j < p1.Param2.Count; j++)
				{
					mTask.ActivateSceneNodeByName(p1.Param2.get_Item(0), p2: false);
				}
			}
			break;
		case ActivitySceneActionType.ActivitySceneActionType_PlaySceneObjAnimation:
			break;
		}
	}
}
