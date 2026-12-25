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
	public GuildInfoGetAck(GuildInfoGetAck p1)
		: this()
	{
		Result_ = p1.Result_;
		GuildId_ = p1.GuildId_;
		Guild_ = ((p1.Guild_ != null) ? p1.Guild_.Clone() : null);
		DataSectionIds_ = p1.DataSectionIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildInfoGetAck Clone()
	{
		return new GuildInfoGetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GuildInfoGetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildInfoGetAck p1)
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
		if (GuildId != p1.GuildId)
		{
			return false;
		}
		if (!object.Equals(Guild, p1.Guild))
		{
			return false;
		}
		if (!DataSectionIds_.Equals(p1.DataSectionIds_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Result != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Result);
		}
		if (GuildId != 0L)
		{
			p1.WriteRawTag(16);
			p1.WriteUInt64(GuildId);
		}
		if (Guild_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(Guild);
		}
		DataSectionIds_.WriteTo(p1, _repeated_DataSectionIds_codec);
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
	public void MergeFrom(GuildInfoGetAck p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.Result != 0)
		{
			Result = p1.Result;
		}
		if (p1.GuildId != 0L)
		{
			GuildId = p1.GuildId;
		}
		if (p1.Guild_ != null)
		{
			if (Guild_ == null)
			{
				Guild_ = new ProGuildInfo();
			}
			Guild.MergeFrom(p1.Guild);
		}
		DataSectionIds_.Add(p1.DataSectionIds_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
				GuildId = p1.ReadUInt64();
				break;
			case 26u:
				if (Guild_ == null)
				{
					Guild_ = new ProGuildInfo();
				}
				p1.ReadMessage(Guild_);
				break;
			case 32u:
			case 34u:
				DataSectionIds_.AddEntriesFrom(p1, _repeated_DataSectionIds_codec);
				break;
			}
		}
	}
}
