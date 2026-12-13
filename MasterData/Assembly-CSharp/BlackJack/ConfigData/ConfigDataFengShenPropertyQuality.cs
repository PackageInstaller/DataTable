using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFengShenPropertyQuality : IMessage<ConfigDataFengShenPropertyQuality>, IMessage, IEquatable<ConfigDataFengShenPropertyQuality>, IDeepCloneable<ConfigDataFengShenPropertyQuality>
{
	private static readonly MessageParser<ConfigDataFengShenPropertyQuality> _parser = new MessageParser<ConfigDataFengShenPropertyQuality>(() => new ConfigDataFengShenPropertyQuality());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterPropertyQuaFieldNumber = 3;

	private static readonly FieldCodec<CharacterPropertyInfo> _repeated_CharacterPropertyQua_codec = FieldCodec.ForMessage(26u, CharacterPropertyInfo.Parser);

	private RepeatedField<CharacterPropertyInfo> CharacterPropertyQua_ = CommonFields.DefaultCharacterPropertyInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFengShenPropertyQuality> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFengShenPropertyQualityReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<CharacterPropertyInfo> CharacterPropertyQua => CharacterPropertyQua_;

	[DebuggerNonUserCode]
	public ConfigDataFengShenPropertyQuality()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenPropertyQuality(ConfigDataFengShenPropertyQuality _1)
		: this()
	{
		ID_ = _1.ID_;
		CharacterPropertyQua_ = _1.CharacterPropertyQua_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFengShenPropertyQuality Clone()
	{
		return new ConfigDataFengShenPropertyQuality(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFengShenPropertyQuality);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFengShenPropertyQuality _1)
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
		if (!CharacterPropertyQua_.Equals(_1.CharacterPropertyQua_))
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
		num ^= CharacterPropertyQua_.GetHashCode();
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
		CharacterPropertyQua_.WriteTo(_1, _repeated_CharacterPropertyQua_codec);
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
		num += CharacterPropertyQua_.CalculateSize(_repeated_CharacterPropertyQua_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFengShenPropertyQuality _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CharacterPropertyQua_ == CommonFields.DefaultCharacterPropertyInfos)
		{
			CharacterPropertyQua_ = CommonFields.TempCharacterPropertyInfos;
			CharacterPropertyQua_.Add(_1.CharacterPropertyQua_);
			if (CharacterPropertyQua_.Count != 0)
			{
				CommonFields.TempCharacterPropertyInfos = new RepeatedField<CharacterPropertyInfo>();
			}
			else
			{
				CharacterPropertyQua_ = CommonFields.DefaultCharacterPropertyInfos;
			}
		}
		else
		{
			CharacterPropertyQua_.Add(_1.CharacterPropertyQua_);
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
				if (CharacterPropertyQua_ == CommonFields.DefaultCharacterPropertyInfos)
				{
					CharacterPropertyQua_ = CommonFields.TempCharacterPropertyInfos;
					CharacterPropertyQua_.AddEntriesFrom(_1, _repeated_CharacterPropertyQua_codec);
					if (CharacterPropertyQua_.Count != 0)
					{
						CommonFields.TempCharacterPropertyInfos = new RepeatedField<CharacterPropertyInfo>();
					}
					else
					{
						CharacterPropertyQua_ = CommonFields.DefaultCharacterPropertyInfos;
					}
				}
				else
				{
					CharacterPropertyQua_.AddEntriesFrom(_1, _repeated_CharacterPropertyQua_codec);
				}
				break;
			}
		}
	}
}
