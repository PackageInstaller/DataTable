using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProExpeditionInfo : IMessage<ProExpeditionInfo>, IMessage, IEquatable<ProExpeditionInfo>, IDeepCloneable<ProExpeditionInfo>
{
	private static readonly MessageParser<ProExpeditionInfo> _parser = new MessageParser<ProExpeditionInfo>(() => new ProExpeditionInfo());

	private UnknownFieldSet _unknownFields;

	public const int BossIdFieldNumber = 1;

	private int BossId_;

	public const int FightFieldNumber = 2;

	private int Fight_;

	public const int FightMemebersFieldNumber = 3;

	private static readonly FieldCodec<string> _repeated_FightMemebers_codec = FieldCodec.ForString(26u);

	private readonly RepeatedField<string> FightMemebers_ = new RepeatedField<string>();

	public const int GetRewardMembersFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_GetRewardMembers_codec = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> GetRewardMembers_ = new RepeatedField<string>();

	public const int RecordFieldNumber = 5;

	private static readonly FieldCodec<ProGuildExpeditionFightInfo> _repeated_Record_codec = FieldCodec.ForMessage(42u, ProGuildExpeditionFightInfo.Parser);

	private readonly RepeatedField<ProGuildExpeditionFightInfo> Record_ = new RepeatedField<ProGuildExpeditionFightInfo>();

	public const int FightStartTimeFieldNumber = 6;

	private long FightStartTime_;

	[DebuggerNonUserCode]
	public static MessageParser<ProExpeditionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int BossId
	{
		get
		{
			return BossId_;
		}
		set
		{
			BossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Fight
	{
		get
		{
			return Fight_;
		}
		set
		{
			Fight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> FightMemebers => FightMemebers_;

	[DebuggerNonUserCode]
	public RepeatedField<string> GetRewardMembers => GetRewardMembers_;

	[DebuggerNonUserCode]
	public RepeatedField<ProGuildExpeditionFightInfo> Record => Record_;

	[DebuggerNonUserCode]
	public long FightStartTime
	{
		get
		{
			return FightStartTime_;
		}
		set
		{
			FightStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProExpeditionInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProExpeditionInfo(ProExpeditionInfo p1)
		: this()
	{
		BossId_ = p1.BossId_;
		Fight_ = p1.Fight_;
		FightMemebers_ = p1.FightMemebers_.Clone();
		GetRewardMembers_ = p1.GetRewardMembers_.Clone();
		Record_ = p1.Record_.Clone();
		FightStartTime_ = p1.FightStartTime_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProExpeditionInfo Clone()
	{
		return new ProExpeditionInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProExpeditionInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProExpeditionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BossId != p1.BossId)
		{
			return false;
		}
		if (Fight != p1.Fight)
		{
			return false;
		}
		if (!FightMemebers_.Equals(p1.FightMemebers_))
		{
			return false;
		}
		if (!GetRewardMembers_.Equals(p1.GetRewardMembers_))
		{
			return false;
		}
		if (!Record_.Equals(p1.Record_))
		{
			return false;
		}
		if (FightStartTime != p1.FightStartTime)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
		}
		if (Fight != 0)
		{
			num ^= Fight.GetHashCode();
		}
		num ^= FightMemebers_.GetHashCode();
		num ^= GetRewardMembers_.GetHashCode();
		num ^= Record_.GetHashCode();
		if (FightStartTime != 0L)
		{
			num ^= FightStartTime.GetHashCode();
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
		if (BossId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(BossId);
		}
		if (Fight != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Fight);
		}
		FightMemebers_.WriteTo(p1, _repeated_FightMemebers_codec);
		GetRewardMembers_.WriteTo(p1, _repeated_GetRewardMembers_codec);
		Record_.WriteTo(p1, _repeated_Record_codec);
		if (FightStartTime != 0L)
		{
			p1.WriteRawTag(48);
			p1.WriteInt64(FightStartTime);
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
		if (BossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		if (Fight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Fight);
		}
		num += FightMemebers_.CalculateSize(_repeated_FightMemebers_codec);
		num += GetRewardMembers_.CalculateSize(_repeated_GetRewardMembers_codec);
		num += Record_.CalculateSize(_repeated_Record_codec);
		if (FightStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FightStartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProExpeditionInfo p1)
	{
		if (p1 != null)
		{
			if (p1.BossId != 0)
			{
				BossId = p1.BossId;
			}
			if (p1.Fight != 0)
			{
				Fight = p1.Fight;
			}
			FightMemebers_.Add(p1.FightMemebers_);
			GetRewardMembers_.Add(p1.GetRewardMembers_);
			Record_.Add(p1.Record_);
			if (p1.FightStartTime != 0L)
			{
				FightStartTime = p1.FightStartTime;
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
				BossId = p1.ReadInt32();
				break;
			case 16u:
				Fight = p1.ReadInt32();
				break;
			case 26u:
				FightMemebers_.AddEntriesFrom(p1, _repeated_FightMemebers_codec);
				break;
			case 34u:
				GetRewardMembers_.AddEntriesFrom(p1, _repeated_GetRewardMembers_codec);
				break;
			case 42u:
				Record_.AddEntriesFrom(p1, _repeated_Record_codec);
				break;
			case 48u:
				FightStartTime = p1.ReadInt64();
				break;
			}
		}
	}
}
