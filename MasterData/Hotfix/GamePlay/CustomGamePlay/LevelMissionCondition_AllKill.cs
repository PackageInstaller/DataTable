using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay.MessageService;
using cfg.AI;

namespace CustomGamePlay;

public sealed class LevelMissionCondition_AllKill : LevelMissionConditionBase
{
	protected override void AddListeners()
	{
		base.AddListeners();
		mWorld.GetService<IMessageSystem>("MessageService").AddListenerCB<string, int, Race?, float3?>(6803u, OnAiDead);
	}

	protected override void RemoveListeners()
	{
		mWorld.GetService<IMessageSystem>("MessageService").RemoveListenerCB<string, int, Race?, float3?>(6803u, OnAiDead);
		base.RemoveListeners();
	}

	private void OnAiDead(string _eventName, int _monsterXlsId, Race? _race, float3? pos)
	{
		if (mRet || mHangingUp)
		{
			return;
		}
		lastPos = pos;
		LevelModuleDataImpl_Ai levelAiImpl = GetLevelAiImpl();
		if (levelAiImpl == null)
		{
			mRet = false;
		}
		else
		{
			if (!CheckEventName(_eventName))
			{
				return;
			}
			if (mNeedCheckEventName)
			{
				foreach (string mTargetEventName in mTargetEventNameList)
				{
					if (!levelAiImpl.AllMonsterID.TryGetValue(mTargetEventName, out Dictionary<int, List<uint>> value))
					{
						mRet = true;
						mDirty = true;
						break;
					}
					mRet = true;
					foreach (KeyValuePair<int, List<uint>> item in value)
					{
						if (item.Value.Count > 0)
						{
							mRet = false;
							break;
						}
					}
					if (mRet)
					{
						mDirty = true;
						break;
					}
				}
				return;
			}
			mRet = levelAiImpl.AllMonsterEntityIDS.Count > 0;
			if (mRet)
			{
				mDirty = true;
			}
		}
	}

	public override bool Check()
	{
		return mRet;
	}
}
