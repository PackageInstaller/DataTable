using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataExtraHpBarCharacterInfo : IMessage<ConfigDataExtraHpBarCharacterInfo>, IMessage, IEquatable<ConfigDataExtraHpBarCharacterInfo>, IDeepCloneable<ConfigDataExtraHpBarCharacterInfo>
{
	private static readonly MessageParser<ConfigDataExtraHpBarCharacterInfo> _parser = new MessageParser<ConfigDataExtraHpBarCharacterInfo>(() => new ConfigDataExtraHpBarCharacterInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ExtraHpBarListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_ExtraHpBarList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> ExtraHpBarList_ = CommonFields.DefaultInts;

	public const int ExtraHpBufIdFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_ExtraHpBufId_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> ExtraHpBufId_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataExtraHpBarCharacterInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataExtraHpBarCharacterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> ExtraHpBarList => ExtraHpBarList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ExtraHpBufId => ExtraHpBufId_;

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarCharacterInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarCharacterInfo(ConfigDataExtraHpBarCharacterInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ExtraHpBarList_ = p1.ExtraHpBarList_.Clone();
		ExtraHpBufId_ = p1.ExtraHpBufId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarCharacterInfo Clone()
	{
		return new ConfigDataExtraHpBarCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataExtraHpBarCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExtraHpBarCharacterInfo p1)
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
		if (!ExtraHpBarList_.Equals(p1.ExtraHpBarList_))
		{
			return false;
		}
		if (!ExtraHpBufId_.Equals(p1.ExtraHpBufId_))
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
		num ^= ExtraHpBarList_.GetHashCode();
		num ^= ExtraHpBufId_.GetHashCode();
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
		ExtraHpBarList_.WriteTo(p1, _repeated_ExtraHpBarList_codec);
		ExtraHpBufId_.WriteTo(p1, _repeated_ExtraHpBufId_codec);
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
		num += ExtraHpBarList_.CalculateSize(_repeated_ExtraHpBarList_codec);
		num += ExtraHpBufId_.CalculateSize(_repeated_ExtraHpBufId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataExtraHpBarCharacterInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ExtraHpBarList_ == CommonFields.DefaultInts)
		{
			ExtraHpBarList_ = CommonFields.TempInts;
			ExtraHpBarList_.Add(p1.ExtraHpBarList_);
			if (ExtraHpBarList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExtraHpBarList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExtraHpBarList_.Add(p1.ExtraHpBarList_);
		}
		if (ExtraHpBufId_ == CommonFields.DefaultInts)
		{
			ExtraHpBufId_ = CommonFields.TempInts;
			ExtraHpBufId_.Add(p1.ExtraHpBufId_);
			if (ExtraHpBufId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ExtraHpBufId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ExtraHpBufId_.Add(p1.ExtraHpBufId_);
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
				if (ExtraHpBarList_ == CommonFields.DefaultInts)
				{
					ExtraHpBarList_ = CommonFields.TempInts;
					ExtraHpBarList_.AddEntriesFrom(p1, _repeated_ExtraHpBarList_codec);
					if (ExtraHpBarList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExtraHpBarList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExtraHpBarList_.AddEntriesFrom(p1, _repeated_ExtraHpBarList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ExtraHpBufId_ == CommonFields.DefaultInts)
				{
					ExtraHpBufId_ = CommonFields.TempInts;
					ExtraHpBufId_.AddEntriesFrom(p1, _repeated_ExtraHpBufId_codec);
					if (ExtraHpBufId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ExtraHpBufId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ExtraHpBufId_.AddEntriesFrom(p1, _repeated_ExtraHpBufId_codec);
				}
				break;
			}
		}
	}
}
