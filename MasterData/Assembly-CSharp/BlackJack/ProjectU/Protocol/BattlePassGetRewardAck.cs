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
	public BattlePassGetRewardAck(BattlePassGetRewardAck p1)
		: this()
	{
		Result_ = p1.Result_;
		BagItemList_ = p1.BagItemList_.Clone();
		LevelOfNormalRewardInvalid_ = p1.LevelOfNormalRewardInvalid_;
		LevelOfAdvanceRewardInvalid_ = p1.LevelOfAdvanceRewardInvalid_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattlePassGetRewardAck Clone()
	{
		return new BattlePassGetRewardAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattlePassGetRewardAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattlePassGetRewardAck p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Result != p1.Result)
		{
			return false;
		}
		if (!BagItemList_.Equals(p1.BagItemList_))
		{
			return false;
		}
		if (LevelOfNormalRewardInvalid != p1.LevelOfNormalRewardInvalid)
		{
			return false;
		}
		if (LevelOfAdvanceRewardInvalid != p1.LevelOfAdvanceRewardInvalid)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		BagItemList_.WriteTo(p1, _repeated_BagItemList_codec);
		if (LevelOfNormalRewardInvalid != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelOfNormalRewardInvalid);
		}
		if (LevelOfAdvanceRewardInvalid != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(LevelOfAdvanceRewardInvalid);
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
	public void MergeFrom(BattlePassGetRewardAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			BagItemList_.Add(p1.BagItemList_);
			if (p1.LevelOfNormalRewardInvalid != 0)
			{
				LevelOfNormalRewardInvalid = p1.LevelOfNormalRewardInvalid;
			}
			if (p1.LevelOfAdvanceRewardInvalid != 0)
			{
				LevelOfAdvanceRewardInvalid = p1.LevelOfAdvanceRewardInvalid;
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
				Result = p1.ReadInt32();
				break;
			case 18u:
				BagItemList_.AddEntriesFrom(p1, _repeated_BagItemList_codec);
				break;
			case 24u:
				LevelOfNormalRewardInvalid = p1.ReadInt32();
				break;
			case 32u:
				LevelOfAdvanceRewardInvalid = p1.ReadInt32();
				break;
			}
		}
	}
}
