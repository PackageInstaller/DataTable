using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class PeakArenaMatchingReq : IMessage<PeakArenaMatchingReq>, IMessage, IEquatable<PeakArenaMatchingReq>, IDeepCloneable<PeakArenaMatchingReq>
{
	private static readonly MessageParser<PeakArenaMatchingReq> _parser = new MessageParser<PeakArenaMatchingReq>(() => new PeakArenaMatchingReq());

	private UnknownFieldSet _unknownFields;

	public const int BattleTypeFieldNumber = 1;

	private int BattleType_;

	public const int UseProtectItemFieldNumber = 2;

	private bool UseProtectItem_;

	public const int BattleTypeExtFieldNumber = 3;

	private int BattleTypeExt_;

	[DebuggerNonUserCode]
	public static MessageParser<PeakArenaMatchingReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PeakArenaProtocolReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool UseProtectItem
	{
		get
		{
			return UseProtectItem_;
		}
		set
		{
			UseProtectItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleTypeExt
	{
		get
		{
			return BattleTypeExt_;
		}
		set
		{
			BattleTypeExt_ = value;
		}
	}

	[DebuggerNonUserCode]
	public PeakArenaMatchingReq()
	{
	}

	[DebuggerNonUserCode]
	public PeakArenaMatchingReq(PeakArenaMatchingReq p1)
		: this()
	{
		BattleType_ = p1.BattleType_;
		UseProtectItem_ = p1.UseProtectItem_;
		BattleTypeExt_ = p1.BattleTypeExt_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public PeakArenaMatchingReq Clone()
	{
		return new PeakArenaMatchingReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as PeakArenaMatchingReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(PeakArenaMatchingReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (UseProtectItem != p1.UseProtectItem)
		{
			return false;
		}
		if (BattleTypeExt != p1.BattleTypeExt)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (UseProtectItem)
		{
			num ^= UseProtectItem.GetHashCode();
		}
		if (BattleTypeExt != 0)
		{
			num ^= BattleTypeExt.GetHashCode();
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
		if (BattleType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BattleType);
		}
		if (UseProtectItem)
		{
			p1.WriteRawTag(16);
			p1.WriteBool(UseProtectItem);
		}
		if (BattleTypeExt != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleTypeExt);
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
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (UseProtectItem)
		{
			num += 2;
		}
		if (BattleTypeExt != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleTypeExt);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PeakArenaMatchingReq p1)
	{
		if (p1 != null)
		{
			if (p1.BattleType != 0)
			{
				BattleType = p1.BattleType;
			}
			if (p1.UseProtectItem)
			{
				UseProtectItem = p1.UseProtectItem;
			}
			if (p1.BattleTypeExt != 0)
			{
				BattleTypeExt = p1.BattleTypeExt;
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
				BattleType = p1.ReadInt32();
				break;
			case 16u:
				UseProtectItem = p1.ReadBool();
				break;
			case 24u:
				BattleTypeExt = p1.ReadInt32();
				break;
			}
		}
	}
}
