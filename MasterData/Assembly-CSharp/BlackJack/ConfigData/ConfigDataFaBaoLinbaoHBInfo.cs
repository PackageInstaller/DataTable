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

	public ConfigDataFaBaoLinbaoInfo GetLinbaoInfoByLevel(int p1)
	{
		p1--;
		if (p1 < 0 || p1 >= LinbaoList.Count)
		{
			return null;
		}
		return LinbaoList.get_Item(p1);
	}

	public bool HaveLinBaoIntheHandbook(int p1)
	{
		return GetLinbaoInfoById(p1) != null;
	}

	public ConfigDataFaBaoLinbaoInfo GetLinbaoInfoById(int p1)
	{
		foreach (ConfigDataFaBaoLinbaoInfo linbao in LinbaoList)
		{
			if (linbao.ID == p1)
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
	public ConfigDataFaBaoLinbaoHBInfo(ConfigDataFaBaoLinbaoHBInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		LinbaoType_ = p1.LinbaoType_;
		LinbaoIds_ = p1.LinbaoIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoLinbaoHBInfo Clone()
	{
		return new ConfigDataFaBaoLinbaoHBInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoLinbaoHBInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoLinbaoHBInfo p1)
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
		if (LinbaoType != p1.LinbaoType)
		{
			return false;
		}
		if (!LinbaoIds_.Equals(p1.LinbaoIds_))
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			p1.WriteRawTag(24);
			p1.WriteEnum((int)LinbaoType);
		}
		LinbaoIds_.WriteTo(p1, _repeated_LinbaoIds_codec);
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
	public void MergeFrom(ConfigDataFaBaoLinbaoHBInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.LinbaoType != FaBaoLinbaoType.FaBaoLinbaoType_None)
		{
			LinbaoType = p1.LinbaoType;
		}
		if (LinbaoIds_ == CommonFields.DefaultInts)
		{
			LinbaoIds_ = CommonFields.TempInts;
			LinbaoIds_.Add(p1.LinbaoIds_);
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
			LinbaoIds_.Add(p1.LinbaoIds_);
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
				LinbaoType_ = (FaBaoLinbaoType)p1.ReadEnum();
				break;
			case 32u:
			case 34u:
				if (LinbaoIds_ == CommonFields.DefaultInts)
				{
					LinbaoIds_ = CommonFields.TempInts;
					LinbaoIds_.AddEntriesFrom(p1, _repeated_LinbaoIds_codec);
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
					LinbaoIds_.AddEntriesFrom(p1, _repeated_LinbaoIds_codec);
				}
				break;
			}
		}
	}
}
