using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataSkillBatchChangeInfo : IMessage<ConfigDataSkillBatchChangeInfo>, IMessage, IEquatable<ConfigDataSkillBatchChangeInfo>, IDeepCloneable<ConfigDataSkillBatchChangeInfo>
{
	private static readonly MessageParser<ConfigDataSkillBatchChangeInfo> _parser = new MessageParser<ConfigDataSkillBatchChangeInfo>(() => new ConfigDataSkillBatchChangeInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int ChangeSkillIdAToBsFieldNumber = 3;

	private static readonly FieldCodec<RelationForSkillBatchChange> _repeated_ChangeSkillIdAToBs_codec = FieldCodec.ForMessage(26u, RelationForSkillBatchChange.Parser);

	private RepeatedField<RelationForSkillBatchChange> ChangeSkillIdAToBs_ = CommonFields.DefaultRelationForSkillBatchChanges;

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataSkillBatchChangeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataSkillBatchChangeInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<RelationForSkillBatchChange> ChangeSkillIdAToBs => ChangeSkillIdAToBs_;

	[DebuggerNonUserCode]
	public ConfigDataSkillBatchChangeInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillBatchChangeInfo(ConfigDataSkillBatchChangeInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		ChangeSkillIdAToBs_ = p1.ChangeSkillIdAToBs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillBatchChangeInfo Clone()
	{
		return new ConfigDataSkillBatchChangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataSkillBatchChangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillBatchChangeInfo p1)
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
		if (!ChangeSkillIdAToBs_.Equals(p1.ChangeSkillIdAToBs_))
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
		num ^= ChangeSkillIdAToBs_.GetHashCode();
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
		ChangeSkillIdAToBs_.WriteTo(p1, _repeated_ChangeSkillIdAToBs_codec);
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
		num += ChangeSkillIdAToBs_.CalculateSize(_repeated_ChangeSkillIdAToBs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillBatchChangeInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (ChangeSkillIdAToBs_ == CommonFields.DefaultRelationForSkillBatchChanges)
		{
			ChangeSkillIdAToBs_ = CommonFields.TempRelationForSkillBatchChanges;
			ChangeSkillIdAToBs_.Add(p1.ChangeSkillIdAToBs_);
			if (ChangeSkillIdAToBs_.Count != 0)
			{
				CommonFields.TempRelationForSkillBatchChanges = new RepeatedField<RelationForSkillBatchChange>();
			}
			else
			{
				ChangeSkillIdAToBs_ = CommonFields.DefaultRelationForSkillBatchChanges;
			}
		}
		else
		{
			ChangeSkillIdAToBs_.Add(p1.ChangeSkillIdAToBs_);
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
				if (ChangeSkillIdAToBs_ == CommonFields.DefaultRelationForSkillBatchChanges)
				{
					ChangeSkillIdAToBs_ = CommonFields.TempRelationForSkillBatchChanges;
					ChangeSkillIdAToBs_.AddEntriesFrom(p1, _repeated_ChangeSkillIdAToBs_codec);
					if (ChangeSkillIdAToBs_.Count != 0)
					{
						CommonFields.TempRelationForSkillBatchChanges = new RepeatedField<RelationForSkillBatchChange>();
					}
					else
					{
						ChangeSkillIdAToBs_ = CommonFields.DefaultRelationForSkillBatchChanges;
					}
				}
				else
				{
					ChangeSkillIdAToBs_.AddEntriesFrom(p1, _repeated_ChangeSkillIdAToBs_codec);
				}
				break;
			}
		}
	}
}
