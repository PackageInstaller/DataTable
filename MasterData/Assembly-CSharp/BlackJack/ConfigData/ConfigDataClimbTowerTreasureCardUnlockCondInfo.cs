using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataClimbTowerTreasureCardUnlockCondInfo : IMessage<ConfigDataClimbTowerTreasureCardUnlockCondInfo>, IMessage, IEquatable<ConfigDataClimbTowerTreasureCardUnlockCondInfo>, IDeepCloneable<ConfigDataClimbTowerTreasureCardUnlockCondInfo>
{
	private static readonly MessageParser<ConfigDataClimbTowerTreasureCardUnlockCondInfo> _parser = new MessageParser<ConfigDataClimbTowerTreasureCardUnlockCondInfo>(() => new ConfigDataClimbTowerTreasureCardUnlockCondInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int UnlockCondTypeFieldNumber = 3;

	private ClimbTowerTreasureCardUnlockCondType UnlockCondType_;

	public const int P1FieldNumber = 4;

	private int P1_;

	public const int P2FieldNumber = 5;

	private int P2_;

	public const int PList1FieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_PList1_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> PList1_ = CommonFields.DefaultInts;

	public const int UnlockDescriptStrKeyFieldNumber = 7;

	private string UnlockDescriptStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataClimbTowerTreasureCardUnlockCondInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataClimbTowerTreasureCardUnlockCondInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public ClimbTowerTreasureCardUnlockCondType UnlockCondType
	{
		get
		{
			return UnlockCondType_;
		}
		set
		{
			UnlockCondType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P1
	{
		get
		{
			return P1_;
		}
		set
		{
			P1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int P2
	{
		get
		{
			return P2_;
		}
		set
		{
			P2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> PList1 => PList1_;

	[DebuggerNonUserCode]
	public string UnlockDescriptStrKey
	{
		get
		{
			return UnlockDescriptStrKey_;
		}
		set
		{
			UnlockDescriptStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string UnlockDescript => ConfigDataUtils._0024kGb(UnlockDescriptStrKey);

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardUnlockCondInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardUnlockCondInfo(ConfigDataClimbTowerTreasureCardUnlockCondInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		UnlockCondType_ = _1.UnlockCondType_;
		P1_ = _1.P1_;
		P2_ = _1.P2_;
		PList1_ = _1.PList1_.Clone();
		UnlockDescriptStrKey_ = _1.UnlockDescriptStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataClimbTowerTreasureCardUnlockCondInfo Clone()
	{
		return new ConfigDataClimbTowerTreasureCardUnlockCondInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataClimbTowerTreasureCardUnlockCondInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataClimbTowerTreasureCardUnlockCondInfo _1)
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
		if (UnlockCondType != _1.UnlockCondType)
		{
			return false;
		}
		if (P1 != _1.P1)
		{
			return false;
		}
		if (P2 != _1.P2)
		{
			return false;
		}
		if (!PList1_.Equals(_1.PList1_))
		{
			return false;
		}
		if (UnlockDescriptStrKey != _1.UnlockDescriptStrKey)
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
		if (UnlockCondType != ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_None)
		{
			num ^= UnlockCondType.GetHashCode();
		}
		if (P1 != 0)
		{
			num ^= P1.GetHashCode();
		}
		if (P2 != 0)
		{
			num ^= P2.GetHashCode();
		}
		num ^= PList1_.GetHashCode();
		if (UnlockDescriptStrKey.Length != 0)
		{
			num ^= UnlockDescriptStrKey.GetHashCode();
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
		if (UnlockCondType != ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)UnlockCondType);
		}
		if (P1 != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(P1);
		}
		if (P2 != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(P2);
		}
		PList1_.WriteTo(_1, _repeated_PList1_codec);
		if (UnlockDescriptStrKey.Length != 0)
		{
			_1.WriteRawTag(58);
			_1.WriteString(UnlockDescriptStrKey);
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
		if (UnlockCondType != ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UnlockCondType);
		}
		if (P1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P1);
		}
		if (P2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(P2);
		}
		num += PList1_.CalculateSize(_repeated_PList1_codec);
		if (UnlockDescriptStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(UnlockDescriptStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataClimbTowerTreasureCardUnlockCondInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.UnlockCondType != ClimbTowerTreasureCardUnlockCondType.ClimbTowerTreasureCardUnlockCondType_None)
		{
			UnlockCondType = _1.UnlockCondType;
		}
		if (_1.P1 != 0)
		{
			P1 = _1.P1;
		}
		if (_1.P2 != 0)
		{
			P2 = _1.P2;
		}
		if (PList1_ == CommonFields.DefaultInts)
		{
			PList1_ = CommonFields.TempInts;
			PList1_.Add(_1.PList1_);
			if (PList1_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PList1_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PList1_.Add(_1.PList1_);
		}
		if (_1.UnlockDescriptStrKey.Length != 0)
		{
			UnlockDescriptStrKey = _1.UnlockDescriptStrKey;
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
				UnlockCondType_ = (ClimbTowerTreasureCardUnlockCondType)_1.ReadEnum();
				break;
			case 32u:
				P1 = _1.ReadInt32();
				break;
			case 40u:
				P2 = _1.ReadInt32();
				break;
			case 48u:
			case 50u:
				if (PList1_ == CommonFields.DefaultInts)
				{
					PList1_ = CommonFields.TempInts;
					PList1_.AddEntriesFrom(_1, _repeated_PList1_codec);
					if (PList1_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PList1_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PList1_.AddEntriesFrom(_1, _repeated_PList1_codec);
				}
				break;
			case 58u:
				UnlockDescriptStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
