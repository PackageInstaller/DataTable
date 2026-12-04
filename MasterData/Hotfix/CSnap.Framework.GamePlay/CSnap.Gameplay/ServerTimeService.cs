#define LOG_PUBLISH
using CSnap.Core;
using UnityEngine;

namespace CSnap.Gameplay;

public class ServerTimeService : ITimeService, IService
{
	private uint mLogicTimeStartFrame;

	private uint mLogicRunFrame;

	private float mLogicTimeInprogress;

	private float mLogicTimeDt;

	private ELogicTimePauseType mLogicPauseType;

	private bool mRunning;

	private float statTime;

	public EServiceType ServiceType => EServiceType.TimeService;

	public ServerTimeService()
	{
		Debug.Log("[TimeService]:ctor");
	}

	public void Initialize()
	{
		statTime = Time.realtimeSinceStartup;
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
		Reset();
	}

	public void Shutdown()
	{
	}

	public void Reset()
	{
		Log.Publish("[TimeService] ===> Reset");
		mLogicPauseType = ELogicTimePauseType.None;
		mLogicTimeInprogress = 0f;
		mLogicTimeStartFrame = 0u;
		mLogicRunFrame = 0u;
		mLogicTimeDt = 0f;
		mRunning = false;
	}

	public void InitLogicTimeFrame(World _world)
	{
		Log.Publish($"[TimeService] ===> UpdateFrameExecuteCount mLogicRunFrame : {mLogicRunFrame}");
		mLogicTimeStartFrame = _world.CommandFrame;
		mLogicTimeInprogress = 0f;
		mLogicRunFrame = 0u;
		mLogicTimeDt = _world.ConstantCommandFrameInterval;
		mRunning = true;
	}

	public uint GetStartLogicFrame()
	{
		if (!mRunning)
		{
			return 0u;
		}
		return mLogicTimeStartFrame;
	}

	public uint GetCurrentLogicRunFrame()
	{
		if (!mRunning)
		{
			return 0u;
		}
		return mLogicRunFrame;
	}

	public float GetCurrentLogicTime()
	{
		if (!mRunning)
		{
			return 0f;
		}
		return mLogicTimeInprogress;
	}

	public bool CheckLogicPauseType(ELogicTimePauseType _checkType)
	{
		return _checkType == mLogicPauseType;
	}

	public void UpdateLogicFrame(World _world)
	{
		if (mRunning && CheckLogicPauseType(ELogicTimePauseType.None))
		{
			mLogicRunFrame++;
			mLogicTimeInprogress += _world.CurrentFrameCommandFrameInterval;
		}
	}

	public void SetLogicPauseType(ELogicTimePauseType _pauseType)
	{
		if (mRunning)
		{
			mLogicPauseType = _pauseType;
			Log.Publish($"[TimeService] SetLogicPauseType mLogicPauseType : {mLogicPauseType}");
		}
	}

	public float RealTimeSinceStartup()
	{
		return Time.realtimeSinceStartup - statTime;
	}

	public float DeltaTime()
	{
		return Time.deltaTime;
	}

	public float CurrentTime()
	{
		return Time.time;
	}

	public int UpdateFrameExecuteCount()
	{
		return Time.frameCount;
	}
}
