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
	public ConfigDataSouShenActiveTaskRewardInfo(ConfigDataSouShenActiveTaskRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActiveNum_ = p1.ActiveNum_;
		Rewards_ = p1.Rewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenActiveTaskRewardInfo Clone()
	{
		return new ConfigDataSouShenActiveTaskRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenActiveTaskRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenActiveTaskRewardInfo p1)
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
		if (ActiveNum != p1.ActiveNum)
		{
			return false;
		}
		if (!Rewards_.Equals(p1.Rewards_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (ActiveNum != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(ActiveNum);
		}
		Rewards_.WriteTo(p1, _repeated_Rewards_codec);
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
	public void MergeFrom(ConfigDataSouShenActiveTaskRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.ActiveNum != 0)
		{
			ActiveNum = p1.ActiveNum;
		}
		if (Rewards_ == CommonFields.DefaultActiveRewardInfos)
		{
			Rewards_ = CommonFields.TempActiveRewardInfos;
			Rewards_.Add(p1.Rewards_);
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
			Rewards_.Add(p1.Rewards_);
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
				ActiveNum = p1.ReadInt32();
				break;
			case 34u:
				if (Rewards_ == CommonFields.DefaultActiveRewardInfos)
				{
					Rewards_ = CommonFields.TempActiveRewardInfos;
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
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
					Rewards_.AddEntriesFrom(p1, _repeated_Rewards_codec);
				}
				break;
			}
		}
	}
}
