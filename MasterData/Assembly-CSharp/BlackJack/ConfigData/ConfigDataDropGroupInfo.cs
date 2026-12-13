using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataDropGroupInfo : IMessage<ConfigDataDropGroupInfo>, IMessage, IEquatable<ConfigDataDropGroupInfo>, IDeepCloneable<ConfigDataDropGroupInfo>
{
	private static readonly MessageParser<ConfigDataDropGroupInfo> _parser = new MessageParser<ConfigDataDropGroupInfo>(() => new ConfigDataDropGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int RandomDropIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_RandomDropIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> RandomDropIds_ = CommonFields.DefaultInts;

	public const int ConstantDropIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ConstantDropIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ConstantDropIds_ = CommonFields.DefaultInts;

	public const int ShowItemsFieldNumber = 5;

	private static readonly FieldCodec<ItemInfo> _repeated_ShowItems_codec = FieldCodec.ForMessage(42u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> ShowItems_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataDropGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataDropGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> RandomDropIds => RandomDropIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ConstantDropIds => ConstantDropIds_;

	[DebuggerNonUserCode]
	public RepeatedField<ItemInfo> ShowItems => ShowItems_;

	[DebuggerNonUserCode]
	public ConfigDataDropGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataDropGroupInfo(ConfigDataDropGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		RandomDropIds_ = _1.RandomDropIds_.Clone();
		ConstantDropIds_ = _1.ConstantDropIds_.Clone();
		ShowItems_ = _1.ShowItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataDropGroupInfo Clone()
	{
		return new ConfigDataDropGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataDropGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataDropGroupInfo _1)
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
		if (!RandomDropIds_.Equals(_1.RandomDropIds_))
		{
			return false;
		}
		if (!ConstantDropIds_.Equals(_1.ConstantDropIds_))
		{
			return false;
		}
		if (!ShowItems_.Equals(_1.ShowItems_))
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
		num ^= RandomDropIds_.GetHashCode();
		num ^= ConstantDropIds_.GetHashCode();
		num ^= ShowItems_.GetHashCode();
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
		RandomDropIds_.WriteTo(_1, _repeated_RandomDropIds_codec);
		ConstantDropIds_.WriteTo(_1, _repeated_ConstantDropIds_codec);
		ShowItems_.WriteTo(_1, _repeated_ShowItems_codec);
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
		num += RandomDropIds_.CalculateSize(_repeated_RandomDropIds_codec);
		num += ConstantDropIds_.CalculateSize(_repeated_ConstantDropIds_codec);
		num += ShowItems_.CalculateSize(_repeated_ShowItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataDropGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (RandomDropIds_ == CommonFields.DefaultInts)
		{
			RandomDropIds_ = CommonFields.TempInts;
			RandomDropIds_.Add(_1.RandomDropIds_);
			if (RandomDropIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				RandomDropIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			RandomDropIds_.Add(_1.RandomDropIds_);
		}
		if (ConstantDropIds_ == CommonFields.DefaultInts)
		{
			ConstantDropIds_ = CommonFields.TempInts;
			ConstantDropIds_.Add(_1.ConstantDropIds_);
			if (ConstantDropIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ConstantDropIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ConstantDropIds_.Add(_1.ConstantDropIds_);
		}
		if (ShowItems_ == CommonFields.DefaultItemInfos)
		{
			ShowItems_ = CommonFields.TempItemInfos;
			ShowItems_.Add(_1.ShowItems_);
			if (ShowItems_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				ShowItems_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			ShowItems_.Add(_1.ShowItems_);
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
			case 24u:
			case 26u:
				if (RandomDropIds_ == CommonFields.DefaultInts)
				{
					RandomDropIds_ = CommonFields.TempInts;
					RandomDropIds_.AddEntriesFrom(_1, _repeated_RandomDropIds_codec);
					if (RandomDropIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						RandomDropIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					RandomDropIds_.AddEntriesFrom(_1, _repeated_RandomDropIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ConstantDropIds_ == CommonFields.DefaultInts)
				{
					ConstantDropIds_ = CommonFields.TempInts;
					ConstantDropIds_.AddEntriesFrom(_1, _repeated_ConstantDropIds_codec);
					if (ConstantDropIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ConstantDropIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ConstantDropIds_.AddEntriesFrom(_1, _repeated_ConstantDropIds_codec);
				}
				break;
			case 42u:
				if (ShowItems_ == CommonFields.DefaultItemInfos)
				{
					ShowItems_ = CommonFields.TempItemInfos;
					ShowItems_.AddEntriesFrom(_1, _repeated_ShowItems_codec);
					if (ShowItems_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						ShowItems_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					ShowItems_.AddEntriesFrom(_1, _repeated_ShowItems_codec);
				}
				break;
			}
		}
	}
}
