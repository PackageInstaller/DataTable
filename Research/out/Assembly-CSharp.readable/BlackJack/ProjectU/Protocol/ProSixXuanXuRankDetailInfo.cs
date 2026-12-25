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
	public ProSixXuanXuRankDetailInfo(ProSixXuanXuRankDetailInfo p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		UserId_ = p1.UserId_;
		TotalDamage_ = p1.TotalDamage_;
		ChallengeRecords_ = p1.ChallengeRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSixXuanXuRankDetailInfo Clone()
	{
		return new ProSixXuanXuRankDetailInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSixXuanXuRankDetailInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSixXuanXuRankDetailInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		if (TotalDamage != p1.TotalDamage)
		{
			return false;
		}
		if (!ChallengeRecords_.Equals(p1.ChallengeRecords_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(18);
			p1.WriteString(UserId);
		}
		if (TotalDamage != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(TotalDamage);
		}
		ChallengeRecords_.WriteTo(p1, _repeated_ChallengeRecords_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProSixXuanXuRankDetailInfo p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
			}
			if (p1.TotalDamage != 0)
			{
				TotalDamage = p1.TotalDamage;
			}
			ChallengeRecords_.Add(p1.ChallengeRecords_);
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
				EntryId = p1.ReadInt32();
				break;
			case 18u:
				UserId = p1.ReadString();
				break;
			case 24u:
				TotalDamage = p1.ReadInt32();
				break;
			case 34u:
				ChallengeRecords_.AddEntriesFrom(p1, _repeated_ChallengeRecords_codec);
				break;
			}
		}
	}
}
