using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouConstInfo : IMessage<ConfigDataXiyouConstInfo>, IMessage, IEquatable<ConfigDataXiyouConstInfo>, IDeepCloneable<ConfigDataXiyouConstInfo>
{
	private static readonly MessageParser<ConfigDataXiyouConstInfo> _parser = new MessageParser<ConfigDataXiyouConstInfo>(() => new ConfigDataXiyouConstInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int GameRecordMaxFieldNumber = 3;

	private int GameRecordMax_;

	public const int GoldItemIdFieldNumber = 4;

	private int GoldItemId_;

	public const int PackCoinItemIdFieldNumber = 5;

	private int PackCoinItemId_;

	public const int GameConfIDFieldNumber = 6;

	private int GameConfID_;

	public const int DefaultDifficultIDFieldNumber = 7;

	private int DefaultDifficultID_;

	public const int VeteranConditionFieldNumber = 8;

	private static readonly FieldCodec<ConditionInfo> _repeated_VeteranCondition_codec = FieldCodec.ForMessage(66u, ConditionInfo.Parser);

	private RepeatedField<ConditionInfo> VeteranCondition_ = CommonFields.DefaultConditionInfos;

	public const int SelectCardIdFieldNumber = 9;

	private int SelectCardId_;

	public const int DescriptionStrKeyFieldNumber = 10;

	private string DescriptionStrKey_ = "";

	public static ConfigDataXiyouConstInfo ConstValue { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouConstInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouConstInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int GameRecordMax
	{
		get
		{
			return GameRecordMax_;
		}
		set
		{
			GameRecordMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GoldItemId
	{
		get
		{
			return GoldItemId_;
		}
		set
		{
			GoldItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int PackCoinItemId
	{
		get
		{
			return PackCoinItemId_;
		}
		set
		{
			PackCoinItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int GameConfID
	{
		get
		{
			return GameConfID_;
		}
		set
		{
			GameConfID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DefaultDifficultID
	{
		get
		{
			return DefaultDifficultID_;
		}
		set
		{
			DefaultDifficultID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ConditionInfo> VeteranCondition => VeteranCondition_;

	[DebuggerNonUserCode]
	public int SelectCardId
	{
		get
		{
			return SelectCardId_;
		}
		set
		{
			SelectCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024MGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouConstInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouConstInfo(ConfigDataXiyouConstInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		GameRecordMax_ = _1.GameRecordMax_;
		GoldItemId_ = _1.GoldItemId_;
		PackCoinItemId_ = _1.PackCoinItemId_;
		GameConfID_ = _1.GameConfID_;
		DefaultDifficultID_ = _1.DefaultDifficultID_;
		VeteranCondition_ = _1.VeteranCondition_.Clone();
		SelectCardId_ = _1.SelectCardId_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouConstInfo Clone()
	{
		return new ConfigDataXiyouConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouConstInfo _1)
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
		if (GameRecordMax != _1.GameRecordMax)
		{
			return false;
		}
		if (GoldItemId != _1.GoldItemId)
		{
			return false;
		}
		if (PackCoinItemId != _1.PackCoinItemId)
		{
			return false;
		}
		if (GameConfID != _1.GameConfID)
		{
			return false;
		}
		if (DefaultDifficultID != _1.DefaultDifficultID)
		{
			return false;
		}
		if (!VeteranCondition_.Equals(_1.VeteranCondition_))
		{
			return false;
		}
		if (SelectCardId != _1.SelectCardId)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
		if (GameRecordMax != 0)
		{
			num ^= GameRecordMax.GetHashCode();
		}
		if (GoldItemId != 0)
		{
			num ^= GoldItemId.GetHashCode();
		}
		if (PackCoinItemId != 0)
		{
			num ^= PackCoinItemId.GetHashCode();
		}
		if (GameConfID != 0)
		{
			num ^= GameConfID.GetHashCode();
		}
		if (DefaultDifficultID != 0)
		{
			num ^= DefaultDifficultID.GetHashCode();
		}
		num ^= VeteranCondition_.GetHashCode();
		if (SelectCardId != 0)
		{
			num ^= SelectCardId.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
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
		if (GameRecordMax != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(GameRecordMax);
		}
		if (GoldItemId != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(GoldItemId);
		}
		if (PackCoinItemId != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(PackCoinItemId);
		}
		if (GameConfID != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(GameConfID);
		}
		if (DefaultDifficultID != 0)
		{
			_1.WriteRawTag(56);
			_1.WriteInt32(DefaultDifficultID);
		}
		VeteranCondition_.WriteTo(_1, _repeated_VeteranCondition_codec);
		if (SelectCardId != 0)
		{
			_1.WriteRawTag(72);
			_1.WriteInt32(SelectCardId);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(82);
			_1.WriteString(DescriptionStrKey);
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
		if (GameRecordMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameRecordMax);
		}
		if (GoldItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GoldItemId);
		}
		if (PackCoinItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PackCoinItemId);
		}
		if (GameConfID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GameConfID);
		}
		if (DefaultDifficultID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DefaultDifficultID);
		}
		num += VeteranCondition_.CalculateSize(_repeated_VeteranCondition_codec);
		if (SelectCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectCardId);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouConstInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.GameRecordMax != 0)
		{
			GameRecordMax = _1.GameRecordMax;
		}
		if (_1.GoldItemId != 0)
		{
			GoldItemId = _1.GoldItemId;
		}
		if (_1.PackCoinItemId != 0)
		{
			PackCoinItemId = _1.PackCoinItemId;
		}
		if (_1.GameConfID != 0)
		{
			GameConfID = _1.GameConfID;
		}
		if (_1.DefaultDifficultID != 0)
		{
			DefaultDifficultID = _1.DefaultDifficultID;
		}
		if (VeteranCondition_ == CommonFields.DefaultConditionInfos)
		{
			VeteranCondition_ = CommonFields.TempConditionInfos;
			VeteranCondition_.Add(_1.VeteranCondition_);
			if (VeteranCondition_.Count != 0)
			{
				CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
			}
			else
			{
				VeteranCondition_ = CommonFields.DefaultConditionInfos;
			}
		}
		else
		{
			VeteranCondition_.Add(_1.VeteranCondition_);
		}
		if (_1.SelectCardId != 0)
		{
			SelectCardId = _1.SelectCardId;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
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
				GameRecordMax = _1.ReadInt32();
				break;
			case 32u:
				GoldItemId = _1.ReadInt32();
				break;
			case 40u:
				PackCoinItemId = _1.ReadInt32();
				break;
			case 48u:
				GameConfID = _1.ReadInt32();
				break;
			case 56u:
				DefaultDifficultID = _1.ReadInt32();
				break;
			case 66u:
				if (VeteranCondition_ == CommonFields.DefaultConditionInfos)
				{
					VeteranCondition_ = CommonFields.TempConditionInfos;
					VeteranCondition_.AddEntriesFrom(_1, _repeated_VeteranCondition_codec);
					if (VeteranCondition_.Count != 0)
					{
						CommonFields.TempConditionInfos = new RepeatedField<ConditionInfo>();
					}
					else
					{
						VeteranCondition_ = CommonFields.DefaultConditionInfos;
					}
				}
				else
				{
					VeteranCondition_.AddEntriesFrom(_1, _repeated_VeteranCondition_codec);
				}
				break;
			case 72u:
				SelectCardId = _1.ReadInt32();
				break;
			case 82u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
