using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetGuildSimpleInfoReq : IMessage<GetGuildSimpleInfoReq>, IMessage, IEquatable<GetGuildSimpleInfoReq>, IDeepCloneable<GetGuildSimpleInfoReq>
{
	private static readonly MessageParser<GetGuildSimpleInfoReq> _parser = new MessageParser<GetGuildSimpleInfoReq>(() => new GetGuildSimpleInfoReq());

	private UnknownFieldSet _unknownFields;

	public const int GuildIdsFieldNumber = 1;

	private static readonly FieldCodec<ulong> _repeated_GuildIds_codec = FieldCodec.ForUInt64(10u);

	private readonly RepeatedField<ulong> GuildIds_ = new RepeatedField<ulong>();

	[DebuggerNonUserCode]
	public static MessageParser<GetGuildSimpleInfoReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes.get_Item(96);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ulong> GuildIds => GuildIds_;

	[DebuggerNonUserCode]
	public GetGuildSimpleInfoReq()
	{
	}

	[DebuggerNonUserCode]
	public GetGuildSimpleInfoReq(GetGuildSimpleInfoReq p1)
		: this()
	{
		GuildIds_ = p1.GuildIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetGuildSimpleInfoReq Clone()
	{
		return new GetGuildSimpleInfoReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetGuildSimpleInfoReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetGuildSimpleInfoReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!GuildIds_.Equals(p1.GuildIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GuildIds_.GetHashCode();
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
		GuildIds_.WriteTo(p1, _repeated_GuildIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += GuildIds_.CalculateSize(_repeated_GuildIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetGuildSimpleInfoReq p1)
	{
		if (p1 != null)
		{
			GuildIds_.Add(p1.GuildIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 8 && num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				GuildIds_.AddEntriesFrom(p1, _repeated_GuildIds_codec);
			}
		}
	}
}
