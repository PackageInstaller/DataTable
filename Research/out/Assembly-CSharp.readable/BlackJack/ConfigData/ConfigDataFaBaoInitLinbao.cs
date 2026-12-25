using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataFaBaoInitLinbao : IMessage<ConfigDataFaBaoInitLinbao>, IMessage, IEquatable<ConfigDataFaBaoInitLinbao>, IDeepCloneable<ConfigDataFaBaoInitLinbao>
{
	private static readonly MessageParser<ConfigDataFaBaoInitLinbao> _parser = new MessageParser<ConfigDataFaBaoInitLinbao>(() => new ConfigDataFaBaoInitLinbao());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int InitLinbaosFieldNumber = 3;

	private static readonly FieldCodec<ItemInfo> _repeated_InitLinbaos_codec = FieldCodec.ForMessage(26u, ItemInfo.Parser);

	private RepeatedField<ItemInfo> InitLinbaos_ = CommonFields.DefaultItemInfos;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataFaBaoInitLinbao> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataFaBaoInitLinbaoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<ItemInfo> InitLinbaos => InitLinbaos_;

	[DebuggerNonUserCode]
	public ConfigDataFaBaoInitLinbao()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoInitLinbao(ConfigDataFaBaoInitLinbao p1)
		: this()
	{
		ID_ = p1.ID_;
		InitLinbaos_ = p1.InitLinbaos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoInitLinbao Clone()
	{
		return new ConfigDataFaBaoInitLinbao(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataFaBaoInitLinbao);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoInitLinbao p1)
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
		if (!InitLinbaos_.Equals(p1.InitLinbaos_))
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
		num ^= InitLinbaos_.GetHashCode();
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
		InitLinbaos_.WriteTo(p1, _repeated_InitLinbaos_codec);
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
		num += InitLinbaos_.CalculateSize(_repeated_InitLinbaos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoInitLinbao p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (InitLinbaos_ == CommonFields.DefaultItemInfos)
		{
			InitLinbaos_ = CommonFields.TempItemInfos;
			InitLinbaos_.Add(p1.InitLinbaos_);
			if (InitLinbaos_.Count != 0)
			{
				CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
			}
			else
			{
				InitLinbaos_ = CommonFields.DefaultItemInfos;
			}
		}
		else
		{
			InitLinbaos_.Add(p1.InitLinbaos_);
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
			case 26u:
				if (InitLinbaos_ == CommonFields.DefaultItemInfos)
				{
					InitLinbaos_ = CommonFields.TempItemInfos;
					InitLinbaos_.AddEntriesFrom(p1, _repeated_InitLinbaos_codec);
					if (InitLinbaos_.Count != 0)
					{
						CommonFields.TempItemInfos = new RepeatedField<ItemInfo>();
					}
					else
					{
						InitLinbaos_ = CommonFields.DefaultItemInfos;
					}
				}
				else
				{
					InitLinbaos_.AddEntriesFrom(p1, _repeated_InitLinbaos_codec);
				}
				break;
			}
		}
	}
}
