using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCollectionParamInfo : IMessage<ConfigDataCollectionParamInfo>, IMessage, IEquatable<ConfigDataCollectionParamInfo>, IDeepCloneable<ConfigDataCollectionParamInfo>
{
	public List<List<ItemInfo>> AllChoices = new List<List<ItemInfo>>();

	private static readonly MessageParser<ConfigDataCollectionParamInfo> _parser = new MessageParser<ConfigDataCollectionParamInfo>(() => new ConfigDataCollectionParamInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int Choice1FieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_Choice1_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Choice1_ = CommonFields.DefaultItemInfos;

	public const int Choice2FieldNumber = 4;

	private static readonly FieldCodec<ItemInfo> _repeated_Choice2_codec = FieldCodec.ForMessage(34u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Choice2_ = CommonFields.DefaultItemInfos;

	public const int Choice3FieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_Choice3_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> Choice3_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCollectionParamInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCollectionParamInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> Choice1 => Choice1_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Choice2 => Choice2_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> Choice3 => Choice3_;

	[DebuggerNonUserCode]
	public ConfigDataCollectionParamInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionParamInfo(ConfigDataCollectionParamInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Choice1_ = p1.Choice1_.Clone();
		Choice2_ = p1.Choice2_.Clone();
		Choice3_ = p1.Choice3_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCollectionParamInfo Clone()
	{
		return new ConfigDataCollectionParamInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCollectionParamInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCollectionParamInfo p1)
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
		if (!Choice1_.Equals(p1.Choice1_))
		{
			return false;
		}
		if (!Choice2_.Equals(p1.Choice2_))
		{
			return false;
		}
		if (!Choice3_.Equals(p1.Choice3_))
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
		num ^= Choice1_.GetHashCode();
		num ^= Choice2_.GetHashCode();
		num ^= Choice3_.GetHashCode();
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
		Choice1_.WriteTo(p1, _repeated_Choice1_codec);
		Choice2_.WriteTo(p1, _repeated_Choice2_codec);
		Choice3_.WriteTo(p1, _repeated_Choice3_codec);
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
		num += Choice1_.CalculateSize(_repeated_Choice1_codec);
		num += Choice2_.CalculateSize(_repeated_Choice2_codec);
		num += Choice3_.CalculateSize(_repeated_Choice3_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCollectionParamInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Choice1_ == CommonFields.DefaultItemInfos)
		{
			Choice1_ = CommonFields.TempItemInfos;
			Choice1_.Add(p1.Choice1_);
			if (Choice1_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Choice1_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Choice1_.Add(p1.Choice1_);
		}
		if (Choice2_ == CommonFields.DefaultItemInfos)
		{
			Choice2_ = CommonFields.TempItemInfos;
			Choice2_.Add(p1.Choice2_);
			if (Choice2_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Choice2_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Choice2_.Add(p1.Choice2_);
		}
		if (Choice3_ == CommonFields.DefaultItemInfos)
		{
			Choice3_ = CommonFields.TempItemInfos;
			Choice3_.Add(p1.Choice3_);
			if (Choice3_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				Choice3_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			Choice3_.Add(p1.Choice3_);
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
				if (Choice1_ == CommonFields.DefaultItemInfos)
				{
					Choice1_ = CommonFields.TempItemInfos;
					Choice1_.AddEntriesFrom(p1, _repeated_Choice1_codec);
					if (Choice1_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Choice1_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Choice1_.AddEntriesFrom(p1, _repeated_Choice1_codec);
				}
				break;
			case 34u:
				if (Choice2_ == CommonFields.DefaultItemInfos)
				{
					Choice2_ = CommonFields.TempItemInfos;
					Choice2_.AddEntriesFrom(p1, _repeated_Choice2_codec);
					if (Choice2_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Choice2_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Choice2_.AddEntriesFrom(p1, _repeated_Choice2_codec);
				}
				break;
			case 42u:
				if (Choice3_ == CommonFields.DefaultItemInfos)
				{
					Choice3_ = CommonFields.TempItemInfos;
					Choice3_.AddEntriesFrom(p1, _repeated_Choice3_codec);
					if (Choice3_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						Choice3_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					Choice3_.AddEntriesFrom(p1, _repeated_Choice3_codec);
				}
				break;
			}
		}
	}
}
