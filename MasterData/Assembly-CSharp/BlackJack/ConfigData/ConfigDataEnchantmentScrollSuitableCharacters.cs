using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEnchantmentScrollSuitableCharacters : IMessage<ConfigDataEnchantmentScrollSuitableCharacters>, IMessage, IEquatable<ConfigDataEnchantmentScrollSuitableCharacters>, IDeepCloneable<ConfigDataEnchantmentScrollSuitableCharacters>
{
	private static readonly MessageParser<ConfigDataEnchantmentScrollSuitableCharacters> _parser = new MessageParser<ConfigDataEnchantmentScrollSuitableCharacters>(() => new ConfigDataEnchantmentScrollSuitableCharacters());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SuitableCharacterListFieldNumber = 3;

	private static readonly FieldCodec<EnchantmentScrollSuitableCharacterList> _repeated_SuitableCharacterList_codec = FieldCodec.ForMessage(26u, EnchantmentScrollSuitableCharacterList.Parser);

	private RepeatedField<EnchantmentScrollSuitableCharacterList> SuitableCharacterList_ = CommonFields.DefaultEnchantmentScrollSuitableCharacterLists;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEnchantmentScrollSuitableCharacters> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEnchantmentScrollSuitableCharactersReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<EnchantmentScrollSuitableCharacterList> SuitableCharacterList => SuitableCharacterList_;

	[DebuggerNonUserCode]
	public ConfigDataEnchantmentScrollSuitableCharacters()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEnchantmentScrollSuitableCharacters(ConfigDataEnchantmentScrollSuitableCharacters _1)
		: this()
	{
		ID_ = _1.ID_;
		SuitableCharacterList_ = _1.SuitableCharacterList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEnchantmentScrollSuitableCharacters Clone()
	{
		return new ConfigDataEnchantmentScrollSuitableCharacters(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataEnchantmentScrollSuitableCharacters);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEnchantmentScrollSuitableCharacters _1)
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
		if (!SuitableCharacterList_.Equals(_1.SuitableCharacterList_))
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
		num ^= SuitableCharacterList_.GetHashCode();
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
		SuitableCharacterList_.WriteTo(_1, _repeated_SuitableCharacterList_codec);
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
		num += SuitableCharacterList_.CalculateSize(_repeated_SuitableCharacterList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEnchantmentScrollSuitableCharacters _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (SuitableCharacterList_ == CommonFields.DefaultEnchantmentScrollSuitableCharacterLists)
		{
			SuitableCharacterList_ = CommonFields.TempEnchantmentScrollSuitableCharacterLists;
			SuitableCharacterList_.Add(_1.SuitableCharacterList_);
			if (SuitableCharacterList_.Count != 0)
			{
				CommonFields.TempEnchantmentScrollSuitableCharacterLists = new RepeatedField<EnchantmentScrollSuitableCharacterList>();
			}
			else
			{
				SuitableCharacterList_ = CommonFields.DefaultEnchantmentScrollSuitableCharacterLists;
			}
		}
		else
		{
			SuitableCharacterList_.Add(_1.SuitableCharacterList_);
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
				if (SuitableCharacterList_ == CommonFields.DefaultEnchantmentScrollSuitableCharacterLists)
				{
					SuitableCharacterList_ = CommonFields.TempEnchantmentScrollSuitableCharacterLists;
					SuitableCharacterList_.AddEntriesFrom(_1, _repeated_SuitableCharacterList_codec);
					if (SuitableCharacterList_.Count != 0)
					{
						CommonFields.TempEnchantmentScrollSuitableCharacterLists = new RepeatedField<EnchantmentScrollSuitableCharacterList>();
					}
					else
					{
						SuitableCharacterList_ = CommonFields.DefaultEnchantmentScrollSuitableCharacterLists;
					}
				}
				else
				{
					SuitableCharacterList_.AddEntriesFrom(_1, _repeated_SuitableCharacterList_codec);
				}
				break;
			}
		}
	}
}
