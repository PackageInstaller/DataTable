using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCampaignCliqueRuleInfo : IMessage<ConfigDataCampaignCliqueRuleInfo>, IMessage, IEquatable<ConfigDataCampaignCliqueRuleInfo>, IDeepCloneable<ConfigDataCampaignCliqueRuleInfo>
{
	private static readonly MessageParser<ConfigDataCampaignCliqueRuleInfo> _parser = new MessageParser<ConfigDataCampaignCliqueRuleInfo>(() => new ConfigDataCampaignCliqueRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExcludetEventIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ExcludetEventIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ExcludetEventIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCampaignCliqueRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCampaignCliqueRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ExcludetEventIds => ExcludetEventIds_;

	[DebuggerNonUserCode]
	public ConfigDataCampaignCliqueRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampaignCliqueRuleInfo(ConfigDataCampaignCliqueRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExcludetEventIds_ = p1.ExcludetEventIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampaignCliqueRuleInfo Clone()
	{
		return new ConfigDataCampaignCliqueRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCampaignCliqueRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampaignCliqueRuleInfo p1)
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
		if (!ExcludetEventIds_.Equals(p1.ExcludetEventIds_))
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
		num ^= ExcludetEventIds_.GetHashCode();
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
		ExcludetEventIds_.WriteTo(p1, _repeated_ExcludetEventIds_codec);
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
		num += ExcludetEventIds_.CalculateSize(_repeated_ExcludetEventIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCampaignCliqueRuleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ExcludetEventIds_ == CommonFields.DefaultInts)
		{
			ExcludetEventIds_ = CommonFields.TempInts;
			ExcludetEventIds_.Add(p1.ExcludetEventIds_);
			if (ExcludetEventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExcludetEventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExcludetEventIds_.Add(p1.ExcludetEventIds_);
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
				if (ExcludetEventIds_ == CommonFields.DefaultInts)
				{
					ExcludetEventIds_ = CommonFields.TempInts;
					ExcludetEventIds_.AddEntriesFrom(p1, _repeated_ExcludetEventIds_codec);
					if (ExcludetEventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExcludetEventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExcludetEventIds_.AddEntriesFrom(p1, _repeated_ExcludetEventIds_codec);
				}
				break;
			}
		}
	}
}
