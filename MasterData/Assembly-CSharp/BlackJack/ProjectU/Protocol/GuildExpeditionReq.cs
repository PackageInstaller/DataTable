using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildExpeditionReq : IMessage<GuildExpeditionReq>, IMessage, IEquatable<GuildExpeditionReq>, IDeepCloneable<GuildExpeditionReq>
{
	private static readonly MessageParser<GuildExpeditionReq> _parser = new MessageParser<GuildExpeditionReq>(() => new GuildExpeditionReq());

	private UnknownFieldSet _unknownFields;

	public const int ActivityInstanceIdFieldNumber = 1;

	private ulong ActivityInstanceId_;

	public const int BossIdFieldNumber = 2;

	private int BossId_;

	public const int ExpeditionCharactersFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ExpeditionCharacters_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> ExpeditionCharacters_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildExpeditionReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(72);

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
	public GuildExpeditionReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildExpeditionReq(GuildExpeditionReq _1)
		: this()
	{
		ActivityInstanceId_ = _1.ActivityInstanceId_;
		BossId_ = _1.BossId_;
		ExpeditionCharacters_ = _1.ExpeditionCharacters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildExpeditionReq Clone()
	{
		return new GuildExpeditionReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildExpeditionReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildExpeditionReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActivityInstanceId != _1.ActivityInstanceId)
		{
			return false;
		}
		if (BossId != _1.BossId)
		{
			return false;
		}
		if (!ExpeditionCharacters_.Equals(_1.ExpeditionCharacters_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
		if (ActivityInstanceId != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt64(ActivityInstanceId);
		}
		if (BossId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BossId);
		}
		ExpeditionCharacters_.WriteTo(_1, _repeated_ExpeditionCharacters_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildExpeditionReq _1)
	{
		if (_1 != null)
		{
			if (_1.ActivityInstanceId != 0L)
			{
				ActivityInstanceId = _1.ActivityInstanceId;
			}
			if (_1.BossId != 0)
			{
				BossId = _1.BossId;
			}
			ExpeditionCharacters_.Add(_1.ExpeditionCharacters_);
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
				ActivityInstanceId = _1.ReadUInt64();
				break;
			case 16u:
				BossId = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				ExpeditionCharacters_.AddEntriesFrom(_1, _repeated_ExpeditionCharacters_codec);
				break;
			}
		}
	}
}
