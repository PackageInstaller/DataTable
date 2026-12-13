using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProFengShenDailyExtraAddGoldEffectInfo : IMessage<ProFengShenDailyExtraAddGoldEffectInfo>, IMessage, IEquatable<ProFengShenDailyExtraAddGoldEffectInfo>, IDeepCloneable<ProFengShenDailyExtraAddGoldEffectInfo>
{
	private static readonly MessageParser<ProFengShenDailyExtraAddGoldEffectInfo> _parser = new MessageParser<ProFengShenDailyExtraAddGoldEffectInfo>(() => new ProFengShenDailyExtraAddGoldEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int ValueFieldNumber = 1;

	private int Value_;

	public const int LeftTimeFieldNumber = 2;

	private int LeftTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProFengShenDailyExtraAddGoldEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(7);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Value
	{
		get
		{
			return Value_;
		}
		set
		{
			Value_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LeftTime
	{
		get
		{
			return LeftTime_;
		}
		set
		{
			LeftTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProFengShenDailyExtraAddGoldEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProFengShenDailyExtraAddGoldEffectInfo(ProFengShenDailyExtraAddGoldEffectInfo _1)
		: this()
	{
		Value_ = _1.Value_;
		LeftTime_ = _1.LeftTime_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProFengShenDailyExtraAddGoldEffectInfo Clone()
	{
		return new ProFengShenDailyExtraAddGoldEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProFengShenDailyExtraAddGoldEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProFengShenDailyExtraAddGoldEffectInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Value != _1.Value)
		{
			return false;
		}
		if (LeftTime != _1.LeftTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Value != 0)
		{
			num ^= Value.GetHashCode();
		}
		if (LeftTime != 0)
		{
			num ^= LeftTime.GetHashCode();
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
		if (Value != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Value);
		}
		if (LeftTime != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LeftTime);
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
		if (Value != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Value);
		}
		if (LeftTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProFengShenDailyExtraAddGoldEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Value != 0)
			{
				Value = _1.Value;
			}
			if (_1.LeftTime != 0)
			{
				LeftTime = _1.LeftTime;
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
				Value = _1.ReadInt32();
				break;
			case 16u:
				LeftTime = _1.ReadInt32();
				break;
			}
		}
	}
}
