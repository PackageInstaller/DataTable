using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SelectWishJewelryDataSectionNtf : IMessage<SelectWishJewelryDataSectionNtf>, IMessage, IEquatable<SelectWishJewelryDataSectionNtf>, IDeepCloneable<SelectWishJewelryDataSectionNtf>
{
	private static readonly MessageParser<SelectWishJewelryDataSectionNtf> _parser = new MessageParser<SelectWishJewelryDataSectionNtf>(() => new SelectWishJewelryDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int PoolInfosFieldNumber = 2;

	private static readonly FieldCodec<ProWishJewelryPoolInfo> _repeated_PoolInfos_codec = FieldCodec.ForMessage(18u, ProWishJewelryPoolInfo.Parser);

	private readonly RepeatedField<ProWishJewelryPoolInfo> PoolInfos_ = new RepeatedField<ProWishJewelryPoolInfo>();

	[DebuggerNonUserCode]
	public static MessageParser<SelectWishJewelryDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(92);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public uint Version
	{
		get
		{
			return Version_;
		}
		set
		{
			Version_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProWishJewelryPoolInfo> PoolInfos => PoolInfos_;

	[DebuggerNonUserCode]
	public SelectWishJewelryDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryDataSectionNtf(SelectWishJewelryDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		PoolInfos_ = _1.PoolInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryDataSectionNtf Clone()
	{
		return new SelectWishJewelryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SelectWishJewelryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelryDataSectionNtf _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Version != _1.Version)
		{
			return false;
		}
		if (!PoolInfos_.Equals(_1.PoolInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Version != 0)
		{
			num ^= Version.GetHashCode();
		}
		num ^= PoolInfos_.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		PoolInfos_.WriteTo(_1, _repeated_PoolInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += PoolInfos_.CalculateSize(_repeated_PoolInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SelectWishJewelryDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			PoolInfos_.Add(_1.PoolInfos_);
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
				Version = _1.ReadUInt32();
				break;
			case 18u:
				PoolInfos_.AddEntriesFrom(_1, _repeated_PoolInfos_codec);
				break;
			}
		}
	}
}
