using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFengShenBattleScheduleInfo : IMessage<ProFengShenBattleScheduleInfo>, IMessage, IEquatable<ProFengShenBattleScheduleInfo>, IDeepCloneable<ProFengShenBattleScheduleInfo>
{
	private static readonly MessageParser<ProFengShenBattleScheduleInfo> _parser = new MessageParser<ProFengShenBattleScheduleInfo>(() => new ProFengShenBattleScheduleInfo());

	private UnknownFieldSet _unknownFields;

	public const int EffectIdFieldNumber = 1;

	private int EffectId_;

	public const int LifeTimeFieldNumber = 2;

	private int LifeTime_;

	public const int EffectGroupIdFieldNumber = 3;

	private int EffectGroupId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFengShenBattleScheduleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EffectId
	{
		get
		{
			return EffectId_;
		}
		set
		{
			EffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LifeTime
	{
		get
		{
			return LifeTime_;
		}
		set
		{
			LifeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int EffectGroupId
	{
		get
		{
			return EffectGroupId_;
		}
		set
		{
			EffectGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFengShenBattleScheduleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFengShenBattleScheduleInfo(ProFengShenBattleScheduleInfo p1)
		: this()
	{
		EffectId_ = p1.EffectId_;
		LifeTime_ = p1.LifeTime_;
		EffectGroupId_ = p1.EffectGroupId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenBattleScheduleInfo Clone()
	{
		return new ProFengShenBattleScheduleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProFengShenBattleScheduleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenBattleScheduleInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EffectId != p1.EffectId)
		{
			return false;
		}
		if (LifeTime != p1.LifeTime)
		{
			return false;
		}
		if (EffectGroupId != p1.EffectGroupId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EffectId != 0)
		{
			num ^= EffectId.GetHashCode();
		}
		if (LifeTime != 0)
		{
			num ^= LifeTime.GetHashCode();
		}
		if (EffectGroupId != 0)
		{
			num ^= EffectGroupId.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream p1)
	{
		if (EffectId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EffectId);
		}
		if (LifeTime != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LifeTime);
		}
		if (EffectGroupId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(EffectGroupId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectId);
		}
		if (LifeTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LifeTime);
		}
		if (EffectGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectGroupId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFengShenBattleScheduleInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EffectId != 0)
			{
				EffectId = p1.EffectId;
			}
			if (p1.LifeTime != 0)
			{
				LifeTime = p1.LifeTime;
			}
			if (p1.EffectGroupId != 0)
			{
				EffectGroupId = p1.EffectGroupId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 8u:
				EffectId = p1.ReadInt32();
				break;
			case 16u:
				LifeTime = p1.ReadInt32();
				break;
			case 24u:
				EffectGroupId = p1.ReadInt32();
				break;
			}
		}
	}
}
