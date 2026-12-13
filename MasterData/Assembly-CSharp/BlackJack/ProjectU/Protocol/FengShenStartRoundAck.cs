using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class FengShenStartRoundAck : IMessage<FengShenStartRoundAck>, IMessage, IEquatable<FengShenStartRoundAck>, IDeepCloneable<FengShenStartRoundAck>
{
	private static readonly MessageParser<FengShenStartRoundAck> _parser = new MessageParser<FengShenStartRoundAck>(() => new FengShenStartRoundAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int RoundIdFieldNumber = 2;

	private int RoundId_;

	public const int ChiefIdFieldNumber = 3;

	private int ChiefId_;

	[DebuggerNonUserCode]
	public static MessageParser<FengShenStartRoundAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => FengShenReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RoundId
	{
		get
		{
			return RoundId_;
		}
		set
		{
			RoundId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ChiefId
	{
		get
		{
			return ChiefId_;
		}
		set
		{
			ChiefId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public FengShenStartRoundAck()
	{
	}

	[DebuggerNonUserCode]
	public FengShenStartRoundAck(FengShenStartRoundAck _1)
		: this()
	{
		Result_ = _1.Result_;
		RoundId_ = _1.RoundId_;
		ChiefId_ = _1.ChiefId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public FengShenStartRoundAck Clone()
	{
		return new FengShenStartRoundAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as FengShenStartRoundAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(FengShenStartRoundAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (RoundId != _1.RoundId)
		{
			return false;
		}
		if (ChiefId != _1.ChiefId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (RoundId != 0)
		{
			num ^= RoundId.GetHashCode();
		}
		if (ChiefId != 0)
		{
			num ^= ChiefId.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (RoundId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(RoundId);
		}
		if (ChiefId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ChiefId);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (RoundId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundId);
		}
		if (ChiefId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChiefId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FengShenStartRoundAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.RoundId != 0)
			{
				RoundId = _1.RoundId;
			}
			if (_1.ChiefId != 0)
			{
				ChiefId = _1.ChiefId;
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				RoundId = _1.ReadInt32();
				break;
			case 24u:
				ChiefId = _1.ReadInt32();
				break;
			}
		}
	}
}
