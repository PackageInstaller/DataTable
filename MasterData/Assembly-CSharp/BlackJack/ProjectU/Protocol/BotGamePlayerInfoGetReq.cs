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
	public BotGamePlayerInfoGetReq(BotGamePlayerInfoGetReq _1)
		: this()
	{
		UserIds_ = _1.UserIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BotGamePlayerInfoGetReq Clone()
	{
		return new BotGamePlayerInfoGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BotGamePlayerInfoGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BotGamePlayerInfoGetReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!UserIds_.Equals(_1.UserIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		UserIds_.WriteTo(_1, _repeated_UserIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(BotGamePlayerInfoGetReq _1)
	{
		if (_1 != null)
		{
			UserIds_.Add(_1.UserIds_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			if (num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
			}
			else
			{
				UserIds_.AddEntriesFrom(_1, _repeated_UserIds_codec);
			}
		}
	}
}
