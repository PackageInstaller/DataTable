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
	public ConfigDataCTriditionalStyleExtLevelInfo(ConfigDataCTriditionalStyleExtLevelInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		InitSecretItems_ = p1.InitSecretItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataCTriditionalStyleExtLevelInfo Clone()
	{
		return new ConfigDataCTriditionalStyleExtLevelInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataCTriditionalStyleExtLevelInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataCTriditionalStyleExtLevelInfo p1)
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
		if (!InitSecretItems_.Equals(p1.InitSecretItems_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		InitSecretItems_.WriteTo(p1, _repeated_InitSecretItems_codec);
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
		num += InitSecretItems_.CalculateSize(_repeated_InitSecretItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataCTriditionalStyleExtLevelInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (InitSecretItems_ == CommonFields.DefaultInts)
		{
			InitSecretItems_ = CommonFields.TempInts;
			InitSecretItems_.Add(p1.InitSecretItems_);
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
			InitSecretItems_.Add(p1.InitSecretItems_);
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
				if (InitSecretItems_ == CommonFields.DefaultInts)
				{
					InitSecretItems_ = CommonFields.TempInts;
					InitSecretItems_.AddEntriesFrom(p1, _repeated_InitSecretItems_codec);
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
					InitSecretItems_.AddEntriesFrom(p1, _repeated_InitSecretItems_codec);
				}
				break;
			}
		}
	}
}
