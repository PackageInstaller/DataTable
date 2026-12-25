using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProEquipSeparatorEntityInfo : IMessage<ProEquipSeparatorEntityInfo>, IMessage, IEquatable<ProEquipSeparatorEntityInfo>, IDeepCloneable<ProEquipSeparatorEntityInfo>
{
	private static readonly MessageParser<ProEquipSeparatorEntityInfo> _parser = new MessageParser<ProEquipSeparatorEntityInfo>(() => new ProEquipSeparatorEntityInfo());

	private UnknownFieldSet _unknownFields;

	public const int ESTypeFieldNumber = 1;

	private int ESType_;

	public const int AllCharactersFieldNumber = 2;

	private static readonly FieldCodec<ProEquipSeparatorCharacterInfo> _repeated_AllCharacters_codec = FieldCodec.ForMessage(18u, ProEquipSeparatorCharacterInfo.Parser);

	private readonly RepeatedField<ProEquipSeparatorCharacterInfo> AllCharacters_ = new RepeatedField<ProEquipSeparatorCharacterInfo>();

	public const int NewCharacterIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_NewCharacterIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> NewCharacterIds_ = new RepeatedField<int>();

	public const int ReInforceItemsFieldNumber = 4;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceItems_codec = FieldCodec.ForMessage(34u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<ProEquipSeparatorEntityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ESType
	{
		get
		{
			return ESType_;
		}
		set
		{
			ESType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ProEquipSeparatorCharacterInfo> AllCharacters => AllCharacters_;

	[DebuggerNonUserCode]
	public RepeatedField<int> NewCharacterIds => NewCharacterIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems => ReInforceItems_;

	[DebuggerNonUserCode]
	public ProEquipSeparatorEntityInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProEquipSeparatorEntityInfo(ProEquipSeparatorEntityInfo p1)
		: this()
	{
		ESType_ = p1.ESType_;
		AllCharacters_ = p1.AllCharacters_.Clone();
		NewCharacterIds_ = p1.NewCharacterIds_.Clone();
		ReInforceItems_ = p1.ReInforceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProEquipSeparatorEntityInfo Clone()
	{
		return new ProEquipSeparatorEntityInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProEquipSeparatorEntityInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProEquipSeparatorEntityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ESType != p1.ESType)
		{
			return false;
		}
		if (!AllCharacters_.Equals(p1.AllCharacters_))
		{
			return false;
		}
		if (!NewCharacterIds_.Equals(p1.NewCharacterIds_))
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
		if (ESType != 0)
		{
			num ^= ESType.GetHashCode();
		}
		num ^= AllCharacters_.GetHashCode();
		num ^= NewCharacterIds_.GetHashCode();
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
		if (ESType != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(ESType);
		}
		AllCharacters_.WriteTo(p1, _repeated_AllCharacters_codec);
		NewCharacterIds_.WriteTo(p1, _repeated_NewCharacterIds_codec);
		ReInforceItems_.WriteTo(p1, _repeated_ReInforceItems_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ESType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ESType);
		}
		num += AllCharacters_.CalculateSize(_repeated_AllCharacters_codec);
		num += NewCharacterIds_.CalculateSize(_repeated_NewCharacterIds_codec);
		num += ReInforceItems_.CalculateSize(_repeated_ReInforceItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProEquipSeparatorEntityInfo p1)
	{
		if (p1 != null)
		{
			if (p1.ESType != 0)
			{
				ESType = p1.ESType;
			}
			AllCharacters_.Add(p1.AllCharacters_);
			NewCharacterIds_.Add(p1.NewCharacterIds_);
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
			case 8u:
				ESType = p1.ReadInt32();
				break;
			case 18u:
				AllCharacters_.AddEntriesFrom(p1, _repeated_AllCharacters_codec);
				break;
			case 24u:
			case 26u:
				NewCharacterIds_.AddEntriesFrom(p1, _repeated_NewCharacterIds_codec);
				break;
			case 34u:
				ReInforceItems_.AddEntriesFrom(p1, _repeated_ReInforceItems_codec);
				break;
			}
		}
	}
}
