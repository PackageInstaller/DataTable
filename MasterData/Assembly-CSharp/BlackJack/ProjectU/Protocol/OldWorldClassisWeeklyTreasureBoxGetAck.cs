using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class OldWorldClassisWeeklyTreasureBoxGetAck : IMessage<OldWorldClassisWeeklyTreasureBoxGetAck>, IMessage, IEquatable<OldWorldClassisWeeklyTreasureBoxGetAck>, IDeepCloneable<OldWorldClassisWeeklyTreasureBoxGetAck>
{
	private static readonly MessageParser<OldWorldClassisWeeklyTreasureBoxGetAck> _parser = new MessageParser<OldWorldClassisWeeklyTreasureBoxGetAck>(() => new OldWorldClassisWeeklyTreasureBoxGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GameFunctionTypeFieldNumber = 2;

	private int GameFunctionType_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<OldWorldClassisWeeklyTreasureBoxGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => OldWorldClassicReflection.Descriptor.MessageTypes.get_Item(1);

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
	public int GameFunctionType
	{
		get
		{
			return GameFunctionType_;
		}
		set
		{
			GameFunctionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public OldWorldClassisWeeklyTreasureBoxGetAck()
	{
	}

	[DebuggerNonUserCode]
	public OldWorldClassisWeeklyTreasureBoxGetAck(OldWorldClassisWeeklyTreasureBoxGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GameFunctionType_ = p1.GameFunctionType_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public OldWorldClassisWeeklyTreasureBoxGetAck Clone()
	{
		return new OldWorldClassisWeeklyTreasureBoxGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as OldWorldClassisWeeklyTreasureBoxGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(OldWorldClassisWeeklyTreasureBoxGetAck p1)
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
		if (GameFunctionType != p1.GameFunctionType)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
		if (GameFunctionType != 0)
		{
			num ^= GameFunctionType.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (GameFunctionType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(GameFunctionType);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
		if (GameFunctionType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameFunctionType);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OldWorldClassisWeeklyTreasureBoxGetAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.GameFunctionType != 0)
			{
				GameFunctionType = p1.GameFunctionType;
			}
			Rewards_.Add(p1.Rewards_);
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
			case 16u:
				GameFunctionType = p1.ReadInt32();
				break;
			case 26u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
