using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleRecordRelicExtraInfo : IMessage<ProBattleRecordRelicExtraInfo>, IMessage, IEquatable<ProBattleRecordRelicExtraInfo>, IDeepCloneable<ProBattleRecordRelicExtraInfo>
{
	private static readonly MessageParser<ProBattleRecordRelicExtraInfo> _parser = new MessageParser<ProBattleRecordRelicExtraInfo>(() => new ProBattleRecordRelicExtraInfo());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 1;

	private int EntryId_;

	public const int LevelIdFieldNumber = 2;

	private int LevelId_;

	public const int RelicIdFieldNumber = 3;

	private int RelicId_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleRecordRelicExtraInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(55);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int EntryId
	{
		get
		{
			return EntryId_;
		}
		set
		{
			EntryId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int LevelId
	{
		get
		{
			return LevelId_;
		}
		set
		{
			LevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int RelicId
	{
		get
		{
			return RelicId_;
		}
		set
		{
			RelicId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecordRelicExtraInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleRecordRelicExtraInfo(ProBattleRecordRelicExtraInfo _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		LevelId_ = _1.LevelId_;
		RelicId_ = _1.RelicId_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleRecordRelicExtraInfo Clone()
	{
		return new ProBattleRecordRelicExtraInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleRecordRelicExtraInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleRecordRelicExtraInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (EntryId != _1.EntryId)
		{
			return false;
		}
		if (LevelId != _1.LevelId)
		{
			return false;
		}
		if (RelicId != _1.RelicId)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EntryId != 0)
		{
			num ^= EntryId.GetHashCode();
		}
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (RelicId != 0)
		{
			num ^= RelicId.GetHashCode();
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
	public void WriteTo(CodedOutputStream _1)
	{
		if (EntryId != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(EntryId);
		}
		if (LevelId != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(LevelId);
		}
		if (RelicId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RelicId);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EntryId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntryId);
		}
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (RelicId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelicId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleRecordRelicExtraInfo _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.LevelId != 0)
			{
				LevelId = _1.LevelId;
			}
			if (_1.RelicId != 0)
			{
				RelicId = _1.RelicId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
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
			case 8u:
				EntryId = _1.ReadInt32();
				break;
			case 16u:
				LevelId = _1.ReadInt32();
				break;
			case 24u:
				RelicId = _1.ReadInt32();
				break;
			}
		}
	}
}
