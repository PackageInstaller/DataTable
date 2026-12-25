using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class BattleFormationArchiveUpdateReq : IMessage<BattleFormationArchiveUpdateReq>, IMessage, IEquatable<BattleFormationArchiveUpdateReq>, IDeepCloneable<BattleFormationArchiveUpdateReq>
{
	private static readonly MessageParser<BattleFormationArchiveUpdateReq> _parser = new MessageParser<BattleFormationArchiveUpdateReq>(() => new BattleFormationArchiveUpdateReq());

	private UnknownFieldSet _unknownFields;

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

	public const int ReInforceItemsFieldNumber = 1;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceItems_codec = FieldCodec.ForMessage(10u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<BattleFormationArchiveUpdateReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => BattleLevelReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public BattleFormationArchiveUpdateReq()
	{
	}

	[DebuggerNonUserCode]
	public BattleFormationArchiveUpdateReq(BattleFormationArchiveUpdateReq p1)
		: this()
	{
		BattleFormationArchiveType_ = p1.BattleFormationArchiveType_;
		FormationCharIds_ = p1.FormationCharIds_.Clone();
		BattleAssistId_ = p1.BattleAssistId_;
		ForceActionOrderCharIds_ = p1.ForceActionOrderCharIds_.Clone();
		ReInforceItems_ = p1.ReInforceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public BattleFormationArchiveUpdateReq Clone()
	{
		return new BattleFormationArchiveUpdateReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as BattleFormationArchiveUpdateReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(BattleFormationArchiveUpdateReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (BattleFormationArchiveType != p1.BattleFormationArchiveType)
		{
			return false;
		}
		if (!FormationCharIds_.Equals(p1.FormationCharIds_))
		{
			return false;
		}
		if (BattleAssistId != p1.BattleAssistId)
		{
			return false;
		}
		if (!ForceActionOrderCharIds_.Equals(p1.ForceActionOrderCharIds_))
		{
			return false;
		}
		if (!ReInforceItems_.Equals(p1.ReInforceItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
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
	public void WriteTo(CodedOutputStream p1)
	{
		ReInforceItems_.WriteTo(p1, _repeated_ReInforceItems_codec);
		if (BattleFormationArchiveType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleFormationArchiveType);
		}
		FormationCharIds_.WriteTo(p1, _repeated_FormationCharIds_codec);
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(BattleAssistId);
		}
		ForceActionOrderCharIds_.WriteTo(p1, _repeated_ForceActionOrderCharIds_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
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
	public void MergeFrom(BattleFormationArchiveUpdateReq p1)
	{
		if (p1 != null)
		{
			if (p1.BattleFormationArchiveType != 0)
			{
				BattleFormationArchiveType = p1.BattleFormationArchiveType;
			}
			FormationCharIds_.Add(p1.FormationCharIds_);
			if (p1.BattleAssistId != 0)
			{
				BattleAssistId = p1.BattleAssistId;
			}
			ForceActionOrderCharIds_.Add(p1.ForceActionOrderCharIds_);
			ReInforceItems_.Add(p1.ReInforceItems_);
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
			case 10u:
				ReInforceItems_.AddEntriesFrom(p1, _repeated_ReInforceItems_codec);
				break;
			case 16u:
				BattleFormationArchiveType = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				FormationCharIds_.AddEntriesFrom(p1, _repeated_FormationCharIds_codec);
				break;
			case 32u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				ForceActionOrderCharIds_.AddEntriesFrom(p1, _repeated_ForceActionOrderCharIds_codec);
				break;
			}
		}
	}
}
