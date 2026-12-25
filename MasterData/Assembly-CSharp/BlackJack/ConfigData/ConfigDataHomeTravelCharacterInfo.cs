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

	private static readonly FieldCodec<HomeTravelCharacterTagType> _repeated_Tags_codec = FieldCodec.ForEnum(26u, (HomeTravelCharacterTagType p1) => (int)p1, (int p1) => (HomeTravelCharacterTagType)p1);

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
	public ConfigDataHomeTravelCharacterInfo(ConfigDataHomeTravelCharacterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Tags_ = p1.Tags_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeTravelCharacterInfo Clone()
	{
		return new ConfigDataHomeTravelCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeTravelCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeTravelCharacterInfo p1)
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
		if (!Tags_.Equals(p1.Tags_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		Tags_.WriteTo(p1, _repeated_Tags_codec);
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
		num += Tags_.CalculateSize(_repeated_Tags_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeTravelCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (Tags_ == CommonFields.DefaultHomeTravelCharacterTagTypes)
		{
			Tags_ = CommonFields.TempHomeTravelCharacterTagTypes;
			Tags_.Add(p1.Tags_);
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
			Tags_.Add(p1.Tags_);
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
				if (Tags_ == CommonFields.DefaultHomeTravelCharacterTagTypes)
				{
					Tags_ = CommonFields.TempHomeTravelCharacterTagTypes;
					Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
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
					Tags_.AddEntriesFrom(p1, _repeated_Tags_codec);
				}
				break;
			}
		}
	}
}
