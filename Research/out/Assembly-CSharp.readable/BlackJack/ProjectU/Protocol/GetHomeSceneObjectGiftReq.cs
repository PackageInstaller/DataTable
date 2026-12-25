using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetHomeSceneObjectGiftReq : IMessage<GetHomeSceneObjectGiftReq>, IMessage, IEquatable<GetHomeSceneObjectGiftReq>, IDeepCloneable<GetHomeSceneObjectGiftReq>
{
	private static readonly MessageParser<GetHomeSceneObjectGiftReq> _parser = new MessageParser<GetHomeSceneObjectGiftReq>(() => new GetHomeSceneObjectGiftReq());

	private UnknownFieldSet _unknownFields;

	public const int PosTypeFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_PosType_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> PosType_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<GetHomeSceneObjectGiftReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => HomeReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<int> PosType => PosType_;

	[DebuggerNonUserCode]
	public GetHomeSceneObjectGiftReq()
	{
	}

	[DebuggerNonUserCode]
	public GetHomeSceneObjectGiftReq(GetHomeSceneObjectGiftReq p1)
		: this()
	{
		PosType_ = p1.PosType_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetHomeSceneObjectGiftReq Clone()
	{
		return new GetHomeSceneObjectGiftReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as GetHomeSceneObjectGiftReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetHomeSceneObjectGiftReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!PosType_.Equals(p1.PosType_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PosType_.GetHashCode();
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
		PosType_.WriteTo(p1, _repeated_PosType_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += PosType_.CalculateSize(_repeated_PosType_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetHomeSceneObjectGiftReq p1)
	{
		if (p1 != null)
		{
			PosType_.Add(p1.PosType_);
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
				PosType_.AddEntriesFrom(p1, _repeated_PosType_codec);
			}
		}
	}
}
