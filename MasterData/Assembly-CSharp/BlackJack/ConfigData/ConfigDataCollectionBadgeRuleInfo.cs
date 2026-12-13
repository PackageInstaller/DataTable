using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCollectionBadgeRuleInfo : IMessage<ConfigDataCollectionBadgeRuleInfo>, IMessage, IEquatable<ConfigDataCollectionBadgeRuleInfo>, IDeepCloneable<ConfigDataCollectionBadgeRuleInfo>
{
	private static readonly MessageParser<ConfigDataCollectionBadgeRuleInfo> _parser = new MessageParser<ConfigDataCollectionBadgeRuleInfo>(() => new ConfigDataCollectionBadgeRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int MissionTypesFieldNumber = 3;

	private static readonly FieldCodec<MissionType> _repeated_MissionTypes_codec = FieldCodec.ForEnum(26u, (MissionType result) => (int)result, (int result) => (MissionType)result);

	private RepeatedField<MissionType> MissionTypes_ = CommonFields.DefaultMissionTypes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCollectionBadgeRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCollectionBadgeRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<MissionType> MissionTypes => MissionTypes_;

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeRuleInfo(ConfigDataCollectionBadgeRuleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		MissionTypes_ = _1.MissionTypes_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionBadgeRuleInfo Clone()
	{
		return new ConfigDataCollectionBadgeRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCollectionBadgeRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCollectionBadgeRuleInfo _1)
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
		if (!MissionTypes_.Equals(_1.MissionTypes_))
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
		num ^= MissionTypes_.GetHashCode();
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
		MissionTypes_.WriteTo(_1, _repeated_MissionTypes_codec);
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
		num += MissionTypes_.CalculateSize(_repeated_MissionTypes_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCollectionBadgeRuleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (MissionTypes_ == CommonFields.DefaultMissionTypes)
		{
			MissionTypes_ = CommonFields.TempMissionTypes;
			MissionTypes_.Add(_1.MissionTypes_);
			if (MissionTypes_.Count != 0)
			{
				CommonFields.TempMissionTypes = new RepeatedField<MissionType>();
			}
			else
			{
				MissionTypes_ = CommonFields.DefaultMissionTypes;
			}
		}
		else
		{
			MissionTypes_.Add(_1.MissionTypes_);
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
				if (MissionTypes_ == CommonFields.DefaultMissionTypes)
				{
					MissionTypes_ = CommonFields.TempMissionTypes;
					MissionTypes_.AddEntriesFrom(_1, _repeated_MissionTypes_codec);
					if (MissionTypes_.Count != 0)
					{
						CommonFields.TempMissionTypes = new RepeatedField<MissionType>();
					}
					else
					{
						MissionTypes_ = CommonFields.DefaultMissionTypes;
					}
				}
				else
				{
					MissionTypes_.AddEntriesFrom(_1, _repeated_MissionTypes_codec);
				}
				break;
			}
		}
	}
}
