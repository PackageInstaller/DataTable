using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSixXuanXuRankDetailInfo : IMessage<ProSixXuanXuRankDetailInfo>, IMessage, IEquatable<ProSixXuanXuRankDetailInfo>, IDeepCloneable<ProSixXuanXuRankDetailInfo>
{
	private static readonly MessageParser<ProSixXuanXuRankDetailInfo> _parser = new MessageParser<ProSixXuanXuRankDetailInfo>(() => new ProSixXuanXuRankDetailInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int UserIdFieldNumber = 2;

	private string UserId_ = "";

	public const int TotalDamageFieldNumber = 3;

	private int TotalDamage_;

	public const int ChallengeRecordsFieldNumber = 4;

	private static readonly FieldCodec<ProSixXuanXuChallengeRecordItem> _repeated_ChallengeRecords_codec = FieldCodec.ForMessage(34u, ProSixXuanXuChallengeRecordItem.Parser);

	private readonly RepeatedField<ProSixXuanXuChallengeRecordItem> ChallengeRecords_ = new RepeatedField<ProSixXuanXuChallengeRecordItem>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSixXuanXuRankDetailInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string UserId
	{
		get
		{
			return UserId_;
		}
		set
		{
			UserId_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int TotalDamage
	{
		get
		{
			return TotalDamage_;
		}
		set
		{
			TotalDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProSixXuanXuChallengeRecordItem> ChallengeRecords => ChallengeRecords_;

	[DebuggerNonUserCode]
	public ProSixXuanXuRankDetailInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuRankDetailInfo(ProSixXuanXuRankDetailInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		UserId_ = _1.UserId_;
		TotalDamage_ = _1.TotalDamage_;
		ChallengeRecords_ = _1.ChallengeRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuRankDetailInfo Clone()
	{
		return new ProSixXuanXuRankDetailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSixXuanXuRankDetailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuRankDetailInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (UserId != _1.UserId)
		{
			return false;
		}
		if (TotalDamage != _1.TotalDamage)
		{
			return false;
		}
		if (!ChallengeRecords_.Equals(_1.ChallengeRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
		}
		if (TotalDamage != 0)
		{
			num ^= TotalDamage.GetHashCode();
		}
		num ^= ChallengeRecords_.GetHashCode();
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
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (UserId.Length != 0)
		{
			_1.WriteRawTag(18);
			_1.WriteString(UserId);
		}
		if (TotalDamage != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(TotalDamage);
		}
		ChallengeRecords_.WriteTo(_1, _repeated_ChallengeRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (TotalDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDamage);
		}
		num += ChallengeRecords_.CalculateSize(_repeated_ChallengeRecords_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSixXuanXuRankDetailInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.UserId.Length != 0)
			{
				UserId = _1.UserId;
			}
			if (_1.TotalDamage != 0)
			{
				TotalDamage = _1.TotalDamage;
			}
			ChallengeRecords_.Add(_1.ChallengeRecords_);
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
				EntryId = _1.ReadInt32();
				break;
			case 18u:
				UserId = _1.ReadString();
				break;
			case 24u:
				TotalDamage = _1.ReadInt32();
				break;
			case 34u:
				ChallengeRecords_.AddEntriesFrom(_1, _repeated_ChallengeRecords_codec);
				break;
			}
		}
	}
}
