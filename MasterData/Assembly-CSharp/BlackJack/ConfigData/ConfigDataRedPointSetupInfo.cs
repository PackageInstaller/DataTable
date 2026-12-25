using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRedPointSetupInfo : IMessage<ConfigDataRedPointSetupInfo>, IMessage, IEquatable<ConfigDataRedPointSetupInfo>, IDeepCloneable<ConfigDataRedPointSetupInfo>
{
	private static readonly MessageParser<ConfigDataRedPointSetupInfo> _parser = new MessageParser<ConfigDataRedPointSetupInfo>(() => new ConfigDataRedPointSetupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ActivityRewardTypesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ActivityRewardTypes_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ActivityRewardTypes_ = CommonFields.DefaultInts;

	public const int LightNotifyIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LightNotifyIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LightNotifyIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRedPointSetupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRedPointSetupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ActivityRewardTypes => ActivityRewardTypes_;

	[DebuggerNonUserCode]
	public RepeatedField<int> LightNotifyIds => LightNotifyIds_;

	[DebuggerNonUserCode]
	public ConfigDataRedPointSetupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRedPointSetupInfo(ConfigDataRedPointSetupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ActivityRewardTypes_ = p1.ActivityRewardTypes_.Clone();
		LightNotifyIds_ = p1.LightNotifyIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRedPointSetupInfo Clone()
	{
		return new ConfigDataRedPointSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRedPointSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRedPointSetupInfo p1)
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
		if (!ActivityRewardTypes_.Equals(p1.ActivityRewardTypes_))
		{
			return false;
		}
		if (!LightNotifyIds_.Equals(p1.LightNotifyIds_))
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
		num ^= ActivityRewardTypes_.GetHashCode();
		num ^= LightNotifyIds_.GetHashCode();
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
		ActivityRewardTypes_.WriteTo(p1, _repeated_ActivityRewardTypes_codec);
		LightNotifyIds_.WriteTo(p1, _repeated_LightNotifyIds_codec);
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
		num += ActivityRewardTypes_.CalculateSize(_repeated_ActivityRewardTypes_codec);
		num += LightNotifyIds_.CalculateSize(_repeated_LightNotifyIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRedPointSetupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ActivityRewardTypes_ == CommonFields.DefaultInts)
		{
			ActivityRewardTypes_ = CommonFields.TempInts;
			ActivityRewardTypes_.Add(p1.ActivityRewardTypes_);
			if (ActivityRewardTypes_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ActivityRewardTypes_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ActivityRewardTypes_.Add(p1.ActivityRewardTypes_);
		}
		if (LightNotifyIds_ == CommonFields.DefaultInts)
		{
			LightNotifyIds_ = CommonFields.TempInts;
			LightNotifyIds_.Add(p1.LightNotifyIds_);
			if (LightNotifyIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LightNotifyIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LightNotifyIds_.Add(p1.LightNotifyIds_);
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
				if (ActivityRewardTypes_ == CommonFields.DefaultInts)
				{
					ActivityRewardTypes_ = CommonFields.TempInts;
					ActivityRewardTypes_.AddEntriesFrom(p1, _repeated_ActivityRewardTypes_codec);
					if (ActivityRewardTypes_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ActivityRewardTypes_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ActivityRewardTypes_.AddEntriesFrom(p1, _repeated_ActivityRewardTypes_codec);
				}
				break;
			case 32u:
			case 34u:
				if (LightNotifyIds_ == CommonFields.DefaultInts)
				{
					LightNotifyIds_ = CommonFields.TempInts;
					LightNotifyIds_.AddEntriesFrom(p1, _repeated_LightNotifyIds_codec);
					if (LightNotifyIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LightNotifyIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LightNotifyIds_.AddEntriesFrom(p1, _repeated_LightNotifyIds_codec);
				}
				break;
			}
		}
	}
}
