using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class AbyssReappearReceiveDamageRewardReq : IMessage<AbyssReappearReceiveDamageRewardReq>, IMessage, IEquatable<AbyssReappearReceiveDamageRewardReq>, IDeepCloneable<AbyssReappearReceiveDamageRewardReq>
{
	private static readonly MessageParser<AbyssReappearReceiveDamageRewardReq> _parser = new MessageParser<AbyssReappearReceiveDamageRewardReq>(() => new AbyssReappearReceiveDamageRewardReq());

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int LevelId_;

	public const int TargetRewardIndexFieldNumber = 2;

	private int TargetRewardIndex_;

	[DebuggerNonUserCode]
	public static MessageParser<AbyssReappearReceiveDamageRewardReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => AbyssReappearReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetRewardIndex
	{
		get
		{
			return TargetRewardIndex_;
		}
		set
		{
			TargetRewardIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	public AbyssReappearReceiveDamageRewardReq()
	{
	}

	[DebuggerNonUserCode]
	public AbyssReappearReceiveDamageRewardReq(AbyssReappearReceiveDamageRewardReq p1)
		: this()
	{
		LevelId_ = p1.LevelId_;
		TargetRewardIndex_ = p1.TargetRewardIndex_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public AbyssReappearReceiveDamageRewardReq Clone()
	{
		return new AbyssReappearReceiveDamageRewardReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as AbyssReappearReceiveDamageRewardReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(AbyssReappearReceiveDamageRewardReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (LevelId != p1.LevelId)
		{
			return false;
		}
		if (TargetRewardIndex != p1.TargetRewardIndex)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (TargetRewardIndex != 0)
		{
			num ^= TargetRewardIndex.GetHashCode();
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
		if (LevelId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(LevelId);
		}
		if (TargetRewardIndex != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(TargetRewardIndex);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (TargetRewardIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetRewardIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AbyssReappearReceiveDamageRewardReq p1)
	{
		if (p1 != null)
		{
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
			}
			if (p1.TargetRewardIndex != 0)
			{
				TargetRewardIndex = p1.TargetRewardIndex;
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
				LevelId = p1.ReadInt32();
				break;
			case 16u:
				TargetRewardIndex = p1.ReadInt32();
				break;
			}
		}
	}
}
