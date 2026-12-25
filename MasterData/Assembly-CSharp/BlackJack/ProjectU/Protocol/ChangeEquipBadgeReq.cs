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
	public ChangeEquipBadgeReq(ChangeEquipBadgeReq p1)
		: this()
	{
		Index_ = p1.Index_;
		BadgeId_ = p1.BadgeId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ChangeEquipBadgeReq Clone()
	{
		return new ChangeEquipBadgeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ChangeEquipBadgeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(ChangeEquipBadgeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Index != p1.Index)
		{
			return false;
		}
		if (BadgeId != p1.BadgeId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Index != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Index);
		}
		if (BadgeId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BadgeId);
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
	public void MergeFrom(ChangeEquipBadgeReq p1)
	{
		if (p1 != null)
		{
			if (p1.Index != 0)
			{
				Index = p1.Index;
			}
			if (p1.BadgeId != 0)
			{
				BadgeId = p1.BadgeId;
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
				Index = p1.ReadInt32();
				break;
			case 16u:
				BadgeId = p1.ReadInt32();
				break;
			}
		}
	}
}
