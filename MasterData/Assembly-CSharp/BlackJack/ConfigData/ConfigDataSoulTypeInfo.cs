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
	public ConfigDataSoulTypeInfo(ConfigDataSoulTypeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Type_ = _1.Type_;
		MaterialIds_ = _1.MaterialIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulTypeInfo Clone()
	{
		return new ConfigDataSoulTypeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulTypeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulTypeInfo _1)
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
		if (Type != _1.Type)
		{
			return false;
		}
		if (!MaterialIds_.Equals(_1.MaterialIds_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Type != SoulStoneType.SoulStoneType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)Type);
		}
		MaterialIds_.WriteTo(_1, _repeated_MaterialIds_codec);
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
	public void MergeFrom(ConfigDataSoulTypeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Type != SoulStoneType.SoulStoneType_None)
		{
			Type = _1.Type;
		}
		if (MaterialIds_ == CommonFields.DefaultInts)
		{
			MaterialIds_ = CommonFields.TempInts;
			MaterialIds_.Add(_1.MaterialIds_);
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
			MaterialIds_.Add(_1.MaterialIds_);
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
				Type_ = (SoulStoneType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (MaterialIds_ == CommonFields.DefaultInts)
				{
					MaterialIds_ = CommonFields.TempInts;
					MaterialIds_.AddEntriesFrom(_1, _repeated_MaterialIds_codec);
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
					MaterialIds_.AddEntriesFrom(_1, _repeated_MaterialIds_codec);
				}
				break;
			}
		}
	}
}
