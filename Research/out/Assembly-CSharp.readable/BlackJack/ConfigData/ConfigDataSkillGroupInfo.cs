using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillGroupInfo : IMessage<ConfigDataSkillGroupInfo>, IMessage, IEquatable<ConfigDataSkillGroupInfo>, IDeepCloneable<ConfigDataSkillGroupInfo>
{
	private static readonly MessageParser<ConfigDataSkillGroupInfo> _parser = new MessageParser<ConfigDataSkillGroupInfo>(() => new ConfigDataSkillGroupInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int SkillIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_SkillIds_codec = FieldCodec.ForInt32(26u);

	private RepeatedField<int> SkillIds_ = CommonFields.DefaultInts;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillGroupInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<int> SkillIds => SkillIds_;

	[DebuggerNonUserCode]
	public ConfigDataSkillGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillGroupInfo(ConfigDataSkillGroupInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		SkillIds_ = p1.SkillIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillGroupInfo Clone()
	{
		return new ConfigDataSkillGroupInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillGroupInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillGroupInfo p1)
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
		num += SkillIds_.CalculateSize(_repeated_SkillIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillGroupInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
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
			case 26u:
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
