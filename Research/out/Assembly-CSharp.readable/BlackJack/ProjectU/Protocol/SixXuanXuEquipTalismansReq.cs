using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SixXuanXuEquipTalismansReq : IMessage<SixXuanXuEquipTalismansReq>, IMessage, IEquatable<SixXuanXuEquipTalismansReq>, IDeepCloneable<SixXuanXuEquipTalismansReq>
{
	private static readonly MessageParser<SixXuanXuEquipTalismansReq> _parser = new MessageParser<SixXuanXuEquipTalismansReq>(() => new SixXuanXuEquipTalismansReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int TalismanIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_TalismanIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> TalismanIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<SixXuanXuEquipTalismansReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SixXuanXuReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TalismanIds => TalismanIds_;

	[DebuggerNonUserCode]
	public SixXuanXuEquipTalismansReq()
	{
	}

	[DebuggerNonUserCode]
	public SixXuanXuEquipTalismansReq(SixXuanXuEquipTalismansReq p1)
		: this()
	{
		EntryId_ = p1.EntryId_;
		TalismanIds_ = p1.TalismanIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SixXuanXuEquipTalismansReq Clone()
	{
		return new SixXuanXuEquipTalismansReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SixXuanXuEquipTalismansReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SixXuanXuEquipTalismansReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (EntryId != p1.EntryId)
		{
			return false;
		}
		if (!TalismanIds_.Equals(p1.TalismanIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		num ^= TalismanIds_.GetHashCode();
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
		if (EntryId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(EntryId);
		}
		TalismanIds_.WriteTo(p1, _repeated_TalismanIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		num += TalismanIds_.CalculateSize(_repeated_TalismanIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SixXuanXuEquipTalismansReq p1)
	{
		if (p1 != null)
		{
			if (p1.EntryId != 0)
			{
				EntryId = p1.EntryId;
			}
			TalismanIds_.Add(p1.TalismanIds_);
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
				EntryId = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				TalismanIds_.AddEntriesFrom(p1, _repeated_TalismanIds_codec);
				break;
			}
		}
	}
}
