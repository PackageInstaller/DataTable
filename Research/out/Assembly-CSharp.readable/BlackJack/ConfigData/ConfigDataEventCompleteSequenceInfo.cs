using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataEventCompleteSequenceInfo : IMessage<ConfigDataEventCompleteSequenceInfo>, IMessage, IEquatable<ConfigDataEventCompleteSequenceInfo>, IDeepCloneable<ConfigDataEventCompleteSequenceInfo>
{
	private static readonly MessageParser<ConfigDataEventCompleteSequenceInfo> _parser = new MessageParser<ConfigDataEventCompleteSequenceInfo>(() => new ConfigDataEventCompleteSequenceInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int NameFieldNumber = 3;

	private string Name_ = "";

	public const int WorldGroupIdFieldNumber = 4;

	private int WorldGroupId_;

	public const int SequenceFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_Sequence_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> Sequence_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataEventCompleteSequenceInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataEventCompleteSequenceInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string Name
	{
		get
		{
			return Name_;
		}
		set
		{
			Name_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int WorldGroupId
	{
		get
		{
			return WorldGroupId_;
		}
		set
		{
			WorldGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> Sequence => Sequence_;

	[DebuggerNonUserCode]
	public ConfigDataEventCompleteSequenceInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataEventCompleteSequenceInfo(ConfigDataEventCompleteSequenceInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Name_ = p1.Name_;
		WorldGroupId_ = p1.WorldGroupId_;
		Sequence_ = p1.Sequence_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataEventCompleteSequenceInfo Clone()
	{
		return new ConfigDataEventCompleteSequenceInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataEventCompleteSequenceInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataEventCompleteSequenceInfo p1)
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
		if (Name != p1.Name)
		{
			return false;
		}
		if (WorldGroupId != p1.WorldGroupId)
		{
			return false;
		}
		if (!Sequence_.Equals(p1.Sequence_))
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (WorldGroupId != 0)
		{
			num ^= WorldGroupId.GetHashCode();
		}
		num ^= Sequence_.GetHashCode();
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
		if (Name.Length != 0)
		{
			p1.WriteRawTag(26);
			p1.WriteString(Name);
		}
		if (WorldGroupId != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(WorldGroupId);
		}
		Sequence_.WriteTo(p1, _repeated_Sequence_codec);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (WorldGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WorldGroupId);
		}
		num += Sequence_.CalculateSize(_repeated_Sequence_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataEventCompleteSequenceInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Name.Length != 0)
		{
			Name = p1.Name;
		}
		if (p1.WorldGroupId != 0)
		{
			WorldGroupId = p1.WorldGroupId;
		}
		if (Sequence_ == CommonFields.DefaultInts)
		{
			Sequence_ = CommonFields.TempInts;
			Sequence_.Add(p1.Sequence_);
			if (Sequence_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				Sequence_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			Sequence_.Add(p1.Sequence_);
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
				Name = string.Intern(p1.ReadString());
				break;
			case 32u:
				WorldGroupId = p1.ReadInt32();
				break;
			case 40u:
			case 42u:
				if (Sequence_ == CommonFields.DefaultInts)
				{
					Sequence_ = CommonFields.TempInts;
					Sequence_.AddEntriesFrom(p1, _repeated_Sequence_codec);
					if (Sequence_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						Sequence_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					Sequence_.AddEntriesFrom(p1, _repeated_Sequence_codec);
				}
				break;
			}
		}
	}
}
