using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCampaignRuleInfo : IMessage<ConfigDataCampaignRuleInfo>, IMessage, IEquatable<ConfigDataCampaignRuleInfo>, IDeepCloneable<ConfigDataCampaignRuleInfo>
{
	private static readonly MessageParser<ConfigDataCampaignRuleInfo> _parser = new MessageParser<ConfigDataCampaignRuleInfo>(() => new ConfigDataCampaignRuleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ContainerChapterIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ContainerChapterIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ContainerChapterIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCampaignRuleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCampaignRuleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ContainerChapterIds => ContainerChapterIds_;

	[DebuggerNonUserCode]
	public ConfigDataCampaignRuleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCampaignRuleInfo(ConfigDataCampaignRuleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ContainerChapterIds_ = p1.ContainerChapterIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCampaignRuleInfo Clone()
	{
		return new ConfigDataCampaignRuleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCampaignRuleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCampaignRuleInfo p1)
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
		if (!ContainerChapterIds_.Equals(p1.ContainerChapterIds_))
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
		num ^= ContainerChapterIds_.GetHashCode();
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
		ContainerChapterIds_.WriteTo(p1, _repeated_ContainerChapterIds_codec);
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
		num += ContainerChapterIds_.CalculateSize(_repeated_ContainerChapterIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCampaignRuleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ContainerChapterIds_ == CommonFields.DefaultInts)
		{
			ContainerChapterIds_ = CommonFields.TempInts;
			ContainerChapterIds_.Add(p1.ContainerChapterIds_);
			if (ContainerChapterIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ContainerChapterIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ContainerChapterIds_.Add(p1.ContainerChapterIds_);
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
				if (ContainerChapterIds_ == CommonFields.DefaultInts)
				{
					ContainerChapterIds_ = CommonFields.TempInts;
					ContainerChapterIds_.AddEntriesFrom(p1, _repeated_ContainerChapterIds_codec);
					if (ContainerChapterIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ContainerChapterIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ContainerChapterIds_.AddEntriesFrom(p1, _repeated_ContainerChapterIds_codec);
				}
				break;
			}
		}
	}
}
