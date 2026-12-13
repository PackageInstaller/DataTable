using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeTravelCharacterInfo : IMessage<ConfigDataHomeTravelCharacterInfo>, IMessage, IEquatable<ConfigDataHomeTravelCharacterInfo>, IDeepCloneable<ConfigDataHomeTravelCharacterInfo>
{
	private static readonly MessageParser<ConfigDataHomeTravelCharacterInfo> _parser = new MessageParser<ConfigDataHomeTravelCharacterInfo>(() => new ConfigDataHomeTravelCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TagsFieldNumber = 3;

	private static readonly FieldCodec<HomeTravelCharacterTagType> _repeated_Tags_codec = FieldCodec.ForEnum(26u, (HomeTravelCharacterTagType result) => (int)result, (int result) => (HomeTravelCharacterTagType)result);

	private RepeatedField<HomeTravelCharacterTagType> Tags_ = CommonFields.DefaultHomeTravelCharacterTagTypes;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeTravelCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeTravelCharacterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<HomeTravelCharacterTagType> Tags => Tags_;

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterInfo(ConfigDataHomeTravelCharacterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Tags_ = _1.Tags_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterInfo Clone()
	{
		return new ConfigDataHomeTravelCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataHomeTravelCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCharacterInfo _1)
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
		if (!Tags_.Equals(_1.Tags_))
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
		num ^= Tags_.GetHashCode();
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
		Tags_.WriteTo(_1, _repeated_Tags_codec);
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
		num += Tags_.CalculateSize(_repeated_Tags_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Tags_ == CommonFields.DefaultHomeTravelCharacterTagTypes)
		{
			Tags_ = CommonFields.TempHomeTravelCharacterTagTypes;
			Tags_.Add(_1.Tags_);
			if (Tags_.Count != 0)
			{
				CommonFields.TempHomeTravelCharacterTagTypes = new RepeatedField<HomeTravelCharacterTagType>();
			}
			else
			{
				Tags_ = CommonFields.DefaultHomeTravelCharacterTagTypes;
			}
		}
		else
		{
			Tags_.Add(_1.Tags_);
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
				if (Tags_ == CommonFields.DefaultHomeTravelCharacterTagTypes)
				{
					Tags_ = CommonFields.TempHomeTravelCharacterTagTypes;
					Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
					if (Tags_.Count != 0)
					{
						CommonFields.TempHomeTravelCharacterTagTypes = new RepeatedField<HomeTravelCharacterTagType>();
					}
					else
					{
						Tags_ = CommonFields.DefaultHomeTravelCharacterTagTypes;
					}
				}
				else
				{
					Tags_.AddEntriesFrom(_1, _repeated_Tags_codec);
				}
				break;
			}
		}
	}
}
