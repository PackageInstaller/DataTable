using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProSBSectHuanShouBattleInstanceInfo : IMessage<ProSBSectHuanShouBattleInstanceInfo>, IMessage, IEquatable<ProSBSectHuanShouBattleInstanceInfo>, IDeepCloneable<ProSBSectHuanShouBattleInstanceInfo>
{
	private static readonly MessageParser<ProSBSectHuanShouBattleInstanceInfo> _parser = new MessageParser<ProSBSectHuanShouBattleInstanceInfo>(() => new ProSBSectHuanShouBattleInstanceInfo());

	private UnknownFieldSet _unknownFields;

	public const int HuanShouIdFieldNumber = 1;

	private int HuanShouId_;

	public const int LevelFieldNumber = 2;

	private int Level_;

	public const int PropertyInfoFieldNumber = 3;

	private static readonly FieldCodec<ProDictionary> _repeated_PropertyInfo_codec = FieldCodec.ForMessage(26u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> PropertyInfo_ = new RepeatedField<ProDictionary>();

	public const int ElementInfoFieldNumber = 4;

	private static readonly FieldCodec<ProDictionary> _repeated_ElementInfo_codec = FieldCodec.ForMessage(34u, ProDictionary.Parser);

	private readonly RepeatedField<ProDictionary> ElementInfo_ = new RepeatedField<ProDictionary>();

	public const int CrystalTermBuffListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_CrystalTermBuffList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> CrystalTermBuffList_ = new RepeatedField<int>();

	public const int CrystalPlateBuffListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_CrystalPlateBuffList_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> CrystalPlateBuffList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<ProSBSectHuanShouBattleInstanceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(345);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int HuanShouId
	{
		get
		{
			return HuanShouId_;
		}
		set
		{
			HuanShouId_ = value;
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
	public RepeatedField<ProDictionary> PropertyInfo => PropertyInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<ProDictionary> ElementInfo => ElementInfo_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CrystalTermBuffList => CrystalTermBuffList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> CrystalPlateBuffList => CrystalPlateBuffList_;

	[DebuggerNonUserCode]
	public ProSBSectHuanShouBattleInstanceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouBattleInstanceInfo(ProSBSectHuanShouBattleInstanceInfo _1)
		: this()
	{
		HuanShouId_ = _1.HuanShouId_;
		Level_ = _1.Level_;
		PropertyInfo_ = _1.PropertyInfo_.Clone();
		ElementInfo_ = _1.ElementInfo_.Clone();
		CrystalTermBuffList_ = _1.CrystalTermBuffList_.Clone();
		CrystalPlateBuffList_ = _1.CrystalPlateBuffList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouBattleInstanceInfo Clone()
	{
		return new ProSBSectHuanShouBattleInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProSBSectHuanShouBattleInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouBattleInstanceInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (HuanShouId != _1.HuanShouId)
		{
			return false;
		}
		if (Level != _1.Level)
		{
			return false;
		}
		if (!PropertyInfo_.Equals(_1.PropertyInfo_))
		{
			return false;
		}
		if (!ElementInfo_.Equals(_1.ElementInfo_))
		{
			return false;
		}
		if (!CrystalTermBuffList_.Equals(_1.CrystalTermBuffList_))
		{
			return false;
		}
		if (!CrystalPlateBuffList_.Equals(_1.CrystalPlateBuffList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HuanShouId != 0)
		{
			num ^= HuanShouId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= PropertyInfo_.GetHashCode();
		num ^= ElementInfo_.GetHashCode();
		num ^= CrystalTermBuffList_.GetHashCode();
		num ^= CrystalPlateBuffList_.GetHashCode();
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
		if (HuanShouId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(HuanShouId);
		}
		if (Level != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(Level);
		}
		PropertyInfo_.WriteTo(_1, _repeated_PropertyInfo_codec);
		ElementInfo_.WriteTo(_1, _repeated_ElementInfo_codec);
		CrystalTermBuffList_.WriteTo(_1, _repeated_CrystalTermBuffList_codec);
		CrystalPlateBuffList_.WriteTo(_1, _repeated_CrystalPlateBuffList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HuanShouId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HuanShouId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += PropertyInfo_.CalculateSize(_repeated_PropertyInfo_codec);
		num += ElementInfo_.CalculateSize(_repeated_ElementInfo_codec);
		num += CrystalTermBuffList_.CalculateSize(_repeated_CrystalTermBuffList_codec);
		num += CrystalPlateBuffList_.CalculateSize(_repeated_CrystalPlateBuffList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProSBSectHuanShouBattleInstanceInfo _1)
	{
		if (_1 != null)
		{
			if (_1.HuanShouId != 0)
			{
				HuanShouId = _1.HuanShouId;
			}
			if (_1.Level != 0)
			{
				Level = _1.Level;
			}
			PropertyInfo_.Add(_1.PropertyInfo_);
			ElementInfo_.Add(_1.ElementInfo_);
			CrystalTermBuffList_.Add(_1.CrystalTermBuffList_);
			CrystalPlateBuffList_.Add(_1.CrystalPlateBuffList_);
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
				HuanShouId = _1.ReadInt32();
				break;
			case 16u:
				Level = _1.ReadInt32();
				break;
			case 26u:
				PropertyInfo_.AddEntriesFrom(_1, _repeated_PropertyInfo_codec);
				break;
			case 34u:
				ElementInfo_.AddEntriesFrom(_1, _repeated_ElementInfo_codec);
				break;
			case 40u:
			case 42u:
				CrystalTermBuffList_.AddEntriesFrom(_1, _repeated_CrystalTermBuffList_codec);
				break;
			case 48u:
			case 50u:
				CrystalPlateBuffList_.AddEntriesFrom(_1, _repeated_CrystalPlateBuffList_codec);
				break;
			}
		}
	}
}
