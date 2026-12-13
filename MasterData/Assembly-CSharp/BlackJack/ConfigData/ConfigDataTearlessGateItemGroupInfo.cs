using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateItemGroupInfo : IMessage<ConfigDataTearlessGateItemGroupInfo>, IMessage, IEquatable<ConfigDataTearlessGateItemGroupInfo>, IDeepCloneable<ConfigDataTearlessGateItemGroupInfo>
{
	private static readonly MessageParser<ConfigDataTearlessGateItemGroupInfo> _parser = new MessageParser<ConfigDataTearlessGateItemGroupInfo>(() => new ConfigDataTearlessGateItemGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ItemsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_Items_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> Items_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateItemGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateItemGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> Items => Items_;

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateItemGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateItemGroupInfo(ConfigDataTearlessGateItemGroupInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Items_ = _1.Items_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateItemGroupInfo Clone()
	{
		return new ConfigDataTearlessGateItemGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateItemGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateItemGroupInfo _1)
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
		if (!Items_.Equals(_1.Items_))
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
		num ^= Items_.GetHashCode();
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
		Items_.WriteTo(_1, _repeated_Items_codec);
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
		num += Items_.CalculateSize(_repeated_Items_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateItemGroupInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (Items_ == CommonFields.DefaultInts)
		{
			Items_ = CommonFields.TempInts;
			Items_.Add(_1.Items_);
			if (Items_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Items_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Items_.Add(_1.Items_);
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
				if (Items_ == CommonFields.DefaultInts)
				{
					Items_ = CommonFields.TempInts;
					Items_.AddEntriesFrom(_1, _repeated_Items_codec);
					if (Items_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Items_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Items_.AddEntriesFrom(_1, _repeated_Items_codec);
				}
				break;
			}
		}
	}
}
