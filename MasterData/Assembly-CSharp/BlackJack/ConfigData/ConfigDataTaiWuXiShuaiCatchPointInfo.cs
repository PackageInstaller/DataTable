using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTaiWuXiShuaiCatchPointInfo : IMessage<ConfigDataTaiWuXiShuaiCatchPointInfo>, IMessage, IEquatable<ConfigDataTaiWuXiShuaiCatchPointInfo>, IDeepCloneable<ConfigDataTaiWuXiShuaiCatchPointInfo>
{
	private static readonly MessageParser<ConfigDataTaiWuXiShuaiCatchPointInfo> _parser = new MessageParser<ConfigDataTaiWuXiShuaiCatchPointInfo>(() => new ConfigDataTaiWuXiShuaiCatchPointInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WeightFieldNumber = 3;

	private int Weight_;

	public const int ColorWeightsFieldNumber = 4;

	private static readonly FieldCodec<TaiWuXSColorInfo> _repeated_ColorWeights_codec = FieldCodec.ForMessage(34u, TaiWuXSColorInfo.Parser);

	private RepeatedField<TaiWuXSColorInfo> ColorWeights_ = CommonFields.DefaultTaiWuXSColorInfos;

	public const int NormalColorGroupIdFieldNumber = 5;

	private int NormalColorGroupId_;

	public const int NormalPartGroupIdFieldNumber = 6;

	private int NormalPartGroupId_;

	public const int TrueColorGroupIdFieldNumber = 7;

	private int TrueColorGroupId_;

	public const int RareCricketGroupIdFieldNumber = 8;

	private int RareCricketGroupId_;

	public const int CatchPointIconFieldNumber = 9;

	private string CatchPointIcon_ = "";

	public const int CatchPointPrefabFieldNumber = 10;

	private string CatchPointPrefab_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTaiWuXiShuaiCatchPointInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTaiWuXiShuaiCatchPointInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<TaiWuXSColorInfo> ColorWeights => ColorWeights_;

	[DebuggerNonUserCode]
	public int NormalColorGroupId
	{
		get
		{
			return NormalColorGroupId_;
		}
		set
		{
			NormalColorGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NormalPartGroupId
	{
		get
		{
			return NormalPartGroupId_;
		}
		set
		{
			NormalPartGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int TrueColorGroupId
	{
		get
		{
			return TrueColorGroupId_;
		}
		set
		{
			TrueColorGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RareCricketGroupId
	{
		get
		{
			return RareCricketGroupId_;
		}
		set
		{
			RareCricketGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string CatchPointIcon
	{
		get
		{
			return CatchPointIcon_;
		}
		set
		{
			CatchPointIcon_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CatchPointPrefab
	{
		get
		{
			return CatchPointPrefab_;
		}
		set
		{
			CatchPointPrefab_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCatchPointInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCatchPointInfo(ConfigDataTaiWuXiShuaiCatchPointInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Weight_ = _1.Weight_;
		ColorWeights_ = _1.ColorWeights_.Clone();
		NormalColorGroupId_ = _1.NormalColorGroupId_;
		NormalPartGroupId_ = _1.NormalPartGroupId_;
		TrueColorGroupId_ = _1.TrueColorGroupId_;
		RareCricketGroupId_ = _1.RareCricketGroupId_;
		CatchPointIcon_ = _1.CatchPointIcon_;
		CatchPointPrefab_ = _1.CatchPointPrefab_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCatchPointInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiCatchPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTaiWuXiShuaiCatchPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiCatchPointInfo _1)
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
		if (Weight != _1.Weight)
		{
			return false;
		}
		if (!ColorWeights_.Equals(_1.ColorWeights_))
		{
			return false;
		}
		if (NormalColorGroupId != _1.NormalColorGroupId)
		{
			return false;
		}
		if (NormalPartGroupId != _1.NormalPartGroupId)
		{
			return false;
		}
		if (TrueColorGroupId != _1.TrueColorGroupId)
		{
			return false;
		}
		if (RareCricketGroupId != _1.RareCricketGroupId)
		{
			return false;
		}
		if (CatchPointIcon != _1.CatchPointIcon)
		{
			return false;
		}
		if (CatchPointPrefab != _1.CatchPointPrefab)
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
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		num ^= ColorWeights_.GetHashCode();
		if (NormalColorGroupId != 0)
		{
			num ^= NormalColorGroupId.GetHashCode();
		}
		if (NormalPartGroupId != 0)
		{
			num ^= NormalPartGroupId.GetHashCode();
		}
		if (TrueColorGroupId != 0)
		{
			num ^= TrueColorGroupId.GetHashCode();
		}
		if (RareCricketGroupId != 0)
		{
			num ^= RareCricketGroupId.GetHashCode();
		}
		if (CatchPointIcon.Length != 0)
		{
			num ^= CatchPointIcon.GetHashCode();
		}
		if (CatchPointPrefab.Length != 0)
		{
			num ^= CatchPointPrefab.GetHashCode();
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
		if (Weight != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Weight);
		}
		ColorWeights_.WriteTo(_1, _repeated_ColorWeights_codec);
		if (NormalColorGroupId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(NormalColorGroupId);
		}
		if (NormalPartGroupId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(NormalPartGroupId);
		}
		if (TrueColorGroupId != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(TrueColorGroupId);
		}
		if (RareCricketGroupId != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(RareCricketGroupId);
		}
		if (CatchPointIcon.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(CatchPointIcon);
		}
		if (CatchPointPrefab.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(CatchPointPrefab);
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
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		num += ColorWeights_.CalculateSize(_repeated_ColorWeights_codec);
		if (NormalColorGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalColorGroupId);
		}
		if (NormalPartGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NormalPartGroupId);
		}
		if (TrueColorGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrueColorGroupId);
		}
		if (RareCricketGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RareCricketGroupId);
		}
		if (CatchPointIcon.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CatchPointIcon);
		}
		if (CatchPointPrefab.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CatchPointPrefab);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTaiWuXiShuaiCatchPointInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Weight != 0)
		{
			Weight = _1.Weight;
		}
		if (ColorWeights_ == CommonFields.DefaultTaiWuXSColorInfos)
		{
			ColorWeights_ = CommonFields.TempTaiWuXSColorInfos;
			ColorWeights_.Add(_1.ColorWeights_);
			if (ColorWeights_.Count != 0)
			{
				CommonFields.TempTaiWuXSColorInfos = new RepeatedField<TaiWuXSColorInfo>();
			}
			else
			{
				ColorWeights_ = CommonFields.DefaultTaiWuXSColorInfos;
			}
		}
		else
		{
			ColorWeights_.Add(_1.ColorWeights_);
		}
		if (_1.NormalColorGroupId != 0)
		{
			NormalColorGroupId = _1.NormalColorGroupId;
		}
		if (_1.NormalPartGroupId != 0)
		{
			NormalPartGroupId = _1.NormalPartGroupId;
		}
		if (_1.TrueColorGroupId != 0)
		{
			TrueColorGroupId = _1.TrueColorGroupId;
		}
		if (_1.RareCricketGroupId != 0)
		{
			RareCricketGroupId = _1.RareCricketGroupId;
		}
		if (_1.CatchPointIcon.Length != 0)
		{
			CatchPointIcon = _1.CatchPointIcon;
		}
		if (_1.CatchPointPrefab.Length != 0)
		{
			CatchPointPrefab = _1.CatchPointPrefab;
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
				Weight = _1.ReadInt32();
				break;
			case 34u:
				if (ColorWeights_ == CommonFields.DefaultTaiWuXSColorInfos)
				{
					ColorWeights_ = CommonFields.TempTaiWuXSColorInfos;
					ColorWeights_.AddEntriesFrom(_1, _repeated_ColorWeights_codec);
					if (ColorWeights_.Count != 0)
					{
						CommonFields.TempTaiWuXSColorInfos = new RepeatedField<TaiWuXSColorInfo>();
					}
					else
					{
						ColorWeights_ = CommonFields.DefaultTaiWuXSColorInfos;
					}
				}
				else
				{
					ColorWeights_.AddEntriesFrom(_1, _repeated_ColorWeights_codec);
				}
				break;
			case 40u:
				NormalColorGroupId = _1.ReadInt32();
				break;
			case 48u:
				NormalPartGroupId = _1.ReadInt32();
				break;
			case 56u:
				TrueColorGroupId = _1.ReadInt32();
				break;
			case 64u:
				RareCricketGroupId = _1.ReadInt32();
				break;
			case 74u:
				CatchPointIcon = string.Intern(_1.ReadString());
				break;
			case 82u:
				CatchPointPrefab = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
