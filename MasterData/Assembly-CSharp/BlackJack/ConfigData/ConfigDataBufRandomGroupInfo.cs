using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBufRandomGroupInfo : IMessage<ConfigDataBufRandomGroupInfo>, IMessage, IEquatable<ConfigDataBufRandomGroupInfo>, IDeepCloneable<ConfigDataBufRandomGroupInfo>
{
	private static readonly MessageParser<ConfigDataBufRandomGroupInfo> _parser = new MessageParser<ConfigDataBufRandomGroupInfo>(() => new ConfigDataBufRandomGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufRandomItemListFieldNumber = 3;

	private static readonly FieldCodec<BufRandomItem> _repeated_BufRandomItemList_codec = FieldCodec.ForMessage(26u, BufRandomItem.Parser);

	private RepeatedField<BufRandomItem> BufRandomItemList_ = CommonFields.DefaultBufRandomItems;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBufRandomGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBufRandomGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<BufRandomItem> BufRandomItemList => BufRandomItemList_;

	[DebuggerNonUserCode]
	public ConfigDataBufRandomGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBufRandomGroupInfo(ConfigDataBufRandomGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BufRandomItemList_ = p1.BufRandomItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBufRandomGroupInfo Clone()
	{
		return new ConfigDataBufRandomGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBufRandomGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBufRandomGroupInfo p1)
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
		if (!BufRandomItemList_.Equals(p1.BufRandomItemList_))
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
		num ^= BufRandomItemList_.GetHashCode();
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
		BufRandomItemList_.WriteTo(p1, _repeated_BufRandomItemList_codec);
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
		num += BufRandomItemList_.CalculateSize(_repeated_BufRandomItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBufRandomGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BufRandomItemList_ == CommonFields.DefaultBufRandomItems)
		{
			BufRandomItemList_ = CommonFields.TempBufRandomItems;
			BufRandomItemList_.Add(p1.BufRandomItemList_);
			if (BufRandomItemList_.Count != 0)
			{
				CommonFields.TempBufRandomItems = new RepeatedField<BufRandomItem>();
			}
			else
			{
				BufRandomItemList_ = CommonFields.DefaultBufRandomItems;
			}
		}
		else
		{
			BufRandomItemList_.Add(p1.BufRandomItemList_);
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
				if (BufRandomItemList_ == CommonFields.DefaultBufRandomItems)
				{
					BufRandomItemList_ = CommonFields.TempBufRandomItems;
					BufRandomItemList_.AddEntriesFrom(p1, _repeated_BufRandomItemList_codec);
					if (BufRandomItemList_.Count != 0)
					{
						CommonFields.TempBufRandomItems = new RepeatedField<BufRandomItem>();
					}
					else
					{
						BufRandomItemList_ = CommonFields.DefaultBufRandomItems;
					}
				}
				else
				{
					BufRandomItemList_.AddEntriesFrom(p1, _repeated_BufRandomItemList_codec);
				}
				break;
			}
		}
	}
}
