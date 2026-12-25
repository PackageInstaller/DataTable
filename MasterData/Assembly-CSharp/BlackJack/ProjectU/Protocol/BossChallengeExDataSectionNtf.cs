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
	public BossChallengeExDataSectionNtf(BossChallengeExDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		EntryInfos_ = p1.EntryInfos_.Clone();
		SignFormationInfos_ = p1.SignFormationInfos_.Clone();
		IsFirstPackage_ = p1.IsFirstPackage_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BossChallengeExDataSectionNtf Clone()
	{
		return new BossChallengeExDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BossChallengeExDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BossChallengeExDataSectionNtf p1)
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
		if (!EntryInfos_.Equals(p1.EntryInfos_))
		{
			return false;
		}
		if (!SignFormationInfos_.Equals(p1.SignFormationInfos_))
		{
			return false;
		}
		if (IsFirstPackage != p1.IsFirstPackage)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (Version != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteUInt32(Version);
		}
		EntryInfos_.WriteTo(p1, _repeated_EntryInfos_codec);
		SignFormationInfos_.WriteTo(p1, _repeated_SignFormationInfos_codec);
		if (IsFirstPackage)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsFirstPackage);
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
	public void MergeFrom(BossChallengeExDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			EntryInfos_.Add(p1.EntryInfos_);
			SignFormationInfos_.Add(p1.SignFormationInfos_);
			if (p1.IsFirstPackage)
			{
				IsFirstPackage = p1.IsFirstPackage;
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
				Version = p1.ReadUInt32();
				break;
			case 18u:
				EntryInfos_.AddEntriesFrom(p1, _repeated_EntryInfos_codec);
				break;
			case 26u:
				SignFormationInfos_.AddEntriesFrom(p1, _repeated_SignFormationInfos_codec);
				break;
			case 32u:
				IsFirstPackage = p1.ReadBool();
				break;
			}
		}
	}
}
