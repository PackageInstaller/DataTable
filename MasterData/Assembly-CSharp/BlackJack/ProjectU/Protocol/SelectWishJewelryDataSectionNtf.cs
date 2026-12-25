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
	public SelectWishJewelryDataSectionNtf(SelectWishJewelryDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		PoolInfos_ = p1.PoolInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SelectWishJewelryDataSectionNtf Clone()
	{
		return new SelectWishJewelryDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SelectWishJewelryDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(SelectWishJewelryDataSectionNtf p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Version != p1.Version)
		{
			return false;
		}
		if (!PoolInfos_.Equals(p1.PoolInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		PoolInfos_.WriteTo(p1, _repeated_PoolInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(SelectWishJewelryDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			PoolInfos_.Add(p1.PoolInfos_);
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
				Version = p1.ReadUInt32();
				break;
			case 18u:
				PoolInfos_.AddEntriesFrom(p1, _repeated_PoolInfos_codec);
				break;
			}
		}
	}
}
