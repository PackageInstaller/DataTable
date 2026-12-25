using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataNoviceMissionRewardInfo : IMessage<ConfigDataNoviceMissionRewardInfo>, IMessage, IEquatable<ConfigDataNoviceMissionRewardInfo>, IDeepCloneable<ConfigDataNoviceMissionRewardInfo>
{
	private static readonly MessageParser<ConfigDataNoviceMissionRewardInfo> _parser = new MessageParser<ConfigDataNoviceMissionRewardInfo>(() => new ConfigDataNoviceMissionRewardInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NovicePointsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_NovicePoints_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> NovicePoints_ = CommonFields.DefaultInts;

	public const int DropRewardFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DropReward_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DropReward_ = CommonFields.DefaultInts;

	public const int ExtraPointsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ExtraPoints_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ExtraPoints_ = CommonFields.DefaultInts;

	public const int ExtraRewardsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ExtraRewards_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ExtraRewards_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataNoviceMissionRewardInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataNoviceMissionRewardInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> NovicePoints => NovicePoints_;

	[DebuggerNonUserCode]
	public RepeatedField<int> DropReward => DropReward_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExtraPoints => ExtraPoints_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExtraRewards => ExtraRewards_;

	[DebuggerNonUserCode]
	public ConfigDataNoviceMissionRewardInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceMissionRewardInfo(ConfigDataNoviceMissionRewardInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		NovicePoints_ = p1.NovicePoints_.Clone();
		DropReward_ = p1.DropReward_.Clone();
		ExtraPoints_ = p1.ExtraPoints_.Clone();
		ExtraRewards_ = p1.ExtraRewards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataNoviceMissionRewardInfo Clone()
	{
		return new ConfigDataNoviceMissionRewardInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataNoviceMissionRewardInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataNoviceMissionRewardInfo p1)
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
		if (!NovicePoints_.Equals(p1.NovicePoints_))
		{
			return false;
		}
		if (!DropReward_.Equals(p1.DropReward_))
		{
			return false;
		}
		if (!ExtraPoints_.Equals(p1.ExtraPoints_))
		{
			return false;
		}
		if (!ExtraRewards_.Equals(p1.ExtraRewards_))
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
		num ^= NovicePoints_.GetHashCode();
		num ^= DropReward_.GetHashCode();
		num ^= ExtraPoints_.GetHashCode();
		num ^= ExtraRewards_.GetHashCode();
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
		NovicePoints_.WriteTo(p1, _repeated_NovicePoints_codec);
		DropReward_.WriteTo(p1, _repeated_DropReward_codec);
		ExtraPoints_.WriteTo(p1, _repeated_ExtraPoints_codec);
		ExtraRewards_.WriteTo(p1, _repeated_ExtraRewards_codec);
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
		num += NovicePoints_.CalculateSize(_repeated_NovicePoints_codec);
		num += DropReward_.CalculateSize(_repeated_DropReward_codec);
		num += ExtraPoints_.CalculateSize(_repeated_ExtraPoints_codec);
		num += ExtraRewards_.CalculateSize(_repeated_ExtraRewards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataNoviceMissionRewardInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (NovicePoints_ == CommonFields.DefaultInts)
		{
			NovicePoints_ = CommonFields.TempInts;
			NovicePoints_.Add(p1.NovicePoints_);
			if (NovicePoints_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				NovicePoints_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			NovicePoints_.Add(p1.NovicePoints_);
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
		if (ExtraPoints_ == CommonFields.DefaultInts)
		{
			ExtraPoints_ = CommonFields.TempInts;
			ExtraPoints_.Add(p1.ExtraPoints_);
			if (ExtraPoints_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExtraPoints_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExtraPoints_.Add(p1.ExtraPoints_);
		}
		if (ExtraRewards_ == CommonFields.DefaultInts)
		{
			ExtraRewards_ = CommonFields.TempInts;
			ExtraRewards_.Add(p1.ExtraRewards_);
			if (ExtraRewards_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExtraRewards_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExtraRewards_.Add(p1.ExtraRewards_);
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
				if (NovicePoints_ == CommonFields.DefaultInts)
				{
					NovicePoints_ = CommonFields.TempInts;
					NovicePoints_.AddEntriesFrom(p1, _repeated_NovicePoints_codec);
					if (NovicePoints_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						NovicePoints_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					NovicePoints_.AddEntriesFrom(p1, _repeated_NovicePoints_codec);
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
			case 42u:
				if (ExtraPoints_ == CommonFields.DefaultInts)
				{
					ExtraPoints_ = CommonFields.TempInts;
					ExtraPoints_.AddEntriesFrom(p1, _repeated_ExtraPoints_codec);
					if (ExtraPoints_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExtraPoints_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExtraPoints_.AddEntriesFrom(p1, _repeated_ExtraPoints_codec);
				}
				break;
			case 48u:
			case 50u:
				if (ExtraRewards_ == CommonFields.DefaultInts)
				{
					ExtraRewards_ = CommonFields.TempInts;
					ExtraRewards_.AddEntriesFrom(p1, _repeated_ExtraRewards_codec);
					if (ExtraRewards_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExtraRewards_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExtraRewards_.AddEntriesFrom(p1, _repeated_ExtraRewards_codec);
				}
				break;
			}
		}
	}
}
