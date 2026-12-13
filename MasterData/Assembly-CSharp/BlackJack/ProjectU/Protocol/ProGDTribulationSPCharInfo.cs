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
	public ProGDTribulationSPCharInfo(ProGDTribulationSPCharInfo _1)
		: this()
	{
		CharId_ = _1.CharId_;
		UpInnerCosts_ = _1.UpInnerCosts_;
		Study3CActiveSkillIds_ = _1.Study3CActiveSkillIds_.Clone();
		Study3CPassiveSkillIds_ = _1.Study3CPassiveSkillIds_.Clone();
		TreasureIdEquiped_ = _1.TreasureIdEquiped_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProGDTribulationSPCharInfo Clone()
	{
		return new ProGDTribulationSPCharInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProGDTribulationSPCharInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProGDTribulationSPCharInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (CharId != _1.CharId)
		{
			return false;
		}
		if (UpInnerCosts != _1.UpInnerCosts)
		{
			return false;
		}
		if (!Study3CActiveSkillIds_.Equals(_1.Study3CActiveSkillIds_))
		{
			return false;
		}
		if (!Study3CPassiveSkillIds_.Equals(_1.Study3CPassiveSkillIds_))
		{
			return false;
		}
		if (TreasureIdEquiped != _1.TreasureIdEquiped)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (CharId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(CharId);
		}
		if (UpInnerCosts != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(UpInnerCosts);
		}
		Study3CActiveSkillIds_.WriteTo(_1, _repeated_Study3CActiveSkillIds_codec);
		Study3CPassiveSkillIds_.WriteTo(_1, _repeated_Study3CPassiveSkillIds_codec);
		if (TreasureIdEquiped != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(TreasureIdEquiped);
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
	public void MergeFrom(ProGDTribulationSPCharInfo _1)
	{
		if (_1 != null)
		{
			if (_1.CharId != 0)
			{
				CharId = _1.CharId;
			}
			if (_1.UpInnerCosts != 0)
			{
				UpInnerCosts = _1.UpInnerCosts;
			}
			Study3CActiveSkillIds_.Add(_1.Study3CActiveSkillIds_);
			Study3CPassiveSkillIds_.Add(_1.Study3CPassiveSkillIds_);
			if (_1.TreasureIdEquiped != 0)
			{
				TreasureIdEquiped = _1.TreasureIdEquiped;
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
				CharId = _1.ReadInt32();
				break;
			case 16u:
				UpInnerCosts = _1.ReadInt32();
				break;
			case 24u:
			case 26u:
				Study3CActiveSkillIds_.AddEntriesFrom(_1, _repeated_Study3CActiveSkillIds_codec);
				break;
			case 32u:
			case 34u:
				Study3CPassiveSkillIds_.AddEntriesFrom(_1, _repeated_Study3CPassiveSkillIds_codec);
				break;
			case 40u:
				TreasureIdEquiped = _1.ReadInt32();
				break;
			}
		}
	}
}
