#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public abstract class PassiveEventListenerBase
{
	public int argsCount;

	public OnPassiveEventCallBack OnPassiveEventCallBack;

	public OnPassiveEventRemoveCallBack OnPassiveEventRemoveCallBack;

	public OnPassiveAntiCheatCallBack OnPassiveAntiCheatCallBack;

	protected List<int> EventParamA;

	protected List<int> EventParamB;

	protected List<int> EventParamC;

	protected List<int> EventParamD;

	protected List<int> EventParamE;

	protected World _world;

	public virtual bool NeedAntiCheat => false;

	public string ListParamsToStringDebug<T>(List<T> paramsVal, string paramsName)
	{
		return string.Empty;
	}

	public void LoadParamFromSkillInfo(PassiveSkillBase skillInfo)
	{
		EventParamA = skillInfo.GetCfg().EventParamA;
		EventParamB = skillInfo.GetCfg().EventParamB;
		EventParamC = skillInfo.GetCfg().EventParamC;
		EventParamD = skillInfo.GetCfg().EventParamD;
		EventParamE = skillInfo.GetCfg().EventParamE;
	}

	public void LoadRemoveParamFromSkillInfo(PassiveSkillBase skillInfo)
	{
		EventParamA = skillInfo.GetCfg().EventRemoveParamA;
		EventParamB = skillInfo.GetCfg().EventRemoveParamB;
		EventParamC = skillInfo.GetCfg().EventRemoveParamC;
		EventParamD = skillInfo.GetCfg().EventRemoveParamD;
		EventParamE = skillInfo.GetCfg().EventRemoveParamE;
	}

	public void InitListener(World world)
	{
		_world = world;
		OnInitListener(world);
	}

	protected virtual void OnInitListener(World world)
	{
	}

	public void CauseEvent(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (skillInfo == null)
		{
			Log.Error($"CauseEvent {operationID} But skillInfo NULL");
			return;
		}
		LoadParamFromSkillInfo(skillInfo);
		OnEventInvoke(operationID, skillInfo, selfID, senderID, args);
	}

	public void CauseRemoveEvent(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args)
	{
		if (skillInfo == null)
		{
			Log.Error($"CauseEvent {operationID} But skillInfo NULL");
			return;
		}
		LoadRemoveParamFromSkillInfo(skillInfo);
		OnRemoveEventInvoke(operationID, skillInfo, selfID, senderID, args);
	}

	public abstract void OnEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args);

	public abstract void OnRemoveEventInvoke(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, PassiveCommandArgs? args);

	public virtual bool CheckAntiCheat(CommandID operationID, PassiveSkillBase skillInfo, uint selfID, uint senderID, AntiCheatCommandArgs? antiArgs)
	{
		return false;
	}

	protected bool CheckCompareNum(float a, float b, int compareType)
	{
		return compareType switch
		{
			0 => BDUtils.ApproximatelyEqual(a, b), 
			1 => BDUtils.ApproximatelyLess(a, b), 
			2 => BDUtils.ApproximatelyGreater(a, b), 
			_ => BDUtils.ApproximatelyEqual(a, b), 
		};
	}
}
