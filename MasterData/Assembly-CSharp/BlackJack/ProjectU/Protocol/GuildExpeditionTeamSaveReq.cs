using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GuildExpeditionTeamSaveReq : IMessage<GuildExpeditionTeamSaveReq>, IMessage, IEquatable<GuildExpeditionTeamSaveReq>, IDeepCloneable<GuildExpeditionTeamSaveReq>
{
	private static readonly MessageParser<GuildExpeditionTeamSaveReq> _parser = new MessageParser<GuildExpeditionTeamSaveReq>(() => new GuildExpeditionTeamSaveReq());

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int Index_;

	public const int CharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CharIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GuildExpeditionTeamSaveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildExpeditionTeamReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Index
	{
		get
		{
			return Index_;
		}
		set
		{
			Index_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public GuildExpeditionTeamSaveReq()
	{
	}

	[DebuggerNonUserCode]
	public GuildExpeditionTeamSaveReq(GuildExpeditionTeamSaveReq _1)
		: this()
	{
		Index_ = _1.Index_;
		CharIds_ = _1.CharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GuildExpeditionTeamSaveReq Clone()
	{
		return new GuildExpeditionTeamSaveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GuildExpeditionTeamSaveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GuildExpeditionTeamSaveReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Index != _1.Index)
		{
			return false;
		}
		if (!CharIds_.Equals(_1.CharIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		num ^= CharIds_.GetHashCode();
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
		if (Index != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Index);
		}
		CharIds_.WriteTo(_1, _repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GuildExpeditionTeamSaveReq _1)
	{
		if (_1 != null)
		{
			if (_1.Index != 0)
			{
				Index = _1.Index;
			}
			CharIds_.Add(_1.CharIds_);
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
				Index = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CharIds_.AddEntriesFrom(_1, _repeated_CharIds_codec);
				break;
			}
		}
	}
}
