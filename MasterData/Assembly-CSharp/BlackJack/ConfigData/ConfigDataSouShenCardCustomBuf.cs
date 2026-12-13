using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSouShenCardCustomBuf : IMessage<ConfigDataSouShenCardCustomBuf>, IMessage, IEquatable<ConfigDataSouShenCardCustomBuf>, IDeepCloneable<ConfigDataSouShenCardCustomBuf>
{
	private static readonly MessageParser<ConfigDataSouShenCardCustomBuf> _parser = new MessageParser<ConfigDataSouShenCardCustomBuf>(() => new ConfigDataSouShenCardCustomBuf());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int BufTypeFieldNumber = 3;

	private SouShenCardCustomBufType BufType_;

	public const int FuncParamsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_FuncParams_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> FuncParams_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 5;

	private string NameStrKey_ = "";

	public const int DescriptionStrKeyFieldNumber = 6;

	private string DescriptionStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSouShenCardCustomBuf> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSouShenCardCustomBufReflection.Descriptor.MessageTypes.get_Item(0);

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
	public SouShenCardCustomBufType BufType
	{
		get
		{
			return BufType_;
		}
		set
		{
			BufType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> FuncParams => FuncParams_;

	[DebuggerNonUserCode]
	public string NameStrKey
	{
		get
		{
			return NameStrKey_;
		}
		set
		{
			NameStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Name => ConfigDataUtils._0024kGb(NameStrKey);

	[DebuggerNonUserCode]
	public string DescriptionStrKey
	{
		get
		{
			return DescriptionStrKey_;
		}
		set
		{
			DescriptionStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Description => ConfigDataUtils._0024kGb(DescriptionStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardCustomBuf()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardCustomBuf(ConfigDataSouShenCardCustomBuf _1)
		: this()
	{
		ID_ = _1.ID_;
		BufType_ = _1.BufType_;
		FuncParams_ = _1.FuncParams_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		DescriptionStrKey_ = _1.DescriptionStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSouShenCardCustomBuf Clone()
	{
		return new ConfigDataSouShenCardCustomBuf(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSouShenCardCustomBuf);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSouShenCardCustomBuf _1)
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
		if (BufType != _1.BufType)
		{
			return false;
		}
		if (!FuncParams_.Equals(_1.FuncParams_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
		{
			return false;
		}
		if (DescriptionStrKey != _1.DescriptionStrKey)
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
		if (BufType != SouShenCardCustomBufType.SouShenCardCustomBufType_None)
		{
			num ^= BufType.GetHashCode();
		}
		num ^= FuncParams_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
		}
		if (DescriptionStrKey.Length != 0)
		{
			num ^= DescriptionStrKey.GetHashCode();
		}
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
		if (BufType != SouShenCardCustomBufType.SouShenCardCustomBufType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)BufType);
		}
		FuncParams_.WriteTo(_1, _repeated_FuncParams_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(42);
			_1.WriteString(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			_1.WriteRawTag(50);
			_1.WriteString(DescriptionStrKey);
		}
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
		if (BufType != SouShenCardCustomBufType.SouShenCardCustomBufType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BufType);
		}
		num += FuncParams_.CalculateSize(_repeated_FuncParams_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (DescriptionStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescriptionStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSouShenCardCustomBuf _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.BufType != SouShenCardCustomBufType.SouShenCardCustomBufType_None)
		{
			BufType = _1.BufType;
		}
		if (FuncParams_ == CommonFields.DefaultInts)
		{
			FuncParams_ = CommonFields.TempInts;
			FuncParams_.Add(_1.FuncParams_);
			if (FuncParams_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				FuncParams_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			FuncParams_.Add(_1.FuncParams_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
		}
		if (_1.DescriptionStrKey.Length != 0)
		{
			DescriptionStrKey = _1.DescriptionStrKey;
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
				BufType_ = (SouShenCardCustomBufType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (FuncParams_ == CommonFields.DefaultInts)
				{
					FuncParams_ = CommonFields.TempInts;
					FuncParams_.AddEntriesFrom(_1, _repeated_FuncParams_codec);
					if (FuncParams_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						FuncParams_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					FuncParams_.AddEntriesFrom(_1, _repeated_FuncParams_codec);
				}
				break;
			case 42u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			case 50u:
				DescriptionStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
