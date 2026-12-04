using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class InteractHandleState : BeanBase
{
	public readonly int Id;

	public readonly string Desc;

	public readonly EInteractHandleType HandleType;

	public readonly HashSet<int> LegalEntityType;

	public readonly HashSet<int> LegalTeamType;

	public readonly bool MatchTeamType;

	public readonly int MaxTeamNum;

	public readonly int MaxHandlerNum;

	public readonly int MaxHandleSuccess;

	public readonly float HandleCD;

	public readonly float HandleTime;

	public readonly int HandleUIType;

	public readonly List<float> HandleUITypeParam;

	public readonly HashSet<int> HandleStopType;

	public readonly bool RecordHandleTime;

	public readonly bool BoudaryCountChangeEvent;

	public readonly List<int> EnterEffect;

	public readonly List<float> EffectScale;

	public readonly List<float> EffectShift;

	public readonly string EnterAudio;

	public readonly string ExitAudio;

	public readonly string EnterAnim;

	public readonly int EnterTips;

	public readonly int EnterGuide;

	public readonly int? InputUIDesc;

	public readonly int HandleSuccessT;

	public readonly List<int> HandleSuccessEvent;

	public readonly int SwitchState;

	public readonly int FailureState;

	public readonly int InteractiveIcon;

	public readonly int CancelHandleIcon;

	public const int __ID__ = -33061232;

	public InteractHandleState(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Desc = _buf.ReadString();
		HandleType = (EInteractHandleType)_buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		LegalEntityType = new HashSet<int>();
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			LegalEntityType.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		LegalTeamType = new HashSet<int>();
		for (int j = 0; j < num2; j++)
		{
			int item2 = _buf.ReadInt();
			LegalTeamType.Add(item2);
		}
		MatchTeamType = _buf.ReadBool();
		MaxTeamNum = _buf.ReadInt();
		MaxHandlerNum = _buf.ReadInt();
		MaxHandleSuccess = _buf.ReadInt();
		HandleCD = _buf.ReadFloat();
		HandleTime = _buf.ReadFloat();
		HandleUIType = _buf.ReadInt();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		HandleUITypeParam = new List<float>(num3);
		for (int k = 0; k < num3; k++)
		{
			float item3 = _buf.ReadFloat();
			HandleUITypeParam.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		HandleStopType = new HashSet<int>();
		for (int l = 0; l < num4; l++)
		{
			int item4 = _buf.ReadInt();
			HandleStopType.Add(item4);
		}
		RecordHandleTime = _buf.ReadBool();
		BoudaryCountChangeEvent = _buf.ReadBool();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		EnterEffect = new List<int>(num5);
		for (int m = 0; m < num5; m++)
		{
			int item5 = _buf.ReadInt();
			EnterEffect.Add(item5);
		}
		int num6 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectScale = new List<float>(num6);
		for (int n = 0; n < num6; n++)
		{
			float item6 = _buf.ReadFloat();
			EffectScale.Add(item6);
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		EffectShift = new List<float>(num7);
		for (int num8 = 0; num8 < num7; num8++)
		{
			float item7 = _buf.ReadFloat();
			EffectShift.Add(item7);
		}
		EnterAudio = _buf.ReadString();
		ExitAudio = _buf.ReadString();
		EnterAnim = _buf.ReadString();
		EnterTips = _buf.ReadInt();
		EnterGuide = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			InputUIDesc = _buf.ReadInt();
		}
		else
		{
			InputUIDesc = null;
		}
		HandleSuccessT = _buf.ReadInt();
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		HandleSuccessEvent = new List<int>(num9);
		for (int num10 = 0; num10 < num9; num10++)
		{
			int item8 = _buf.ReadInt();
			HandleSuccessEvent.Add(item8);
		}
		SwitchState = _buf.ReadInt();
		FailureState = _buf.ReadInt();
		InteractiveIcon = _buf.ReadInt();
		CancelHandleIcon = _buf.ReadInt();
	}

	public static InteractHandleState DeserializeInteractHandleState(ByteBuf _buf)
	{
		return new InteractHandleState(_buf);
	}

	public override int GetTypeId()
	{
		return -33061232;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",desc:" + Desc + ",handleType:" + HandleType.ToString() + ",legalEntityType:" + StringUtil.CollectionToString(LegalEntityType) + ",legalTeamType:" + StringUtil.CollectionToString(LegalTeamType) + ",matchTeamType:" + MatchTeamType + ",maxTeamNum:" + MaxTeamNum + ",maxHandlerNum:" + MaxHandlerNum + ",maxHandleSuccess:" + MaxHandleSuccess + ",handleCD:" + HandleCD + ",handleTime:" + HandleTime + ",handleUIType:" + HandleUIType + ",handleUITypeParam:" + StringUtil.CollectionToString(HandleUITypeParam) + ",handleStopType:" + StringUtil.CollectionToString(HandleStopType) + ",recordHandleTime:" + RecordHandleTime + ",BoudaryCountChangeEvent:" + BoudaryCountChangeEvent + ",enterEffect:" + StringUtil.CollectionToString(EnterEffect) + ",effectScale:" + StringUtil.CollectionToString(EffectScale) + ",effectShift:" + StringUtil.CollectionToString(EffectShift) + ",enterAudio:" + EnterAudio + ",exitAudio:" + ExitAudio + ",enterAnim:" + EnterAnim + ",enterTips:" + EnterTips + ",enterGuide:" + EnterGuide + ",InputUIDesc:" + InputUIDesc + ",handleSuccessT:" + HandleSuccessT + ",handleSuccessEvent:" + StringUtil.CollectionToString(HandleSuccessEvent) + ",switchState:" + SwitchState + ",failureState:" + FailureState + ",InteractiveIcon:" + InteractiveIcon + ",CancelHandleIcon:" + CancelHandleIcon + ",}";
	}
}
