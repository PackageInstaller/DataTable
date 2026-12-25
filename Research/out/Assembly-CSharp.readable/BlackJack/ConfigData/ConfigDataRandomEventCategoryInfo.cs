using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataRandomEventCategoryInfo : IMessage<ConfigDataRandomEventCategoryInfo>, IMessage, IEquatable<ConfigDataRandomEventCategoryInfo>, IDeepCloneable<ConfigDataRandomEventCategoryInfo>
{
	private static readonly MessageParser<ConfigDataRandomEventCategoryInfo> _parser = new MessageParser<ConfigDataRandomEventCategoryInfo>(() => new ConfigDataRandomEventCategoryInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int EventIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_EventIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> EventIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataRandomEventCategoryInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataRandomEventCategoryInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> EventIds => EventIds_;

	[DebuggerNonUserCode]
	public ConfigDataRandomEventCategoryInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomEventCategoryInfo(ConfigDataRandomEventCategoryInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		EventIds_ = p1.EventIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataRandomEventCategoryInfo Clone()
	{
		return new ConfigDataRandomEventCategoryInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataRandomEventCategoryInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataRandomEventCategoryInfo p1)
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
		if (!EventIds_.Equals(p1.EventIds_))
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
		num ^= EventIds_.GetHashCode();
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
		EventIds_.WriteTo(p1, _repeated_EventIds_codec);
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
		num += EventIds_.CalculateSize(_repeated_EventIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataRandomEventCategoryInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (EventIds_ == CommonFields.DefaultInts)
		{
			EventIds_ = CommonFields.TempInts;
			EventIds_.Add(p1.EventIds_);
			if (EventIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				EventIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			EventIds_.Add(p1.EventIds_);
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
				if (EventIds_ == CommonFields.DefaultInts)
				{
					EventIds_ = CommonFields.TempInts;
					EventIds_.AddEntriesFrom(p1, _repeated_EventIds_codec);
					if (EventIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						EventIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					EventIds_.AddEntriesFrom(p1, _repeated_EventIds_codec);
				}
				break;
			}
		}
	}
}
