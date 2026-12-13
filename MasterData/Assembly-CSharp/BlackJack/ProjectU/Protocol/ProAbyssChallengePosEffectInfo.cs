using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProAbyssChallengePosEffectInfo : IMessage<ProAbyssChallengePosEffectInfo>, IMessage, IEquatable<ProAbyssChallengePosEffectInfo>, IDeepCloneable<ProAbyssChallengePosEffectInfo>
{
	private static readonly MessageParser<ProAbyssChallengePosEffectInfo> _parser = new MessageParser<ProAbyssChallengePosEffectInfo>(() => new ProAbyssChallengePosEffectInfo());

	private UnknownFieldSet _unknownFields;

	public const int SignFieldNumber = 1;

	private int Sign_;

	public const int CareerFieldNumber = 2;

	private int Career_;

	[DebuggerNonUserCode]
	public static MessageParser<ProAbyssChallengePosEffectInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(312);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Sign
	{
		get
		{
			return Sign_;
		}
		set
		{
			Sign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Career
	{
		get
		{
			return Career_;
		}
		set
		{
			Career_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengePosEffectInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengePosEffectInfo(ProAbyssChallengePosEffectInfo _1)
		: this()
	{
		Sign_ = _1.Sign_;
		Career_ = _1.Career_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProAbyssChallengePosEffectInfo Clone()
	{
		return new ProAbyssChallengePosEffectInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProAbyssChallengePosEffectInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProAbyssChallengePosEffectInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Sign != _1.Sign)
		{
			return false;
		}
		if (Career != _1.Career)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Sign != 0)
		{
			num ^= Sign.GetHashCode();
		}
		if (Career != 0)
		{
			num ^= Career.GetHashCode();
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
		if (Sign != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Sign);
		}
		if (Career != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Career);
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
		if (Sign != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sign);
		}
		if (Career != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Career);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProAbyssChallengePosEffectInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Sign != 0)
			{
				Sign = _1.Sign;
			}
			if (_1.Career != 0)
			{
				Career = _1.Career;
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
				Sign = _1.ReadInt32();
				break;
			case 16u:
				Career = _1.ReadInt32();
				break;
			}
		}
	}
}
