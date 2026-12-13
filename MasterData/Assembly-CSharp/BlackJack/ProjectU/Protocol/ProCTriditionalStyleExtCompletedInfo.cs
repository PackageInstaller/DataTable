using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProCTriditionalStyleExtCompletedInfo : IMessage<ProCTriditionalStyleExtCompletedInfo>, IMessage, IEquatable<ProCTriditionalStyleExtCompletedInfo>, IDeepCloneable<ProCTriditionalStyleExtCompletedInfo>
{
	private static readonly MessageParser<ProCTriditionalStyleExtCompletedInfo> _parser = new MessageParser<ProCTriditionalStyleExtCompletedInfo>(() => new ProCTriditionalStyleExtCompletedInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharInfosFieldNumber = 1;

	private static readonly FieldCodec<ProCharSimpleInfo> _repeated_CharInfos_codec = FieldCodec.ForMessage(10u, ProCharSimpleInfo.Parser);

	private readonly RepeatedField<ProCharSimpleInfo> CharInfos_ = new RepeatedField<ProCharSimpleInfo>();

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int SubCatFieldNumber = 3;

	private int SubCat_;

	[DebuggerNonUserCode]
	public static MessageParser<ProCTriditionalStyleExtCompletedInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CTriditionalStyleReflection.Descriptor.MessageTypes.get_Item(11);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<ProCharSimpleInfo> CharInfos => CharInfos_;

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
	public int SubCat
	{
		get
		{
			return SubCat_;
		}
		set
		{
			SubCat_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleExtCompletedInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleExtCompletedInfo(ProCTriditionalStyleExtCompletedInfo _1)
		: this()
	{
		CharInfos_ = _1.CharInfos_.Clone();
		EntryId_ = _1.EntryId_;
		SubCat_ = _1.SubCat_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProCTriditionalStyleExtCompletedInfo Clone()
	{
		return new ProCTriditionalStyleExtCompletedInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProCTriditionalStyleExtCompletedInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProCTriditionalStyleExtCompletedInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (!CharInfos_.Equals(_1.CharInfos_))
		{
			return false;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (SubCat != _1.SubCat)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CharInfos_.GetHashCode();
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (SubCat != 0)
		{
			num ^= SubCat.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		CharInfos_.WriteTo(_1, _repeated_CharInfos_codec);
		if (EntryId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (SubCat != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(SubCat);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CharInfos_.CalculateSize(_repeated_CharInfos_codec);
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (SubCat != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubCat);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProCTriditionalStyleExtCompletedInfo _1)
	{
		if (_1 != null)
		{
			CharInfos_.Add(_1.CharInfos_);
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.SubCat != 0)
			{
				SubCat = _1.SubCat;
			}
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
			case 10u:
				CharInfos_.AddEntriesFrom(_1, _repeated_CharInfos_codec);
				break;
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				SubCat = _1.ReadInt32();
				break;
			}
		}
	}
}
