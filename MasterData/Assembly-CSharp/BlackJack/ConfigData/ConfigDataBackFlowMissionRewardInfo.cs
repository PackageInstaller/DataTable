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
	public ConfigDataBackFlowMissionRewardInfo(ConfigDataBackFlowMissionRewardInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		BackFlowPoints_ = _1.BackFlowPoints_.Clone();
		DropReward_ = _1.DropReward_.Clone();
		BackFlowID_ = _1.BackFlowID_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBackFlowMissionRewardInfo Clone()
	{
		return new ConfigDataBackFlowMissionRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBackFlowMissionRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBackFlowMissionRewardInfo _1)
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
		if (!BackFlowPoints_.Equals(_1.BackFlowPoints_))
		{
			return false;
		}
		if (!DropReward_.Equals(_1.DropReward_))
		{
			return false;
		}
		if (BackFlowID != _1.BackFlowID)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		BackFlowPoints_.WriteTo(_1, _repeated_BackFlowPoints_codec);
		DropReward_.WriteTo(_1, _repeated_DropReward_codec);
		if (BackFlowID != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(BackFlowID);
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
	public void MergeFrom(ConfigDataBackFlowMissionRewardInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (BackFlowPoints_ == CommonFields.DefaultInts)
		{
			BackFlowPoints_ = CommonFields.TempInts;
			BackFlowPoints_.Add(_1.BackFlowPoints_);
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
			BackFlowPoints_.Add(_1.BackFlowPoints_);
		}
		if (DropReward_ == CommonFields.DefaultInts)
		{
			DropReward_ = CommonFields.TempInts;
			DropReward_.Add(_1.DropReward_);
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
			DropReward_.Add(_1.DropReward_);
		}
		if (_1.BackFlowID != 0)
		{
			BackFlowID = _1.BackFlowID;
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
				if (BackFlowPoints_ == CommonFields.DefaultInts)
				{
					BackFlowPoints_ = CommonFields.TempInts;
					BackFlowPoints_.AddEntriesFrom(_1, _repeated_BackFlowPoints_codec);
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
					BackFlowPoints_.AddEntriesFrom(_1, _repeated_BackFlowPoints_codec);
				}
				break;
			case 32u:
			case 34u:
				if (DropReward_ == CommonFields.DefaultInts)
				{
					DropReward_ = CommonFields.TempInts;
					DropReward_.AddEntriesFrom(_1, _repeated_DropReward_codec);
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
					DropReward_.AddEntriesFrom(_1, _repeated_DropReward_codec);
				}
				break;
			case 40u:
				BackFlowID = _1.ReadInt32();
				break;
			}
		}
	}
}
