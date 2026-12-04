using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InteractInstance : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly List<int> StateActionList;

	public readonly int SubType;

	public readonly int HandlePriority;

	public readonly int Statistic;

	public readonly string ServerResPath;

	public readonly string ClientResPath;

	public readonly string ClientResPathEnemy;

	public readonly string FlowPath;

	public readonly int InitialHandleState;

	public readonly int HitLogicType;

	public readonly int MinHealth;

	public readonly int MaxHealth;

	public readonly int InitHealth;

	public readonly int PropId;

	public readonly int LifeCtrlTypeA;

	public readonly int LifeCtrlParamA;

	public readonly int LifeCtrlTypeB;

	public readonly int LifeCtrlParamB;

	public readonly float DeadDelayDestroy;

	public readonly int DeadEffectId;

	public readonly int HudDisplay;

	public readonly float Height;

	public readonly float Radius;

	public readonly List<float> HudPosition;

	public readonly int ShowMap;

	public readonly int ShowMapIcon;

	public readonly int IconRender;

	public const int __ID__ = 695642798;

	public InteractInstance(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		StateActionList = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			StateActionList.Add(item);
		}
		SubType = _buf.ReadInt();
		HandlePriority = _buf.ReadInt();
		Statistic = _buf.ReadInt();
		ServerResPath = _buf.ReadString();
		ClientResPath = _buf.ReadString();
		ClientResPathEnemy = _buf.ReadString();
		FlowPath = _buf.ReadString();
		InitialHandleState = _buf.ReadInt();
		HitLogicType = _buf.ReadInt();
		MinHealth = _buf.ReadInt();
		MaxHealth = _buf.ReadInt();
		InitHealth = _buf.ReadInt();
		PropId = _buf.ReadInt();
		LifeCtrlTypeA = _buf.ReadInt();
		LifeCtrlParamA = _buf.ReadInt();
		LifeCtrlTypeB = _buf.ReadInt();
		LifeCtrlParamB = _buf.ReadInt();
		DeadDelayDestroy = _buf.ReadFloat();
		DeadEffectId = _buf.ReadInt();
		HudDisplay = _buf.ReadInt();
		Height = _buf.ReadFloat();
		Radius = _buf.ReadFloat();
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		HudPosition = new List<float>(num2);
		for (int j = 0; j < num2; j++)
		{
			float item2 = _buf.ReadFloat();
			HudPosition.Add(item2);
		}
		ShowMap = _buf.ReadInt();
		ShowMapIcon = _buf.ReadInt();
		IconRender = _buf.ReadInt();
	}

	public static InteractInstance DeserializeInteractInstance(ByteBuf _buf)
	{
		return new InteractInstance(_buf);
	}

	public override int GetTypeId()
	{
		return 695642798;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",stateActionList:" + StringUtil.CollectionToString(StateActionList) + ",subType:" + SubType + ",handlePriority:" + HandlePriority + ",statistic:" + Statistic + ",serverResPath:" + ServerResPath + ",clientResPath:" + ClientResPath + ",clientResPathEnemy:" + ClientResPathEnemy + ",flowPath:" + FlowPath + ",initialHandleState:" + InitialHandleState + ",hitLogicType:" + HitLogicType + ",minHealth:" + MinHealth + ",maxHealth:" + MaxHealth + ",initHealth:" + InitHealth + ",PropId:" + PropId + ",lifeCtrlTypeA:" + LifeCtrlTypeA + ",lifeCtrlParamA:" + LifeCtrlParamA + ",lifeCtrlTypeB:" + LifeCtrlTypeB + ",lifeCtrlParamB:" + LifeCtrlParamB + ",deadDelayDestroy:" + DeadDelayDestroy + ",deadEffectId:" + DeadEffectId + ",HudDisplay:" + HudDisplay + ",Height:" + Height + ",Radius:" + Radius + ",HudPosition:" + StringUtil.CollectionToString(HudPosition) + ",showMap:" + ShowMap + ",showMapIcon:" + ShowMapIcon + ",iconRender:" + IconRender + ",}";
	}
}
