using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataXiyouRewardEventInfo : IMessage<ConfigDataXiyouRewardEventInfo>, IMessage, IEquatable<ConfigDataXiyouRewardEventInfo>, IDeepCloneable<ConfigDataXiyouRewardEventInfo>
{
	private static readonly MessageParser<ConfigDataXiyouRewardEventInfo> _parser = new MessageParser<ConfigDataXiyouRewardEventInfo>(() => new ConfigDataXiyouRewardEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardItemIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RewardItemIdList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> RewardItemIdList_ = CommonFields.DefaultInts;

	public const int CanGetAllFieldNumber = 4;

	private bool CanGetAll_;

	public const int DescStrKeyFieldNumber = 5;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataXiyouRewardEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataXiyouRewardEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> RewardItemIdList => RewardItemIdList_;

	[DebuggerNonUserCode]
	public bool CanGetAll
	{
		get
		{
			return CanGetAll_;
		}
		set
		{
			CanGetAll_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataXiyouRewardEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRewardEventInfo(ConfigDataXiyouRewardEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RewardItemIdList_ = _1.RewardItemIdList_.Clone();
		CanGetAll_ = _1.CanGetAll_;
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataXiyouRewardEventInfo Clone()
	{
		return new ConfigDataXiyouRewardEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataXiyouRewardEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataXiyouRewardEventInfo _1)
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
		if (!RewardItemIdList_.Equals(_1.RewardItemIdList_))
		{
			return false;
		}
		if (CanGetAll != _1.CanGetAll)
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		num ^= RewardItemIdList_.GetHashCode();
		if (CanGetAll)
		{
			num ^= CanGetAll.GetHashCode();
		}
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		RewardItemIdList_.WriteTo(_1, _repeated_RewardItemIdList_codec);
		if (CanGetAll)
		{
			_1.WriteRawTag(32);
			_1.WriteBool(CanGetAll);
		}
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(DescStrKey);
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
		num += RewardItemIdList_.CalculateSize(_repeated_RewardItemIdList_codec);
		if (CanGetAll)
		{
			num += 2;
		}
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataXiyouRewardEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RewardItemIdList_ == CommonFields.DefaultInts)
		{
			RewardItemIdList_ = CommonFields.TempInts;
			RewardItemIdList_.Add(_1.RewardItemIdList_);
			if (RewardItemIdList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RewardItemIdList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RewardItemIdList_.Add(_1.RewardItemIdList_);
		}
		if (_1.CanGetAll)
		{
			CanGetAll = _1.CanGetAll;
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
			case 26u:
				if (RewardItemIdList_ == CommonFields.DefaultInts)
				{
					RewardItemIdList_ = CommonFields.TempInts;
					RewardItemIdList_.AddEntriesFrom(_1, _repeated_RewardItemIdList_codec);
					if (RewardItemIdList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RewardItemIdList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RewardItemIdList_.AddEntriesFrom(_1, _repeated_RewardItemIdList_codec);
				}
				break;
			case 32u:
				CanGetAll = _1.ReadBool();
				break;
			case 42u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
