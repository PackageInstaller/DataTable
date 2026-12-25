using System;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillAngerSlotInfo : IMessage<ConfigDataSkillAngerSlotInfo>, IMessage, IEquatable<ConfigDataSkillAngerSlotInfo>, IDeepCloneable<ConfigDataSkillAngerSlotInfo>
{
	public List<ConfigDataSkillAngerRaiseCondInfo> AngerRaiseCondInfos = new List<ConfigDataSkillAngerRaiseCondInfo>();

	private static readonly MessageParser<ConfigDataSkillAngerSlotInfo> _parser = new MessageParser<ConfigDataSkillAngerSlotInfo>(() => new ConfigDataSkillAngerSlotInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int AngerSkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_AngerSkillIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> AngerSkillIds_ = CommonFields.DefaultInts;

	public const int AngerRaiseCondIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_AngerRaiseCondIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> AngerRaiseCondIds_ = CommonFields.DefaultInts;

	public const int AngerNecessaryFieldNumber = 5;

	private int AngerNecessary_;

	public int AngerMax { get; set; }

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillAngerSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillAngerSlotInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> AngerSkillIds => AngerSkillIds_;

	[DebuggerNonUserCode]
	public RepeatedField<int> AngerRaiseCondIds => AngerRaiseCondIds_;

	[DebuggerNonUserCode]
	public int AngerNecessary
	{
		get
		{
			return AngerNecessary_;
		}
		set
		{
			AngerNecessary_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAngerSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAngerSlotInfo(ConfigDataSkillAngerSlotInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		AngerSkillIds_ = p1.AngerSkillIds_.Clone();
		AngerRaiseCondIds_ = p1.AngerRaiseCondIds_.Clone();
		AngerNecessary_ = p1.AngerNecessary_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillAngerSlotInfo Clone()
	{
		return new ConfigDataSkillAngerSlotInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillAngerSlotInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillAngerSlotInfo p1)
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
		if (!AngerSkillIds_.Equals(p1.AngerSkillIds_))
		{
			return false;
		}
		if (!AngerRaiseCondIds_.Equals(p1.AngerRaiseCondIds_))
		{
			return false;
		}
		if (AngerNecessary != p1.AngerNecessary)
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
		num ^= AngerSkillIds_.GetHashCode();
		num ^= AngerRaiseCondIds_.GetHashCode();
		if (AngerNecessary != 0)
		{
			num ^= AngerNecessary.GetHashCode();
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		AngerSkillIds_.WriteTo(p1, _repeated_AngerSkillIds_codec);
		AngerRaiseCondIds_.WriteTo(p1, _repeated_AngerRaiseCondIds_codec);
		if (AngerNecessary != 0)
		{
			p1.WriteRawTag(40);
			p1.WriteInt32(AngerNecessary);
		}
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
		num += AngerSkillIds_.CalculateSize(_repeated_AngerSkillIds_codec);
		num += AngerRaiseCondIds_.CalculateSize(_repeated_AngerRaiseCondIds_codec);
		if (AngerNecessary != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AngerNecessary);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillAngerSlotInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (AngerSkillIds_ == CommonFields.DefaultInts)
		{
			AngerSkillIds_ = CommonFields.TempInts;
			AngerSkillIds_.Add(p1.AngerSkillIds_);
			if (AngerSkillIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AngerSkillIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AngerSkillIds_.Add(p1.AngerSkillIds_);
		}
		if (AngerRaiseCondIds_ == CommonFields.DefaultInts)
		{
			AngerRaiseCondIds_ = CommonFields.TempInts;
			AngerRaiseCondIds_.Add(p1.AngerRaiseCondIds_);
			if (AngerRaiseCondIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				AngerRaiseCondIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			AngerRaiseCondIds_.Add(p1.AngerRaiseCondIds_);
		}
		if (p1.AngerNecessary != 0)
		{
			AngerNecessary = p1.AngerNecessary;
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
				if (AngerSkillIds_ == CommonFields.DefaultInts)
				{
					AngerSkillIds_ = CommonFields.TempInts;
					AngerSkillIds_.AddEntriesFrom(p1, _repeated_AngerSkillIds_codec);
					if (AngerSkillIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AngerSkillIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AngerSkillIds_.AddEntriesFrom(p1, _repeated_AngerSkillIds_codec);
				}
				break;
			case 32u:
			case 34u:
				if (AngerRaiseCondIds_ == CommonFields.DefaultInts)
				{
					AngerRaiseCondIds_ = CommonFields.TempInts;
					AngerRaiseCondIds_.AddEntriesFrom(p1, _repeated_AngerRaiseCondIds_codec);
					if (AngerRaiseCondIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						AngerRaiseCondIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					AngerRaiseCondIds_.AddEntriesFrom(p1, _repeated_AngerRaiseCondIds_codec);
				}
				break;
			case 40u:
				AngerNecessary = p1.ReadInt32();
				break;
			}
		}
	}
}
