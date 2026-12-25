using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SoulRemakeReq : IMessage<SoulRemakeReq>, IMessage, IEquatable<SoulRemakeReq>, IDeepCloneable<SoulRemakeReq>
{
	private static readonly MessageParser<SoulRemakeReq> _parser = new MessageParser<SoulRemakeReq>(() => new SoulRemakeReq());

	private UnknownFieldSet _unknownFields;

	public const int SoulMaterialInsIdsFieldNumber = 1;

	private static readonly FieldCodec<long> _repeated_SoulMaterialInsIds_codec = FieldCodec.ForInt64(10u);

	private readonly RepeatedField<long> SoulMaterialInsIds_ = new RepeatedField<long>();

	public const int LockPropertyIdFieldNumber = 2;

	private int LockPropertyId_;

	[DebuggerNonUserCode]
	public static MessageParser<SoulRemakeReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BagReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<long> SoulMaterialInsIds => SoulMaterialInsIds_;

	[DebuggerNonUserCode]
	public int LockPropertyId
	{
		get
		{
			return LockPropertyId_;
		}
		set
		{
			LockPropertyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SoulRemakeReq()
	{
	}

	[DebuggerNonUserCode]
	public SoulRemakeReq(SoulRemakeReq p1)
		: this()
	{
		SoulMaterialInsIds_ = p1.SoulMaterialInsIds_.Clone();
		LockPropertyId_ = p1.LockPropertyId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SoulRemakeReq Clone()
	{
		return new SoulRemakeReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SoulRemakeReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SoulRemakeReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (!SoulMaterialInsIds_.Equals(p1.SoulMaterialInsIds_))
		{
			return false;
		}
		if (LockPropertyId != p1.LockPropertyId)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= SoulMaterialInsIds_.GetHashCode();
		if (LockPropertyId != 0)
		{
			num ^= LockPropertyId.GetHashCode();
		}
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
		SoulMaterialInsIds_.WriteTo(p1, _repeated_SoulMaterialInsIds_codec);
		if (LockPropertyId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(LockPropertyId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += SoulMaterialInsIds_.CalculateSize(_repeated_SoulMaterialInsIds_codec);
		if (LockPropertyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LockPropertyId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SoulRemakeReq p1)
	{
		if (p1 != null)
		{
			SoulMaterialInsIds_.Add(p1.SoulMaterialInsIds_);
			if (p1.LockPropertyId != 0)
			{
				LockPropertyId = p1.LockPropertyId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 10u:
				SoulMaterialInsIds_.AddEntriesFrom(p1, _repeated_SoulMaterialInsIds_codec);
				break;
			case 16u:
				LockPropertyId = p1.ReadInt32();
				break;
			}
		}
	}
}
