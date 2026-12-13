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
	public ProCustomizedCharacterEquipInfo(ProCustomizedCharacterEquipInfo _1)
		: this()
	{
		EquipType_ = _1.EquipType_;
		ScrollInstanceId_ = _1.ScrollInstanceId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCustomizedCharacterEquipInfo Clone()
	{
		return new ProCustomizedCharacterEquipInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCustomizedCharacterEquipInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCustomizedCharacterEquipInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EquipType != _1.EquipType)
		{
			return false;
		}
		if (ScrollInstanceId != _1.ScrollInstanceId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EquipType != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EquipType);
		}
		if (ScrollInstanceId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteInt64(ScrollInstanceId);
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
	public void MergeFrom(ProCustomizedCharacterEquipInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EquipType != 0)
			{
				EquipType = _1.EquipType;
			}
			if (_1.ScrollInstanceId != 0L)
			{
				ScrollInstanceId = _1.ScrollInstanceId;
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
				EquipType = _1.ReadInt32();
				break;
			case 16u:
				ScrollInstanceId = _1.ReadInt64();
				break;
			}
		}
	}
}
