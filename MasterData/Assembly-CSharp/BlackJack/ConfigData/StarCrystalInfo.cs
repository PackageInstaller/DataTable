using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class StarCrystalInfo : IMessage<StarCrystalInfo>, IMessage, IEquatable<StarCrystalInfo>, IDeepCloneable<StarCrystalInfo>
{
	private static readonly MessageParser<StarCrystalInfo> _parser = new MessageParser<StarCrystalInfo>(() => new StarCrystalInfo());

	private UnknownFieldSet _unknownFields;

	public const int SlotIdFieldNumber = 1;

	private int SlotId_;

	public const int CrystalIdFieldNumber = 2;

	private int CrystalId_;

	[DebuggerNonUserCode]
	public static MessageParser<StarCrystalInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(204);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int SlotId
	{
		get
		{
			return SlotId_;
		}
		set
		{
			SlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CrystalId
	{
		get
		{
			return CrystalId_;
		}
		set
		{
			CrystalId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public StarCrystalInfo()
	{
	}

	[DebuggerNonUserCode]
	public StarCrystalInfo(StarCrystalInfo p1)
		: this()
	{
		SlotId_ = p1.SlotId_;
		CrystalId_ = p1.CrystalId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public StarCrystalInfo Clone()
	{
		return new StarCrystalInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as StarCrystalInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(StarCrystalInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SlotId != p1.SlotId)
		{
			return false;
		}
		if (CrystalId != p1.CrystalId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (CrystalId != 0)
		{
			num ^= CrystalId.GetHashCode();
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
		if (SlotId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(SlotId);
		}
		if (CrystalId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CrystalId);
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
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (CrystalId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CrystalId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(StarCrystalInfo p1)
	{
		if (p1 != null)
		{
			if (p1.SlotId != 0)
			{
				SlotId = p1.SlotId;
			}
			if (p1.CrystalId != 0)
			{
				CrystalId = p1.CrystalId;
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
				SlotId = p1.ReadInt32();
				break;
			case 16u:
				CrystalId = p1.ReadInt32();
				break;
			}
		}
	}
}
