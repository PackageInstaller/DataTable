using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCustomizedCharacterEquipInfo : IMessage<ProCustomizedCharacterEquipInfo>, IMessage, IEquatable<ProCustomizedCharacterEquipInfo>, IDeepCloneable<ProCustomizedCharacterEquipInfo>
{
	private static readonly MessageParser<ProCustomizedCharacterEquipInfo> _parser = new MessageParser<ProCustomizedCharacterEquipInfo>(() => new ProCustomizedCharacterEquipInfo());

	private UnknownFieldSet _unknownFields;

	public const int EquipTypeFieldNumber = 1;

	private int EquipType_;

	public const int ScrollInstanceIdFieldNumber = 2;

	private long ScrollInstanceId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCustomizedCharacterEquipInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CustomizedCharacterReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EquipType
	{
		get
		{
			return EquipType_;
		}
		set
		{
			EquipType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long ScrollInstanceId
	{
		get
		{
			return ScrollInstanceId_;
		}
		set
		{
			ScrollInstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCustomizedCharacterEquipInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCustomizedCharacterEquipInfo(ProCustomizedCharacterEquipInfo p1)
		: this()
	{
		EquipType_ = p1.EquipType_;
		ScrollInstanceId_ = p1.ScrollInstanceId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCustomizedCharacterEquipInfo Clone()
	{
		return new ProCustomizedCharacterEquipInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProCustomizedCharacterEquipInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCustomizedCharacterEquipInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EquipType != p1.EquipType)
		{
			return false;
		}
		if (ScrollInstanceId != p1.ScrollInstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EquipType != 0)
		{
			num ^= EquipType.GetHashCode();
		}
		if (ScrollInstanceId != 0L)
		{
			num ^= ScrollInstanceId.GetHashCode();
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
		if (EquipType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EquipType);
		}
		if (ScrollInstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(ScrollInstanceId);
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
		if (EquipType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquipType);
		}
		if (ScrollInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ScrollInstanceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCustomizedCharacterEquipInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EquipType != 0)
			{
				EquipType = p1.EquipType;
			}
			if (p1.ScrollInstanceId != 0L)
			{
				ScrollInstanceId = p1.ScrollInstanceId;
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
				EquipType = p1.ReadInt32();
				break;
			case 16u:
				ScrollInstanceId = p1.ReadInt64();
				break;
			}
		}
	}
}
