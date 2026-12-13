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
	public ConfigDataFaBaoInitLinbao(ConfigDataFaBaoInitLinbao _1)
		: this()
	{
		ID_ = _1.ID_;
		InitLinbaos_ = _1.InitLinbaos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataFaBaoInitLinbao Clone()
	{
		return new ConfigDataFaBaoInitLinbao(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataFaBaoInitLinbao);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataFaBaoInitLinbao _1)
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
		if (!InitLinbaos_.Equals(_1.InitLinbaos_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		InitLinbaos_.WriteTo(_1, _repeated_InitLinbaos_codec);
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
		num += InitLinbaos_.CalculateSize(_repeated_InitLinbaos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataFaBaoInitLinbao _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (InitLinbaos_ == CommonFields.DefaultItemInfos)
		{
			InitLinbaos_ = CommonFields.TempItemInfos;
			InitLinbaos_.Add(_1.InitLinbaos_);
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
			InitLinbaos_.Add(_1.InitLinbaos_);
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
			case 26u:
				if (InitLinbaos_ == CommonFields.DefaultItemInfos)
				{
					InitLinbaos_ = CommonFields.TempItemInfos;
					InitLinbaos_.AddEntriesFrom(_1, _repeated_InitLinbaos_codec);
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
					InitLinbaos_.AddEntriesFrom(_1, _repeated_InitLinbaos_codec);
				}
				break;
			}
		}
	}
}
