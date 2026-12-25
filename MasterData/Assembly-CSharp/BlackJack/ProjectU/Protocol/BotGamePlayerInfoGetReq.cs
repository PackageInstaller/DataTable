using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BotGamePlayerInfoGetReq : IMessage<BotGamePlayerInfoGetReq>, IMessage, IEquatable<BotGamePlayerInfoGetReq>, IDeepCloneable<BotGamePlayerInfoGetReq>
{
	private static readonly MessageParser<BotGamePlayerInfoGetReq> _parser = new MessageParser<BotGamePlayerInfoGetReq>(() => new BotGamePlayerInfoGetReq());

	private UnknownFieldSet _unknownFields;

	public const int UserIdsFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	public static MessageParser<BotGamePlayerInfoGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BotGameReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> UserIds => UserIds_;

	[DebuggerNonUserCode]
	public BotGamePlayerInfoGetReq()
	{
	}

	[DebuggerNonUserCode]
	public BotGamePlayerInfoGetReq(BotGamePlayerInfoGetReq p1)
		: this()
	{
		UserIds_ = p1.UserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGamePlayerInfoGetReq Clone()
	{
		return new BotGamePlayerInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BotGamePlayerInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGamePlayerInfoGetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!UserIds_.Equals(p1.UserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= UserIds_.GetHashCode();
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
		UserIds_.WriteTo(p1, _repeated_UserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += UserIds_.CalculateSize(_repeated_UserIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BotGamePlayerInfoGetReq p1)
	{
		if (p1 != null)
		{
			UserIds_.Add(p1.UserIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				UserIds_.AddEntriesFrom(p1, _repeated_UserIds_codec);
			}
		}
	}
}
