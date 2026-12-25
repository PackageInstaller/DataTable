using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GDTribulationStrengthLevelUpAck : IMessage<GDTribulationStrengthLevelUpAck>, IMessage, IEquatable<GDTribulationStrengthLevelUpAck>, IDeepCloneable<GDTribulationStrengthLevelUpAck>
{
	private static readonly MessageParser<GDTribulationStrengthLevelUpAck> _parser = new MessageParser<GDTribulationStrengthLevelUpAck>(() => new GDTribulationStrengthLevelUpAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int STypeFieldNumber = 3;

	private int SType_;

	public const int TargetLevelFieldNumber = 4;

	private int TargetLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<GDTribulationStrengthLevelUpAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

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
	public int SType
	{
		get
		{
			return SType_;
		}
		set
		{
			SType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TargetLevel
	{
		get
		{
			return TargetLevel_;
		}
		set
		{
			TargetLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GDTribulationStrengthLevelUpAck()
	{
	}

	[DebuggerNonUserCode]
	public GDTribulationStrengthLevelUpAck(GDTribulationStrengthLevelUpAck p1)
		: this()
	{
		Result_ = p1.Result_;
		EntryId_ = p1.EntryId_;
		SType_ = p1.SType_;
		TargetLevel_ = p1.TargetLevel_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GDTribulationStrengthLevelUpAck Clone()
	{
		return new GDTribulationStrengthLevelUpAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GDTribulationStrengthLevelUpAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GDTribulationStrengthLevelUpAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (SType != p1.SType)
		{
			return false;
		}
		if (TargetLevel != p1.TargetLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (SType != 0)
		{
			num ^= SType.GetHashCode();
		}
		if (TargetLevel != 0)
		{
			num ^= TargetLevel.GetHashCode();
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
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (EntryId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(EntryId);
		}
		if (SType != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SType);
		}
		if (TargetLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(TargetLevel);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (SType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SType);
		}
		if (TargetLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GDTribulationStrengthLevelUpAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.SType != 0)
			{
				SType = p1.SType;
			}
			if (p1.TargetLevel != 0)
			{
				TargetLevel = p1.TargetLevel;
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
				Result = p1.ReadInt32();
				break;
			case 16u:
				EntryId = p1.ReadInt32();
				break;
			case 24u:
				SType = p1.ReadInt32();
				break;
			case 32u:
				TargetLevel = p1.ReadInt32();
				break;
			}
		}
	}
}
