using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ChangeEquipBadgeReq : IMessage<ChangeEquipBadgeReq>, IMessage, IEquatable<ChangeEquipBadgeReq>, IDeepCloneable<ChangeEquipBadgeReq>
{
	private static readonly MessageParser<ChangeEquipBadgeReq> _parser = new MessageParser<ChangeEquipBadgeReq>(() => new ChangeEquipBadgeReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int BadgeIdFieldNumber = 2;

	private int BadgeId_;

	[DebuggerNonUserCode]
	public static MessageParser<ChangeEquipBadgeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BadgeId
	{
		get
		{
			return BadgeId_;
		}
		set
		{
			BadgeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ChangeEquipBadgeReq()
	{
	}

	[DebuggerNonUserCode]
	public ChangeEquipBadgeReq(ChangeEquipBadgeReq _1)
		: this()
	{
		Index_ = _1.Index_;
		BadgeId_ = _1.BadgeId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeEquipBadgeReq Clone()
	{
		return new ChangeEquipBadgeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ChangeEquipBadgeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeEquipBadgeReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (BadgeId != _1.BadgeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (BadgeId != 0)
		{
			num ^= BadgeId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Index != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Index);
		}
		if (BadgeId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BadgeId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (BadgeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BadgeId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ChangeEquipBadgeReq _1)
	{
		if (_1 != null)
		{
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			if (_1.BadgeId != 0)
			{
				BadgeId = _1.BadgeId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				Index = _1.ReadInt32();
				break;
			case 16u:
				BadgeId = _1.ReadInt32();
				break;
			}
		}
	}
}
