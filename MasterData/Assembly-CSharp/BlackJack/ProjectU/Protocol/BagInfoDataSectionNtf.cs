using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BagInfoDataSectionNtf : IMessage<BagInfoDataSectionNtf>, IMessage, IEquatable<BagInfoDataSectionNtf>, IDeepCloneable<BagInfoDataSectionNtf>
{
	private static readonly MessageParser<BagInfoDataSectionNtf> _parser = new MessageParser<BagInfoDataSectionNtf>(() => new BagInfoDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int BagItemInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBagItemInfo> _repeated_BagItemInfos_codec = FieldCodec.ForMessage(18u, ProBagItemInfo.Parser);

	private readonly RepeatedField<ProBagItemInfo> BagItemInfos_ = new RepeatedField<ProBagItemInfo>();

	public const int WaitSelectItemInfosFieldNumber = 3;

	private static readonly FieldCodec<ProSoulRemakeWaitSelectItemInfo> _repeated_WaitSelectItemInfos_codec = FieldCodec.ForMessage(26u, ProSoulRemakeWaitSelectItemInfo.Parser);

	private readonly RepeatedField<ProSoulRemakeWaitSelectItemInfo> WaitSelectItemInfos_ = new RepeatedField<ProSoulRemakeWaitSelectItemInfo>();

	public const int SoulRedefineLuckValueFieldNumber = 4;

	private int SoulRedefineLuckValue_;

	public const int SoulExtraCapacityFieldNumber = 5;

	private int SoulExtraCapacity_;

	public const int HandbookFieldNumber = 8;

	private static readonly MapField<int, long>.Codec _map_Handbook_codec = new MapField<int, long>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt64(16u), 66u);

	private readonly MapField<int, long> Handbook_ = new MapField<int, long>();

	public const int SoulLabelsFieldNumber = 9;

	private static readonly MapField<long, int>.Codec _map_SoulLabels_codec = new MapField<long, int>.Codec(FieldCodec.ForInt64(8u), FieldCodec.ForInt32(16u), 74u);

	private readonly MapField<long, int> SoulLabels_ = new MapField<long, int>();

	public const int LockedFragmentIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_LockedFragmentIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> LockedFragmentIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BagInfoDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(1);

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
	public RepeatedField<ProBagItemInfo> BagItemInfos => BagItemInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProSoulRemakeWaitSelectItemInfo> WaitSelectItemInfos => WaitSelectItemInfos_;

	[DebuggerNonUserCode]
	public int SoulRedefineLuckValue
	{
		get
		{
			return SoulRedefineLuckValue_;
		}
		set
		{
			SoulRedefineLuckValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int SoulExtraCapacity
	{
		get
		{
			return SoulExtraCapacity_;
		}
		set
		{
			SoulExtraCapacity_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, long> Handbook => Handbook_;

	[DebuggerNonUserCode]
	public MapField<long, int> SoulLabels => SoulLabels_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LockedFragmentIds => LockedFragmentIds_;

	[DebuggerNonUserCode]
	public BagInfoDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BagInfoDataSectionNtf(BagInfoDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		BagItemInfos_ = _1.BagItemInfos_.Clone();
		WaitSelectItemInfos_ = _1.WaitSelectItemInfos_.Clone();
		SoulRedefineLuckValue_ = _1.SoulRedefineLuckValue_;
		SoulExtraCapacity_ = _1.SoulExtraCapacity_;
		Handbook_ = _1.Handbook_.Clone();
		SoulLabels_ = _1.SoulLabels_.Clone();
		LockedFragmentIds_ = _1.LockedFragmentIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BagInfoDataSectionNtf Clone()
	{
		return new BagInfoDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BagInfoDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BagInfoDataSectionNtf _1)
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
		if (!BagItemInfos_.Equals(_1.BagItemInfos_))
		{
			return false;
		}
		if (!WaitSelectItemInfos_.Equals(_1.WaitSelectItemInfos_))
		{
			return false;
		}
		if (SoulRedefineLuckValue != _1.SoulRedefineLuckValue)
		{
			return false;
		}
		if (SoulExtraCapacity != _1.SoulExtraCapacity)
		{
			return false;
		}
		if (!Handbook.Equals(_1.Handbook))
		{
			return false;
		}
		if (!SoulLabels.Equals(_1.SoulLabels))
		{
			return false;
		}
		if (!LockedFragmentIds_.Equals(_1.LockedFragmentIds_))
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
		num ^= BagItemInfos_.GetHashCode();
		num ^= WaitSelectItemInfos_.GetHashCode();
		if (SoulRedefineLuckValue != 0)
		{
			num ^= SoulRedefineLuckValue.GetHashCode();
		}
		if (SoulExtraCapacity != 0)
		{
			num ^= SoulExtraCapacity.GetHashCode();
		}
		num ^= Handbook.GetHashCode();
		num ^= SoulLabels.GetHashCode();
		num ^= LockedFragmentIds_.GetHashCode();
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
		BagItemInfos_.WriteTo(_1, _repeated_BagItemInfos_codec);
		WaitSelectItemInfos_.WriteTo(_1, _repeated_WaitSelectItemInfos_codec);
		if (SoulRedefineLuckValue != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(SoulRedefineLuckValue);
		}
		if (SoulExtraCapacity != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(SoulExtraCapacity);
		}
		Handbook_.WriteTo(_1, _map_Handbook_codec);
		SoulLabels_.WriteTo(_1, _map_SoulLabels_codec);
		LockedFragmentIds_.WriteTo(_1, _repeated_LockedFragmentIds_codec);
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
		num += BagItemInfos_.CalculateSize(_repeated_BagItemInfos_codec);
		num += WaitSelectItemInfos_.CalculateSize(_repeated_WaitSelectItemInfos_codec);
		if (SoulRedefineLuckValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoulRedefineLuckValue);
		}
		if (SoulExtraCapacity != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SoulExtraCapacity);
		}
		num += Handbook_.CalculateSize(_map_Handbook_codec);
		num += SoulLabels_.CalculateSize(_map_SoulLabels_codec);
		num += LockedFragmentIds_.CalculateSize(_repeated_LockedFragmentIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BagInfoDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			BagItemInfos_.Add(_1.BagItemInfos_);
			WaitSelectItemInfos_.Add(_1.WaitSelectItemInfos_);
			if (_1.SoulRedefineLuckValue != 0)
			{
				SoulRedefineLuckValue = _1.SoulRedefineLuckValue;
			}
			if (_1.SoulExtraCapacity != 0)
			{
				SoulExtraCapacity = _1.SoulExtraCapacity;
			}
			Handbook_.Add(_1.Handbook_);
			SoulLabels_.Add(_1.SoulLabels_);
			LockedFragmentIds_.Add(_1.LockedFragmentIds_);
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
				BagItemInfos_.AddEntriesFrom(_1, _repeated_BagItemInfos_codec);
				break;
			case 26u:
				WaitSelectItemInfos_.AddEntriesFrom(_1, _repeated_WaitSelectItemInfos_codec);
				break;
			case 32u:
				SoulRedefineLuckValue = _1.ReadInt32();
				break;
			case 40u:
				SoulExtraCapacity = _1.ReadInt32();
				break;
			case 66u:
				Handbook_.AddEntriesFrom(_1, _map_Handbook_codec);
				break;
			case 74u:
				SoulLabels_.AddEntriesFrom(_1, _map_SoulLabels_codec);
				break;
			case 80u:
			case 82u:
				LockedFragmentIds_.AddEntriesFrom(_1, _repeated_LockedFragmentIds_codec);
				break;
			}
		}
	}
}
