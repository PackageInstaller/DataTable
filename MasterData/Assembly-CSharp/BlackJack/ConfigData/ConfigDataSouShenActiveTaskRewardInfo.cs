using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenActiveTaskRewardInfo : IMessage<ConfigDataSouShenActiveTaskRewardInfo>, IMessage, IEquatable<ConfigDataSouShenActiveTaskRewardInfo>, IDeepCloneable<ConfigDataSouShenActiveTaskRewardInfo>
{
	private static readonly MessageParser<ConfigDataSouShenActiveTaskRewardInfo> _parser = new MessageParser<ConfigDataSouShenActiveTaskRewardInfo>(() => new ConfigDataSouShenActiveTaskRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActiveNumFieldNumber = 3;

	private int ActiveNum_;

	public const int RewardsFieldNumber = 4;

	private static readonly FieldCodec<ActiveRewardInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(34u, ActiveRewardInfo.Parser);

	private RepeatedField<ActiveRewardInfo> Rewards_ = CommonFields.DefaultActiveRewardInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenActiveTaskRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenActiveTaskRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int ActiveNum
	{
		get
		{
			return ActiveNum_;
		}
		set
		{
			ActiveNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ActiveRewardInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public ConfigDataSouShenActiveTaskRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenActiveTaskRewardInfo(ConfigDataSouShenActiveTaskRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActiveNum_ = _1.ActiveNum_;
		Rewards_ = _1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenActiveTaskRewardInfo Clone()
	{
		return new ConfigDataSouShenActiveTaskRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenActiveTaskRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenActiveTaskRewardInfo _1)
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
		if (ActiveNum != _1.ActiveNum)
		{
			return false;
		}
		if (!Rewards_.Equals(_1.Rewards_))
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
		if (ActiveNum != 0)
		{
			num ^= ActiveNum.GetHashCode();
		}
		num ^= Rewards_.GetHashCode();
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
		if (ActiveNum != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(ActiveNum);
		}
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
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
		if (ActiveNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActiveNum);
		}
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenActiveTaskRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.ActiveNum != 0)
		{
			ActiveNum = _1.ActiveNum;
		}
		if (Rewards_ == CommonFields.DefaultActiveRewardInfos)
		{
			Rewards_ = CommonFields.TempActiveRewardInfos;
			Rewards_.Add(_1.Rewards_);
			if (Rewards_.Count != 0)
			{
				CommonFields.TempActiveRewardInfos = new RepeatedField<ActiveRewardInfo>();
			}
			else
			{
				Rewards_ = CommonFields.DefaultActiveRewardInfos;
			}
		}
		else
		{
			Rewards_.Add(_1.Rewards_);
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
				ActiveNum = _1.ReadInt32();
				break;
			case 34u:
				if (Rewards_ == CommonFields.DefaultActiveRewardInfos)
				{
					Rewards_ = CommonFields.TempActiveRewardInfos;
					Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
					if (Rewards_.Count != 0)
					{
						CommonFields.TempActiveRewardInfos = new RepeatedField<ActiveRewardInfo>();
					}
					else
					{
						Rewards_ = CommonFields.DefaultActiveRewardInfos;
					}
				}
				else
				{
					Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				}
				break;
			}
		}
	}
}
