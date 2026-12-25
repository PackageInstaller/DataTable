using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProGDTribulationSPCharInfo : IMessage<ProGDTribulationSPCharInfo>, IMessage, IEquatable<ProGDTribulationSPCharInfo>, IDeepCloneable<ProGDTribulationSPCharInfo>
{
	private static readonly MessageParser<ProGDTribulationSPCharInfo> _parser = new MessageParser<ProGDTribulationSPCharInfo>(() => new ProGDTribulationSPCharInfo());

	private UnknownFieldSet _unknownFields;

	public const int CharIdFieldNumber = 1;

	private int CharId_;

	public const int UpInnerCostsFieldNumber = 2;

	private int UpInnerCosts_;

	public const int Study3CActiveSkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Study3CActiveSkillIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> Study3CActiveSkillIds_ = new RepeatedField<int>();

	public const int Study3CPassiveSkillIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_Study3CPassiveSkillIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> Study3CPassiveSkillIds_ = new RepeatedField<int>();

	public const int TreasureIdEquipedFieldNumber = 5;

	private int TreasureIdEquiped_;

	[DebuggerNonUserCode]
	public static MessageParser<ProGDTribulationSPCharInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => GDTribulationReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UpInnerCosts
	{
		get
		{
			return UpInnerCosts_;
		}
		set
		{
			UpInnerCosts_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Study3CActiveSkillIds => Study3CActiveSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> Study3CPassiveSkillIds => Study3CPassiveSkillIds_;

	[DebuggerNonUserCode]
	public int TreasureIdEquiped
	{
		get
		{
			return TreasureIdEquiped_;
		}
		set
		{
			TreasureIdEquiped_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProGDTribulationSPCharInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProGDTribulationSPCharInfo(ProGDTribulationSPCharInfo p1)
		: this()
	{
		CharId_ = p1.CharId_;
		UpInnerCosts_ = p1.UpInnerCosts_;
		Study3CActiveSkillIds_ = p1.Study3CActiveSkillIds_.Clone();
		Study3CPassiveSkillIds_ = p1.Study3CPassiveSkillIds_.Clone();
		TreasureIdEquiped_ = p1.TreasureIdEquiped_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationSPCharInfo Clone()
	{
		return new ProGDTribulationSPCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProGDTribulationSPCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationSPCharInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (UpInnerCosts != p1.UpInnerCosts)
		{
			return false;
		}
		if (!Study3CActiveSkillIds_.Equals(p1.Study3CActiveSkillIds_))
		{
			return false;
		}
		if (!Study3CPassiveSkillIds_.Equals(p1.Study3CPassiveSkillIds_))
		{
			return false;
		}
		if (TreasureIdEquiped != p1.TreasureIdEquiped)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (UpInnerCosts != 0)
		{
			num ^= UpInnerCosts.GetHashCode();
		}
		num ^= Study3CActiveSkillIds_.GetHashCode();
		num ^= Study3CPassiveSkillIds_.GetHashCode();
		if (TreasureIdEquiped != 0)
		{
			num ^= TreasureIdEquiped.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(CharId);
		}
		if (UpInnerCosts != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(UpInnerCosts);
		}
		Study3CActiveSkillIds_.WriteTo(p1, _repeated_Study3CActiveSkillIds_codec);
		Study3CPassiveSkillIds_.WriteTo(p1, _repeated_Study3CPassiveSkillIds_codec);
		if (TreasureIdEquiped != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(TreasureIdEquiped);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (UpInnerCosts != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UpInnerCosts);
		}
		num += Study3CActiveSkillIds_.CalculateSize(_repeated_Study3CActiveSkillIds_codec);
		num += Study3CPassiveSkillIds_.CalculateSize(_repeated_Study3CPassiveSkillIds_codec);
		if (TreasureIdEquiped != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreasureIdEquiped);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProGDTribulationSPCharInfo p1)
	{
		if (p1 != null)
		{
			if (p1.CharId != 0)
			{
				CharId = p1.CharId;
			}
			if (p1.UpInnerCosts != 0)
			{
				UpInnerCosts = p1.UpInnerCosts;
			}
			Study3CActiveSkillIds_.Add(p1.Study3CActiveSkillIds_);
			Study3CPassiveSkillIds_.Add(p1.Study3CPassiveSkillIds_);
			if (p1.TreasureIdEquiped != 0)
			{
				TreasureIdEquiped = p1.TreasureIdEquiped;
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
				CharId = p1.ReadInt32();
				break;
			case 16u:
				UpInnerCosts = p1.ReadInt32();
				break;
			case 24u:
			case 26u:
				Study3CActiveSkillIds_.AddEntriesFrom(p1, _repeated_Study3CActiveSkillIds_codec);
				break;
			case 32u:
			case 34u:
				Study3CPassiveSkillIds_.AddEntriesFrom(p1, _repeated_Study3CPassiveSkillIds_codec);
				break;
			case 40u:
				TreasureIdEquiped = p1.ReadInt32();
				break;
			}
		}
	}
}
