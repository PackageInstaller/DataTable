using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCardPoolGroupInfo : IMessage<ConfigDataCardPoolGroupInfo>, IMessage, IEquatable<ConfigDataCardPoolGroupInfo>, IDeepCloneable<ConfigDataCardPoolGroupInfo>
{
	public Dictionary<int, ConfigDataCardItemsInfo> CardItemInfos = new Dictionary<int, ConfigDataCardItemsInfo>();

	private static readonly MessageParser<ConfigDataCardPoolGroupInfo> _parser = new MessageParser<ConfigDataCardPoolGroupInfo>(() => new ConfigDataCardPoolGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardItemsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CardItems_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CardItems_ = CommonFields.DefaultInts;

	public const int IsRareFieldNumber = 4;

	private bool IsRare_;

	public const int UpCardItemIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_UpCardItemIds_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> UpCardItemIds_ = CommonFields.DefaultInts;

	public const int ChoicenessItemIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_ChoicenessItemIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> ChoicenessItemIds_ = CommonFields.DefaultInts;

	public const int FiveTimesSelectFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_FiveTimesSelect_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> FiveTimesSelect_ = CommonFields.DefaultInts;

	public const int GuaranteeSPItemIdsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_GuaranteeSPItemIds_codec = FieldCodec.ForInt32(66u);

	private RepeatedField<int> GuaranteeSPItemIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCardPoolGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCardPoolGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> UpCardItemIds => UpCardItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ChoicenessItemIds => ChoicenessItemIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> FiveTimesSelect => FiveTimesSelect_;

	[DebuggerNonUserCode]
	public RepeatedField<int> GuaranteeSPItemIds => GuaranteeSPItemIds_;

	[DebuggerNonUserCode]
	public ConfigDataCardPoolGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolGroupInfo(ConfigDataCardPoolGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CardItems_ = p1.CardItems_.Clone();
		IsRare_ = p1.IsRare_;
		UpCardItemIds_ = p1.UpCardItemIds_.Clone();
		ChoicenessItemIds_ = p1.ChoicenessItemIds_.Clone();
		FiveTimesSelect_ = p1.FiveTimesSelect_.Clone();
		GuaranteeSPItemIds_ = p1.GuaranteeSPItemIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCardPoolGroupInfo Clone()
	{
		return new ConfigDataCardPoolGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCardPoolGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCardPoolGroupInfo p1)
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
		if (!UpCardItemIds_.Equals(p1.UpCardItemIds_))
		{
			return false;
		}
		if (!ChoicenessItemIds_.Equals(p1.ChoicenessItemIds_))
		{
			return false;
		}
		if (!FiveTimesSelect_.Equals(p1.FiveTimesSelect_))
		{
			return false;
		}
		if (!GuaranteeSPItemIds_.Equals(p1.GuaranteeSPItemIds_))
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
		num ^= UpCardItemIds_.GetHashCode();
		num ^= ChoicenessItemIds_.GetHashCode();
		num ^= FiveTimesSelect_.GetHashCode();
		num ^= GuaranteeSPItemIds_.GetHashCode();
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
		UpCardItemIds_.WriteTo(p1, _repeated_UpCardItemIds_codec);
		ChoicenessItemIds_.WriteTo(p1, _repeated_ChoicenessItemIds_codec);
		FiveTimesSelect_.WriteTo(p1, _repeated_FiveTimesSelect_codec);
		GuaranteeSPItemIds_.WriteTo(p1, _repeated_GuaranteeSPItemIds_codec);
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
		num += UpCardItemIds_.CalculateSize(_repeated_UpCardItemIds_codec);
		num += ChoicenessItemIds_.CalculateSize(_repeated_ChoicenessItemIds_codec);
		num += FiveTimesSelect_.CalculateSize(_repeated_FiveTimesSelect_codec);
		num += GuaranteeSPItemIds_.CalculateSize(_repeated_GuaranteeSPItemIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCardPoolGroupInfo p1)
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
		if (UpCardItemIds_ == CommonFields.DefaultInts)
		{
			UpCardItemIds_ = CommonFields.TempInts;
			UpCardItemIds_.Add(p1.UpCardItemIds_);
			if (UpCardItemIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				UpCardItemIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			UpCardItemIds_.Add(p1.UpCardItemIds_);
		}
		if (ChoicenessItemIds_ == CommonFields.DefaultInts)
		{
			ChoicenessItemIds_ = CommonFields.TempInts;
			ChoicenessItemIds_.Add(p1.ChoicenessItemIds_);
			if (ChoicenessItemIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ChoicenessItemIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ChoicenessItemIds_.Add(p1.ChoicenessItemIds_);
		}
		if (FiveTimesSelect_ == CommonFields.DefaultInts)
		{
			FiveTimesSelect_ = CommonFields.TempInts;
			FiveTimesSelect_.Add(p1.FiveTimesSelect_);
			if (FiveTimesSelect_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FiveTimesSelect_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FiveTimesSelect_.Add(p1.FiveTimesSelect_);
		}
		if (GuaranteeSPItemIds_ == CommonFields.DefaultInts)
		{
			GuaranteeSPItemIds_ = CommonFields.TempInts;
			GuaranteeSPItemIds_.Add(p1.GuaranteeSPItemIds_);
			if (GuaranteeSPItemIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				GuaranteeSPItemIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			GuaranteeSPItemIds_.Add(p1.GuaranteeSPItemIds_);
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
			case 40u:
			case 42u:
				if (UpCardItemIds_ == CommonFields.DefaultInts)
				{
					UpCardItemIds_ = CommonFields.TempInts;
					UpCardItemIds_.AddEntriesFrom(p1, _repeated_UpCardItemIds_codec);
					if (UpCardItemIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						UpCardItemIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					UpCardItemIds_.AddEntriesFrom(p1, _repeated_UpCardItemIds_codec);
				}
				break;
			case 48u:
			case 50u:
				if (ChoicenessItemIds_ == CommonFields.DefaultInts)
				{
					ChoicenessItemIds_ = CommonFields.TempInts;
					ChoicenessItemIds_.AddEntriesFrom(p1, _repeated_ChoicenessItemIds_codec);
					if (ChoicenessItemIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ChoicenessItemIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ChoicenessItemIds_.AddEntriesFrom(p1, _repeated_ChoicenessItemIds_codec);
				}
				break;
			case 56u:
			case 58u:
				if (FiveTimesSelect_ == CommonFields.DefaultInts)
				{
					FiveTimesSelect_ = CommonFields.TempInts;
					FiveTimesSelect_.AddEntriesFrom(p1, _repeated_FiveTimesSelect_codec);
					if (FiveTimesSelect_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FiveTimesSelect_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FiveTimesSelect_.AddEntriesFrom(p1, _repeated_FiveTimesSelect_codec);
				}
				break;
			case 64u:
			case 66u:
				if (GuaranteeSPItemIds_ == CommonFields.DefaultInts)
				{
					GuaranteeSPItemIds_ = CommonFields.TempInts;
					GuaranteeSPItemIds_.AddEntriesFrom(p1, _repeated_GuaranteeSPItemIds_codec);
					if (GuaranteeSPItemIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						GuaranteeSPItemIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					GuaranteeSPItemIds_.AddEntriesFrom(p1, _repeated_GuaranteeSPItemIds_codec);
				}
				break;
			}
		}
	}
}
