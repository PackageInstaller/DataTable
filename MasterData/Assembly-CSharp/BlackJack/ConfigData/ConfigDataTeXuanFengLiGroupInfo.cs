using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTeXuanFengLiGroupInfo : IMessage<ConfigDataTeXuanFengLiGroupInfo>, IMessage, IEquatable<ConfigDataTeXuanFengLiGroupInfo>, IDeepCloneable<ConfigDataTeXuanFengLiGroupInfo>
{
	private static readonly MessageParser<ConfigDataTeXuanFengLiGroupInfo> _parser = new MessageParser<ConfigDataTeXuanFengLiGroupInfo>(() => new ConfigDataTeXuanFengLiGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CardPoolIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_CardPoolIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> CardPoolIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTeXuanFengLiGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTeXuanFengLiGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> CardPoolIds => CardPoolIds_;

	[DebuggerNonUserCode]
	public ConfigDataTeXuanFengLiGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTeXuanFengLiGroupInfo(ConfigDataTeXuanFengLiGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		CardPoolIds_ = _1.CardPoolIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTeXuanFengLiGroupInfo Clone()
	{
		return new ConfigDataTeXuanFengLiGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTeXuanFengLiGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTeXuanFengLiGroupInfo _1)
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
		if (!CardPoolIds_.Equals(_1.CardPoolIds_))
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
		num ^= CardPoolIds_.GetHashCode();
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
		CardPoolIds_.WriteTo(_1, _repeated_CardPoolIds_codec);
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
		num += CardPoolIds_.CalculateSize(_repeated_CardPoolIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTeXuanFengLiGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (CardPoolIds_ == CommonFields.DefaultInts)
		{
			CardPoolIds_ = CommonFields.TempInts;
			CardPoolIds_.Add(_1.CardPoolIds_);
			if (CardPoolIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				CardPoolIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			CardPoolIds_.Add(_1.CardPoolIds_);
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
				if (CardPoolIds_ == CommonFields.DefaultInts)
				{
					CardPoolIds_ = CommonFields.TempInts;
					CardPoolIds_.AddEntriesFrom(_1, _repeated_CardPoolIds_codec);
					if (CardPoolIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						CardPoolIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					CardPoolIds_.AddEntriesFrom(_1, _repeated_CardPoolIds_codec);
				}
				break;
			}
		}
	}
}
