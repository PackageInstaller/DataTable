using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleFormationArchiveInfo : IMessage<ProBattleFormationArchiveInfo>, IMessage, IEquatable<ProBattleFormationArchiveInfo>, IDeepCloneable<ProBattleFormationArchiveInfo>
{
	private static readonly MessageParser<ProBattleFormationArchiveInfo> _parser = new MessageParser<ProBattleFormationArchiveInfo>(() => new ProBattleFormationArchiveInfo());

	private UnknownFieldSet _unknownFields;

	public const int ArchTypeFieldNumber = 1;

	private int ArchType_;

	public const int FormationCharIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_FormationCharIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> FormationCharIds_ = new RepeatedField<int>();

	public const int BattleAssistIdFieldNumber = 3;

	private int BattleAssistId_;

	public const int ForceActionOrderCharIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ForceActionOrderCharIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> ForceActionOrderCharIds_ = new RepeatedField<int>();

	public const int FormationReInforceItemsFieldNumber = 5;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_FormationReInforceItems_codec = FieldCodec.ForMessage(42u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> FormationReInforceItems_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleFormationArchiveInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(76);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ArchType
	{
		get
		{
			return ArchType_;
		}
		set
		{
			ArchType_ = value;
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
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> FormationReInforceItems => FormationReInforceItems_;

	[DebuggerNonUserCode]
	public ProBattleFormationArchiveInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleFormationArchiveInfo(ProBattleFormationArchiveInfo p1)
		: this()
	{
		ArchType_ = p1.ArchType_;
		FormationCharIds_ = p1.FormationCharIds_.Clone();
		BattleAssistId_ = p1.BattleAssistId_;
		ForceActionOrderCharIds_ = p1.ForceActionOrderCharIds_.Clone();
		FormationReInforceItems_ = p1.FormationReInforceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleFormationArchiveInfo Clone()
	{
		return new ProBattleFormationArchiveInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleFormationArchiveInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleFormationArchiveInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ArchType != p1.ArchType)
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
		if (!FormationReInforceItems_.Equals(p1.FormationReInforceItems_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ArchType != 0)
		{
			num ^= ArchType.GetHashCode();
		}
		num ^= FormationCharIds_.GetHashCode();
		if (BattleAssistId != 0)
		{
			num ^= BattleAssistId.GetHashCode();
		}
		num ^= ForceActionOrderCharIds_.GetHashCode();
		num ^= FormationReInforceItems_.GetHashCode();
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
		if (ArchType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ArchType);
		}
		FormationCharIds_.WriteTo(p1, _repeated_FormationCharIds_codec);
		if (BattleAssistId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(BattleAssistId);
		}
		ForceActionOrderCharIds_.WriteTo(p1, _repeated_ForceActionOrderCharIds_codec);
		FormationReInforceItems_.WriteTo(p1, _repeated_FormationReInforceItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ArchType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ArchType);
		}
		num += FormationCharIds_.CalculateSize(_repeated_FormationCharIds_codec);
		if (BattleAssistId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleAssistId);
		}
		num += ForceActionOrderCharIds_.CalculateSize(_repeated_ForceActionOrderCharIds_codec);
		num += FormationReInforceItems_.CalculateSize(_repeated_FormationReInforceItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleFormationArchiveInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ArchType != 0)
			{
				ArchType = p1.ArchType;
			}
			FormationCharIds_.Add(p1.FormationCharIds_);
			if (p1.BattleAssistId != 0)
			{
				BattleAssistId = p1.BattleAssistId;
			}
			ForceActionOrderCharIds_.Add(p1.ForceActionOrderCharIds_);
			FormationReInforceItems_.Add(p1.FormationReInforceItems_);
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
				ArchType = p1.ReadInt32();
				break;
			case 16u:
			case 18u:
				FormationCharIds_.AddEntriesFrom(p1, _repeated_FormationCharIds_codec);
				break;
			case 24u:
				BattleAssistId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				ForceActionOrderCharIds_.AddEntriesFrom(p1, _repeated_ForceActionOrderCharIds_codec);
				break;
			case 42u:
				FormationReInforceItems_.AddEntriesFrom(p1, _repeated_FormationReInforceItems_codec);
				break;
			}
		}
	}
}
