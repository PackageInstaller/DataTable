using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UserGuideSetAck : IMessage<UserGuideSetAck>, IMessage, IEquatable<UserGuideSetAck>, IDeepCloneable<UserGuideSetAck>
{
	private static readonly MessageParser<UserGuideSetAck> _parser = new MessageParser<UserGuideSetAck>(() => new UserGuideSetAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int CompleteStepIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CompleteStepIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CompleteStepIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserGuideSetAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(22);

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
	public RepeatedField<int> CompleteStepIds => CompleteStepIds_;

	[DebuggerNonUserCode]
	public UserGuideSetAck()
	{
	}

	[DebuggerNonUserCode]
	public UserGuideSetAck(UserGuideSetAck _1)
		: this()
	{
		Result_ = _1.Result_;
		CompleteStepIds_ = _1.CompleteStepIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserGuideSetAck Clone()
	{
		return new UserGuideSetAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as UserGuideSetAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserGuideSetAck _1)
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
		if (!CompleteStepIds_.Equals(_1.CompleteStepIds_))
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
		num ^= CompleteStepIds_.GetHashCode();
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
		CompleteStepIds_.WriteTo(_1, _repeated_CompleteStepIds_codec);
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
		num += CompleteStepIds_.CalculateSize(_repeated_CompleteStepIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserGuideSetAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			CompleteStepIds_.Add(_1.CompleteStepIds_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CompleteStepIds_.AddEntriesFrom(_1, _repeated_CompleteStepIds_codec);
				break;
			}
		}
	}
}
