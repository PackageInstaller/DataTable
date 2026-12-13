using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateHandbookChapterInfo : IMessage<ConfigDataTearlessGateHandbookChapterInfo>, IMessage, IEquatable<ConfigDataTearlessGateHandbookChapterInfo>, IDeepCloneable<ConfigDataTearlessGateHandbookChapterInfo>
{
	public List<ConfigDataTearlessGateHandbookSeriesInfo> SeriesConfigs = new List<ConfigDataTearlessGateHandbookSeriesInfo>();

	private static readonly MessageParser<ConfigDataTearlessGateHandbookChapterInfo> _parser = new MessageParser<ConfigDataTearlessGateHandbookChapterInfo>(() => new ConfigDataTearlessGateHandbookChapterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<KeyValueInfo> _repeated_Rewards_codec = FieldCodec.ForMessage(26u, KeyValueInfo.Parser);

	private RepeatedField<KeyValueInfo> Rewards_ = CommonFields.DefaultKeyValueInfos;

	public const int HandbookNameFieldNumber = 4;

	private string HandbookName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateHandbookChapterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateHandbookChapterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<KeyValueInfo> Rewards => Rewards_;

	[DebuggerNonUserCode]
	public string HandbookName
	{
		get
		{
			return HandbookName_;
		}
		set
		{
			HandbookName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookChapterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookChapterInfo(ConfigDataTearlessGateHandbookChapterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Rewards_ = _1.Rewards_.Clone();
		HandbookName_ = _1.HandbookName_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateHandbookChapterInfo Clone()
	{
		return new ConfigDataTearlessGateHandbookChapterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateHandbookChapterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateHandbookChapterInfo _1)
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
		if (!Rewards_.Equals(_1.Rewards_))
		{
			return false;
		}
		if (HandbookName != _1.HandbookName)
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
		num ^= Rewards_.GetHashCode();
		if (HandbookName.Length != 0)
		{
			num ^= HandbookName.GetHashCode();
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
		Rewards_.WriteTo(_1, _repeated_Rewards_codec);
		if (HandbookName.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(HandbookName);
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
		num += Rewards_.CalculateSize(_repeated_Rewards_codec);
		if (HandbookName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HandbookName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateHandbookChapterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Rewards_ == CommonFields.DefaultKeyValueInfos)
		{
			Rewards_ = CommonFields.TempKeyValueInfos;
			Rewards_.Add(_1.Rewards_);
			if (Rewards_.Count != 0)
			{
				CommonFields.TempKeyValueInfos = new RepeatedField<KeyValueInfo>();
			}
			else
			{
				Rewards_ = CommonFields.DefaultKeyValueInfos;
			}
		}
		else
		{
			Rewards_.Add(_1.Rewards_);
		}
		if (_1.HandbookName.Length != 0)
		{
			HandbookName = _1.HandbookName;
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
				if (Rewards_ == CommonFields.DefaultKeyValueInfos)
				{
					Rewards_ = CommonFields.TempKeyValueInfos;
					Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
					if (Rewards_.Count != 0)
					{
						CommonFields.TempKeyValueInfos = new RepeatedField<KeyValueInfo>();
					}
					else
					{
						Rewards_ = CommonFields.DefaultKeyValueInfos;
					}
				}
				else
				{
					Rewards_.AddEntriesFrom(_1, _repeated_Rewards_codec);
				}
				break;
			case 34u:
				HandbookName = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
