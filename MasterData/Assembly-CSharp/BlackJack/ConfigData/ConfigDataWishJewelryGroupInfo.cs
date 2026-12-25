using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataWishJewelryGroupInfo : IMessage<ConfigDataWishJewelryGroupInfo>, IMessage, IEquatable<ConfigDataWishJewelryGroupInfo>, IDeepCloneable<ConfigDataWishJewelryGroupInfo>
{
	private static readonly MessageParser<ConfigDataWishJewelryGroupInfo> _parser = new MessageParser<ConfigDataWishJewelryGroupInfo>(() => new ConfigDataWishJewelryGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Items_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Items_ = CommonFields.DefaultInts;

	public const int IsRareFieldNumber = 4;

	private bool IsRare_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataWishJewelryGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataWishJewelryGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Items => Items_;

	[DebuggerNonUserCode]
	public bool IsRare
	{
		get
		{
			return IsRare_;
		}
		set
		{
			IsRare_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryGroupInfo(ConfigDataWishJewelryGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Items_ = p1.Items_.Clone();
		IsRare_ = p1.IsRare_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataWishJewelryGroupInfo Clone()
	{
		return new ConfigDataWishJewelryGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataWishJewelryGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataWishJewelryGroupInfo p1)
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
		if (!Items_.Equals(p1.Items_))
		{
			return false;
		}
		if (IsRare != p1.IsRare)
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
		num ^= Items_.GetHashCode();
		if (IsRare)
		{
			num ^= IsRare.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		Items_.WriteTo(p1, _repeated_Items_codec);
		if (IsRare)
		{
			p1.WriteRawTag(32);
			p1.WriteBool(IsRare);
		}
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
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (IsRare)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataWishJewelryGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Items_ == CommonFields.DefaultInts)
		{
			Items_ = CommonFields.TempInts;
			Items_.Add(p1.Items_);
			if (Items_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Items_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Items_.Add(p1.Items_);
		}
		if (p1.IsRare)
		{
			IsRare = p1.IsRare;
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
				if (Items_ == CommonFields.DefaultInts)
				{
					Items_ = CommonFields.TempInts;
					Items_.AddEntriesFrom(p1, _repeated_Items_codec);
					if (Items_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Items_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Items_.AddEntriesFrom(p1, _repeated_Items_codec);
				}
				break;
			case 32u:
				IsRare = p1.ReadBool();
				break;
			}
		}
	}
}
