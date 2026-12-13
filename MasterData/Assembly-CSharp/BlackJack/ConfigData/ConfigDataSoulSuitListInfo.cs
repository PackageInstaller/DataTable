using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSoulSuitListInfo : IMessage<ConfigDataSoulSuitListInfo>, IMessage, IEquatable<ConfigDataSoulSuitListInfo>, IDeepCloneable<ConfigDataSoulSuitListInfo>
{
	private static readonly MessageParser<ConfigDataSoulSuitListInfo> _parser = new MessageParser<ConfigDataSoulSuitListInfo>(() => new ConfigDataSoulSuitListInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SoulSuitIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SoulSuitIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> SoulSuitIds_ = CommonFields.DefaultInts;

	public const int DescStrKeyFieldNumber = 4;

	private string DescStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSoulSuitListInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSoulSuitListInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> SoulSuitIds => SoulSuitIds_;

	[DebuggerNonUserCode]
	public string DescStrKey
	{
		get
		{
			return DescStrKey_;
		}
		set
		{
			DescStrKey_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public string Desc => ConfigDataUtils._0024kGb(DescStrKey);

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitListInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitListInfo(ConfigDataSoulSuitListInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		SoulSuitIds_ = _1.SoulSuitIds_.Clone();
		DescStrKey_ = _1.DescStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSoulSuitListInfo Clone()
	{
		return new ConfigDataSoulSuitListInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSoulSuitListInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSoulSuitListInfo _1)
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
		if (!SoulSuitIds_.Equals(_1.SoulSuitIds_))
		{
			return false;
		}
		if (DescStrKey != _1.DescStrKey)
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
		num ^= SoulSuitIds_.GetHashCode();
		if (DescStrKey.Length != 0)
		{
			num ^= DescStrKey.GetHashCode();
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
		SoulSuitIds_.WriteTo(_1, _repeated_SoulSuitIds_codec);
		if (DescStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(DescStrKey);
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
		num += SoulSuitIds_.CalculateSize(_repeated_SoulSuitIds_codec);
		if (DescStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DescStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSoulSuitListInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (SoulSuitIds_ == CommonFields.DefaultInts)
		{
			SoulSuitIds_ = CommonFields.TempInts;
			SoulSuitIds_.Add(_1.SoulSuitIds_);
			if (SoulSuitIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SoulSuitIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SoulSuitIds_.Add(_1.SoulSuitIds_);
		}
		if (_1.DescStrKey.Length != 0)
		{
			DescStrKey = _1.DescStrKey;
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
				if (SoulSuitIds_ == CommonFields.DefaultInts)
				{
					SoulSuitIds_ = CommonFields.TempInts;
					SoulSuitIds_.AddEntriesFrom(_1, _repeated_SoulSuitIds_codec);
					if (SoulSuitIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SoulSuitIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SoulSuitIds_.AddEntriesFrom(_1, _repeated_SoulSuitIds_codec);
				}
				break;
			case 34u:
				DescStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
