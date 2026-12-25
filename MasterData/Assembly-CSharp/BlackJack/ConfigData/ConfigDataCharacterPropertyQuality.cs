using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterPropertyQuality : IMessage<ConfigDataCharacterPropertyQuality>, IMessage, IEquatable<ConfigDataCharacterPropertyQuality>, IDeepCloneable<ConfigDataCharacterPropertyQuality>
{
	private static readonly MessageParser<ConfigDataCharacterPropertyQuality> _parser = new MessageParser<ConfigDataCharacterPropertyQuality>(() => new ConfigDataCharacterPropertyQuality());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharacterPropertyQuaFieldNumber = 3;

	private static readonly FieldCodec<CharacterPropertyInfo> _repeated_CharacterPropertyQua_codec = FieldCodec.ForMessage(26u, CharacterPropertyInfo.Parser);

	private RepeatedField<CharacterPropertyInfo> CharacterPropertyQua_ = CommonFields.DefaultCharacterPropertyInfos;

	public const int SortFieldNumber = 4;

	private int Sort_;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterPropertyQuality> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterPropertyQualityReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int Sort
	{
		get
		{
			return Sort_;
		}
		set
		{
			Sort_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPropertyQuality()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPropertyQuality(ConfigDataCharacterPropertyQuality p1)
		: this()
	{
		ID_ = p1.ID_;
		CharacterPropertyQua_ = p1.CharacterPropertyQua_.Clone();
		Sort_ = p1.Sort_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterPropertyQuality Clone()
	{
		return new ConfigDataCharacterPropertyQuality(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterPropertyQuality);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterPropertyQuality p1)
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
		if (!CharacterPropertyQua_.Equals(p1.CharacterPropertyQua_))
		{
			return false;
		}
		if (Sort != p1.Sort)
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
		num ^= CharacterPropertyQua_.GetHashCode();
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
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
		CharacterPropertyQua_.WriteTo(p1, _repeated_CharacterPropertyQua_codec);
		if (Sort != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Sort);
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
		num += CharacterPropertyQua_.CalculateSize(_repeated_CharacterPropertyQua_codec);
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterPropertyQuality p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CharacterPropertyQua_ == CommonFields.DefaultCharacterPropertyInfos)
		{
			CharacterPropertyQua_ = CommonFields.TempCharacterPropertyInfos;
			CharacterPropertyQua_.Add(p1.CharacterPropertyQua_);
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
			CharacterPropertyQua_.Add(p1.CharacterPropertyQua_);
		}
		if (p1.Sort != 0)
		{
			Sort = p1.Sort;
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
				if (CharacterPropertyQua_ == CommonFields.DefaultCharacterPropertyInfos)
				{
					CharacterPropertyQua_ = CommonFields.TempCharacterPropertyInfos;
					CharacterPropertyQua_.AddEntriesFrom(p1, _repeated_CharacterPropertyQua_codec);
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
					CharacterPropertyQua_.AddEntriesFrom(p1, _repeated_CharacterPropertyQua_codec);
				}
				break;
			case 32u:
				Sort = p1.ReadInt32();
				break;
			}
		}
	}
}
