using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class MajorBattleFieldPerformanceRewardClaimReq : IMessage<MajorBattleFieldPerformanceRewardClaimReq>, IMessage, IEquatable<MajorBattleFieldPerformanceRewardClaimReq>, IDeepCloneable<MajorBattleFieldPerformanceRewardClaimReq>
{
	private static readonly MessageParser<MajorBattleFieldPerformanceRewardClaimReq> _parser = new MessageParser<MajorBattleFieldPerformanceRewardClaimReq>(() => new MajorBattleFieldPerformanceRewardClaimReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int PerformanceIdFieldNumber = 2;

	private int PerformanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<MajorBattleFieldPerformanceRewardClaimReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => MajorBattleFieldReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PerformanceId
	{
		get
		{
			return PerformanceId_;
		}
		set
		{
			PerformanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldPerformanceRewardClaimReq()
	{
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldPerformanceRewardClaimReq(MajorBattleFieldPerformanceRewardClaimReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		PerformanceId_ = p1.PerformanceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public MajorBattleFieldPerformanceRewardClaimReq Clone()
	{
		return new MajorBattleFieldPerformanceRewardClaimReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as MajorBattleFieldPerformanceRewardClaimReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(MajorBattleFieldPerformanceRewardClaimReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (PerformanceId != p1.PerformanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (PerformanceId != 0)
		{
			num ^= PerformanceId.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (PerformanceId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(PerformanceId);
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
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (PerformanceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PerformanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MajorBattleFieldPerformanceRewardClaimReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.PerformanceId != 0)
			{
				PerformanceId = p1.PerformanceId;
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
				PerformanceId = p1.ReadInt32();
				break;
			}
		}
	}
}
