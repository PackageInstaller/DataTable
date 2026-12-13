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
	public ConfigDataMountainPrayEventInfo(ConfigDataMountainPrayEventInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Buffs_ = _1.Buffs_.Clone();
		Weight_ = _1.Weight_;
		Group_ = _1.Group_;
		ModelId_ = _1.ModelId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataMountainPrayEventInfo Clone()
	{
		return new ConfigDataMountainPrayEventInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataMountainPrayEventInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataMountainPrayEventInfo _1)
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
		if (!Buffs_.Equals(_1.Buffs_))
		{
			return false;
		}
		if (Weight != _1.Weight)
		{
			return false;
		}
		if (Group != _1.Group)
		{
			return false;
		}
		if (ModelId != _1.ModelId)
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		Buffs_.WriteTo(_1, _repeated_Buffs_codec);
		if (Weight != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Weight);
		}
		if (Group != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(Group);
		}
		if (ModelId != 0)
		{
			_1.WriteRawTag(48);
			_1.WriteInt32(ModelId);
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
	public void MergeFrom(ConfigDataMountainPrayEventInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Buffs_ == CommonFields.DefaultMountainBuffWithWeights)
		{
			Buffs_ = CommonFields.TempMountainBuffWithWeights;
			Buffs_.Add(_1.Buffs_);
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
			Buffs_.Add(_1.Buffs_);
		}
		if (_1.Weight != 0)
		{
			Weight = _1.Weight;
		}
		if (_1.Group != 0)
		{
			Group = _1.Group;
		}
		if (_1.ModelId != 0)
		{
			ModelId = _1.ModelId;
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
			case 26u:
				if (Buffs_ == CommonFields.DefaultMountainBuffWithWeights)
				{
					Buffs_ = CommonFields.TempMountainBuffWithWeights;
					Buffs_.AddEntriesFrom(_1, _repeated_Buffs_codec);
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
					Buffs_.AddEntriesFrom(_1, _repeated_Buffs_codec);
				}
				break;
			case 32u:
				Weight = _1.ReadInt32();
				break;
			case 40u:
				Group = _1.ReadInt32();
				break;
			case 48u:
				ModelId = _1.ReadInt32();
				break;
			}
		}
	}
}
