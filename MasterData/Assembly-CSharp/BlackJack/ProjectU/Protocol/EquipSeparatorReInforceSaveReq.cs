using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class EquipSeparatorReInforceSaveReq : IMessage<EquipSeparatorReInforceSaveReq>, IMessage, IEquatable<EquipSeparatorReInforceSaveReq>, IDeepCloneable<EquipSeparatorReInforceSaveReq>
{
	private static readonly MessageParser<EquipSeparatorReInforceSaveReq> _parser = new MessageParser<EquipSeparatorReInforceSaveReq>(() => new EquipSeparatorReInforceSaveReq());

	private UnknownFieldSet _unknownFields;

	public const int ESTypeFieldNumber = 1;

	private int ESType_;

	public const int ReInforceItemsFieldNumber = 2;

	private static readonly FieldCodec<ProPlayerTeamBattleFormationReInforceItem> _repeated_ReInforceItems_codec = FieldCodec.ForMessage(18u, ProPlayerTeamBattleFormationReInforceItem.Parser);

	private readonly RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems_ = new RepeatedField<ProPlayerTeamBattleFormationReInforceItem>();

	[DebuggerNonUserCode]
	public static MessageParser<EquipSeparatorReInforceSaveReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => EquipSeparatorReflection.Descriptor.MessageTypes.get_Item(25);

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
	public RepeatedField<ProPlayerTeamBattleFormationReInforceItem> ReInforceItems => ReInforceItems_;

	[DebuggerNonUserCode]
	public EquipSeparatorReInforceSaveReq()
	{
	}

	[DebuggerNonUserCode]
	public EquipSeparatorReInforceSaveReq(EquipSeparatorReInforceSaveReq p1)
		: this()
	{
		ESType_ = p1.ESType_;
		ReInforceItems_ = p1.ReInforceItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public EquipSeparatorReInforceSaveReq Clone()
	{
		return new EquipSeparatorReInforceSaveReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as EquipSeparatorReInforceSaveReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(EquipSeparatorReInforceSaveReq p1)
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
		num += ReInforceItems_.CalculateSize(_repeated_ReInforceItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EquipSeparatorReInforceSaveReq p1)
	{
		if (p1 != null)
		{
			if (p1.ESType != 0)
			{
				ESType = p1.ESType;
			}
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
				ReInforceItems_.AddEntriesFrom(p1, _repeated_ReInforceItems_codec);
				break;
			}
		}
	}
}
