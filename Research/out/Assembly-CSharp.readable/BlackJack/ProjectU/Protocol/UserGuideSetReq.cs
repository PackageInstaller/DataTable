using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class UserGuideSetReq : IMessage<UserGuideSetReq>, IMessage, IEquatable<UserGuideSetReq>, IDeepCloneable<UserGuideSetReq>
{
	private static readonly MessageParser<UserGuideSetReq> _parser = new MessageParser<UserGuideSetReq>(() => new UserGuideSetReq());

	private UnknownFieldSet _unknownFields;

	public const int CompleteStepIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_CompleteStepIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> CompleteStepIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<UserGuideSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerBasicProtocolReflection.Descriptor.MessageTypes.get_Item(21);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> CompleteStepIds => CompleteStepIds_;

	[DebuggerNonUserCode]
	public UserGuideSetReq()
	{
	}

	[DebuggerNonUserCode]
	public UserGuideSetReq(UserGuideSetReq p1)
		: this()
	{
		CompleteStepIds_ = p1.CompleteStepIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public UserGuideSetReq Clone()
	{
		return new UserGuideSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as UserGuideSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(UserGuideSetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!CompleteStepIds_.Equals(p1.CompleteStepIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		CompleteStepIds_.WriteTo(p1, _repeated_CompleteStepIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CompleteStepIds_.CalculateSize(_repeated_CompleteStepIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(UserGuideSetReq p1)
	{
		if (p1 != null)
		{
			CompleteStepIds_.Add(p1.CompleteStepIds_);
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
				CompleteStepIds_.AddEntriesFrom(p1, _repeated_CompleteStepIds_codec);
			}
		}
	}
}
