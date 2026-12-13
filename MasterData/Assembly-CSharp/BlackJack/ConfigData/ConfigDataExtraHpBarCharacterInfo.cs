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
	public ConfigDataExtraHpBarCharacterInfo(ConfigDataExtraHpBarCharacterInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ExtraHpBarList_ = _1.ExtraHpBarList_.Clone();
		ExtraHpBufId_ = _1.ExtraHpBufId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataExtraHpBarCharacterInfo Clone()
	{
		return new ConfigDataExtraHpBarCharacterInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataExtraHpBarCharacterInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataExtraHpBarCharacterInfo _1)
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
		if (!ExtraHpBarList_.Equals(_1.ExtraHpBarList_))
		{
			return false;
		}
		if (!ExtraHpBufId_.Equals(_1.ExtraHpBufId_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		ExtraHpBarList_.WriteTo(_1, _repeated_ExtraHpBarList_codec);
		ExtraHpBufId_.WriteTo(_1, _repeated_ExtraHpBufId_codec);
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
		num += ExtraHpBarList_.CalculateSize(_repeated_ExtraHpBarList_codec);
		num += ExtraHpBufId_.CalculateSize(_repeated_ExtraHpBufId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataExtraHpBarCharacterInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ExtraHpBarList_ == CommonFields.DefaultInts)
		{
			ExtraHpBarList_ = CommonFields.TempInts;
			ExtraHpBarList_.Add(_1.ExtraHpBarList_);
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
			ExtraHpBarList_.Add(_1.ExtraHpBarList_);
		}
		if (ExtraHpBufId_ == CommonFields.DefaultInts)
		{
			ExtraHpBufId_ = CommonFields.TempInts;
			ExtraHpBufId_.Add(_1.ExtraHpBufId_);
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
			ExtraHpBufId_.Add(_1.ExtraHpBufId_);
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
				if (ExtraHpBarList_ == CommonFields.DefaultInts)
				{
					ExtraHpBarList_ = CommonFields.TempInts;
					ExtraHpBarList_.AddEntriesFrom(_1, _repeated_ExtraHpBarList_codec);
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
					ExtraHpBarList_.AddEntriesFrom(_1, _repeated_ExtraHpBarList_codec);
				}
				break;
			case 32u:
			case 34u:
				if (ExtraHpBufId_ == CommonFields.DefaultInts)
				{
					ExtraHpBufId_ = CommonFields.TempInts;
					ExtraHpBufId_.AddEntriesFrom(_1, _repeated_ExtraHpBufId_codec);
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
					ExtraHpBufId_.AddEntriesFrom(_1, _repeated_ExtraHpBufId_codec);
				}
				break;
			}
		}
	}
}
