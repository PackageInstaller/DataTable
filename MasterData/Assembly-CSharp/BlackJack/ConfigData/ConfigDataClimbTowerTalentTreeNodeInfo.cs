using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerTalentTreeNodeInfo : IMessage<ConfigDataClimbTowerTalentTreeNodeInfo>, IMessage, IEquatable<ConfigDataClimbTowerTalentTreeNodeInfo>, IDeepCloneable<ConfigDataClimbTowerTalentTreeNodeInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerTalentTreeNodeInfo> _parser = new MessageParser<ConfigDataClimbTowerTalentTreeNodeInfo>(() => new ConfigDataClimbTowerTalentTreeNodeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UsedTalentPointsFieldNumber = 3;

	private int UsedTalentPoints_;

	public const int EffectTypeFieldNumber = 4;

	private ClimbTowerTalentType EffectType_;

	public const int TalentIDListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_TalentIDList_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> TalentIDList_ = CommonFields.DefaultInts;

	public const int ImagePathFieldNumber = 6;

	private string ImagePath_ = "";

	public const int NameStrKeyFieldNumber = 7;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerTalentTreeNodeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerTalentTreeNodeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int UsedTalentPoints
	{
		get
		{
			return UsedTalentPoints_;
		}
		set
		{
			UsedTalentPoints_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ClimbTowerTalentType EffectType
	{
		get
		{
			return EffectType_;
		}
		set
		{
			EffectType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> TalentIDList => TalentIDList_;

	[DebuggerNonUserCode]
	public string ImagePath
	{
		get
		{
			return ImagePath_;
		}
		set
		{
			ImagePath_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentTreeNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentTreeNodeInfo(ConfigDataClimbTowerTalentTreeNodeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UsedTalentPoints_ = _1.UsedTalentPoints_;
		EffectType_ = _1.EffectType_;
		TalentIDList_ = _1.TalentIDList_.Clone();
		ImagePath_ = _1.ImagePath_;
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTalentTreeNodeInfo Clone()
	{
		return new ConfigDataClimbTowerTalentTreeNodeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerTalentTreeNodeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTalentTreeNodeInfo _1)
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
		if (UsedTalentPoints != _1.UsedTalentPoints)
		{
			return false;
		}
		if (EffectType != _1.EffectType)
		{
			return false;
		}
		if (!TalentIDList_.Equals(_1.TalentIDList_))
		{
			return false;
		}
		if (ImagePath != _1.ImagePath)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		if (UsedTalentPoints != 0)
		{
			num ^= UsedTalentPoints.GetHashCode();
		}
		if (EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			num ^= EffectType.GetHashCode();
		}
		num ^= TalentIDList_.GetHashCode();
		if (ImagePath.Length != 0)
		{
			num ^= ImagePath.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		if (UsedTalentPoints != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(UsedTalentPoints);
		}
		if (EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)EffectType);
		}
		TalentIDList_.WriteTo(_1, _repeated_TalentIDList_codec);
		if (ImagePath.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(ImagePath);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(NameStrKey);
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
		if (UsedTalentPoints != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedTalentPoints);
		}
		if (EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EffectType);
		}
		num += TalentIDList_.CalculateSize(_repeated_TalentIDList_codec);
		if (ImagePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ImagePath);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerTalentTreeNodeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.UsedTalentPoints != 0)
		{
			UsedTalentPoints = _1.UsedTalentPoints;
		}
		if (_1.EffectType != ClimbTowerTalentType.ClimbTowerTalentType_Unknow)
		{
			EffectType = _1.EffectType;
		}
		if (TalentIDList_ == CommonFields.DefaultInts)
		{
			TalentIDList_ = CommonFields.TempInts;
			TalentIDList_.Add(_1.TalentIDList_);
			if (TalentIDList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				TalentIDList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			TalentIDList_.Add(_1.TalentIDList_);
		}
		if (_1.ImagePath.Length != 0)
		{
			ImagePath = _1.ImagePath;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				UsedTalentPoints = _1.ReadInt32();
				break;
			case 32u:
				EffectType_ = (ClimbTowerTalentType)_1.ReadEnum();
				break;
			case 40u:
			case 42u:
				if (TalentIDList_ == CommonFields.DefaultInts)
				{
					TalentIDList_ = CommonFields.TempInts;
					TalentIDList_.AddEntriesFrom(_1, _repeated_TalentIDList_codec);
					if (TalentIDList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						TalentIDList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					TalentIDList_.AddEntriesFrom(_1, _repeated_TalentIDList_codec);
				}
				break;
			case 50u:
				ImagePath = string.Intern(_1.ReadString());
				break;
			case 58u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
