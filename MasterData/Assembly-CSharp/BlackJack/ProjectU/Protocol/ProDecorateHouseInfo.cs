using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProDecorateHouseInfo : IMessage<ProDecorateHouseInfo>, IMessage, IEquatable<ProDecorateHouseInfo>, IDeepCloneable<ProDecorateHouseInfo>
{
	private static readonly MessageParser<ProDecorateHouseInfo> _parser = new MessageParser<ProDecorateHouseInfo>(() => new ProDecorateHouseInfo());

	private UnknownFieldSet _unknownFields;

	public const int FestiveValueFieldNumber = 1;

	private int FestiveValue_;

	public const int FestiveLevelFieldNumber = 2;

	private int FestiveLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<ProDecorateHouseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(159);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int FestiveValue
	{
		get
		{
			return FestiveValue_;
		}
		set
		{
			FestiveValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int FestiveLevel
	{
		get
		{
			return FestiveLevel_;
		}
		set
		{
			FestiveLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProDecorateHouseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProDecorateHouseInfo(ProDecorateHouseInfo _1)
		: this()
	{
		FestiveValue_ = _1.FestiveValue_;
		FestiveLevel_ = _1.FestiveLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProDecorateHouseInfo Clone()
	{
		return new ProDecorateHouseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProDecorateHouseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProDecorateHouseInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (FestiveValue != _1.FestiveValue)
		{
			return false;
		}
		if (FestiveLevel != _1.FestiveLevel)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FestiveValue != 0)
		{
			num ^= FestiveValue.GetHashCode();
		}
		if (FestiveLevel != 0)
		{
			num ^= FestiveLevel.GetHashCode();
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
		if (FestiveValue != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(FestiveValue);
		}
		if (FestiveLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(FestiveLevel);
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
		if (FestiveValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FestiveValue);
		}
		if (FestiveLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FestiveLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProDecorateHouseInfo _1)
	{
		if (_1 != null)
		{
			if (_1.FestiveValue != 0)
			{
				FestiveValue = _1.FestiveValue;
			}
			if (_1.FestiveLevel != 0)
			{
				FestiveLevel = _1.FestiveLevel;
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
				FestiveValue = _1.ReadInt32();
				break;
			case 16u:
				FestiveLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
