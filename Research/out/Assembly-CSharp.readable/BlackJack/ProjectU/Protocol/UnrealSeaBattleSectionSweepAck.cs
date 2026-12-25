using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UnrealSeaBattleSectionSweepAck : IMessage<UnrealSeaBattleSectionSweepAck>, IMessage, IEquatable<UnrealSeaBattleSectionSweepAck>, IDeepCloneable<UnrealSeaBattleSectionSweepAck>
{
	private static readonly MessageParser<UnrealSeaBattleSectionSweepAck> _parser = new MessageParser<UnrealSeaBattleSectionSweepAck>(() => new UnrealSeaBattleSectionSweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int LevelIdFieldNumber = 3;

	private int LevelId_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> Rewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<UnrealSeaBattleSectionSweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => UnrealSeaReflection.Descriptor.MessageTypes.get_Item(9);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionSweepAck()
	{
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionSweepAck(UnrealSeaBattleSectionSweepAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ActivityId_ = p1.ActivityId_;
		LevelId_ = p1.LevelId_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UnrealSeaBattleSectionSweepAck Clone()
	{
		return new UnrealSeaBattleSectionSweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UnrealSeaBattleSectionSweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UnrealSeaBattleSectionSweepAck p1)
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
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (LevelId != p1.LevelId)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		if (LevelId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(LevelId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UnrealSeaBattleSectionSweepAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			if (p1.LevelId != 0)
			{
				LevelId = p1.LevelId;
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
				ActivityId = p1.ReadInt32();
				break;
			case 24u:
				LevelId = p1.ReadInt32();
				break;
			case 34u:
				Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				break;
			}
		}
	}
}
