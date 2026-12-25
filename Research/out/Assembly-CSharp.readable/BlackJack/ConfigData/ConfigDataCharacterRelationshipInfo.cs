using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCharacterRelationshipInfo : IMessage<ConfigDataCharacterRelationshipInfo>, IMessage, IEquatable<ConfigDataCharacterRelationshipInfo>, IDeepCloneable<ConfigDataCharacterRelationshipInfo>
{
	private static readonly MessageParser<ConfigDataCharacterRelationshipInfo> _parser = new MessageParser<ConfigDataCharacterRelationshipInfo>(() => new ConfigDataCharacterRelationshipInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CharIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CharIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCharacterRelationshipInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCharacterRelationshipInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CharIds => CharIds_;

	[DebuggerNonUserCode]
	public ConfigDataCharacterRelationshipInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterRelationshipInfo(ConfigDataCharacterRelationshipInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharIds_ = p1.CharIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCharacterRelationshipInfo Clone()
	{
		return new ConfigDataCharacterRelationshipInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCharacterRelationshipInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCharacterRelationshipInfo p1)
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
		if (!CharIds_.Equals(p1.CharIds_))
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
		num ^= CharIds_.GetHashCode();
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
		CharIds_.WriteTo(p1, _repeated_CharIds_codec);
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
		num += CharIds_.CalculateSize(_repeated_CharIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCharacterRelationshipInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (CharIds_ == CommonFields.DefaultInts)
		{
			CharIds_ = CommonFields.TempInts;
			CharIds_.Add(p1.CharIds_);
			if (CharIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CharIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CharIds_.Add(p1.CharIds_);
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
				if (CharIds_ == CommonFields.DefaultInts)
				{
					CharIds_ = CommonFields.TempInts;
					CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
					if (CharIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CharIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CharIds_.AddEntriesFrom(p1, _repeated_CharIds_codec);
				}
				break;
			}
		}
	}
}
