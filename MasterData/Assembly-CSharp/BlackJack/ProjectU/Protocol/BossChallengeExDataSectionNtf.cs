using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BossChallengeExDataSectionNtf : IMessage<BossChallengeExDataSectionNtf>, IMessage, IEquatable<BossChallengeExDataSectionNtf>, IDeepCloneable<BossChallengeExDataSectionNtf>
{
	private static readonly MessageParser<BossChallengeExDataSectionNtf> _parser = new MessageParser<BossChallengeExDataSectionNtf>(() => new BossChallengeExDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int EntryInfosFieldNumber = 2;

	private static readonly FieldCodec<ProBossChallengeExEntryInfo> _repeated_EntryInfos_codec = FieldCodec.ForMessage(18u, ProBossChallengeExEntryInfo.Parser);

	private readonly RepeatedField<ProBossChallengeExEntryInfo> EntryInfos_ = new RepeatedField<ProBossChallengeExEntryInfo>();

	public const int SignFormationInfosFieldNumber = 3;

	private static readonly FieldCodec<ProBossChallengeExtSignFormationsInfo> _repeated_SignFormationInfos_codec = FieldCodec.ForMessage(26u, ProBossChallengeExtSignFormationsInfo.Parser);

	private readonly RepeatedField<ProBossChallengeExtSignFormationsInfo> SignFormationInfos_ = new RepeatedField<ProBossChallengeExtSignFormationsInfo>();

	public const int IsFirstPackageFieldNumber = 4;

	private bool IsFirstPackage_;

	[DebuggerNonUserCode]
	public static MessageParser<BossChallengeExDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(53);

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
	public RepeatedField<ProBossChallengeExEntryInfo> EntryInfos => EntryInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBossChallengeExtSignFormationsInfo> SignFormationInfos => SignFormationInfos_;

	[DebuggerNonUserCode]
	public bool IsFirstPackage
	{
		get
		{
			return IsFirstPackage_;
		}
		set
		{
			IsFirstPackage_ = value;
		}
	}

	[DebuggerNonUserCode]
	public BossChallengeExDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BossChallengeExDataSectionNtf(BossChallengeExDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		EntryInfos_ = _1.EntryInfos_.Clone();
		SignFormationInfos_ = _1.SignFormationInfos_.Clone();
		IsFirstPackage_ = _1.IsFirstPackage_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossChallengeExDataSectionNtf Clone()
	{
		return new BossChallengeExDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BossChallengeExDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossChallengeExDataSectionNtf _1)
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
		if (!EntryInfos_.Equals(_1.EntryInfos_))
		{
			return false;
		}
		if (!SignFormationInfos_.Equals(_1.SignFormationInfos_))
		{
			return false;
		}
		if (IsFirstPackage != _1.IsFirstPackage)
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
		num ^= EntryInfos_.GetHashCode();
		num ^= SignFormationInfos_.GetHashCode();
		if (IsFirstPackage)
		{
			num ^= IsFirstPackage.GetHashCode();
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
		EntryInfos_.WriteTo(_1, _repeated_EntryInfos_codec);
		SignFormationInfos_.WriteTo(_1, _repeated_SignFormationInfos_codec);
		if (IsFirstPackage)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(IsFirstPackage);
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
		num += EntryInfos_.CalculateSize(_repeated_EntryInfos_codec);
		num += SignFormationInfos_.CalculateSize(_repeated_SignFormationInfos_codec);
		if (IsFirstPackage)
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
	public void MergeFrom(BossChallengeExDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			EntryInfos_.Add(_1.EntryInfos_);
			SignFormationInfos_.Add(_1.SignFormationInfos_);
			if (_1.IsFirstPackage)
			{
				IsFirstPackage = _1.IsFirstPackage;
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
				EntryInfos_.AddEntriesFrom(_1, _repeated_EntryInfos_codec);
				break;
			case 26u:
				SignFormationInfos_.AddEntriesFrom(_1, _repeated_SignFormationInfos_codec);
				break;
			case 32u:
				IsFirstPackage = _1.ReadBool();
				break;
			}
		}
	}
}
