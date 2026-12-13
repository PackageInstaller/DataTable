using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattleFormationArchiveUpdateAck : IMessage<BattleFormationArchiveUpdateAck>, IMessage, IEquatable<BattleFormationArchiveUpdateAck>, IDeepCloneable<BattleFormationArchiveUpdateAck>
{
	private static readonly MessageParser<BattleFormationArchiveUpdateAck> _parser = new MessageParser<BattleFormationArchiveUpdateAck>(() => new BattleFormationArchiveUpdateAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BattleFormationArchiveTypeFieldNumber = 2;

	private int BattleFormationArchiveType_;

	public const int FormationCharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_FormationCharIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> FormationCharIds_ = new RepeatedField<int>();

	public const int BattleAssistIdFieldNumber = 4;

	private int BattleAssistId_;

	public const int ForceActionOrderCharIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ForceActionOrderCharIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> ForceActionOrderCharIds_ = new RepeatedField<int>();

	public const int ReInforceItemsFieldNumber = 6;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceItems_codec = FieldCodec.ForMessage(50u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<BattleFormationArchiveUpdateAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleFormationArchiveType
	{
		get
		{
			return BattleFormationArchiveType_;
		}
		set
		{
			BattleFormationArchiveType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FormationCharIds => FormationCharIds_;

	[DebuggerNonUserCode]
	public int BattleAssistId
	{
		get
		{
			return BattleAssistId_;
		}
		set
		{
			BattleAssistId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> ForceActionOrderCharIds => ForceActionOrderCharIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems => ReInforceItems_;

	[DebuggerNonUserCode]
	public BattleFormationArchiveUpdateAck()
	{
	}

	[DebuggerNonUserCode]
	public BattleFormationArchiveUpdateAck(BattleFormationArchiveUpdateAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BattleFormationArchiveType_ = _1.BattleFormationArchiveType_;
		FormationCharIds_ = _1.FormationCharIds_.Clone();
		BattleAssistId_ = _1.BattleAssistId_;
		ForceActionOrderCharIds_ = _1.ForceActionOrderCharIds_.Clone();
		ReInforceItems_ = _1.ReInforceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleFormationArchiveUpdateAck Clone()
	{
		return new BattleFormationArchiveUpdateAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as BattleFormationArchiveUpdateAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleFormationArchiveUpdateAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (BattleFormationArchiveType != _1.BattleFormationArchiveType)
		{
			return false;
		}
		if (!FormationCharIds_.Equals(_1.FormationCharIds_))
		{
			return false;
		}
		if (BattleAssistId != _1.BattleAssistId)
		{
			return false;
		}
		if (!ForceActionOrderCharIds_.Equals(_1.ForceActionOrderCharIds_))
		{
			return false;
		}
		if (!ReInforceItems_.Equals(_1.ReInforceItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (BattleFormationArchiveType != 0)
		{
			num ^= BattleFormationArchiveType.GetHashCode();
		}
		num ^= FormationCharIds_.GetHashCode();
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= ForceActionOrderCharIds_.GetHashCode();
		num ^= ReInforceItems_.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (BattleFormationArchiveType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleFormationArchiveType);
		}
		FormationCharIds_.WriteTo(_1, _repeated_FormationCharIds_codec);
		if (BattleAssistId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(BattleAssistId);
		}
		ForceActionOrderCharIds_.WriteTo(_1, _repeated_ForceActionOrderCharIds_codec);
		ReInforceItems_.WriteTo(_1, _repeated_ReInforceItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (BattleFormationArchiveType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleFormationArchiveType);
		}
		num += FormationCharIds_.CalculateSize(_repeated_FormationCharIds_codec);
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += ForceActionOrderCharIds_.CalculateSize(_repeated_ForceActionOrderCharIds_codec);
		num += ReInforceItems_.CalculateSize(_repeated_ReInforceItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BattleFormationArchiveUpdateAck _1)
	{
		if (_1 != null)
		{
			if (_1.Result != 0)
			{
				Result = _1.Result;
			}
			if (_1.BattleFormationArchiveType != 0)
			{
				BattleFormationArchiveType = _1.BattleFormationArchiveType;
			}
			FormationCharIds_.Add(_1.FormationCharIds_);
			if (_1.BattleAssistId != 0)
			{
				BattleAssistId = _1.BattleAssistId;
			}
			ForceActionOrderCharIds_.Add(_1.ForceActionOrderCharIds_);
			ReInforceItems_.Add(_1.ReInforceItems_);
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
				Result = _1.ReadInt32();
				break;
			case 16u:
				BattleFormationArchiveType = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				FormationCharIds_.AddEntriesFrom(_1, _repeated_FormationCharIds_codec);
				break;
			case 32u:
				BattleAssistId = _1.ReadInt32();
				break;
			case 40u:
			case 42u:
				ForceActionOrderCharIds_.AddEntriesFrom(_1, _repeated_ForceActionOrderCharIds_codec);
				break;
			case 50u:
				ReInforceItems_.AddEntriesFrom(_1, _repeated_ReInforceItems_codec);
				break;
			}
		}
	}
}
