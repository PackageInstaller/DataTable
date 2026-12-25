using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataMountainPrayEventInfo : IMessage<ConfigDataMountainPrayEventInfo>, IMessage, IEquatable<ConfigDataMountainPrayEventInfo>, IDeepCloneable<ConfigDataMountainPrayEventInfo>
{
	private static readonly MessageParser<ConfigDataMountainPrayEventInfo> _parser = new MessageParser<ConfigDataMountainPrayEventInfo>(() => new ConfigDataMountainPrayEventInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BuffsFieldNumber = 3;

	private static readonly FieldCodec<MountainBuffWithWeight> _repeated_Buffs_codec = FieldCodec.ForMessage(26u, MountainBuffWithWeight.Parser);

	private RepeatedField<MountainBuffWithWeight> Buffs_ = CommonFields.DefaultMountainBuffWithWeights;

	public const int WeightFieldNumber = 4;

	private int Weight_;

	public const int GroupFieldNumber = 5;

	private int Group_;

	public const int ModelIdFieldNumber = 6;

	private int ModelId_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataMountainPrayEventInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataMountainPrayEventInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<MountainBuffWithWeight> Buffs => Buffs_;

	[DebuggerNonUserCode]
	public int Weight
	{
		get
		{
			return Weight_;
		}
		set
		{
			Weight_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Group
	{
		get
		{
			return Group_;
		}
		set
		{
			Group_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int ModelId
	{
		get
		{
			return ModelId_;
		}
		set
		{
			ModelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainPrayEventInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainPrayEventInfo(ConfigDataMountainPrayEventInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Buffs_ = p1.Buffs_.Clone();
		Weight_ = p1.Weight_;
		Group_ = p1.Group_;
		ModelId_ = p1.ModelId_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainPrayEventInfo Clone()
	{
		return new ConfigDataMountainPrayEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataMountainPrayEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainPrayEventInfo p1)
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
		if (!Buffs_.Equals(p1.Buffs_))
		{
			return false;
		}
		if (Weight != p1.Weight)
		{
			return false;
		}
		if (Group != p1.Group)
		{
			return false;
		}
		if (ModelId != p1.ModelId)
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
		num ^= Buffs_.GetHashCode();
		if (Weight != 0)
		{
			num ^= Weight.GetHashCode();
		}
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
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
		Buffs_.WriteTo(p1, _repeated_Buffs_codec);
		if (Weight != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Weight);
		}
		if (Group != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(Group);
		}
		if (ModelId != 0)
		{
			p1.WriteRawTag(48);
			p1.WriteInt32(ModelId);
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
		num += Buffs_.CalculateSize(_repeated_Buffs_codec);
		if (Weight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Weight);
		}
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataMountainPrayEventInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Buffs_ == CommonFields.DefaultMountainBuffWithWeights)
		{
			Buffs_ = CommonFields.TempMountainBuffWithWeights;
			Buffs_.Add(p1.Buffs_);
			if (Buffs_.Count != 0)
			{
				CommonFields.TempMountainBuffWithWeights = new RepeatedField<MountainBuffWithWeight>();
			}
			else
			{
				Buffs_ = CommonFields.DefaultMountainBuffWithWeights;
			}
		}
		else
		{
			Buffs_.Add(p1.Buffs_);
		}
		if (p1.Weight != 0)
		{
			Weight = p1.Weight;
		}
		if (p1.Group != 0)
		{
			Group = p1.Group;
		}
		if (p1.ModelId != 0)
		{
			ModelId = p1.ModelId;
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
			case 26u:
				if (Buffs_ == CommonFields.DefaultMountainBuffWithWeights)
				{
					Buffs_ = CommonFields.TempMountainBuffWithWeights;
					Buffs_.AddEntriesFrom(p1, _repeated_Buffs_codec);
					if (Buffs_.Count != 0)
					{
						CommonFields.TempMountainBuffWithWeights = new RepeatedField<MountainBuffWithWeight>();
					}
					else
					{
						Buffs_ = CommonFields.DefaultMountainBuffWithWeights;
					}
				}
				else
				{
					Buffs_.AddEntriesFrom(p1, _repeated_Buffs_codec);
				}
				break;
			case 32u:
				Weight = p1.ReadInt32();
				break;
			case 40u:
				Group = p1.ReadInt32();
				break;
			case 48u:
				ModelId = p1.ReadInt32();
				break;
			}
		}
	}
}
