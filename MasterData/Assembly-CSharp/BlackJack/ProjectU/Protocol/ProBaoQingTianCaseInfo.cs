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
	public ProBaoQingTianCaseInfo(ProBaoQingTianCaseInfo _1)
		: this()
	{
		Id_ = _1.Id_;
		CaseDescriptIds_ = _1.CaseDescriptIds_.Clone();
		NoteIds_ = _1.NoteIds_.Clone();
		QuestionClueIds_ = _1.QuestionClueIds_.Clone();
		QuestionInfos_ = _1.QuestionInfos_.Clone();
		IsCompletedCourtBattle_ = _1.IsCompletedCourtBattle_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBaoQingTianCaseInfo Clone()
	{
		return new ProBaoQingTianCaseInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBaoQingTianCaseInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBaoQingTianCaseInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (!CaseDescriptIds_.Equals(_1.CaseDescriptIds_))
		{
			return false;
		}
		if (!NoteIds_.Equals(_1.NoteIds_))
		{
			return false;
		}
		if (!QuestionClueIds_.Equals(_1.QuestionClueIds_))
		{
			return false;
		}
		if (!QuestionInfos_.Equals(_1.QuestionInfos_))
		{
			return false;
		}
		if (IsCompletedCourtBattle != _1.IsCompletedCourtBattle)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (Id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Id);
		}
		CaseDescriptIds_.WriteTo(_1, _repeated_CaseDescriptIds_codec);
		NoteIds_.WriteTo(_1, _repeated_NoteIds_codec);
		QuestionClueIds_.WriteTo(_1, _repeated_QuestionClueIds_codec);
		QuestionInfos_.WriteTo(_1, _repeated_QuestionInfos_codec);
		if (IsCompletedCourtBattle)
		{
			_1.WriteRawTag(48);
			_1.WriteBool(IsCompletedCourtBattle);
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
	public void MergeFrom(ProBaoQingTianCaseInfo _1)
	{
		if (_1 != null)
		{
			if (_1.Id != 0)
			{
				Id = _1.Id;
			}
			CaseDescriptIds_.Add(_1.CaseDescriptIds_);
			NoteIds_.Add(_1.NoteIds_);
			QuestionClueIds_.Add(_1.QuestionClueIds_);
			QuestionInfos_.Add(_1.QuestionInfos_);
			if (_1.IsCompletedCourtBattle)
			{
				IsCompletedCourtBattle = _1.IsCompletedCourtBattle;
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
				Id = _1.ReadInt32();
				break;
			case 16u:
			case 18u:
				CaseDescriptIds_.AddEntriesFrom(_1, _repeated_CaseDescriptIds_codec);
				break;
			case 24u:
			case 26u:
				NoteIds_.AddEntriesFrom(_1, _repeated_NoteIds_codec);
				break;
			case 32u:
			case 34u:
				QuestionClueIds_.AddEntriesFrom(_1, _repeated_QuestionClueIds_codec);
				break;
			case 42u:
				QuestionInfos_.AddEntriesFrom(_1, _repeated_QuestionInfos_codec);
				break;
			case 48u:
				IsCompletedCourtBattle = _1.ReadBool();
				break;
			}
		}
	}
}
