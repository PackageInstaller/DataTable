using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattlePassGetRewardAck : IMessage<BattlePassGetRewardAck>, IMessage, IEquatable<BattlePassGetRewardAck>, IDeepCloneable<BattlePassGetRewardAck>
{
	private static readonly MessageParser<BattlePassGetRewardAck> _parser = new MessageParser<BattlePassGetRewardAck>(() => new BattlePassGetRewardAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BagItemListFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItemList_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItemList_ = new RepeatedField<ProBagItemInfo>();

	public const int LevelOfNormalRewardInvalidFieldNumber = 3;

	private int LevelOfNormalRewardInvalid_;

	public const int LevelOfAdvanceRewardInvalidFieldNumber = 4;

	private int LevelOfAdvanceRewardInvalid_;

	[DebuggerNonUserCode]
	public static MessageParser<BattlePassGetRewardAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattlePassReflection.Descriptor.MessageTypes.get_Item(3);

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
	public RepeatedField<ProBagItemInfo> BagItemList => BagItemList_;

	[DebuggerNonUserCode]
	public int LevelOfNormalRewardInvalid
	{
		get
		{
			return LevelOfNormalRewardInvalid_;
		}
		set
		{
			LevelOfNormalRewardInvalid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelOfAdvanceRewardInvalid
	{
		get
		{
			return LevelOfAdvanceRewardInvalid_;
		}
		set
		{
			LevelOfAdvanceRewardInvalid_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BattlePassGetRewardAck()
	{
	}

	[DebuggerNonUserCode]
	public BattlePassGetRewardAck(BattlePassGetRewardAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BagItemList_ = _1.BagItemList_.Clone();
		LevelOfNormalRewardInvalid_ = _1.LevelOfNormalRewardInvalid_;
		LevelOfAdvanceRewardInvalid_ = _1.LevelOfAdvanceRewardInvalid_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattlePassGetRewardAck Clone()
	{
		return new BattlePassGetRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattlePassGetRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattlePassGetRewardAck _1)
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
		if (!BagItemList_.Equals(_1.BagItemList_))
		{
			return false;
		}
		if (LevelOfNormalRewardInvalid != _1.LevelOfNormalRewardInvalid)
		{
			return false;
		}
		if (LevelOfAdvanceRewardInvalid != _1.LevelOfAdvanceRewardInvalid)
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
		num ^= BagItemList_.GetHashCode();
		if (LevelOfNormalRewardInvalid != 0)
		{
			num ^= LevelOfNormalRewardInvalid.GetHashCode();
		}
		if (LevelOfAdvanceRewardInvalid != 0)
		{
			num ^= LevelOfAdvanceRewardInvalid.GetHashCode();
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
		BagItemList_.WriteTo(_1, _repeated_BagItemList_codec);
		if (LevelOfNormalRewardInvalid != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LevelOfNormalRewardInvalid);
		}
		if (LevelOfAdvanceRewardInvalid != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(LevelOfAdvanceRewardInvalid);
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
		num += BagItemList_.CalculateSize(_repeated_BagItemList_codec);
		if (LevelOfNormalRewardInvalid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelOfNormalRewardInvalid);
		}
		if (LevelOfAdvanceRewardInvalid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelOfAdvanceRewardInvalid);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattlePassGetRewardAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			BagItemList_.Add(_1.BagItemList_);
			if (_1.LevelOfNormalRewardInvalid != 0)
			{
				LevelOfNormalRewardInvalid = _1.LevelOfNormalRewardInvalid;
			}
			if (_1.LevelOfAdvanceRewardInvalid != 0)
			{
				LevelOfAdvanceRewardInvalid = _1.LevelOfAdvanceRewardInvalid;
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
			case 18u:
				BagItemList_.AddEntriesFrom(_1, _repeated_BagItemList_codec);
				break;
			case 24u:
				LevelOfNormalRewardInvalid = _1.ReadInt32();
				break;
			case 32u:
				LevelOfAdvanceRewardInvalid = _1.ReadInt32();
				break;
			}
		}
	}
}
