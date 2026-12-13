using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProActorSignCultivateInfo : IMessage<ProActorSignCultivateInfo>, IMessage, IEquatable<ProActorSignCultivateInfo>, IDeepCloneable<ProActorSignCultivateInfo>
{
	private static readonly MessageParser<ProActorSignCultivateInfo> _parser = new MessageParser<ProActorSignCultivateInfo>(() => new ProActorSignCultivateInfo());

	private UnknownFieldSet _unknownFields;

	public const int ActorSignFieldNumber = 1;

	private int ActorSign_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int WeaponLevelFieldNumber = 3;

	private int WeaponLevel_;

	public const int WeaponGradeFieldNumber = 4;

	private int WeaponGrade_;

	public const int InnerPowerInfosFieldNumber = 5;

	private static readonly MapField<int, int>.Codec _map_InnerPowerInfos_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 42u);

	private readonly MapField<int, int> InnerPowerInfos_ = new MapField<int, int>();

	public const int EquipInfosFieldNumber = 6;

	private static readonly MapField<int, int>.Codec _map_EquipInfos_codec = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<int, int> EquipInfos_ = new MapField<int, int>();

	public const int StargazingInfosFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_StargazingInfos_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> StargazingInfos_ = new RepeatedField<int>();

	public const int BigStarStepInfosFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_BigStarStepInfos_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> BigStarStepInfos_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProActorSignCultivateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(378);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ActorSign
	{
		get
		{
			return ActorSign_;
		}
		set
		{
			ActorSign_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Level
	{
		get
		{
			return Level_;
		}
		set
		{
			Level_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponLevel
	{
		get
		{
			return WeaponLevel_;
		}
		set
		{
			WeaponLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int WeaponGrade
	{
		get
		{
			return WeaponGrade_;
		}
		set
		{
			WeaponGrade_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, int> InnerPowerInfos => InnerPowerInfos_;

	[DebuggerNonUserCode]
	public MapField<int, int> EquipInfos => EquipInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StargazingInfos => StargazingInfos_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BigStarStepInfos => BigStarStepInfos_;

	[DebuggerNonUserCode]
	public ProActorSignCultivateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProActorSignCultivateInfo(ProActorSignCultivateInfo _1)
		: this()
	{
		ActorSign_ = _1.ActorSign_;
		Level_ = _1.Level_;
		WeaponLevel_ = _1.WeaponLevel_;
		WeaponGrade_ = _1.WeaponGrade_;
		InnerPowerInfos_ = _1.InnerPowerInfos_.Clone();
		EquipInfos_ = _1.EquipInfos_.Clone();
		StargazingInfos_ = _1.StargazingInfos_.Clone();
		BigStarStepInfos_ = _1.BigStarStepInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProActorSignCultivateInfo Clone()
	{
		return new ProActorSignCultivateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProActorSignCultivateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProActorSignCultivateInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ActorSign != _1.ActorSign)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (WeaponLevel != _1.WeaponLevel)
		{
			return false;
		}
		if (WeaponGrade != _1.WeaponGrade)
		{
			return false;
		}
		if (!InnerPowerInfos.Equals(_1.InnerPowerInfos))
		{
			return false;
		}
		if (!EquipInfos.Equals(_1.EquipInfos))
		{
			return false;
		}
		if (!StargazingInfos_.Equals(_1.StargazingInfos_))
		{
			return false;
		}
		if (!BigStarStepInfos_.Equals(_1.BigStarStepInfos_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ActorSign != 0)
		{
			num ^= ActorSign.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (WeaponLevel != 0)
		{
			num ^= WeaponLevel.GetHashCode();
		}
		if (WeaponGrade != 0)
		{
			num ^= WeaponGrade.GetHashCode();
		}
		num ^= InnerPowerInfos.GetHashCode();
		num ^= EquipInfos.GetHashCode();
		num ^= StargazingInfos_.GetHashCode();
		num ^= BigStarStepInfos_.GetHashCode();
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
		if (ActorSign != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(ActorSign);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		if (WeaponLevel != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(WeaponLevel);
		}
		if (WeaponGrade != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(WeaponGrade);
		}
		InnerPowerInfos_.WriteTo(_1, _map_InnerPowerInfos_codec);
		EquipInfos_.WriteTo(_1, _map_EquipInfos_codec);
		StargazingInfos_.WriteTo(_1, _repeated_StargazingInfos_codec);
		BigStarStepInfos_.WriteTo(_1, _repeated_BigStarStepInfos_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ActorSign != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActorSign);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (WeaponLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponLevel);
		}
		if (WeaponGrade != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeaponGrade);
		}
		num += InnerPowerInfos_.CalculateSize(_map_InnerPowerInfos_codec);
		num += EquipInfos_.CalculateSize(_map_EquipInfos_codec);
		num += StargazingInfos_.CalculateSize(_repeated_StargazingInfos_codec);
		num += BigStarStepInfos_.CalculateSize(_repeated_BigStarStepInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProActorSignCultivateInfo _1)
	{
		if (_1 != null)
		{
			if (_1.ActorSign != 0)
			{
				ActorSign = _1.ActorSign;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			if (_1.WeaponLevel != 0)
			{
				WeaponLevel = _1.WeaponLevel;
			}
			if (_1.WeaponGrade != 0)
			{
				WeaponGrade = _1.WeaponGrade;
			}
			InnerPowerInfos_.Add(_1.InnerPowerInfos_);
			EquipInfos_.Add(_1.EquipInfos_);
			StargazingInfos_.Add(_1.StargazingInfos_);
			BigStarStepInfos_.Add(_1.BigStarStepInfos_);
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
				ActorSign = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 24u:
				WeaponLevel = _1.ReadInt32();
				break;
			case 32u:
				WeaponGrade = _1.ReadInt32();
				break;
			case 42u:
				InnerPowerInfos_.AddEntriesFrom(_1, _map_InnerPowerInfos_codec);
				break;
			case 50u:
				EquipInfos_.AddEntriesFrom(_1, _map_EquipInfos_codec);
				break;
			case 56u:
			case 58u:
				StargazingInfos_.AddEntriesFrom(_1, _repeated_StargazingInfos_codec);
				break;
			case 64u:
			case 66u:
				BigStarStepInfos_.AddEntriesFrom(_1, _repeated_BigStarStepInfos_codec);
				break;
			}
		}
	}
}
