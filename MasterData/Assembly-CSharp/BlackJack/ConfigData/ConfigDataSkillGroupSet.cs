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

	private static readonly FieldCodec<SkillGroup> _repeated_SkillGroupList_codec = FieldCodec.ForEnum(26u, (SkillGroup result) => (int)result, (int result) => (SkillGroup)result);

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
	public ConfigDataSkillGroupSet(ConfigDataSkillGroupSet _1)
		: this()
	{
		ID_ = _1.ID_;
		SkillGroupList_ = _1.SkillGroupList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillGroupSet Clone()
	{
		return new ConfigDataSkillGroupSet(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkillGroupSet);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillGroupSet _1)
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
		if (!SkillGroupList_.Equals(_1.SkillGroupList_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		SkillGroupList_.WriteTo(_1, _repeated_SkillGroupList_codec);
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
		num += SkillGroupList_.CalculateSize(_repeated_SkillGroupList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillGroupSet _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (SkillGroupList_ == CommonFields.DefaultSkillGroups)
		{
			SkillGroupList_ = CommonFields.TempSkillGroups;
			SkillGroupList_.Add(_1.SkillGroupList_);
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
			SkillGroupList_.Add(_1.SkillGroupList_);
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
				if (SkillGroupList_ == CommonFields.DefaultSkillGroups)
				{
					SkillGroupList_ = CommonFields.TempSkillGroups;
					SkillGroupList_.AddEntriesFrom(_1, _repeated_SkillGroupList_codec);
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
					SkillGroupList_.AddEntriesFrom(_1, _repeated_SkillGroupList_codec);
				}
				break;
			}
		}
	}
}
