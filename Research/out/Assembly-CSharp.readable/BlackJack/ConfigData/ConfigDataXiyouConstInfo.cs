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

	public string Description => ConfigDataUtils._0024Shb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouConstInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouConstInfo(ConfigDataXiyouConstInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		GameRecordMax_ = p1.GameRecordMax_;
		GoldItemId_ = p1.GoldItemId_;
		PackCoinItemId_ = p1.PackCoinItemId_;
		GameConfID_ = p1.GameConfID_;
		DefaultDifficultID_ = p1.DefaultDifficultID_;
		VeteranCondition_ = p1.VeteranCondition_.Clone();
		SelectCardId_ = p1.SelectCardId_;
		DescriptionStrKey_ = p1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouConstInfo Clone()
	{
		return new ConfigDataXiyouConstInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataXiyouConstInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouConstInfo p1)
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
		if (GameRecordMax != p1.GameRecordMax)
		{
			return false;
		}
		if (GoldItemId != p1.GoldItemId)
		{
			return false;
		}
		if (PackCoinItemId != p1.PackCoinItemId)
		{
			return false;
		}
		if (GameConfID != p1.GameConfID)
		{
			return false;
		}
		if (DefaultDifficultID != p1.DefaultDifficultID)
		{
			return false;
		}
		if (!VeteranCondition_.Equals(p1.VeteranCondition_))
		{
			return false;
		}
		if (SelectCardId != p1.SelectCardId)
		{
			return false;
		}
		if (DescriptionStrKey != p1.DescriptionStrKey)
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (GameRecordMax != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(GameRecordMax);
		}
		if (GoldItemId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(GoldItemId);
		}
		if (PackCoinItemId != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(PackCoinItemId);
		}
		if (GameConfID != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(GameConfID);
		}
		if (DefaultDifficultID != 0)
		{
			p1.WriteRawTag(56);
			p1.WriteInt32(DefaultDifficultID);
		}
		VeteranCondition_.WriteTo(p1, _repeated_VeteranCondition_codec);
		if (SelectCardId != 0)
		{
			p1.WriteRawTag(72);
			p1.WriteInt32(SelectCardId);
		}
		if (DescriptionStrKey.Length != 0)
		{
			p1.WriteRawTag(82);
			p1.WriteString(DescriptionStrKey);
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
	public void MergeFrom(ConfigDataXiyouConstInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.GameRecordMax != 0)
		{
			GameRecordMax = p1.GameRecordMax;
		}
		if (p1.GoldItemId != 0)
		{
			GoldItemId = p1.GoldItemId;
		}
		if (p1.PackCoinItemId != 0)
		{
			PackCoinItemId = p1.PackCoinItemId;
		}
		if (p1.GameConfID != 0)
		{
			GameConfID = p1.GameConfID;
		}
		if (p1.DefaultDifficultID != 0)
		{
			DefaultDifficultID = p1.DefaultDifficultID;
		}
		if (VeteranCondition_ == CommonFields.DefaultConditionInfos)
		{
			VeteranCondition_ = CommonFields.TempConditionInfos;
			VeteranCondition_.Add(p1.VeteranCondition_);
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
			VeteranCondition_.Add(p1.VeteranCondition_);
		}
		if (p1.SelectCardId != 0)
		{
			SelectCardId = p1.SelectCardId;
		}
		if (p1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = p1.DescriptionStrKey;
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
				GameRecordMax = p1.ReadInt32();
				break;
			case 32u:
				GoldItemId = p1.ReadInt32();
				break;
			case 40u:
				PackCoinItemId = p1.ReadInt32();
				break;
			case 48u:
				GameConfID = p1.ReadInt32();
				break;
			case 56u:
				DefaultDifficultID = p1.ReadInt32();
				break;
			case 66u:
				if (VeteranCondition_ == CommonFields.DefaultConditionInfos)
				{
					VeteranCondition_ = CommonFields.TempConditionInfos;
					VeteranCondition_.AddEntriesFrom(p1, _repeated_VeteranCondition_codec);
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
					VeteranCondition_.AddEntriesFrom(p1, _repeated_VeteranCondition_codec);
				}
				break;
			case 72u:
				SelectCardId = p1.ReadInt32();
				break;
			case 82u:
				DescriptionStrKey = string.Intern(p1.ReadString());
				break;
			}
		}
	}
}
