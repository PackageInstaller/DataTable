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
	public ConfigDataTaiWuXiShuaiCatchPointInfo(ConfigDataTaiWuXiShuaiCatchPointInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Weight_ = p1.Weight_;
		ColorWeights_ = p1.ColorWeights_.Clone();
		NormalColorGroupId_ = p1.NormalColorGroupId_;
		NormalPartGroupId_ = p1.NormalPartGroupId_;
		TrueColorGroupId_ = p1.TrueColorGroupId_;
		RareCricketGroupId_ = p1.RareCricketGroupId_;
		CatchPointIcon_ = p1.CatchPointIcon_;
		CatchPointPrefab_ = p1.CatchPointPrefab_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTaiWuXiShuaiCatchPointInfo Clone()
	{
		return new ConfigDataTaiWuXiShuaiCatchPointInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataTaiWuXiShuaiCatchPointInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTaiWuXiShuaiCatchPointInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (!ColorWeights_.Equals(p1.ColorWeights_))
		{
			return false;
		}
		if (NormalColorGroupId != p1.NormalColorGroupId)
		{
			return false;
		}
		if (NormalPartGroupId != p1.NormalPartGroupId)
		{
			return false;
		}
		if (TrueColorGroupId != p1.TrueColorGroupId)
		{
			return false;
		}
		if (RareCricketGroupId != p1.RareCricketGroupId)
		{
			return false;
		}
		if (CatchPointIcon != p1.CatchPointIcon)
		{
			return false;
		}
		if (CatchPointPrefab != p1.CatchPointPrefab)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Weight != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Weight);
		}
		ColorWeights_.WriteTo(p1, _repeated_ColorWeights_codec);
		if (NormalColorGroupId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(NormalColorGroupId);
		}
		if (NormalPartGroupId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(NormalPartGroupId);
		}
		if (TrueColorGroupId != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(TrueColorGroupId);
		}
		if (RareCricketGroupId != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(RareCricketGroupId);
		}
		if (CatchPointIcon.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(CatchPointIcon);
		}
		if (CatchPointPrefab.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(CatchPointPrefab);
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
	public void MergeFrom(ConfigDataTaiWuXiShuaiCatchPointInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (ColorWeights_ == CommonFields.DefaultTaiWuXSColorInfos)
		{
			ColorWeights_ = CommonFields.TempTaiWuXSColorInfos;
			ColorWeights_.Add(p1.ColorWeights_);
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
			ColorWeights_.Add(p1.ColorWeights_);
		}
		if (p1.NormalColorGroupId != 0)
		{
			NormalColorGroupId = p1.NormalColorGroupId;
		}
		if (p1.NormalPartGroupId != 0)
		{
			NormalPartGroupId = p1.NormalPartGroupId;
		}
		if (p1.TrueColorGroupId != 0)
		{
			TrueColorGroupId = p1.TrueColorGroupId;
		}
		if (p1.RareCricketGroupId != 0)
		{
			RareCricketGroupId = p1.RareCricketGroupId;
		}
		if (p1.CatchPointIcon.Length != 0)
		{
			CatchPointIcon = p1.CatchPointIcon;
		}
		if (p1.CatchPointPrefab.Length != 0)
		{
			CatchPointPrefab = p1.CatchPointPrefab;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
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
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				Weight = p1.ReadInt32();
				break;
			case 34u:
				if (ColorWeights_ == CommonFields.DefaultTaiWuXSColorInfos)
				{
					ColorWeights_ = CommonFields.TempTaiWuXSColorInfos;
					ColorWeights_.AddEntriesFrom(p1, _repeated_ColorWeights_codec);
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
					ColorWeights_.AddEntriesFrom(p1, _repeated_ColorWeights_codec);
				}
				break;
			case 40u:
				NormalColorGroupId = p1.ReadInt32();
				break;
			case 48u:
				NormalPartGroupId = p1.ReadInt32();
				break;
			case 56u:
				TrueColorGroupId = p1.ReadInt32();
				break;
			case 64u:
				RareCricketGroupId = p1.ReadInt32();
				break;
			case 74u:
				CatchPointIcon = string.Intern(p1.ReadString());
				break;
			case 82u:
				CatchPointPrefab = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
