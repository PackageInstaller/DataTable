using System;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataTearlessGateCollectionGroup : IMessage<ConfigDataTearlessGateCollectionGroup>, IMessage, IEquatable<ConfigDataTearlessGateCollectionGroup>, IDeepCloneable<ConfigDataTearlessGateCollectionGroup>
{
	private static readonly MessageParser<ConfigDataTearlessGateCollectionGroup> _parser = new MessageParser<ConfigDataTearlessGateCollectionGroup>(() => new ConfigDataTearlessGateCollectionGroup());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SeriesListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SeriesList_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> SeriesList_ = CommonFields.DefaultInts;

	public const int NameStrKeyFieldNumber = 4;

	private string NameStrKey_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataTearlessGateCollectionGroup> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataTearlessGateCollectionGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> SeriesList => SeriesList_;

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
	public ConfigDataTearlessGateCollectionGroup()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionGroup(ConfigDataTearlessGateCollectionGroup _1)
		: this()
	{
		ID_ = _1.ID_;
		SeriesList_ = _1.SeriesList_.Clone();
		NameStrKey_ = _1.NameStrKey_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataTearlessGateCollectionGroup Clone()
	{
		return new ConfigDataTearlessGateCollectionGroup(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataTearlessGateCollectionGroup);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataTearlessGateCollectionGroup _1)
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
		if (!SeriesList_.Equals(_1.SeriesList_))
		{
			return false;
		}
		if (NameStrKey != _1.NameStrKey)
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
		num ^= SeriesList_.GetHashCode();
		if (NameStrKey.Length != 0)
		{
			num ^= NameStrKey.GetHashCode();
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
		SeriesList_.WriteTo(_1, _repeated_SeriesList_codec);
		if (NameStrKey.Length != 0)
		{
			_1.WriteRawTag(34);
			_1.WriteString(NameStrKey);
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
		num += SeriesList_.CalculateSize(_repeated_SeriesList_codec);
		if (NameStrKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NameStrKey);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataTearlessGateCollectionGroup _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (SeriesList_ == CommonFields.DefaultInts)
		{
			SeriesList_ = CommonFields.TempInts;
			SeriesList_.Add(_1.SeriesList_);
			if (SeriesList_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SeriesList_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SeriesList_.Add(_1.SeriesList_);
		}
		if (_1.NameStrKey.Length != 0)
		{
			NameStrKey = _1.NameStrKey;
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
				if (SeriesList_ == CommonFields.DefaultInts)
				{
					SeriesList_ = CommonFields.TempInts;
					SeriesList_.AddEntriesFrom(_1, _repeated_SeriesList_codec);
					if (SeriesList_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SeriesList_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SeriesList_.AddEntriesFrom(_1, _repeated_SeriesList_codec);
				}
				break;
			case 34u:
				NameStrKey = string.Intern(_1.ReadString());
				break;
			}
		}
	}
}
