#define LOG_PUBLISH
using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CustomGamePlay;

public class DirectionGuideDataBase
{
	protected World mWorld;

	protected EDirectionGuideLevelType mLevelType;

	protected EDirectionGuideTargetType mNavigationType;

	protected uint mIndex;

	protected int mId = -1;

	protected uint mSourceId;

	protected long mSubSourceId;

	protected uint mTargetEntityId;

	protected string mTargetEventName;

	protected GameTagEnumExtend mTargetTagType;

	protected Vector3 mForceTargetPos;

	protected LevelMissionNavigation mNavigationXls;

	protected Vector3 mRealTargetPos;

	protected Vector3 mTargetShift;

	protected float mTargetRange;

	protected int mActiveDistance;

	protected int mDistance;

	protected bool mFinished;

	protected bool mHangingUp;

	protected int mMaxShowNum = int.MaxValue;

	protected EDirectionGuideLifeType mLifeType;

	protected bool mLifeEnd;

	protected float mLifeStartTime;

	protected float mLifeEndTime;

	public Vector3 ViewPos = Vector3.zero;

	public EDirectionGuideTargetType NavigationType => mNavigationType;

	public uint Index => mIndex;

	public int Id => mId;

	public uint SourceId => mSourceId;

	public long SubSourceId => mSubSourceId;

	public uint TargetEntityId => mTargetEntityId;

	public EDirectionGuideLevelType LevelType => mLevelType;

	public LevelMissionNavigation NavigationXls => mNavigationXls;

	public Vector3 ForceTargetPos => mForceTargetPos;

	public Vector3 TargetShift => mTargetShift;

	public Vector3 RealTargetPos => mRealTargetPos;

	public int Distance => mDistance;

	public bool Finished => mFinished;

	public bool HangingUp => mHangingUp;

	public float TargetRange => mTargetRange;

	public int MaxShowNum => mMaxShowNum;

	public bool LifeEnd => mLifeEnd;

	public bool Init(World _world, in DirectionGuideSpawnData _spawnData, LevelMissionNavigation _navigationXls)
	{
		mWorld = _world;
		mNavigationXls = _navigationXls;
		mMaxShowNum = ((_navigationXls.NavLimitNum > 0) ? _navigationXls.NavLimitNum : int.MaxValue);
		mActiveDistance = _navigationXls.ActiveDistance;
		mId = _spawnData.NavigationId;
		mIndex = _spawnData.Index;
		mLevelType = _spawnData.LevelType;
		mNavigationType = _spawnData.NavigationType;
		mSourceId = _spawnData.SourceId;
		mSubSourceId = _spawnData.SubSourceId;
		mForceTargetPos = _spawnData.ForceTargetPos;
		mTargetShift = _spawnData.TargetShift;
		mTargetEntityId = _spawnData.TargetEntityId;
		mTargetEventName = _spawnData.TargetEventName;
		mTargetTagType = _spawnData.TargetEntityTag;
		mHangingUp = false;
		mLifeType = EDirectionGuideLifeType.None;
		mLifeEnd = false;
		RefreshLifeType();
		return InitConfig();
	}

	protected virtual bool InitConfig()
	{
		mTargetRange = mNavigationXls.CompleteNaviRange * mNavigationXls.CompleteNaviRange;
		mTargetShift = CalTargetShift();
		return true;
	}

	public void RefreshLifeType()
	{
		if (mWorld != null && mNavigationXls != null)
		{
			mLifeType = (EDirectionGuideLifeType)mNavigationXls.LifeType;
			if (EDirectionGuideLifeType.Time == mLifeType)
			{
				mLifeStartTime = mWorld.CommandFrameTime;
				mLifeEndTime = mLifeStartTime + (float)mNavigationXls.LifeParamInt * 0.001f;
			}
		}
	}

	protected virtual bool TryGetTarget()
	{
		return false;
	}

	protected virtual void CheckLifeEnd()
	{
		if (mLifeType == EDirectionGuideLifeType.Time)
		{
			mLifeEnd = mWorld.CommandFrameTime > mLifeEndTime;
		}
	}

	public virtual void CheckFinished(Vector3 _cameraPos)
	{
		if (!LifeEnd)
		{
			CheckLifeEnd();
		}
	}

	public virtual bool CheckGuideActive(Vector3 _cameraPos)
	{
		return false;
	}

	public bool CheckInView()
	{
		if (ViewPos.x < 0f)
		{
			return false;
		}
		if (ViewPos.x > 1f)
		{
			return false;
		}
		if (ViewPos.y < 0f)
		{
			return false;
		}
		if (ViewPos.y > 1f)
		{
			return false;
		}
		return true;
	}

	protected Vector3 CalTargetShift()
	{
		if (mNavigationXls != null)
		{
			if (mNavigationXls.TargetShift == null)
			{
				Log.Error($"[LevelMissionNavigation] Navigation Guide ID {mId} TargetShift is null!!!Please Check");
			}
			if (mNavigationXls.TargetShift != null && mNavigationXls.TargetShift.Count != 0)
			{
				if (mNavigationXls.TargetShift.Count % 3 != 0)
				{
					Log.Error($"[LevelMissionNavigation] Navigation Guide ID {mId} TargetShift.count %3!=0,Can't Create Vector3,Please Check!!!");
				}
				else if (mNavigationXls.TargetShift.Count >= 3)
				{
					return new Vector3(mNavigationXls.TargetShift[0], mNavigationXls.TargetShift[1], mNavigationXls.TargetShift[2]);
				}
			}
		}
		return default;
	}

	public virtual void Clear()
	{
		mFinished = false;
		mNavigationXls = null;
		mId = -1;
		mSourceId = 0u;
		mIndex = 0u;
		mLevelType = EDirectionGuideLevelType.None;
		mWorld = null;
		mHangingUp = false;
		mTargetEventName = string.Empty;
		mMaxShowNum = int.MaxValue;
	}
}
