using System;
using BehaviorDesigner.Runtime;
using LogEngine;
using UnityEngine;

namespace DarkUnitWorld.DzBehaviorTree;

public class DzBehaviorTreeProxy(BDMBBEEBBJP owner) : FMABEJIKOKB(owner)
{
	private BehaviorTree mBehaviorTree;

	private float fixUpdateInterval = 0.5f;

	private float lastTimeStamp;

	public override void Init()
	{
	}

	public void LoadResource(string uniqueID, string fileName)
	{
		try
		{
			mBehaviorTree = BehaviorTree.Create(CKABOMNFOLJ.HOKPJMCNJPG(fileName));
			mBehaviorTree.ResetValuesOnRestart = true;
			mBehaviorTree.displayName = uniqueID;
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public void LoadCarResource(string uniqueID, string fileName)
	{
		try
		{
			mBehaviorTree = BehaviorTree.Create(CKABOMNFOLJ.CDGMOJHBKAB(fileName));
			mBehaviorTree.ResetValuesOnRestart = true;
			mBehaviorTree.displayName = uniqueID;
		}
		catch (Exception ex)
		{
			LoggerHelper.Error(ex.ToString());
		}
	}

	public void SetUpdateInterval(float updateTime)
	{
		fixUpdateInterval = updateTime;
	}

	public void StartBehavior(DzUnitBridgeContext bridgeContext)
	{
		lastTimeStamp = Time.realtimeSinceStartup;
		mBehaviorTree?.SetDefaultVariableValues("DzUnitBridge", bridgeContext);
		mBehaviorTree?.RestartBehavior();
		mBehaviorTree?.Update();
	}

	public void ResetBehaviour()
	{
		mBehaviorTree?.RestartBehavior();
		mBehaviorTree?.Update();
	}

	public override void Destroy()
	{
		mBehaviorTree?.Dispose();
	}

	public void StopBehavior()
	{
	}

	public void UpdateBehaviorTree()
	{
		if (!(Time.realtimeSinceStartup - lastTimeStamp < fixUpdateInterval))
		{
			lastTimeStamp = Time.realtimeSinceStartup;
			mBehaviorTree?.Update();
		}
	}

	public void SetVariableChange(string key, object value)
	{
		mBehaviorTree?.SetVariableValue(key, value);
	}
}
