using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataActorSignCultivateInfo : IMessage<ConfigDataActorSignCultivateInfo>, IMessage, IEquatable<ConfigDataActorSignCultivateInfo>, IDeepCloneable<ConfigDataActorSignCultivateInfo>
{
	private static readonly MessageParser<ConfigDataActorSignCultivateInfo> _parser = new MessageParser<ConfigDataActorSignCultivateInfo>(() => new ConfigDataActorSignCultivateInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExclusiveCharactersFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ExclusiveCharacters_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ExclusiveCharacters_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataActorSignCultivateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataActorSignCultivateInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ExclusiveCharacters => ExclusiveCharacters_;

	[DebuggerNonUserCode]
	public ConfigDataActorSignCultivateInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataActorSignCultivateInfo(ConfigDataActorSignCultivateInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExclusiveCharacters_ = p1.ExclusiveCharacters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataActorSignCultivateInfo Clone()
	{
		return new ConfigDataActorSignCultivateInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataActorSignCultivateInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataActorSignCultivateInfo p1)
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
		if (!ExclusiveCharacters_.Equals(p1.ExclusiveCharacters_))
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
		num ^= ExclusiveCharacters_.GetHashCode();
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
		ExclusiveCharacters_.WriteTo(p1, _repeated_ExclusiveCharacters_codec);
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
		num += ExclusiveCharacters_.CalculateSize(_repeated_ExclusiveCharacters_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataActorSignCultivateInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ExclusiveCharacters_ == CommonFields.DefaultInts)
		{
			ExclusiveCharacters_ = CommonFields.TempInts;
			ExclusiveCharacters_.Add(p1.ExclusiveCharacters_);
			if (ExclusiveCharacters_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExclusiveCharacters_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExclusiveCharacters_.Add(p1.ExclusiveCharacters_);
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
				if (ExclusiveCharacters_ == CommonFields.DefaultInts)
				{
					ExclusiveCharacters_ = CommonFields.TempInts;
					ExclusiveCharacters_.AddEntriesFrom(p1, _repeated_ExclusiveCharacters_codec);
					if (ExclusiveCharacters_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExclusiveCharacters_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExclusiveCharacters_.AddEntriesFrom(p1, _repeated_ExclusiveCharacters_codec);
				}
				break;
			}
		}
	}
}
