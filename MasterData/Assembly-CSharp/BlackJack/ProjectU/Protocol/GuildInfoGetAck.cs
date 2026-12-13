using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildInfoGetAck : IMessage<GuildInfoGetAck>, IMessage, IEquatable<GuildInfoGetAck>, IDeepCloneable<GuildInfoGetAck>
{
	private static readonly MessageParser<GuildInfoGetAck> _parser = new MessageParser<GuildInfoGetAck>(() => new GuildInfoGetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int GuildIdFieldNumber = 2;

	private ulong GuildId_;

	public const int GuildFieldNumber = 3;

	private ProGuildInfo Guild_;

	public const int DataSectionIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DataSectionIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> DataSectionIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildInfoGetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(32);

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
	public ulong GuildId
	{
		get
		{
			return GuildId_;
		}
		set
		{
			GuildId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGuildInfo Guild
	{
		get
		{
			return Guild_;
		}
		set
		{
			Guild_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DataSectionIds => DataSectionIds_;

	[DebuggerNonUserCode]
	public GuildInfoGetAck()
	{
	}

	[DebuggerNonUserCode]
	public GuildInfoGetAck(GuildInfoGetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		GuildId_ = _1.GuildId_;
		Guild_ = ((_1.Guild_ != null) ? _1.Guild_.Clone() : null);
		DataSectionIds_ = _1.DataSectionIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildInfoGetAck Clone()
	{
		return new GuildInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildInfoGetAck _1)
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
		if (GuildId != _1.GuildId)
		{
			return false;
		}
		if (!object.Equals(Guild, _1.Guild))
		{
			return false;
		}
		if (!DataSectionIds_.Equals(_1.DataSectionIds_))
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
		if (GuildId != 0L)
		{
			num ^= GuildId.GetHashCode();
		}
		if (Guild_ != null)
		{
			num ^= Guild.GetHashCode();
		}
		num ^= DataSectionIds_.GetHashCode();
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
		if (GuildId != 0L)
		{
			_1.WriteRawTag(16);
			_1.WriteUInt64(GuildId);
		}
		if (Guild_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(Guild);
		}
		DataSectionIds_.WriteTo(_1, _repeated_DataSectionIds_codec);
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
		if (GuildId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GuildId);
		}
		if (Guild_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Guild);
		}
		num += DataSectionIds_.CalculateSize(_repeated_DataSectionIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildInfoGetAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.GuildId != 0L)
		{
			GuildId = _1.GuildId;
		}
		if (_1.Guild_ != null)
		{
			if (Guild_ == null)
			{
				Guild_ = new ProGuildInfo();
			}
			Guild.MergeFrom(_1.Guild);
		}
		DataSectionIds_.Add(_1.DataSectionIds_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
				GuildId = _1.ReadUInt64();
				break;
			case 26u:
				if (Guild_ == null)
				{
					Guild_ = new ProGuildInfo();
				}
				_1.ReadMessage(Guild_);
				break;
			case 32u:
			case 34u:
				DataSectionIds_.AddEntriesFrom(_1, _repeated_DataSectionIds_codec);
				break;
			}
		}
	}
}
