using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RedPointSetReq : IMessage<RedPointSetReq>, IMessage, IEquatable<RedPointSetReq>, IDeepCloneable<RedPointSetReq>
{
	private static readonly MessageParser<RedPointSetReq> _parser = new MessageParser<RedPointSetReq>(() => new RedPointSetReq());

	private UnknownFieldSet _unknownFields;

	public const int RedPointsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_RedPoints_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> RedPoints_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<RedPointSetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BasicReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> RedPoints => RedPoints_;

	[DebuggerNonUserCode]
	public RedPointSetReq()
	{
	}

	[DebuggerNonUserCode]
	public RedPointSetReq(RedPointSetReq p1)
		: this()
	{
		RedPoints_ = p1.RedPoints_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RedPointSetReq Clone()
	{
		return new RedPointSetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as RedPointSetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RedPointSetReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!RedPoints_.Equals(p1.RedPoints_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= RedPoints_.GetHashCode();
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
		RedPoints_.WriteTo(p1, _repeated_RedPoints_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += RedPoints_.CalculateSize(_repeated_RedPoints_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RedPointSetReq p1)
	{
		if (p1 != null)
		{
			RedPoints_.Add(p1.RedPoints_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			if (num != 16 && num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
			}
			else
			{
				RedPoints_.AddEntriesFrom(p1, _repeated_RedPoints_codec);
			}
		}
	}
}
