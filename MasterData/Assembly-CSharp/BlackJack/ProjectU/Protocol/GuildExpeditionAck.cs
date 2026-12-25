using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildExpeditionAck : IMessage<GuildExpeditionAck>, IMessage, IEquatable<GuildExpeditionAck>, IDeepCloneable<GuildExpeditionAck>
{
	private static readonly MessageParser<GuildExpeditionAck> _parser = new MessageParser<GuildExpeditionAck>(() => new GuildExpeditionAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int ActivityInstanceIdFieldNumber = 2;

	private ulong ActivityInstanceId_;

	public const int BossIdFieldNumber = 3;

	private int BossId_;

	public const int ExpeditionCharactersFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ExpeditionCharacters_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ExpeditionCharacters_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildExpeditionAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(73);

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
	public GuildExpeditionAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildExpeditionAck(GuildExpeditionAck p1)
		: this()
	{
		Result_ = p1.Result_;
		ActivityInstanceId_ = p1.ActivityInstanceId_;
		BossId_ = p1.BossId_;
		ExpeditionCharacters_ = p1.ExpeditionCharacters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildExpeditionAck Clone()
	{
		return new GuildExpeditionAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildExpeditionAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildExpeditionAck p1)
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
		if (ActivityInstanceId != 0L)
		{
			num ^= ActivityInstanceId.GetHashCode();
		}
		if (BossId != 0)
		{
			num ^= BossId.GetHashCode();
		}
		num ^= ExpeditionCharacters_.GetHashCode();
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
		if (ActivityInstanceId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(ActivityInstanceId);
		}
		if (BossId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BossId);
		}
		ExpeditionCharacters_.WriteTo(p1, _repeated_ExpeditionCharacters_codec);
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
		if (ActivityInstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ActivityInstanceId);
		}
		if (BossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossId);
		}
		num += ExpeditionCharacters_.CalculateSize(_repeated_ExpeditionCharacters_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildExpeditionAck p1)
	{
		if (p1 != null)
		{
			if (p1.Result != 0)
			{
				Result = p1.Result;
			}
			if (p1.ActivityInstanceId != 0L)
			{
				ActivityInstanceId = p1.ActivityInstanceId;
			}
			if (p1.BossId != 0)
			{
				BossId = p1.BossId;
			}
			ExpeditionCharacters_.Add(p1.ExpeditionCharacters_);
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
				ActivityInstanceId = p1.ReadUInt64();
				break;
			case 24u:
				BossId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ExpeditionCharacters_.AddEntriesFrom(p1, _repeated_ExpeditionCharacters_codec);
				break;
			}
		}
	}
}
