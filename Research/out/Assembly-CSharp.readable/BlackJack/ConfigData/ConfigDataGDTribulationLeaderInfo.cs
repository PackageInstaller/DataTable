using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataGDTribulationLeaderInfo : IMessage<ConfigDataGDTribulationLeaderInfo>, IMessage, IEquatable<ConfigDataGDTribulationLeaderInfo>, IDeepCloneable<ConfigDataGDTribulationLeaderInfo>
{
	private static readonly MessageParser<ConfigDataGDTribulationLeaderInfo> _parser = new MessageParser<ConfigDataGDTribulationLeaderInfo>(() => new ConfigDataGDTribulationLeaderInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int CharIdFieldNumber = 3;

	private int CharId_;

	public const int SkillIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_SkillIds_codec = FieldCodec.ForInt32(34u);

	private RepeatedField<int> SkillIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataGDTribulationLeaderInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataGDTribulationLeaderInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int CharId
	{
		get
		{
			return CharId_;
		}
		set
		{
			CharId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> SkillIds => SkillIds_;

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderInfo(ConfigDataGDTribulationLeaderInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		CharId_ = p1.CharId_;
		SkillIds_ = p1.SkillIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataGDTribulationLeaderInfo Clone()
	{
		return new ConfigDataGDTribulationLeaderInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataGDTribulationLeaderInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataGDTribulationLeaderInfo p1)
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
		if (CharId != p1.CharId)
		{
			return false;
		}
		if (!SkillIds_.Equals(p1.SkillIds_))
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
		if (CharId != 0)
		{
			num ^= CharId.GetHashCode();
		}
		num ^= SkillIds_.GetHashCode();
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
		if (CharId != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(CharId);
		}
		SkillIds_.WriteTo(p1, _repeated_SkillIds_codec);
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
		if (CharId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CharId);
		}
		num += SkillIds_.CalculateSize(_repeated_SkillIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataGDTribulationLeaderInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.CharId != 0)
		{
			CharId = p1.CharId;
		}
		if (SkillIds_ == CommonFields.DefaultInts)
		{
			SkillIds_ = CommonFields.TempInts;
			SkillIds_.Add(p1.SkillIds_);
			if (SkillIds_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				SkillIds_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			SkillIds_.Add(p1.SkillIds_);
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
				CharId = p1.ReadInt32();
				break;
			case 32u:
			case 34u:
				if (SkillIds_ == CommonFields.DefaultInts)
				{
					SkillIds_ = CommonFields.TempInts;
					SkillIds_.AddEntriesFrom(p1, _repeated_SkillIds_codec);
					if (SkillIds_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						SkillIds_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					SkillIds_.AddEntriesFrom(p1, _repeated_SkillIds_codec);
				}
				break;
			}
		}
	}
}
