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
	public SixXuanXuEquipTalismansReq(SixXuanXuEquipTalismansReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		TalismanIds_ = _1.TalismanIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SixXuanXuEquipTalismansReq Clone()
	{
		return new SixXuanXuEquipTalismansReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SixXuanXuEquipTalismansReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SixXuanXuEquipTalismansReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (!TalismanIds_.Equals(_1.TalismanIds_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		TalismanIds_.WriteTo(_1, _repeated_TalismanIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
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
	public void MergeFrom(SixXuanXuEquipTalismansReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			TalismanIds_.Add(_1.TalismanIds_);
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
				EntryId = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				TalismanIds_.AddEntriesFrom(_1, _repeated_TalismanIds_codec);
				break;
			}
		}
	}
}
