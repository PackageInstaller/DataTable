using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBackFlowMissionRewardInfo : IMessage<ConfigDataBackFlowMissionRewardInfo>, IMessage, IEquatable<ConfigDataBackFlowMissionRewardInfo>, IDeepCloneable<ConfigDataBackFlowMissionRewardInfo>
{
	private static readonly MessageParser<ConfigDataBackFlowMissionRewardInfo> _parser = new MessageParser<ConfigDataBackFlowMissionRewardInfo>(() => new ConfigDataBackFlowMissionRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BackFlowPointsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BackFlowPoints_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BackFlowPoints_ = CommonFields.DefaultInts;

	public const int DropRewardFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DropReward_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DropReward_ = CommonFields.DefaultInts;

	public const int BackFlowIDFieldNumber = 5;

	private int BackFlowID_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBackFlowMissionRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBackFlowMissionRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BackFlowPoints => BackFlowPoints_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DropReward => DropReward_;

	[DebuggerNonUserCode]
	public int BackFlowID
	{
		get
		{
			return BackFlowID_;
		}
		set
		{
			BackFlowID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowMissionRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowMissionRewardInfo(ConfigDataBackFlowMissionRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BackFlowPoints_ = p1.BackFlowPoints_.Clone();
		DropReward_ = p1.DropReward_.Clone();
		BackFlowID_ = p1.BackFlowID_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowMissionRewardInfo Clone()
	{
		return new ConfigDataBackFlowMissionRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBackFlowMissionRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowMissionRewardInfo p1)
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
		if (!BackFlowPoints_.Equals(p1.BackFlowPoints_))
		{
			return false;
		}
		if (!DropReward_.Equals(p1.DropReward_))
		{
			return false;
		}
		if (BackFlowID != p1.BackFlowID)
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
		num ^= BackFlowPoints_.GetHashCode();
		num ^= DropReward_.GetHashCode();
		if (BackFlowID != 0)
		{
			num ^= BackFlowID.GetHashCode();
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
		BackFlowPoints_.WriteTo(p1, _repeated_BackFlowPoints_codec);
		DropReward_.WriteTo(p1, _repeated_DropReward_codec);
		if (BackFlowID != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(BackFlowID);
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
		num += BackFlowPoints_.CalculateSize(_repeated_BackFlowPoints_codec);
		num += DropReward_.CalculateSize(_repeated_DropReward_codec);
		if (BackFlowID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BackFlowID);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBackFlowMissionRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BackFlowPoints_ == CommonFields.DefaultInts)
		{
			BackFlowPoints_ = CommonFields.TempInts;
			BackFlowPoints_.Add(p1.BackFlowPoints_);
			if (BackFlowPoints_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BackFlowPoints_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BackFlowPoints_.Add(p1.BackFlowPoints_);
		}
		if (DropReward_ == CommonFields.DefaultInts)
		{
			DropReward_ = CommonFields.TempInts;
			DropReward_.Add(p1.DropReward_);
			if (DropReward_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DropReward_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DropReward_.Add(p1.DropReward_);
		}
		if (p1.BackFlowID != 0)
		{
			BackFlowID = p1.BackFlowID;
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
			case 26u:
				if (BackFlowPoints_ == CommonFields.DefaultInts)
				{
					BackFlowPoints_ = CommonFields.TempInts;
					BackFlowPoints_.AddEntriesFrom(p1, _repeated_BackFlowPoints_codec);
					if (BackFlowPoints_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BackFlowPoints_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BackFlowPoints_.AddEntriesFrom(p1, _repeated_BackFlowPoints_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DropReward_ == CommonFields.DefaultInts)
				{
					DropReward_ = CommonFields.TempInts;
					DropReward_.AddEntriesFrom(p1, _repeated_DropReward_codec);
					if (DropReward_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DropReward_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DropReward_.AddEntriesFrom(p1, _repeated_DropReward_codec);
				}
				break;
			case 40u:
				BackFlowID = p1.ReadInt32();
				break;
			}
		}
	}
}
