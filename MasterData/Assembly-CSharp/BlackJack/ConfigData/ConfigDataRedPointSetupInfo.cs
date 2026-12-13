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
	public ConfigDataRedPointSetupInfo(ConfigDataRedPointSetupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ActivityRewardTypes_ = _1.ActivityRewardTypes_.Clone();
		LightNotifyIds_ = _1.LightNotifyIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRedPointSetupInfo Clone()
	{
		return new ConfigDataRedPointSetupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataRedPointSetupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRedPointSetupInfo _1)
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
		if (!ActivityRewardTypes_.Equals(_1.ActivityRewardTypes_))
		{
			return false;
		}
		if (!LightNotifyIds_.Equals(_1.LightNotifyIds_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		ActivityRewardTypes_.WriteTo(_1, _repeated_ActivityRewardTypes_codec);
		LightNotifyIds_.WriteTo(_1, _repeated_LightNotifyIds_codec);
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
		num += ActivityRewardTypes_.CalculateSize(_repeated_ActivityRewardTypes_codec);
		num += LightNotifyIds_.CalculateSize(_repeated_LightNotifyIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRedPointSetupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ActivityRewardTypes_ == CommonFields.DefaultInts)
		{
			ActivityRewardTypes_ = CommonFields.TempInts;
			ActivityRewardTypes_.Add(_1.ActivityRewardTypes_);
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
			ActivityRewardTypes_.Add(_1.ActivityRewardTypes_);
		}
		if (LightNotifyIds_ == CommonFields.DefaultInts)
		{
			LightNotifyIds_ = CommonFields.TempInts;
			LightNotifyIds_.Add(_1.LightNotifyIds_);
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
			LightNotifyIds_.Add(_1.LightNotifyIds_);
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
				if (ActivityRewardTypes_ == CommonFields.DefaultInts)
				{
					ActivityRewardTypes_ = CommonFields.TempInts;
					ActivityRewardTypes_.AddEntriesFrom(_1, _repeated_ActivityRewardTypes_codec);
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
					ActivityRewardTypes_.AddEntriesFrom(_1, _repeated_ActivityRewardTypes_codec);
				}
				break;
			case 32u:
			case 34u:
				if (LightNotifyIds_ == CommonFields.DefaultInts)
				{
					LightNotifyIds_ = CommonFields.TempInts;
					LightNotifyIds_.AddEntriesFrom(_1, _repeated_LightNotifyIds_codec);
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
					LightNotifyIds_.AddEntriesFrom(_1, _repeated_LightNotifyIds_codec);
				}
				break;
			}
		}
	}
}
