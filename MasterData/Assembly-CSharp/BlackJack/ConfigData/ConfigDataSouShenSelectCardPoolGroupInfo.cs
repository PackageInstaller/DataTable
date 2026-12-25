using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenSelectCardPoolGroupInfo : IMessage<ConfigDataSouShenSelectCardPoolGroupInfo>, IMessage, IEquatable<ConfigDataSouShenSelectCardPoolGroupInfo>, IDeepCloneable<ConfigDataSouShenSelectCardPoolGroupInfo>
{
	private static readonly MessageParser<ConfigDataSouShenSelectCardPoolGroupInfo> _parser = new MessageParser<ConfigDataSouShenSelectCardPoolGroupInfo>(() => new ConfigDataSouShenSelectCardPoolGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardItemsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CardItems_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CardItems_ = CommonFields.DefaultInts;

	public const int IsRareFieldNumber = 4;

	private bool IsRare_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenSelectCardPoolGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenSelectCardPoolGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CardItems => CardItems_;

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
	public ConfigDataSouShenSelectCardPoolGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSelectCardPoolGroupInfo(ConfigDataSouShenSelectCardPoolGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardItems_ = p1.CardItems_.Clone();
		IsRare_ = p1.IsRare_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenSelectCardPoolGroupInfo Clone()
	{
		return new ConfigDataSouShenSelectCardPoolGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSouShenSelectCardPoolGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenSelectCardPoolGroupInfo p1)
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
		if (!CardItems_.Equals(p1.CardItems_))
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
		num ^= CardItems_.GetHashCode();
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
		CardItems_.WriteTo(p1, _repeated_CardItems_codec);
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
		num += CardItems_.CalculateSize(_repeated_CardItems_codec);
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
	public void MergeFrom(ConfigDataSouShenSelectCardPoolGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CardItems_ == CommonFields.DefaultInts)
		{
			CardItems_ = CommonFields.TempInts;
			CardItems_.Add(p1.CardItems_);
			if (CardItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardItems_.Add(p1.CardItems_);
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
				if (CardItems_ == CommonFields.DefaultInts)
				{
					CardItems_ = CommonFields.TempInts;
					CardItems_.AddEntriesFrom(p1, _repeated_CardItems_codec);
					if (CardItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardItems_.AddEntriesFrom(p1, _repeated_CardItems_codec);
				}
				break;
			case 32u:
				IsRare = p1.ReadBool();
				break;
			}
		}
	}
}
