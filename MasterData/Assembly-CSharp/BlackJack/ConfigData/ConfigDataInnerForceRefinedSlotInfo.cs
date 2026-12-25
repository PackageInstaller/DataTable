using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataInnerForceRefinedSlotInfo : IMessage<ConfigDataInnerForceRefinedSlotInfo>, IMessage, IEquatable<ConfigDataInnerForceRefinedSlotInfo>, IDeepCloneable<ConfigDataInnerForceRefinedSlotInfo>
{
	private static readonly MessageParser<ConfigDataInnerForceRefinedSlotInfo> _parser = new MessageParser<ConfigDataInnerForceRefinedSlotInfo>(() => new ConfigDataInnerForceRefinedSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int PreSlotIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_PreSlotId_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> PreSlotId_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataInnerForceRefinedSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataInnerForceRefinedSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> PreSlotId => PreSlotId_;

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedSlotInfo(ConfigDataInnerForceRefinedSlotInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		PreSlotId_ = p1.PreSlotId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataInnerForceRefinedSlotInfo Clone()
	{
		return new ConfigDataInnerForceRefinedSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataInnerForceRefinedSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataInnerForceRefinedSlotInfo p1)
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
		if (!PreSlotId_.Equals(p1.PreSlotId_))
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
		num ^= PreSlotId_.GetHashCode();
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
		PreSlotId_.WriteTo(p1, _repeated_PreSlotId_codec);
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
		num += PreSlotId_.CalculateSize(_repeated_PreSlotId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataInnerForceRefinedSlotInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (PreSlotId_ == CommonFields.DefaultInts)
		{
			PreSlotId_ = CommonFields.TempInts;
			PreSlotId_.Add(p1.PreSlotId_);
			if (PreSlotId_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				PreSlotId_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			PreSlotId_.Add(p1.PreSlotId_);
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
			case 26u:
				if (PreSlotId_ == CommonFields.DefaultInts)
				{
					PreSlotId_ = CommonFields.TempInts;
					PreSlotId_.AddEntriesFrom(p1, _repeated_PreSlotId_codec);
					if (PreSlotId_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						PreSlotId_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					PreSlotId_.AddEntriesFrom(p1, _repeated_PreSlotId_codec);
				}
				break;
			}
		}
	}
}
