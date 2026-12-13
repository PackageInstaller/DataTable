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
	public ConfigDataSkillBatchChangeInfo(ConfigDataSkillBatchChangeInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		ChangeSkillIdAToBs_ = _1.ChangeSkillIdAToBs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataSkillBatchChangeInfo Clone()
	{
		return new ConfigDataSkillBatchChangeInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataSkillBatchChangeInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataSkillBatchChangeInfo _1)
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
		if (!ChangeSkillIdAToBs_.Equals(_1.ChangeSkillIdAToBs_))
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		ChangeSkillIdAToBs_.WriteTo(_1, _repeated_ChangeSkillIdAToBs_codec);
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
		num += ChangeSkillIdAToBs_.CalculateSize(_repeated_ChangeSkillIdAToBs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataSkillBatchChangeInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (ChangeSkillIdAToBs_ == CommonFields.DefaultRelationForSkillBatchChanges)
		{
			ChangeSkillIdAToBs_ = CommonFields.TempRelationForSkillBatchChanges;
			ChangeSkillIdAToBs_.Add(_1.ChangeSkillIdAToBs_);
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
			ChangeSkillIdAToBs_.Add(_1.ChangeSkillIdAToBs_);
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
			case 26u:
				if (ChangeSkillIdAToBs_ == CommonFields.DefaultRelationForSkillBatchChanges)
				{
					ChangeSkillIdAToBs_ = CommonFields.TempRelationForSkillBatchChanges;
					ChangeSkillIdAToBs_.AddEntriesFrom(_1, _repeated_ChangeSkillIdAToBs_codec);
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
					ChangeSkillIdAToBs_.AddEntriesFrom(_1, _repeated_ChangeSkillIdAToBs_codec);
				}
				break;
			}
		}
	}
}
