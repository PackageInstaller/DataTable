using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSelfBuildSectRecycleInfo : IMessage<ConfigDataSelfBuildSectRecycleInfo>, IMessage, IEquatable<ConfigDataSelfBuildSectRecycleInfo>, IDeepCloneable<ConfigDataSelfBuildSectRecycleInfo>
{
	private static readonly MessageParser<ConfigDataSelfBuildSectRecycleInfo> _parser = new MessageParser<ConfigDataSelfBuildSectRecycleInfo>(() => new ConfigDataSelfBuildSectRecycleInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RecycleItemsFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_RecycleItems_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> RecycleItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSelfBuildSectRecycleInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSelfBuildSectRecycleInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> RecycleItems => RecycleItems_;

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRecycleInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRecycleInfo(ConfigDataSelfBuildSectRecycleInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		RecycleItems_ = p1.RecycleItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRecycleInfo Clone()
	{
		return new ConfigDataSelfBuildSectRecycleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSelfBuildSectRecycleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectRecycleInfo p1)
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
		if (!RecycleItems_.Equals(p1.RecycleItems_))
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
		num ^= RecycleItems_.GetHashCode();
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
		RecycleItems_.WriteTo(p1, _repeated_RecycleItems_codec);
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
		num += RecycleItems_.CalculateSize(_repeated_RecycleItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectRecycleInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (RecycleItems_ == CommonFields.DefaultItemInfos)
		{
			RecycleItems_ = CommonFields.TempItemInfos;
			RecycleItems_.Add(p1.RecycleItems_);
			if (RecycleItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				RecycleItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			RecycleItems_.Add(p1.RecycleItems_);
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
				if (RecycleItems_ == CommonFields.DefaultItemInfos)
				{
					RecycleItems_ = CommonFields.TempItemInfos;
					RecycleItems_.AddEntriesFrom(p1, _repeated_RecycleItems_codec);
					if (RecycleItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						RecycleItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					RecycleItems_.AddEntriesFrom(p1, _repeated_RecycleItems_codec);
				}
				break;
			}
		}
	}
}
