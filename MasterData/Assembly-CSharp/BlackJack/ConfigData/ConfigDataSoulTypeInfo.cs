using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulTypeInfo : IMessage<ConfigDataSoulTypeInfo>, IMessage, IEquatable<ConfigDataSoulTypeInfo>, IDeepCloneable<ConfigDataSoulTypeInfo>
{
	private static readonly MessageParser<ConfigDataSoulTypeInfo> _parser = new MessageParser<ConfigDataSoulTypeInfo>(() => new ConfigDataSoulTypeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int TypeFieldNumber = 3;

	private SoulStoneType Type_;

	public const int MaterialIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_MaterialIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> MaterialIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulTypeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulTypeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SoulStoneType Type
	{
		get
		{
			return Type_;
		}
		set
		{
			Type_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> MaterialIds => MaterialIds_;

	[DebuggerNonUserCode]
	public ConfigDataSoulTypeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulTypeInfo(ConfigDataSoulTypeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Type_ = p1.Type_;
		MaterialIds_ = p1.MaterialIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulTypeInfo Clone()
	{
		return new ConfigDataSoulTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSoulTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulTypeInfo p1)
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
		if (Type != p1.Type)
		{
			return false;
		}
		if (!MaterialIds_.Equals(p1.MaterialIds_))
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
		if (Type != SoulStoneType.SoulStoneType_None)
		{
			num ^= Type.GetHashCode();
		}
		num ^= MaterialIds_.GetHashCode();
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
		if (Type != SoulStoneType.SoulStoneType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)Type);
		}
		MaterialIds_.WriteTo(p1, _repeated_MaterialIds_codec);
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
		if (Type != SoulStoneType.SoulStoneType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += MaterialIds_.CalculateSize(_repeated_MaterialIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulTypeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Type != SoulStoneType.SoulStoneType_None)
		{
			Type = p1.Type;
		}
		if (MaterialIds_ == CommonFields.DefaultInts)
		{
			MaterialIds_ = CommonFields.TempInts;
			MaterialIds_.Add(p1.MaterialIds_);
			if (MaterialIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				MaterialIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			MaterialIds_.Add(p1.MaterialIds_);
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
				Type_ = (SoulStoneType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (MaterialIds_ == CommonFields.DefaultInts)
				{
					MaterialIds_ = CommonFields.TempInts;
					MaterialIds_.AddEntriesFrom(p1, _repeated_MaterialIds_codec);
					if (MaterialIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						MaterialIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					MaterialIds_.AddEntriesFrom(p1, _repeated_MaterialIds_codec);
				}
				break;
			}
		}
	}
}
