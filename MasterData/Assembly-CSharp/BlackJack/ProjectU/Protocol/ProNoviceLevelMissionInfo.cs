using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProNoviceLevelMissionInfo : IMessage<ProNoviceLevelMissionInfo>, IMessage, IEquatable<ProNoviceLevelMissionInfo>, IDeepCloneable<ProNoviceLevelMissionInfo>
{
	private static readonly MessageParser<ProNoviceLevelMissionInfo> _parser = new MessageParser<ProNoviceLevelMissionInfo>(() => new ProNoviceLevelMissionInfo());

	private UnknownFieldSet _unknownFields;

	public const int StatusFieldNumber = 1;

	private int Status_;

	public const int OpenTimeFieldNumber = 2;

	private long OpenTime_;

	public const int IsChargedFieldNumber = 3;

	private bool IsCharged_;

	public const int ScoreFieldNumber = 4;

	private int Score_;

	public const int FreeRewardsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_FreeRewards_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> FreeRewards_ = new RepeatedField<int>();

	public const int ChargeRewardsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ChargeRewards_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> ChargeRewards_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProNoviceLevelMissionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(109);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Status
	{
		get
		{
			return Status_;
		}
		set
		{
			Status_ = value;
		}
	}

	[DebuggerNonUserCode]
	public long OpenTime
	{
		get
		{
			return OpenTime_;
		}
		set
		{
			OpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool IsCharged
	{
		get
		{
			return IsCharged_;
		}
		set
		{
			IsCharged_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Score
	{
		get
		{
			return Score_;
		}
		set
		{
			Score_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FreeRewards => FreeRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ChargeRewards => ChargeRewards_;

	[DebuggerNonUserCode]
	public ProNoviceLevelMissionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProNoviceLevelMissionInfo(ProNoviceLevelMissionInfo p1)
		: this()
	{
		Status_ = p1.Status_;
		OpenTime_ = p1.OpenTime_;
		IsCharged_ = p1.IsCharged_;
		Score_ = p1.Score_;
		FreeRewards_ = p1.FreeRewards_.Clone();
		ChargeRewards_ = p1.ChargeRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProNoviceLevelMissionInfo Clone()
	{
		return new ProNoviceLevelMissionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProNoviceLevelMissionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProNoviceLevelMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Status != p1.Status)
		{
			return false;
		}
		if (OpenTime != p1.OpenTime)
		{
			return false;
		}
		if (IsCharged != p1.IsCharged)
		{
			return false;
		}
		if (Score != p1.Score)
		{
			return false;
		}
		if (!FreeRewards_.Equals(p1.FreeRewards_))
		{
			return false;
		}
		if (!ChargeRewards_.Equals(p1.ChargeRewards_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Status != 0)
		{
			num ^= Status.GetHashCode();
		}
		if (OpenTime != 0L)
		{
			num ^= OpenTime.GetHashCode();
		}
		if (IsCharged)
		{
			num ^= IsCharged.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		num ^= FreeRewards_.GetHashCode();
		num ^= ChargeRewards_.GetHashCode();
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
		if (Status != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Status);
		}
		if (OpenTime != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteInt64(OpenTime);
		}
		if (IsCharged)
		{
			p1.WriteRawTag(24);
			p1.WriteBool(IsCharged);
		}
		if (Score != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Score);
		}
		FreeRewards_.WriteTo(p1, _repeated_FreeRewards_codec);
		ChargeRewards_.WriteTo(p1, _repeated_ChargeRewards_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Status != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Status);
		}
		if (OpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenTime);
		}
		if (IsCharged)
		{
			num += 2;
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		num += FreeRewards_.CalculateSize(_repeated_FreeRewards_codec);
		num += ChargeRewards_.CalculateSize(_repeated_ChargeRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProNoviceLevelMissionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Status != 0)
			{
				Status = p1.Status;
			}
			if (p1.OpenTime != 0L)
			{
				OpenTime = p1.OpenTime;
			}
			if (p1.IsCharged)
			{
				IsCharged = p1.IsCharged;
			}
			if (p1.Score != 0)
			{
				Score = p1.Score;
			}
			FreeRewards_.Add(p1.FreeRewards_);
			ChargeRewards_.Add(p1.ChargeRewards_);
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
				Status = p1.ReadInt32();
				break;
			case 16u:
				OpenTime = p1.ReadInt64();
				break;
			case 24u:
				IsCharged = p1.ReadBool();
				break;
			case 32u:
				Score = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				FreeRewards_.AddEntriesFrom(p1, _repeated_FreeRewards_codec);
				break;
			case 48u:
			case 50u:
				ChargeRewards_.AddEntriesFrom(p1, _repeated_ChargeRewards_codec);
				break;
			}
		}
	}
}
