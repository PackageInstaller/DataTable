using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoLinbaoHBInfo : IMessage<ConfigDataFaBaoLinbaoHBInfo>, IMessage, IEquatable<ConfigDataFaBaoLinbaoHBInfo>, IDeepCloneable<ConfigDataFaBaoLinbaoHBInfo>
{
	public List<ConfigDataFaBaoLinbaoInfo> LinbaoList = new List<ConfigDataFaBaoLinbaoInfo>();

	private static readonly MessageParser<ConfigDataFaBaoLinbaoHBInfo> _parser = new MessageParser<ConfigDataFaBaoLinbaoHBInfo>(() => new ConfigDataFaBaoLinbaoHBInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int LinbaoTypeFieldNumber = 3;

	private FaBaoLinbaoType LinbaoType_;

	public const int LinbaoIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_LinbaoIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> LinbaoIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoLinbaoHBInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoLinbaoHBInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> LinbaoIds => LinbaoIds_;

	public ConfigDataFaBaoLinbaoInfo GetLinbaoInfoByLevel(int _1)
	{
		_1--;
		if (_1 < 0 || _1 >= LinbaoList.Count)
		{
			return null;
		}
		return LinbaoList.get_Item(_1);
	}

	public bool HaveLinBaoIntheHandbook(int _1)
	{
		return GetLinbaoInfoById(_1) != null;
	}

	public ConfigDataFaBaoLinbaoInfo GetLinbaoInfoById(int _1)
	{
		foreach (ConfigDataFaBaoLinbaoInfo linbao in LinbaoList)
		{
			if (linbao.ID == _1)
			{
				return linbao;
			}
		}
		return null;
	}

	public int GetLinbaoLevelMax()
	{
		return LinbaoList.Count;
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoHBInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoHBInfo(ConfigDataFaBaoLinbaoHBInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		LinbaoType_ = _1.LinbaoType_;
		LinbaoIds_ = _1.LinbaoIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoHBInfo Clone()
	{
		return new ConfigDataFaBaoLinbaoHBInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoLinbaoHBInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoLinbaoHBInfo _1)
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
		if (LinbaoType != _1.LinbaoType)
		{
			return false;
		}
		if (!LinbaoIds_.Equals(_1.LinbaoIds_))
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
		if (LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			num ^= LinbaoType.GetHashCode();
		}
		num ^= LinbaoIds_.GetHashCode();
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
		if (LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			_1.WriteRawTag(24);
			_1.WriteEnum((int)LinbaoType);
		}
		LinbaoIds_.WriteTo(_1, _repeated_LinbaoIds_codec);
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
		if (LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LinbaoType);
		}
		num += LinbaoIds_.CalculateSize(_repeated_LinbaoIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoLinbaoHBInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			LinbaoType = _1.LinbaoType;
		}
		if (LinbaoIds_ == CommonFields.DefaultInts)
		{
			LinbaoIds_ = CommonFields.TempInts;
			LinbaoIds_.Add(_1.LinbaoIds_);
			if (LinbaoIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LinbaoIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LinbaoIds_.Add(_1.LinbaoIds_);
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
				LinbaoType_ = (FaBaoLinbaoType)_1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (LinbaoIds_ == CommonFields.DefaultInts)
				{
					LinbaoIds_ = CommonFields.TempInts;
					LinbaoIds_.AddEntriesFrom(_1, _repeated_LinbaoIds_codec);
					if (LinbaoIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LinbaoIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LinbaoIds_.AddEntriesFrom(_1, _repeated_LinbaoIds_codec);
				}
				break;
			}
		}
	}
}
