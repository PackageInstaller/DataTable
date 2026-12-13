using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataCTriditionalStyleExtLevelInfo : IMessage<ConfigDataCTriditionalStyleExtLevelInfo>, IMessage, IEquatable<ConfigDataCTriditionalStyleExtLevelInfo>, IDeepCloneable<ConfigDataCTriditionalStyleExtLevelInfo>
{
	private static readonly MessageParser<ConfigDataCTriditionalStyleExtLevelInfo> _parser = new MessageParser<ConfigDataCTriditionalStyleExtLevelInfo>(() => new ConfigDataCTriditionalStyleExtLevelInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitSecretItemsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_InitSecretItems_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> InitSecretItems_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataCTriditionalStyleExtLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataCTriditionalStyleExtLevelInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> InitSecretItems => InitSecretItems_;

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtLevelInfo(ConfigDataCTriditionalStyleExtLevelInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		InitSecretItems_ = _1.InitSecretItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtLevelInfo Clone()
	{
		return new ConfigDataCTriditionalStyleExtLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataCTriditionalStyleExtLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleExtLevelInfo _1)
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
		if (!InitSecretItems_.Equals(_1.InitSecretItems_))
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
		num ^= InitSecretItems_.GetHashCode();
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
		InitSecretItems_.WriteTo(_1, _repeated_InitSecretItems_codec);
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
		num += InitSecretItems_.CalculateSize(_repeated_InitSecretItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleExtLevelInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (InitSecretItems_ == CommonFields.DefaultInts)
		{
			InitSecretItems_ = CommonFields.TempInts;
			InitSecretItems_.Add(_1.InitSecretItems_);
			if (InitSecretItems_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				InitSecretItems_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			InitSecretItems_.Add(_1.InitSecretItems_);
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
				if (InitSecretItems_ == CommonFields.DefaultInts)
				{
					InitSecretItems_ = CommonFields.TempInts;
					InitSecretItems_.AddEntriesFrom(_1, _repeated_InitSecretItems_codec);
					if (InitSecretItems_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						InitSecretItems_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					InitSecretItems_.AddEntriesFrom(_1, _repeated_InitSecretItems_codec);
				}
				break;
			}
		}
	}
}
