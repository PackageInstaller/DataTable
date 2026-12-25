using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataStoreSweepInfo : IMessage<ConfigDataStoreSweepInfo>, IMessage, IEquatable<ConfigDataStoreSweepInfo>, IDeepCloneable<ConfigDataStoreSweepInfo>
{
	private static readonly MessageParser<ConfigDataStoreSweepInfo> _parser = new MessageParser<ConfigDataStoreSweepInfo>(() => new ConfigDataStoreSweepInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int OpenConditionFieldNumber = 3;

	private static readonly FieldCodec<ConditionInfo> _repeated_OpenCondition_codec = FieldCodec.ForMessage(26u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> OpenCondition_ = CommonFields.DefaultConditionInfos;

	public const int GameFunTypeFieldNumber = 4;

	private GameFunctionType GameFunType_;

	public const int UseEnergyFieldNumber = 5;

	private int UseEnergy_;

	public const int DropIdFieldNumber = 6;

	private int DropId_;

	public const int PlayerExpFieldNumber = 7;

	private int PlayerExp_;

	public const int CharExpFieldNumber = 8;

	private int CharExp_;

	public const int NameStrKeyFieldNumber = 9;

	private string NameStrKey_ = "";

	public const int UnlockTipStrKeyFieldNumber = 10;

	private string UnlockTipStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataStoreSweepInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataStoreSweepInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ConditionInfo> OpenCondition => OpenCondition_;

	[DebuggerNonUserCode]
	public GameFunctionType GameFunType
	{
		get
		{
			return GameFunType_;
		}
		set
		{
			GameFunType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int UseEnergy
	{
		get
		{
			return UseEnergy_;
		}
		set
		{
			UseEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DropId
	{
		get
		{
			return DropId_;
		}
		set
		{
			DropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PlayerExp
	{
		get
		{
			return PlayerExp_;
		}
		set
		{
			PlayerExp_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int CharExp
	{
		get
		{
			return CharExp_;
		}
		set
		{
			CharExp_ = value;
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

	public string Name => ConfigDataUtils._0024Shb(NameStrKey);

	[DebuggerNonUserCode]
	public string UnlockTipStrKey
	{
		get
		{
			return UnlockTipStrKey_;
		}
		set
		{
			UnlockTipStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockTip => ConfigDataUtils._0024Shb(UnlockTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataStoreSweepInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreSweepInfo(ConfigDataStoreSweepInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		OpenCondition_ = p1.OpenCondition_.Clone();
		GameFunType_ = p1.GameFunType_;
		UseEnergy_ = p1.UseEnergy_;
		DropId_ = p1.DropId_;
		PlayerExp_ = p1.PlayerExp_;
		CharExp_ = p1.CharExp_;
		NameStrKey_ = p1.NameStrKey_;
		UnlockTipStrKey_ = p1.UnlockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreSweepInfo Clone()
	{
		return new ConfigDataStoreSweepInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataStoreSweepInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStoreSweepInfo p1)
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
		if (!OpenCondition_.Equals(p1.OpenCondition_))
		{
			return false;
		}
		if (GameFunType != p1.GameFunType)
		{
			return false;
		}
		if (UseEnergy != p1.UseEnergy)
		{
			return false;
		}
		if (DropId != p1.DropId)
		{
			return false;
		}
		if (PlayerExp != p1.PlayerExp)
		{
			return false;
		}
		if (CharExp != p1.CharExp)
		{
			return false;
		}
		if (NameStrKey != p1.NameStrKey)
		{
			return false;
		}
		if (UnlockTipStrKey != p1.UnlockTipStrKey)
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
		num ^= OpenCondition_.GetHashCode();
		if (GameFunType != GameFunctionType.GameFunctionType_None)
		{
			num ^= GameFunType.GetHashCode();
		}
		if (UseEnergy != 0)
		{
			num ^= UseEnergy.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (PlayerExp != 0)
		{
			num ^= PlayerExp.GetHashCode();
		}
		if (CharExp != 0)
		{
			num ^= CharExp.GetHashCode();
		}
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (UnlockTipStrKey.Length != 0)
		{
			num ^= UnlockTipStrKey.GetHashCode();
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
		OpenCondition_.WriteTo(p1, _repeated_OpenCondition_codec);
		if (GameFunType != GameFunctionType.GameFunctionType_None)
		{
			p1.WriteRawTag(32);
			p1.WriteEnum((int)GameFunType);
		}
		if (UseEnergy != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(UseEnergy);
		}
		if (DropId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(DropId);
		}
		if (PlayerExp != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			p1.WriteRawTag(64);
			p1.WriteInt32(CharExp);
		}
		if (NameStrKey.Length != 0)
		{
			p1.WriteRawTag(74);
			p1.WriteString(NameStrKey);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(UnlockTipStrKey);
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
		num += OpenCondition_.CalculateSize(_repeated_OpenCondition_codec);
		if (GameFunType != GameFunctionType.GameFunctionType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GameFunType);
		}
		if (UseEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseEnergy);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (PlayerExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerExp);
		}
		if (CharExp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharExp);
		}
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockTipStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataStoreSweepInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(p1.OpenCondition_);
			if (OpenCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				OpenCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			OpenCondition_.Add(p1.OpenCondition_);
		}
		if (p1.GameFunType != GameFunctionType.GameFunctionType_None)
		{
			GameFunType = p1.GameFunType;
		}
		if (p1.UseEnergy != 0)
		{
			UseEnergy = p1.UseEnergy;
		}
		if (p1.DropId != 0)
		{
			DropId = p1.DropId;
		}
		if (p1.PlayerExp != 0)
		{
			PlayerExp = p1.PlayerExp;
		}
		if (p1.CharExp != 0)
		{
			CharExp = p1.CharExp;
		}
		if (p1.NameStrKey.Length != 0)
		{
			NameStrKey = p1.NameStrKey;
		}
		if (p1.UnlockTipStrKey.Length != 0)
		{
			UnlockTipStrKey = p1.UnlockTipStrKey;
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
			case 26u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(p1, _repeated_OpenCondition_codec);
					if (OpenCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						OpenCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					OpenCondition_.AddEntriesFrom(p1, _repeated_OpenCondition_codec);
				}
				break;
			case 32u:
				GameFunType_ = (GameFunctionType)p1.ReadEnum();
				break;
			case 40u:
				UseEnergy = p1.ReadInt32();
				break;
			case 48u:
				DropId = p1.ReadInt32();
				break;
			case 56u:
				PlayerExp = p1.ReadInt32();
				break;
			case 64u:
				CharExp = p1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(p1.ReadString());
				break;
			case 82u:
				UnlockTipStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
