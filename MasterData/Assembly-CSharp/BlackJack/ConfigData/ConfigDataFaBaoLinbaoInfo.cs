using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoLinbaoInfo : IMessage<ConfigDataFaBaoLinbaoInfo>, IMessage, IEquatable<ConfigDataFaBaoLinbaoInfo>, IDeepCloneable<ConfigDataFaBaoLinbaoInfo>
{
	private static readonly MessageParser<ConfigDataFaBaoLinbaoInfo> _parser = new MessageParser<ConfigDataFaBaoLinbaoInfo>(() => new ConfigDataFaBaoLinbaoInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LinbaoHandbookIdFieldNumber = 3;

	private int LinbaoHandbookId_;

	public const int DecomposeNumFieldNumber = 4;

	private int DecomposeNum_;

	public const int PropertiesListFieldNumber = 5;

	private static readonly FieldCodec<CommonPropertyInfo> _repeated_PropertiesList_codec = FieldCodec.ForMessage(42u, CommonPropertyInfo.Parser);

	private RepeatedField<CommonPropertyInfo> PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;

	public const int BufIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_BufIds_codec = FieldCodec.ForInt32(50u);

	private RepeatedField<int> BufIds_ = CommonFields.DefaultInts;

	public const int LinbaoTypeFieldNumber = 7;

	private FaBaoLinbaoType LinbaoType_;

	public int Level { get; set; }

	public ConfigDataItemInfo ItemInfo { get; set; }

	public ConfigDataFaBaoLinbaoHBInfo HandBook { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoLinbaoInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoLinbaoInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int LinbaoHandbookId
	{
		get
		{
			return LinbaoHandbookId_;
		}
		set
		{
			LinbaoHandbookId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int DecomposeNum
	{
		get
		{
			return DecomposeNum_;
		}
		set
		{
			DecomposeNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<CommonPropertyInfo> PropertiesList => PropertiesList_;

	[DebuggerNonUserCode]
	public RepeatedField<int> BufIds => BufIds_;

	[DebuggerNonUserCode]
	public FaBaoLinbaoType LinbaoType
	{
		get
		{
			return LinbaoType_;
		}
		set
		{
			LinbaoType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoInfo(ConfigDataFaBaoLinbaoInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LinbaoHandbookId_ = _1.LinbaoHandbookId_;
		DecomposeNum_ = _1.DecomposeNum_;
		PropertiesList_ = _1.PropertiesList_.Clone();
		BufIds_ = _1.BufIds_.Clone();
		LinbaoType_ = _1.LinbaoType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoInfo Clone()
	{
		return new ConfigDataFaBaoLinbaoInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoLinbaoInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoLinbaoInfo _1)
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
		if (LinbaoHandbookId != _1.LinbaoHandbookId)
		{
			return false;
		}
		if (DecomposeNum != _1.DecomposeNum)
		{
			return false;
		}
		if (!PropertiesList_.Equals(_1.PropertiesList_))
		{
			return false;
		}
		if (!BufIds_.Equals(_1.BufIds_))
		{
			return false;
		}
		if (LinbaoType != _1.LinbaoType)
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
		if (LinbaoHandbookId != 0)
		{
			num ^= LinbaoHandbookId.GetHashCode();
		}
		if (DecomposeNum != 0)
		{
			num ^= DecomposeNum.GetHashCode();
		}
		num ^= PropertiesList_.GetHashCode();
		num ^= BufIds_.GetHashCode();
		if (LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			num ^= LinbaoType.GetHashCode();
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
		if (LinbaoHandbookId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(LinbaoHandbookId);
		}
		if (DecomposeNum != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(DecomposeNum);
		}
		PropertiesList_.WriteTo(_1, _repeated_PropertiesList_codec);
		BufIds_.WriteTo(_1, _repeated_BufIds_codec);
		if (LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			_1.WriteRawTag(56);
			_1.WriteEnum((int)LinbaoType);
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
		if (LinbaoHandbookId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LinbaoHandbookId);
		}
		if (DecomposeNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DecomposeNum);
		}
		num += PropertiesList_.CalculateSize(_repeated_PropertiesList_codec);
		num += BufIds_.CalculateSize(_repeated_BufIds_codec);
		if (LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LinbaoType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoLinbaoInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LinbaoHandbookId != 0)
		{
			LinbaoHandbookId = _1.LinbaoHandbookId;
		}
		if (_1.DecomposeNum != 0)
		{
			DecomposeNum = _1.DecomposeNum;
		}
		if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
		{
			PropertiesList_ = CommonFields.TempCommonPropertyInfos;
			PropertiesList_.Add(_1.PropertiesList_);
			if (PropertiesList_.Count != 0)
			{
				CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
			}
			else
			{
				PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
			}
		}
		else
		{
			PropertiesList_.Add(_1.PropertiesList_);
		}
		if (BufIds_ == CommonFields.DefaultInts)
		{
			BufIds_ = CommonFields.TempInts;
			BufIds_.Add(_1.BufIds_);
			if (BufIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				BufIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			BufIds_.Add(_1.BufIds_);
		}
		if (_1.LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			LinbaoType = _1.LinbaoType;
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
				LinbaoHandbookId = _1.ReadInt32();
				break;
			case 32u:
				DecomposeNum = _1.ReadInt32();
				break;
			case 42u:
				if (PropertiesList_ == CommonFields.DefaultCommonPropertyInfos)
				{
					PropertiesList_ = CommonFields.TempCommonPropertyInfos;
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
					if (PropertiesList_.Count != 0)
					{
						CommonFields.TempCommonPropertyInfos = new RepeatedField<CommonPropertyInfo>();
					}
					else
					{
						PropertiesList_ = CommonFields.DefaultCommonPropertyInfos;
					}
				}
				else
				{
					PropertiesList_.AddEntriesFrom(_1, _repeated_PropertiesList_codec);
				}
				break;
			case 48u:
			case 50u:
				if (BufIds_ == CommonFields.DefaultInts)
				{
					BufIds_ = CommonFields.TempInts;
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
					if (BufIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						BufIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					BufIds_.AddEntriesFrom(_1, _repeated_BufIds_codec);
				}
				break;
			case 56u:
				LinbaoType_ = (FaBaoLinbaoType)_1.ReadEnum();
				break;
			}
		}
	}
}
