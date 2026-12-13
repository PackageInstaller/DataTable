using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BuddhaDataSectionNtf : IMessage<BuddhaDataSectionNtf>, IMessage, IEquatable<BuddhaDataSectionNtf>, IDeepCloneable<BuddhaDataSectionNtf>
{
	private static readonly MessageParser<BuddhaDataSectionNtf> _parser = new MessageParser<BuddhaDataSectionNtf>(() => new BuddhaDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int UnitInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBuddhaUnitInfo> _repeated_UnitInfos_codec = FieldCodec.ForMessage(18u, ProBuddhaUnitInfo.Parser);

	private readonly RepeatedField<ProBuddhaUnitInfo> UnitInfos_ = new RepeatedField<ProBuddhaUnitInfo>();

	public const int HighestInfosFieldNumber = 3;

	private static readonly FieldCodec<ProBuddhaHighestInfo> _repeated_HighestInfos_codec = FieldCodec.ForMessage(26u, ProBuddhaHighestInfo.Parser);

	private readonly RepeatedField<ProBuddhaHighestInfo> HighestInfos_ = new RepeatedField<ProBuddhaHighestInfo>();

	public const int IsHighestInfosInitFieldNumber = 4;

	private bool IsHighestInfosInit_;

	[DebuggerNonUserCode]
	public static MessageParser<BuddhaDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(40);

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
	public RepeatedField<ProBuddhaUnitInfo> UnitInfos => UnitInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBuddhaHighestInfo> HighestInfos => HighestInfos_;

	[DebuggerNonUserCode]
	public bool IsHighestInfosInit
	{
		get
		{
			return IsHighestInfosInit_;
		}
		set
		{
			IsHighestInfosInit_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BuddhaDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BuddhaDataSectionNtf(BuddhaDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		UnitInfos_ = _1.UnitInfos_.Clone();
		HighestInfos_ = _1.HighestInfos_.Clone();
		IsHighestInfosInit_ = _1.IsHighestInfosInit_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BuddhaDataSectionNtf Clone()
	{
		return new BuddhaDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BuddhaDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BuddhaDataSectionNtf _1)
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
		if (!UnitInfos_.Equals(_1.UnitInfos_))
		{
			return false;
		}
		if (!HighestInfos_.Equals(_1.HighestInfos_))
		{
			return false;
		}
		if (IsHighestInfosInit != _1.IsHighestInfosInit)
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
		num ^= UnitInfos_.GetHashCode();
		num ^= HighestInfos_.GetHashCode();
		if (IsHighestInfosInit)
		{
			num ^= IsHighestInfosInit.GetHashCode();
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
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		UnitInfos_.WriteTo(_1, _repeated_UnitInfos_codec);
		HighestInfos_.WriteTo(_1, _repeated_HighestInfos_codec);
		if (IsHighestInfosInit)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsHighestInfosInit);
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
		if (Version != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Version);
		}
		num += UnitInfos_.CalculateSize(_repeated_UnitInfos_codec);
		num += HighestInfos_.CalculateSize(_repeated_HighestInfos_codec);
		if (IsHighestInfosInit)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BuddhaDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			UnitInfos_.Add(_1.UnitInfos_);
			HighestInfos_.Add(_1.HighestInfos_);
			if (_1.IsHighestInfosInit)
			{
				IsHighestInfosInit = _1.IsHighestInfosInit;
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
			case 8u:
				Version = _1.ReadUInt32();
				break;
			case 18u:
				UnitInfos_.AddEntriesFrom(_1, _repeated_UnitInfos_codec);
				break;
			case 26u:
				HighestInfos_.AddEntriesFrom(_1, _repeated_HighestInfos_codec);
				break;
			case 32u:
				IsHighestInfosInit = _1.ReadBool();
				break;
			}
		}
	}
}
