using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class WDCPropRewardInfo : IMessage<WDCPropRewardInfo>, IMessage, IEquatable<WDCPropRewardInfo>, IDeepCloneable<WDCPropRewardInfo>
{
	private static readonly MessageParser<WDCPropRewardInfo> _parser = new MessageParser<WDCPropRewardInfo>(() => new WDCPropRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int DifficultyIdFieldNumber = 1;

	private int DifficultyId_;

	public const int DropIdFieldNumber = 2;

	private int DropId_;

	[DebuggerNonUserCode]
	public static MessageParser<WDCPropRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SubDataDefineReflection.Descriptor.MessageTypes.get_Item(230);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int DifficultyId
	{
		get
		{
			return DifficultyId_;
		}
		set
		{
			DifficultyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public WDCPropRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public WDCPropRewardInfo(WDCPropRewardInfo _1)
		: this()
	{
		DifficultyId_ = _1.DifficultyId_;
		DropId_ = _1.DropId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public WDCPropRewardInfo Clone()
	{
		return new WDCPropRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as WDCPropRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(WDCPropRewardInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (DifficultyId != _1.DifficultyId)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DifficultyId != 0)
		{
			num ^= DifficultyId.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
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
		if (DifficultyId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(DifficultyId);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(DropId);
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
		if (DifficultyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DifficultyId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(WDCPropRewardInfo _1)
	{
		if (_1 != null)
		{
			if (_1.DifficultyId != 0)
			{
				DifficultyId = _1.DifficultyId;
			}
			if (_1.DropId != 0)
			{
				DropId = _1.DropId;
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
				DifficultyId = _1.ReadInt32();
				break;
			case 16u:
				DropId = _1.ReadInt32();
				break;
			}
		}
	}
}
