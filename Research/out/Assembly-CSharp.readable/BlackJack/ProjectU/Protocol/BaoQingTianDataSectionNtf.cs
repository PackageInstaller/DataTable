using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BaoQingTianDataSectionNtf : IMessage<BaoQingTianDataSectionNtf>, IMessage, IEquatable<BaoQingTianDataSectionNtf>, IDeepCloneable<BaoQingTianDataSectionNtf>
{
	private static readonly MessageParser<BaoQingTianDataSectionNtf> _parser = new MessageParser<BaoQingTianDataSectionNtf>(() => new BaoQingTianDataSectionNtf());

	private UnknownFieldSet _unknownFields;

	public const int VersionFieldNumber = 1;

	private uint Version_;

	public const int ActivityIdFieldNumber = 2;

	private int ActivityId_;

	public const int CaseInfosFieldNumber = 3;

	private static readonly FieldCodec<ProBaoQingTianCaseInfo> _repeated_CaseInfos_codec = FieldCodec.ForMessage(26u, ProBaoQingTianCaseInfo.Parser);

	private readonly RepeatedField<ProBaoQingTianCaseInfo> CaseInfos_ = new RepeatedField<ProBaoQingTianCaseInfo>();

	public const int BookDialogueIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_BookDialogueIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> BookDialogueIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BaoQingTianDataSectionNtf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GameServerDataSectionProtocolReflection.Descriptor.MessageTypes.get_Item(52);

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
	public int ActivityId
	{
		get
		{
			return ActivityId_;
		}
		set
		{
			ActivityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProBaoQingTianCaseInfo> CaseInfos => CaseInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BookDialogueIds => BookDialogueIds_;

	[DebuggerNonUserCode]
	public BaoQingTianDataSectionNtf()
	{
	}

	[DebuggerNonUserCode]
	public BaoQingTianDataSectionNtf(BaoQingTianDataSectionNtf p1)
		: this()
	{
		Version_ = p1.Version_;
		ActivityId_ = p1.ActivityId_;
		CaseInfos_ = p1.CaseInfos_.Clone();
		BookDialogueIds_ = p1.BookDialogueIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianDataSectionNtf Clone()
	{
		return new BaoQingTianDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BaoQingTianDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianDataSectionNtf p1)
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
		if (ActivityId != p1.ActivityId)
		{
			return false;
		}
		if (!CaseInfos_.Equals(p1.CaseInfos_))
		{
			return false;
		}
		if (!BookDialogueIds_.Equals(p1.BookDialogueIds_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		num ^= CaseInfos_.GetHashCode();
		num ^= BookDialogueIds_.GetHashCode();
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
		if (ActivityId != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ActivityId);
		}
		CaseInfos_.WriteTo(p1, _repeated_CaseInfos_codec);
		BookDialogueIds_.WriteTo(p1, _repeated_BookDialogueIds_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		num += CaseInfos_.CalculateSize(_repeated_CaseInfos_codec);
		num += BookDialogueIds_.CalculateSize(_repeated_BookDialogueIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BaoQingTianDataSectionNtf p1)
	{
		if (p1 != null)
		{
			if (p1.Version != 0)
			{
				Version = p1.Version;
			}
			if (p1.ActivityId != 0)
			{
				ActivityId = p1.ActivityId;
			}
			CaseInfos_.Add(p1.CaseInfos_);
			BookDialogueIds_.Add(p1.BookDialogueIds_);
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
			case 16u:
				ActivityId = p1.ReadInt32();
				break;
			case 26u:
				CaseInfos_.AddEntriesFrom(p1, _repeated_CaseInfos_codec);
				break;
			case 32u:
			case 34u:
				BookDialogueIds_.AddEntriesFrom(p1, _repeated_BookDialogueIds_codec);
				break;
			}
		}
	}
}
