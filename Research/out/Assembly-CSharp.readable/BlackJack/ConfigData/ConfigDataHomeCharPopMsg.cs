using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataHomeCharPopMsg : IMessage<ConfigDataHomeCharPopMsg>, IMessage, IEquatable<ConfigDataHomeCharPopMsg>, IDeepCloneable<ConfigDataHomeCharPopMsg>
{
	private static readonly MessageParser<ConfigDataHomeCharPopMsg> _parser = new MessageParser<ConfigDataHomeCharPopMsg>(() => new ConfigDataHomeCharPopMsg());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int VersionTagFieldNumber = 3;

	private int VersionTag_;

	public const int DefRandomDialogueIDFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_DefRandomDialogueID_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> DefRandomDialogueID_ = CommonFields.DefaultInts;

	public const int ClickDialogueIDFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_ClickDialogueID_codec = FieldCodec.ForInt32(42u);

	private RepeatedField<int> ClickDialogueID_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataHomeCharPopMsg> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataHomeCharPopMsgReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int VersionTag
	{
		get
		{
			return VersionTag_;
		}
		set
		{
			VersionTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DefRandomDialogueID => DefRandomDialogueID_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ClickDialogueID => ClickDialogueID_;

	[DebuggerNonUserCode]
	public ConfigDataHomeCharPopMsg()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharPopMsg(ConfigDataHomeCharPopMsg p1)
		: this()
	{
		ID_ = p1.ID_;
		VersionTag_ = p1.VersionTag_;
		DefRandomDialogueID_ = p1.DefRandomDialogueID_.Clone();
		ClickDialogueID_ = p1.ClickDialogueID_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataHomeCharPopMsg Clone()
	{
		return new ConfigDataHomeCharPopMsg(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataHomeCharPopMsg);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataHomeCharPopMsg p1)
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
		if (VersionTag != p1.VersionTag)
		{
			return false;
		}
		if (!DefRandomDialogueID_.Equals(p1.DefRandomDialogueID_))
		{
			return false;
		}
		if (!ClickDialogueID_.Equals(p1.ClickDialogueID_))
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
		if (VersionTag != 0)
		{
			num ^= VersionTag.GetHashCode();
		}
		num ^= DefRandomDialogueID_.GetHashCode();
		num ^= ClickDialogueID_.GetHashCode();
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
		if (VersionTag != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(VersionTag);
		}
		DefRandomDialogueID_.WriteTo(p1, _repeated_DefRandomDialogueID_codec);
		ClickDialogueID_.WriteTo(p1, _repeated_ClickDialogueID_codec);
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
		if (VersionTag != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VersionTag);
		}
		num += DefRandomDialogueID_.CalculateSize(_repeated_DefRandomDialogueID_codec);
		num += ClickDialogueID_.CalculateSize(_repeated_ClickDialogueID_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataHomeCharPopMsg p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.VersionTag != 0)
		{
			VersionTag = p1.VersionTag;
		}
		if (DefRandomDialogueID_ == CommonFields.DefaultInts)
		{
			DefRandomDialogueID_ = CommonFields.TempInts;
			DefRandomDialogueID_.Add(p1.DefRandomDialogueID_);
			if (DefRandomDialogueID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				DefRandomDialogueID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			DefRandomDialogueID_.Add(p1.DefRandomDialogueID_);
		}
		if (ClickDialogueID_ == CommonFields.DefaultInts)
		{
			ClickDialogueID_ = CommonFields.TempInts;
			ClickDialogueID_.Add(p1.ClickDialogueID_);
			if (ClickDialogueID_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				ClickDialogueID_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			ClickDialogueID_.Add(p1.ClickDialogueID_);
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
				VersionTag = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (DefRandomDialogueID_ == CommonFields.DefaultInts)
				{
					DefRandomDialogueID_ = CommonFields.TempInts;
					DefRandomDialogueID_.AddEntriesFrom(p1, _repeated_DefRandomDialogueID_codec);
					if (DefRandomDialogueID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						DefRandomDialogueID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					DefRandomDialogueID_.AddEntriesFrom(p1, _repeated_DefRandomDialogueID_codec);
				}
				break;
			case 40u:
			case 42u:
				if (ClickDialogueID_ == CommonFields.DefaultInts)
				{
					ClickDialogueID_ = CommonFields.TempInts;
					ClickDialogueID_.AddEntriesFrom(p1, _repeated_ClickDialogueID_codec);
					if (ClickDialogueID_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						ClickDialogueID_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					ClickDialogueID_.AddEntriesFrom(p1, _repeated_ClickDialogueID_codec);
				}
				break;
			}
		}
	}
}
