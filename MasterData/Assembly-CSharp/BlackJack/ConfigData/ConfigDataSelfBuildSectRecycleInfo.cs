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
	public ConfigDataSelfBuildSectRecycleInfo(ConfigDataSelfBuildSectRecycleInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RecycleItems_ = _1.RecycleItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSelfBuildSectRecycleInfo Clone()
	{
		return new ConfigDataSelfBuildSectRecycleInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSelfBuildSectRecycleInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSelfBuildSectRecycleInfo _1)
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
		if (!RecycleItems_.Equals(_1.RecycleItems_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		RecycleItems_.WriteTo(_1, _repeated_RecycleItems_codec);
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
		num += RecycleItems_.CalculateSize(_repeated_RecycleItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSelfBuildSectRecycleInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RecycleItems_ == CommonFields.DefaultItemInfos)
		{
			RecycleItems_ = CommonFields.TempItemInfos;
			RecycleItems_.Add(_1.RecycleItems_);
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
			RecycleItems_.Add(_1.RecycleItems_);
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
				if (RecycleItems_ == CommonFields.DefaultItemInfos)
				{
					RecycleItems_ = CommonFields.TempItemInfos;
					RecycleItems_.AddEntriesFrom(_1, _repeated_RecycleItems_codec);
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
					RecycleItems_.AddEntriesFrom(_1, _repeated_RecycleItems_codec);
				}
				break;
			}
		}
	}
}
