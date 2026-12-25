using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class LearnInnerPowerReq : IMessage<LearnInnerPowerReq>, IMessage, IEquatable<LearnInnerPowerReq>, IDeepCloneable<LearnInnerPowerReq>
{
	private static readonly MessageParser<LearnInnerPowerReq> _parser = new MessageParser<LearnInnerPowerReq>(() => new LearnInnerPowerReq());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int BranchFieldNumber = 3;

	private int Branch_;

	[DebuggerNonUserCode]
	public static MessageParser<LearnInnerPowerReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CharacterReflection.Descriptor.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Branch
	{
		get
		{
			return Branch_;
		}
		set
		{
			Branch_ = value;
		}
	}

	[DebuggerNonUserCode]
	public LearnInnerPowerReq()
	{
	}

	[DebuggerNonUserCode]
	public LearnInnerPowerReq(LearnInnerPowerReq p1)
		: this()
	{
		CharId_ = p1.CharId_;
		Branch_ = p1.Branch_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public LearnInnerPowerReq Clone()
	{
		return new LearnInnerPowerReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as LearnInnerPowerReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(LearnInnerPowerReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (Branch != p1.Branch)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (Branch != 0)
		{
			num ^= Branch.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (Branch != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Branch);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (Branch != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Branch);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LearnInnerPowerReq p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.Branch != 0)
			{
				Branch = p1.Branch;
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
				CharId = p1.ReadInt32();
				break;
			case 24u:
				Branch = p1.ReadInt32();
				break;
			}
		}
	}
}
