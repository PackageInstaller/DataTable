using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillGroupSet : IMessage<ConfigDataSkillGroupSet>, IMessage, IEquatable<ConfigDataSkillGroupSet>, IDeepCloneable<ConfigDataSkillGroupSet>
{
	private static readonly MessageParser<ConfigDataSkillGroupSet> _parser = new MessageParser<ConfigDataSkillGroupSet>(() => new ConfigDataSkillGroupSet());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SkillGroupListFieldNumber = 3;

	private static readonly FieldCodec<SkillGroup> _repeated_SkillGroupList_codec = FieldCodec.ForEnum(26u, (SkillGroup p1) => (int)p1, (int p1) => (SkillGroup)p1);

	private RepeatedField<SkillGroup> SkillGroupList_ = CommonFields.DefaultSkillGroups;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillGroupSet> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillGroupSetReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<SkillGroup> SkillGroupList => SkillGroupList_;

	[DebuggerNonUserCode]
	public ConfigDataSkillGroupSet()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillGroupSet(ConfigDataSkillGroupSet p1)
		: this()
	{
		ID_ = p1.ID_;
		SkillGroupList_ = p1.SkillGroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillGroupSet Clone()
	{
		return new ConfigDataSkillGroupSet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillGroupSet);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillGroupSet p1)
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
		if (!SkillGroupList_.Equals(p1.SkillGroupList_))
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
		num ^= SkillGroupList_.GetHashCode();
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
		SkillGroupList_.WriteTo(p1, _repeated_SkillGroupList_codec);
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
		num += SkillGroupList_.CalculateSize(_repeated_SkillGroupList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillGroupSet p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (SkillGroupList_ == CommonFields.DefaultSkillGroups)
		{
			SkillGroupList_ = CommonFields.TempSkillGroups;
			SkillGroupList_.Add(p1.SkillGroupList_);
			if (SkillGroupList_.Count != 0)
			{
				CommonFields.TempSkillGroups = new RepeatedField<SkillGroup>();
			}
			else
			{
				SkillGroupList_ = CommonFields.DefaultSkillGroups;
			}
		}
		else
		{
			SkillGroupList_.Add(p1.SkillGroupList_);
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
				if (SkillGroupList_ == CommonFields.DefaultSkillGroups)
				{
					SkillGroupList_ = CommonFields.TempSkillGroups;
					SkillGroupList_.AddEntriesFrom(p1, _repeated_SkillGroupList_codec);
					if (SkillGroupList_.Count != 0)
					{
						CommonFields.TempSkillGroups = new RepeatedField<SkillGroup>();
					}
					else
					{
						SkillGroupList_ = CommonFields.DefaultSkillGroups;
					}
				}
				else
				{
					SkillGroupList_.AddEntriesFrom(p1, _repeated_SkillGroupList_codec);
				}
				break;
			}
		}
	}
}
