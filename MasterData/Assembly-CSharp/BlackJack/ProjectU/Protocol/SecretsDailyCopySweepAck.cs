using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SecretsDailyCopySweepAck : IMessage<SecretsDailyCopySweepAck>, IMessage, IEquatable<SecretsDailyCopySweepAck>, IDeepCloneable<SecretsDailyCopySweepAck>
{
	private static readonly MessageParser<SecretsDailyCopySweepAck> _parser = new MessageParser<SecretsDailyCopySweepAck>(() => new SecretsDailyCopySweepAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CopyTypeFieldNumber = 2;

	private int CopyType_;

	public const int SectionIdFieldNumber = 3;

	private int SectionId_;

	public const int CompletedRewardsFieldNumber = 4;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_CompletedRewards_codec = FieldCodec.ForMessage(34u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> CompletedRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int DailyRewardsFieldNumber = 5;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_DailyRewards_codec = FieldCodec.ForMessage(42u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> DailyRewards_ = new RepeatedField<ProBagItemInfo>();

	public const int UseSweepItemFieldNumber = 6;

	private bool UseSweepItem_;

	public const int NoviceSpeedRewardsFieldNumber = 7;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_NoviceSpeedRewards_codec = FieldCodec.ForMessage(58u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> NoviceSpeedRewards_ = new RepeatedField<ProBagItemInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SecretsDailyCopySweepAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SecretsReflection.Descriptor.MessageTypes.get_Item(5);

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
	public int CopyType
	{
		get
		{
			return CopyType_;
		}
		set
		{
			CopyType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SectionId
	{
		get
		{
			return SectionId_;
		}
		set
		{
			SectionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> CompletedRewards => CompletedRewards_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> DailyRewards => DailyRewards_;

	[DebuggerNonUserCode]
	public bool UseSweepItem
	{
		get
		{
			return UseSweepItem_;
		}
		set
		{
			UseSweepItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBagItemInfo> NoviceSpeedRewards => NoviceSpeedRewards_;

	[DebuggerNonUserCode]
	public SecretsDailyCopySweepAck()
	{
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopySweepAck(SecretsDailyCopySweepAck p1)
		: this()
	{
		Result_ = p1.Result_;
		CopyType_ = p1.CopyType_;
		SectionId_ = p1.SectionId_;
		CompletedRewards_ = p1.CompletedRewards_.Clone();
		DailyRewards_ = p1.DailyRewards_.Clone();
		UseSweepItem_ = p1.UseSweepItem_;
		NoviceSpeedRewards_ = p1.NoviceSpeedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopySweepAck Clone()
	{
		return new SecretsDailyCopySweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SecretsDailyCopySweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopySweepAck p1)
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
		if (CopyType != p1.CopyType)
		{
			return false;
		}
		if (SectionId != p1.SectionId)
		{
			return false;
		}
		if (!CompletedRewards_.Equals(p1.CompletedRewards_))
		{
			return false;
		}
		if (!DailyRewards_.Equals(p1.DailyRewards_))
		{
			return false;
		}
		if (UseSweepItem != p1.UseSweepItem)
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(p1.NoviceSpeedRewards_))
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
		if (CopyType != 0)
		{
			num ^= CopyType.GetHashCode();
		}
		if (SectionId != 0)
		{
			num ^= SectionId.GetHashCode();
		}
		num ^= CompletedRewards_.GetHashCode();
		num ^= DailyRewards_.GetHashCode();
		if (UseSweepItem)
		{
			num ^= UseSweepItem.GetHashCode();
		}
		num ^= NoviceSpeedRewards_.GetHashCode();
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
		if (CopyType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(CopyType);
		}
		if (SectionId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(SectionId);
		}
		CompletedRewards_.WriteTo(p1, _repeated_CompletedRewards_codec);
		DailyRewards_.WriteTo(p1, _repeated_DailyRewards_codec);
		if (UseSweepItem)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(UseSweepItem);
		}
		NoviceSpeedRewards_.WriteTo(p1, _repeated_NoviceSpeedRewards_codec);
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
		if (CopyType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CopyType);
		}
		if (SectionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SectionId);
		}
		num += CompletedRewards_.CalculateSize(_repeated_CompletedRewards_codec);
		num += DailyRewards_.CalculateSize(_repeated_DailyRewards_codec);
		if (UseSweepItem)
		{
			num += 2;
		}
		num += NoviceSpeedRewards_.CalculateSize(_repeated_NoviceSpeedRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SecretsDailyCopySweepAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.CopyType != 0)
			{
				CopyType = p1.CopyType;
			}
			if (p1.SectionId != 0)
			{
				SectionId = p1.SectionId;
			}
			CompletedRewards_.Add(p1.CompletedRewards_);
			DailyRewards_.Add(p1.DailyRewards_);
			if (p1.UseSweepItem)
			{
				UseSweepItem = p1.UseSweepItem;
			}
			NoviceSpeedRewards_.Add(p1.NoviceSpeedRewards_);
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
				CopyType = p1.ReadInt32();
				break;
			case 24u:
				SectionId = p1.ReadInt32();
				break;
			case 34u:
				CompletedRewards_.AddEntriesFrom(p1, _repeated_CompletedRewards_codec);
				break;
			case 42u:
				DailyRewards_.AddEntriesFrom(p1, _repeated_DailyRewards_codec);
				break;
			case 48u:
				UseSweepItem = p1.ReadBool();
				break;
			case 58u:
				NoviceSpeedRewards_.AddEntriesFrom(p1, _repeated_NoviceSpeedRewards_codec);
				break;
			}
		}
	}
}
