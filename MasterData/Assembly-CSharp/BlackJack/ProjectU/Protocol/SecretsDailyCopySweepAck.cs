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
	public SecretsDailyCopySweepAck(SecretsDailyCopySweepAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CopyType_ = _1.CopyType_;
		SectionId_ = _1.SectionId_;
		CompletedRewards_ = _1.CompletedRewards_.Clone();
		DailyRewards_ = _1.DailyRewards_.Clone();
		UseSweepItem_ = _1.UseSweepItem_;
		NoviceSpeedRewards_ = _1.NoviceSpeedRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SecretsDailyCopySweepAck Clone()
	{
		return new SecretsDailyCopySweepAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SecretsDailyCopySweepAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(SecretsDailyCopySweepAck _1)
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
		if (CopyType != _1.CopyType)
		{
			return false;
		}
		if (SectionId != _1.SectionId)
		{
			return false;
		}
		if (!CompletedRewards_.Equals(_1.CompletedRewards_))
		{
			return false;
		}
		if (!DailyRewards_.Equals(_1.DailyRewards_))
		{
			return false;
		}
		if (UseSweepItem != _1.UseSweepItem)
		{
			return false;
		}
		if (!NoviceSpeedRewards_.Equals(_1.NoviceSpeedRewards_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (CopyType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(CopyType);
		}
		if (SectionId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SectionId);
		}
		CompletedRewards_.WriteTo(_1, _repeated_CompletedRewards_codec);
		DailyRewards_.WriteTo(_1, _repeated_DailyRewards_codec);
		if (UseSweepItem)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(UseSweepItem);
		}
		NoviceSpeedRewards_.WriteTo(_1, _repeated_NoviceSpeedRewards_codec);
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
	public void MergeFrom(SecretsDailyCopySweepAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.CopyType != 0)
			{
				CopyType = _1.CopyType;
			}
			if (_1.SectionId != 0)
			{
				SectionId = _1.SectionId;
			}
			CompletedRewards_.Add(_1.CompletedRewards_);
			DailyRewards_.Add(_1.DailyRewards_);
			if (_1.UseSweepItem)
			{
				UseSweepItem = _1.UseSweepItem;
			}
			NoviceSpeedRewards_.Add(_1.NoviceSpeedRewards_);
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
				CopyType = _1.ReadInt32();
				break;
			case 24u:
				SectionId = _1.ReadInt32();
				break;
			case 34u:
				CompletedRewards_.AddEntriesFrom(_1, _repeated_CompletedRewards_codec);
				break;
			case 42u:
				DailyRewards_.AddEntriesFrom(_1, _repeated_DailyRewards_codec);
				break;
			case 48u:
				UseSweepItem = _1.ReadBool();
				break;
			case 58u:
				NoviceSpeedRewards_.AddEntriesFrom(_1, _repeated_NoviceSpeedRewards_codec);
				break;
			}
		}
	}
}
