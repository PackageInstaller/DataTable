using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildMemberExpeditionNtf : IMessage<GuildMemberExpeditionNtf>, IMessage, IEquatable<GuildMemberExpeditionNtf>, IDeepCloneable<GuildMemberExpeditionNtf>
{
	private static readonly MessageParser<GuildMemberExpeditionNtf> _parser = new MessageParser<GuildMemberExpeditionNtf>(() => new GuildMemberExpeditionNtf());

	private UnknownFieldSet _unknownFields;

	public const int ActivityInstanceIdFieldNumber = 1;

	private ulong ActivityInstanceId_;

	public const int BossIdFieldNumber = 2;

	private int BossId_;

	public const int ExpeditionCharactersFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ExpeditionCharacters_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ExpeditionCharacters_ = new RepeatedField<int>();

	public const int FightFieldNumber = 4;

	private int Fight_;

	public const int UserIdFieldNumber = 5;

	private string UserId_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<GuildMemberExpeditionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(82);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public ulong ActivityInstanceId
	{
		get
		{
			return ActivityInstanceId_;
		}
		set
		{
			ActivityInstanceId_ = value;
		}
	}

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
	public RepeatedField<int> ExpeditionCharacters => ExpeditionCharacters_;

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
	public GuildMemberExpeditionNtf()
	{
	}

	[DebuggerNonUserCode]
	public GuildMemberExpeditionNtf(GuildMemberExpeditionNtf p1)
		: this()
	{
		ActivityInstanceId_ = p1.ActivityInstanceId_;
		BossId_ = p1.BossId_;
		ExpeditionCharacters_ = p1.ExpeditionCharacters_.Clone();
		Fight_ = p1.Fight_;
		UserId_ = p1.UserId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildMemberExpeditionNtf Clone()
	{
		return new GuildMemberExpeditionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildMemberExpeditionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildMemberExpeditionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ActivityInstanceId != p1.ActivityInstanceId)
		{
			return false;
		}
		if (BossId != p1.BossId)
		{
			return false;
		}
		if (!ExpeditionCharacters_.Equals(p1.ExpeditionCharacters_))
		{
			return false;
		}
		if (Fight != p1.Fight)
		{
			return false;
		}
		if (UserId != p1.UserId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActivityInstanceId != 0L)
		{
			num ^= ActivityInstanceId.GetHashCode();
		}
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
		}
		num ^= ExpeditionCharacters_.GetHashCode();
		if (Fight != 0)
		{
			num ^= Fight.GetHashCode();
		}
		if (UserId.Length != 0)
		{
			num ^= UserId.GetHashCode();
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
		if (ActivityInstanceId != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt64(ActivityInstanceId);
		}
		if (BossId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BossId);
		}
		ExpeditionCharacters_.WriteTo(p1, _repeated_ExpeditionCharacters_codec);
		if (Fight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Fight);
		}
		if (UserId.Length != 0)
		{
			p1.WriteRawTag(42);
			p1.WriteString(UserId);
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
		if (ActivityInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ActivityInstanceId);
		}
		if (BossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		num += ExpeditionCharacters_.CalculateSize(_repeated_ExpeditionCharacters_codec);
		if (Fight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Fight);
		}
		if (UserId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UserId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildMemberExpeditionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.ActivityInstanceId != 0L)
			{
				ActivityInstanceId = p1.ActivityInstanceId;
			}
			if (p1.BossId != 0)
			{
				BossId = p1.BossId;
			}
			ExpeditionCharacters_.Add(p1.ExpeditionCharacters_);
			if (p1.Fight != 0)
			{
				Fight = p1.Fight;
			}
			if (p1.UserId.Length != 0)
			{
				UserId = p1.UserId;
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
				ActivityInstanceId = p1.ReadUInt64();
				break;
			case 16u:
				BossId = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				ExpeditionCharacters_.AddEntriesFrom(p1, _repeated_ExpeditionCharacters_codec);
				break;
			case 32u:
				Fight = p1.ReadInt32();
				break;
			case 42u:
				UserId = p1.ReadString();
				break;
			}
		}
	}
}
