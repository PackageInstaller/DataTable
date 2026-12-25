using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBaoQingTianCaseInfo : IMessage<ProBaoQingTianCaseInfo>, IMessage, IEquatable<ProBaoQingTianCaseInfo>, IDeepCloneable<ProBaoQingTianCaseInfo>
{
	private static readonly MessageParser<ProBaoQingTianCaseInfo> _parser = new MessageParser<ProBaoQingTianCaseInfo>(() => new ProBaoQingTianCaseInfo());

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int Id_;

	public const int CaseDescriptIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_CaseDescriptIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> CaseDescriptIds_ = new RepeatedField<int>();

	public const int NoteIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_NoteIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> NoteIds_ = new RepeatedField<int>();

	public const int QuestionClueIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_QuestionClueIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> QuestionClueIds_ = new RepeatedField<int>();

	public const int QuestionInfosFieldNumber = 5;

	private static readonly FieldCodec<ProBaoQingTianQuestionInfo> _repeated_QuestionInfos_codec = FieldCodec.ForMessage(42u, ProBaoQingTianQuestionInfo.Parser);

	private readonly RepeatedField<ProBaoQingTianQuestionInfo> QuestionInfos_ = new RepeatedField<ProBaoQingTianQuestionInfo>();

	public const int IsCompletedCourtBattleFieldNumber = 6;

	private bool IsCompletedCourtBattle_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBaoQingTianCaseInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(295);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Id
	{
		get
		{
			return Id_;
		}
		set
		{
			Id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> CaseDescriptIds => CaseDescriptIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NoteIds => NoteIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> QuestionClueIds => QuestionClueIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProBaoQingTianQuestionInfo> QuestionInfos => QuestionInfos_;

	[DebuggerNonUserCode]
	public bool IsCompletedCourtBattle
	{
		get
		{
			return IsCompletedCourtBattle_;
		}
		set
		{
			IsCompletedCourtBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBaoQingTianCaseInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBaoQingTianCaseInfo(ProBaoQingTianCaseInfo p1)
		: this()
	{
		Id_ = p1.Id_;
		CaseDescriptIds_ = p1.CaseDescriptIds_.Clone();
		NoteIds_ = p1.NoteIds_.Clone();
		QuestionClueIds_ = p1.QuestionClueIds_.Clone();
		QuestionInfos_ = p1.QuestionInfos_.Clone();
		IsCompletedCourtBattle_ = p1.IsCompletedCourtBattle_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBaoQingTianCaseInfo Clone()
	{
		return new ProBaoQingTianCaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBaoQingTianCaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBaoQingTianCaseInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (!CaseDescriptIds_.Equals(p1.CaseDescriptIds_))
		{
			return false;
		}
		if (!NoteIds_.Equals(p1.NoteIds_))
		{
			return false;
		}
		if (!QuestionClueIds_.Equals(p1.QuestionClueIds_))
		{
			return false;
		}
		if (!QuestionInfos_.Equals(p1.QuestionInfos_))
		{
			return false;
		}
		if (IsCompletedCourtBattle != p1.IsCompletedCourtBattle)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= CaseDescriptIds_.GetHashCode();
		num ^= NoteIds_.GetHashCode();
		num ^= QuestionClueIds_.GetHashCode();
		num ^= QuestionInfos_.GetHashCode();
		if (IsCompletedCourtBattle)
		{
			num ^= IsCompletedCourtBattle.GetHashCode();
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
		if (Id != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(Id);
		}
		CaseDescriptIds_.WriteTo(p1, _repeated_CaseDescriptIds_codec);
		NoteIds_.WriteTo(p1, _repeated_NoteIds_codec);
		QuestionClueIds_.WriteTo(p1, _repeated_QuestionClueIds_codec);
		QuestionInfos_.WriteTo(p1, _repeated_QuestionInfos_codec);
		if (IsCompletedCourtBattle)
		{
			p1.WriteRawTag(48);
			p1.WriteBool(IsCompletedCourtBattle);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += CaseDescriptIds_.CalculateSize(_repeated_CaseDescriptIds_codec);
		num += NoteIds_.CalculateSize(_repeated_NoteIds_codec);
		num += QuestionClueIds_.CalculateSize(_repeated_QuestionClueIds_codec);
		num += QuestionInfos_.CalculateSize(_repeated_QuestionInfos_codec);
		if (IsCompletedCourtBattle)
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
	public void MergeFrom(ProBaoQingTianCaseInfo p1)
	{
		if (p1 != null)
		{
			if (p1.Id != 0)
			{
				Id = p1.Id;
			}
			CaseDescriptIds_.Add(p1.CaseDescriptIds_);
			NoteIds_.Add(p1.NoteIds_);
			QuestionClueIds_.Add(p1.QuestionClueIds_);
			QuestionInfos_.Add(p1.QuestionInfos_);
			if (p1.IsCompletedCourtBattle)
			{
				IsCompletedCourtBattle = p1.IsCompletedCourtBattle;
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
				Id = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CaseDescriptIds_.AddEntriesFrom(p1, _repeated_CaseDescriptIds_codec);
				break;
			case 24u:
			case 26u:
				NoteIds_.AddEntriesFrom(p1, _repeated_NoteIds_codec);
				break;
			case 32u:
			case 34u:
				QuestionClueIds_.AddEntriesFrom(p1, _repeated_QuestionClueIds_codec);
				break;
			case 42u:
				QuestionInfos_.AddEntriesFrom(p1, _repeated_QuestionInfos_codec);
				break;
			case 48u:
				IsCompletedCourtBattle = p1.ReadBool();
				break;
			}
		}
	}
}
