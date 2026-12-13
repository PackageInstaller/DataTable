using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattlePassBuyLevelAck : IMessage<BattlePassBuyLevelAck>, IMessage, IEquatable<BattlePassBuyLevelAck>, IDeepCloneable<BattlePassBuyLevelAck>
{
	private static readonly MessageParser<BattlePassBuyLevelAck> _parser = new MessageParser<BattlePassBuyLevelAck>(() => new BattlePassBuyLevelAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int TargetLevelFieldNumber = 2;

	private int TargetLevel_;

	[DebuggerNonUserCode]
	public static MessageParser<BattlePassBuyLevelAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePassReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int TargetLevel
	{
		get
		{
			return TargetLevel_;
		}
		set
		{
			TargetLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattlePassBuyLevelAck()
	{
	}

	[DebuggerNonUserCode]
	public BattlePassBuyLevelAck(BattlePassBuyLevelAck _1)
		: this()
	{
		Result_ = _1.Result_;
		TargetLevel_ = _1.TargetLevel_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattlePassBuyLevelAck Clone()
	{
		return new BattlePassBuyLevelAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattlePassBuyLevelAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattlePassBuyLevelAck _1)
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
		if (TargetLevel != _1.TargetLevel)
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
		if (TargetLevel != 0)
		{
			num ^= TargetLevel.GetHashCode();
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
		if (TargetLevel != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(TargetLevel);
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
		if (TargetLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattlePassBuyLevelAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.TargetLevel != 0)
			{
				TargetLevel = _1.TargetLevel;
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
				TargetLevel = _1.ReadInt32();
				break;
			}
		}
	}
}
