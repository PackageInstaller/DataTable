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
	public ProSBSectHuanShouBattleInstanceInfo(ProSBSectHuanShouBattleInstanceInfo p1)
		: this()
	{
		HuanShouId_ = p1.HuanShouId_;
		Level_ = p1.Level_;
		PropertyInfo_ = p1.PropertyInfo_.Clone();
		ElementInfo_ = p1.ElementInfo_.Clone();
		CrystalTermBuffList_ = p1.CrystalTermBuffList_.Clone();
		CrystalPlateBuffList_ = p1.CrystalPlateBuffList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProSBSectHuanShouBattleInstanceInfo Clone()
	{
		return new ProSBSectHuanShouBattleInstanceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProSBSectHuanShouBattleInstanceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProSBSectHuanShouBattleInstanceInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (HuanShouId != p1.HuanShouId)
		{
			return false;
		}
		if (Level != p1.Level)
		{
			return false;
		}
		if (!PropertyInfo_.Equals(p1.PropertyInfo_))
		{
			return false;
		}
		if (!ElementInfo_.Equals(p1.ElementInfo_))
		{
			return false;
		}
		if (!CrystalTermBuffList_.Equals(p1.CrystalTermBuffList_))
		{
			return false;
		}
		if (!CrystalPlateBuffList_.Equals(p1.CrystalPlateBuffList_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (HuanShouId != 0)
		{
			p1.WriteRawTag(8);
			p1.WriteInt32(HuanShouId);
		}
		if (Level != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(Level);
		}
		PropertyInfo_.WriteTo(p1, _repeated_PropertyInfo_codec);
		ElementInfo_.WriteTo(p1, _repeated_ElementInfo_codec);
		CrystalTermBuffList_.WriteTo(p1, _repeated_CrystalTermBuffList_codec);
		CrystalPlateBuffList_.WriteTo(p1, _repeated_CrystalPlateBuffList_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProSBSectHuanShouBattleInstanceInfo p1)
	{
		if (p1 != null)
		{
			if (p1.HuanShouId != 0)
			{
				HuanShouId = p1.HuanShouId;
			}
			if (p1.Level != 0)
			{
				Level = p1.Level;
			}
			PropertyInfo_.Add(p1.PropertyInfo_);
			ElementInfo_.Add(p1.ElementInfo_);
			CrystalTermBuffList_.Add(p1.CrystalTermBuffList_);
			CrystalPlateBuffList_.Add(p1.CrystalPlateBuffList_);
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
				HuanShouId = p1.ReadInt32();
				break;
			case 16u:
				Level = p1.ReadInt32();
				break;
			case 26u:
				PropertyInfo_.AddEntriesFrom(p1, _repeated_PropertyInfo_codec);
				break;
			case 34u:
				ElementInfo_.AddEntriesFrom(p1, _repeated_ElementInfo_codec);
				break;
			case 40u:
			case 42u:
				CrystalTermBuffList_.AddEntriesFrom(p1, _repeated_CrystalTermBuffList_codec);
				break;
			case 48u:
			case 50u:
				CrystalPlateBuffList_.AddEntriesFrom(p1, _repeated_CrystalPlateBuffList_codec);
				break;
			}
		}
	}
}
