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
	public BaoQingTianDataSectionNtf(BaoQingTianDataSectionNtf _1)
		: this()
	{
		Version_ = _1.Version_;
		ActivityId_ = _1.ActivityId_;
		CaseInfos_ = _1.CaseInfos_.Clone();
		BookDialogueIds_ = _1.BookDialogueIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BaoQingTianDataSectionNtf Clone()
	{
		return new BaoQingTianDataSectionNtf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BaoQingTianDataSectionNtf);
	}

	[DebuggerNonUserCode]
	public bool Equals(BaoQingTianDataSectionNtf _1)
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
		if (ActivityId != _1.ActivityId)
		{
			return false;
		}
		if (!CaseInfos_.Equals(_1.CaseInfos_))
		{
			return false;
		}
		if (!BookDialogueIds_.Equals(_1.BookDialogueIds_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Version != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteUInt32(Version);
		}
		if (ActivityId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ActivityId);
		}
		CaseInfos_.WriteTo(_1, _repeated_CaseInfos_codec);
		BookDialogueIds_.WriteTo(_1, _repeated_BookDialogueIds_codec);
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
	public void MergeFrom(BaoQingTianDataSectionNtf _1)
	{
		if (_1 != null)
		{
			if (_1.Version != 0)
			{
				Version = _1.Version;
			}
			if (_1.ActivityId != 0)
			{
				ActivityId = _1.ActivityId;
			}
			CaseInfos_.Add(_1.CaseInfos_);
			BookDialogueIds_.Add(_1.BookDialogueIds_);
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
			case 16u:
				ActivityId = _1.ReadInt32();
				break;
			case 26u:
				CaseInfos_.AddEntriesFrom(_1, _repeated_CaseInfos_codec);
				break;
			case 32u:
			case 34u:
				BookDialogueIds_.AddEntriesFrom(_1, _repeated_BookDialogueIds_codec);
				break;
			}
		}
	}
}
