using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBufRankGroupInfo : IMessage<ConfigDataBufRankGroupInfo>, IMessage, IEquatable<ConfigDataBufRankGroupInfo>, IDeepCloneable<ConfigDataBufRankGroupInfo>
{
	public static bool AllHasInit = false;

	public bool HasInit;

	private static readonly MessageParser<ConfigDataBufRankGroupInfo> _parser = new MessageParser<ConfigDataBufRankGroupInfo>(() => new ConfigDataBufRankGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufRankItemListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_BufRankItemList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> BufRankItemList_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBufRankGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBufRankGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> BufRankItemList => BufRankItemList_;

	[DebuggerNonUserCode]
	public ConfigDataBufRankGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBufRankGroupInfo(ConfigDataBufRankGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		BufRankItemList_ = p1.BufRankItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBufRankGroupInfo Clone()
	{
		return new ConfigDataBufRankGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBufRankGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBufRankGroupInfo p1)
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
		if (!BufRankItemList_.Equals(p1.BufRankItemList_))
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
		num ^= BufRankItemList_.GetHashCode();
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
		BufRankItemList_.WriteTo(p1, _repeated_BufRankItemList_codec);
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
		num += BufRankItemList_.CalculateSize(_repeated_BufRankItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBufRankGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (BufRankItemList_ == CommonFields.DefaultInts)
		{
			BufRankItemList_ = CommonFields.TempInts;
			BufRankItemList_.Add(p1.BufRankItemList_);
			if (BufRankItemList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufRankItemList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufRankItemList_.Add(p1.BufRankItemList_);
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
				if (BufRankItemList_ == CommonFields.DefaultInts)
				{
					BufRankItemList_ = CommonFields.TempInts;
					BufRankItemList_.AddEntriesFrom(p1, _repeated_BufRankItemList_codec);
					if (BufRankItemList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufRankItemList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufRankItemList_.AddEntriesFrom(p1, _repeated_BufRankItemList_codec);
				}
				break;
			}
		}
	}
}
