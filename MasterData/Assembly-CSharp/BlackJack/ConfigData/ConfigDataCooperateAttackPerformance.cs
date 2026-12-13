using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCooperateAttackPerformance : IMessage<ConfigDataCooperateAttackPerformance>, IMessage, IEquatable<ConfigDataCooperateAttackPerformance>, IDeepCloneable<ConfigDataCooperateAttackPerformance>
{
	private static readonly MessageParser<ConfigDataCooperateAttackPerformance> _parser = new MessageParser<ConfigDataCooperateAttackPerformance>(() => new ConfigDataCooperateAttackPerformance());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CooperateTypeFieldNumber = 3;

	private CooperateType CooperateType_;

	public const int DramaBehaviorNameFieldNumber = 4;

	private string DramaBehaviorName_ = "";

	public const int DramaBehviorIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_DramaBehviorIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> DramaBehviorIds_ = CommonFields.DefaultInts;

	public const int OffsetXFieldNumber = 6;

	private int OffsetX_;

	public const int OffsetYFieldNumber = 7;

	private int OffsetY_;

	public const int OffsetZFieldNumber = 8;

	private int OffsetZ_;

	public const int OverrideHitEffectIdFieldNumber = 9;

	private int OverrideHitEffectId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCooperateAttackPerformance> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCooperateAttackPerformanceReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public CooperateType CooperateType
	{
		get
		{
			return CooperateType_;
		}
		set
		{
			CooperateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DramaBehaviorName
	{
		get
		{
			return DramaBehaviorName_;
		}
		set
		{
			DramaBehaviorName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DramaBehviorIds => DramaBehviorIds_;

	[DebuggerNonUserCode]
	public int OffsetX
	{
		get
		{
			return OffsetX_;
		}
		set
		{
			OffsetX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OffsetY
	{
		get
		{
			return OffsetY_;
		}
		set
		{
			OffsetY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OffsetZ
	{
		get
		{
			return OffsetZ_;
		}
		set
		{
			OffsetZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int OverrideHitEffectId
	{
		get
		{
			return OverrideHitEffectId_;
		}
		set
		{
			OverrideHitEffectId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCooperateAttackPerformance()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCooperateAttackPerformance(ConfigDataCooperateAttackPerformance _1)
		: this()
	{
		ID_ = _1.ID_;
		CooperateType_ = _1.CooperateType_;
		DramaBehaviorName_ = _1.DramaBehaviorName_;
		DramaBehviorIds_ = _1.DramaBehviorIds_.Clone();
		OffsetX_ = _1.OffsetX_;
		OffsetY_ = _1.OffsetY_;
		OffsetZ_ = _1.OffsetZ_;
		OverrideHitEffectId_ = _1.OverrideHitEffectId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCooperateAttackPerformance Clone()
	{
		return new ConfigDataCooperateAttackPerformance(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCooperateAttackPerformance);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCooperateAttackPerformance _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (CooperateType != _1.CooperateType)
		{
			return false;
		}
		if (DramaBehaviorName != _1.DramaBehaviorName)
		{
			return false;
		}
		if (!DramaBehviorIds_.Equals(_1.DramaBehviorIds_))
		{
			return false;
		}
		if (OffsetX != _1.OffsetX)
		{
			return false;
		}
		if (OffsetY != _1.OffsetY)
		{
			return false;
		}
		if (OffsetZ != _1.OffsetZ)
		{
			return false;
		}
		if (OverrideHitEffectId != _1.OverrideHitEffectId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (CooperateType != CooperateType.CooperateType_None)
		{
			num ^= CooperateType.GetHashCode();
		}
		if (DramaBehaviorName.Length != 0)
		{
			num ^= DramaBehaviorName.GetHashCode();
		}
		num ^= DramaBehviorIds_.GetHashCode();
		if (OffsetX != 0)
		{
			num ^= OffsetX.GetHashCode();
		}
		if (OffsetY != 0)
		{
			num ^= OffsetY.GetHashCode();
		}
		if (OffsetZ != 0)
		{
			num ^= OffsetZ.GetHashCode();
		}
		if (OverrideHitEffectId != 0)
		{
			num ^= OverrideHitEffectId.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (CooperateType != CooperateType.CooperateType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)CooperateType);
		}
		if (DramaBehaviorName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(DramaBehaviorName);
		}
		DramaBehviorIds_.WriteTo(_1, _repeated_DramaBehviorIds_codec);
		if (OffsetX != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(OffsetX);
		}
		if (OffsetY != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(OffsetY);
		}
		if (OffsetZ != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(OffsetZ);
		}
		if (OverrideHitEffectId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(OverrideHitEffectId);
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
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (CooperateType != CooperateType.CooperateType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CooperateType);
		}
		if (DramaBehaviorName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DramaBehaviorName);
		}
		num += DramaBehviorIds_.CalculateSize(_repeated_DramaBehviorIds_codec);
		if (OffsetX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OffsetX);
		}
		if (OffsetY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OffsetY);
		}
		if (OffsetZ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OffsetZ);
		}
		if (OverrideHitEffectId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OverrideHitEffectId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCooperateAttackPerformance _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.CooperateType != CooperateType.CooperateType_None)
		{
			CooperateType = _1.CooperateType;
		}
		if (_1.DramaBehaviorName.Length != 0)
		{
			DramaBehaviorName = _1.DramaBehaviorName;
		}
		if (DramaBehviorIds_ == CommonFields.DefaultInts)
		{
			DramaBehviorIds_ = CommonFields.TempInts;
			DramaBehviorIds_.Add(_1.DramaBehviorIds_);
			if (DramaBehviorIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DramaBehviorIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DramaBehviorIds_.Add(_1.DramaBehviorIds_);
		}
		if (_1.OffsetX != 0)
		{
			OffsetX = _1.OffsetX;
		}
		if (_1.OffsetY != 0)
		{
			OffsetY = _1.OffsetY;
		}
		if (_1.OffsetZ != 0)
		{
			OffsetZ = _1.OffsetZ;
		}
		if (_1.OverrideHitEffectId != 0)
		{
			OverrideHitEffectId = _1.OverrideHitEffectId;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				CooperateType_ = (CooperateType)_1.ReadEnum();
				break;
			case 34u:
				DramaBehaviorName = string.Intern(_1.ReadString());
				break;
			case 40u:
			case 42u:
				if (DramaBehviorIds_ == CommonFields.DefaultInts)
				{
					DramaBehviorIds_ = CommonFields.TempInts;
					DramaBehviorIds_.AddEntriesFrom(_1, _repeated_DramaBehviorIds_codec);
					if (DramaBehviorIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DramaBehviorIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DramaBehviorIds_.AddEntriesFrom(_1, _repeated_DramaBehviorIds_codec);
				}
				break;
			case 48u:
				OffsetX = _1.ReadInt32();
				break;
			case 56u:
				OffsetY = _1.ReadInt32();
				break;
			case 64u:
				OffsetZ = _1.ReadInt32();
				break;
			case 72u:
				OverrideHitEffectId = _1.ReadInt32();
				break;
			}
		}
	}
}
