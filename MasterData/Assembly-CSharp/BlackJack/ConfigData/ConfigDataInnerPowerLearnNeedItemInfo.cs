using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerPowerLearnNeedItemInfo : IMessage<ConfigDataInnerPowerLearnNeedItemInfo>, IMessage, IEquatable<ConfigDataInnerPowerLearnNeedItemInfo>, IDeepCloneable<ConfigDataInnerPowerLearnNeedItemInfo>
{
	public static Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>> CharId2Infos = new Dictionary<int, Dictionary<int, ConfigDataInnerPowerLearnNeedItemInfo>>();

	private static readonly MessageParser<ConfigDataInnerPowerLearnNeedItemInfo> _parser = new MessageParser<ConfigDataInnerPowerLearnNeedItemInfo>(() => new ConfigDataInnerPowerLearnNeedItemInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int NeedCharLevelFieldNumber = 4;

	private int NeedCharLevel_;

	public const int MainNeedItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_MainNeedItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> MainNeedItems_ = CommonFields.DefaultItemInfos;

	public const int Support1NeedItemsFieldNumber = 6;

	private static readonly FieldCodec<ItemInfo> _repeated_Support1NeedItems_codec = FieldCodec.ForMessage(50u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Support1NeedItems_ = CommonFields.DefaultItemInfos;

	public const int Support2NeedItemsFieldNumber = 7;

	private static readonly FieldCodec<ItemInfo> _repeated_Support2NeedItems_codec = FieldCodec.ForMessage(58u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Support2NeedItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerPowerLearnNeedItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerPowerLearnNeedItemInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int NeedCharLevel
	{
		get
		{
			return NeedCharLevel_;
		}
		set
		{
			NeedCharLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> MainNeedItems => MainNeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Support1NeedItems => Support1NeedItems_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Support2NeedItems => Support2NeedItems_;

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerLearnNeedItemInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerLearnNeedItemInfo(ConfigDataInnerPowerLearnNeedItemInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		NeedCharLevel_ = p1.NeedCharLevel_;
		MainNeedItems_ = p1.MainNeedItems_.Clone();
		Support1NeedItems_ = p1.Support1NeedItems_.Clone();
		Support2NeedItems_ = p1.Support2NeedItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerPowerLearnNeedItemInfo Clone()
	{
		return new ConfigDataInnerPowerLearnNeedItemInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataInnerPowerLearnNeedItemInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerPowerLearnNeedItemInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (NeedCharLevel != p1.NeedCharLevel)
		{
			return false;
		}
		if (!MainNeedItems_.Equals(p1.MainNeedItems_))
		{
			return false;
		}
		if (!Support1NeedItems_.Equals(p1.Support1NeedItems_))
		{
			return false;
		}
		if (!Support2NeedItems_.Equals(p1.Support2NeedItems_))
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		if (NeedCharLevel != 0)
		{
			num ^= NeedCharLevel.GetHashCode();
		}
		num ^= MainNeedItems_.GetHashCode();
		num ^= Support1NeedItems_.GetHashCode();
		num ^= Support2NeedItems_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		if (NeedCharLevel != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(NeedCharLevel);
		}
		MainNeedItems_.WriteTo(p1, _repeated_MainNeedItems_codec);
		Support1NeedItems_.WriteTo(p1, _repeated_Support1NeedItems_codec);
		Support2NeedItems_.WriteTo(p1, _repeated_Support2NeedItems_codec);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		if (NeedCharLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NeedCharLevel);
		}
		num += MainNeedItems_.CalculateSize(_repeated_MainNeedItems_codec);
		num += Support1NeedItems_.CalculateSize(_repeated_Support1NeedItems_codec);
		num += Support2NeedItems_.CalculateSize(_repeated_Support2NeedItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerPowerLearnNeedItemInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (p1.NeedCharLevel != 0)
		{
			NeedCharLevel = p1.NeedCharLevel;
		}
		if (MainNeedItems_ == CommonFields.DefaultItemInfos)
		{
			MainNeedItems_ = CommonFields.TempItemInfos;
			MainNeedItems_.Add(p1.MainNeedItems_);
			if (MainNeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				MainNeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			MainNeedItems_.Add(p1.MainNeedItems_);
		}
		if (Support1NeedItems_ == CommonFields.DefaultItemInfos)
		{
			Support1NeedItems_ = CommonFields.TempItemInfos;
			Support1NeedItems_.Add(p1.Support1NeedItems_);
			if (Support1NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Support1NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Support1NeedItems_.Add(p1.Support1NeedItems_);
		}
		if (Support2NeedItems_ == CommonFields.DefaultItemInfos)
		{
			Support2NeedItems_ = CommonFields.TempItemInfos;
			Support2NeedItems_.Add(p1.Support2NeedItems_);
			if (Support2NeedItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Support2NeedItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Support2NeedItems_.Add(p1.Support2NeedItems_);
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
				NeedCharLevel = p1.ReadInt32();
				break;
			case 42u:
				if (MainNeedItems_ == CommonFields.DefaultItemInfos)
				{
					MainNeedItems_ = CommonFields.TempItemInfos;
					MainNeedItems_.AddEntriesFrom(p1, _repeated_MainNeedItems_codec);
					if (MainNeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						MainNeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					MainNeedItems_.AddEntriesFrom(p1, _repeated_MainNeedItems_codec);
				}
				break;
			case 50u:
				if (Support1NeedItems_ == CommonFields.DefaultItemInfos)
				{
					Support1NeedItems_ = CommonFields.TempItemInfos;
					Support1NeedItems_.AddEntriesFrom(p1, _repeated_Support1NeedItems_codec);
					if (Support1NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Support1NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Support1NeedItems_.AddEntriesFrom(p1, _repeated_Support1NeedItems_codec);
				}
				break;
			case 58u:
				if (Support2NeedItems_ == CommonFields.DefaultItemInfos)
				{
					Support2NeedItems_ = CommonFields.TempItemInfos;
					Support2NeedItems_.AddEntriesFrom(p1, _repeated_Support2NeedItems_codec);
					if (Support2NeedItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Support2NeedItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Support2NeedItems_.AddEntriesFrom(p1, _repeated_Support2NeedItems_codec);
				}
				break;
			}
		}
	}
}
