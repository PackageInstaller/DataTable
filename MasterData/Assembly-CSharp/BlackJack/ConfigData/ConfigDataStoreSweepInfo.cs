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

	public string Name => ConfigDataUtils._0024MGb(NameStrKey);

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

	public string UnlockTip => ConfigDataUtils._0024MGb(UnlockTipStrKey);

	[DebuggerNonUserCode]
	public ConfigDataStoreSweepInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreSweepInfo(ConfigDataStoreSweepInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		OpenCondition_ = _1.OpenCondition_.Clone();
		GameFunType_ = _1.GameFunType_;
		UseEnergy_ = _1.UseEnergy_;
		DropId_ = _1.DropId_;
		PlayerExp_ = _1.PlayerExp_;
		CharExp_ = _1.CharExp_;
		NameStrKey_ = _1.NameStrKey_;
		UnlockTipStrKey_ = _1.UnlockTipStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataStoreSweepInfo Clone()
	{
		return new ConfigDataStoreSweepInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataStoreSweepInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataStoreSweepInfo _1)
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
		if (!OpenCondition_.Equals(_1.OpenCondition_))
		{
			return false;
		}
		if (GameFunType != _1.GameFunType)
		{
			return false;
		}
		if (UseEnergy != _1.UseEnergy)
		{
			return false;
		}
		if (DropId != _1.DropId)
		{
			return false;
		}
		if (PlayerExp != _1.PlayerExp)
		{
			return false;
		}
		if (CharExp != _1.CharExp)
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (UnlockTipStrKey != _1.UnlockTipStrKey)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		OpenCondition_.WriteTo(_1, _repeated_OpenCondition_codec);
		if (GameFunType != GameFunctionType.GameFunctionType_None)
		{
			_1.WriteRawTag(32);
			_1.WriteEnum((int)GameFunType);
		}
		if (UseEnergy != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(UseEnergy);
		}
		if (DropId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(DropId);
		}
		if (PlayerExp != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(PlayerExp);
		}
		if (CharExp != 0)
		{
			_1.WriteRawTag(64);
			_1.WriteInt32(CharExp);
		}
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(74);
			_1.WriteString(NameStrKey);
		}
		if (UnlockTipStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(UnlockTipStrKey);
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
	public void MergeFrom(ConfigDataStoreSweepInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (OpenCondition_ == CommonFields.DefaultConditionInfos)
		{
			OpenCondition_ = CommonFields.TempConditionInfos;
			OpenCondition_.Add(_1.OpenCondition_);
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
			OpenCondition_.Add(_1.OpenCondition_);
		}
		if (_1.GameFunType != GameFunctionType.GameFunctionType_None)
		{
			GameFunType = _1.GameFunType;
		}
		if (_1.UseEnergy != 0)
		{
			UseEnergy = _1.UseEnergy;
		}
		if (_1.DropId != 0)
		{
			DropId = _1.DropId;
		}
		if (_1.PlayerExp != 0)
		{
			PlayerExp = _1.PlayerExp;
		}
		if (_1.CharExp != 0)
		{
			CharExp = _1.CharExp;
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.UnlockTipStrKey.Length != 0)
		{
			UnlockTipStrKey = _1.UnlockTipStrKey;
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
			case 26u:
				if (OpenCondition_ == CommonFields.DefaultConditionInfos)
				{
					OpenCondition_ = CommonFields.TempConditionInfos;
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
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
					OpenCondition_.AddEntriesFrom(_1, _repeated_OpenCondition_codec);
				}
				break;
			case 32u:
				GameFunType_ = (GameFunctionType)_1.ReadEnum();
				break;
			case 40u:
				UseEnergy = _1.ReadInt32();
				break;
			case 48u:
				DropId = _1.ReadInt32();
				break;
			case 56u:
				PlayerExp = _1.ReadInt32();
				break;
			case 64u:
				CharExp = _1.ReadInt32();
				break;
			case 74u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 82u:
				UnlockTipStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
