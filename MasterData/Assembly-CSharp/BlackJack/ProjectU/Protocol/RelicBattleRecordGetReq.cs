using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class RelicBattleRecordGetReq : IMessage<RelicBattleRecordGetReq>, IMessage, IEquatable<RelicBattleRecordGetReq>, IDeepCloneable<RelicBattleRecordGetReq>
{
	private static readonly MessageParser<RelicBattleRecordGetReq> _parser = new MessageParser<RelicBattleRecordGetReq>(() => new RelicBattleRecordGetReq());

	private UnknownFieldSet _unknownFields;

	public const int EntryIdFieldNumber = 2;

	private int EntryId_;

	public const int RTypeFieldNumber = 3;

	private int RType_;

	public const int UserIdsFieldNumber = 4;

	private static readonly FieldCodec<string> _repeated_UserIds_codec = FieldCodec.ForString(34u);

	private readonly RepeatedField<string> UserIds_ = new RepeatedField<string>();

	public const int CompleteTypeFieldNumber = 5;

	private int CompleteType_;

	[DebuggerNonUserCode]
	public static MessageParser<RelicBattleRecordGetReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => RelicBattleReflection.Descriptor.MessageTypes.get_Item(10);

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
	public int RType
	{
		get
		{
			return RType_;
		}
		set
		{
			RType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<string> UserIds => UserIds_;

	[DebuggerNonUserCode]
	public int CompleteType
	{
		get
		{
			return CompleteType_;
		}
		set
		{
			CompleteType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RelicBattleRecordGetReq()
	{
	}

	[DebuggerNonUserCode]
	public RelicBattleRecordGetReq(RelicBattleRecordGetReq _1)
		: this()
	{
		EntryId_ = _1.EntryId_;
		RType_ = _1.RType_;
		UserIds_ = _1.UserIds_.Clone();
		CompleteType_ = _1.CompleteType_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public RelicBattleRecordGetReq Clone()
	{
		return new RelicBattleRecordGetReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as RelicBattleRecordGetReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(RelicBattleRecordGetReq _1)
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
		if (RType != _1.RType)
		{
			return false;
		}
		if (!UserIds_.Equals(_1.UserIds_))
		{
			return false;
		}
		if (CompleteType != _1.CompleteType)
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
		if (RType != 0)
		{
			num ^= RType.GetHashCode();
		}
		num ^= UserIds_.GetHashCode();
		if (CompleteType != 0)
		{
			num ^= CompleteType.GetHashCode();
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
			_1.WriteRawTag(16);
			_1.WriteInt32(EntryId);
		}
		if (RType != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(RType);
		}
		UserIds_.WriteTo(_1, _repeated_UserIds_codec);
		if (CompleteType != 0)
		{
			_1.WriteRawTag(40);
			_1.WriteInt32(CompleteType);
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
		if (RType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RType);
		}
		num += UserIds_.CalculateSize(_repeated_UserIds_codec);
		if (CompleteType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CompleteType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(RelicBattleRecordGetReq _1)
	{
		if (_1 != null)
		{
			if (_1.EntryId != 0)
			{
				EntryId = _1.EntryId;
			}
			if (_1.RType != 0)
			{
				RType = _1.RType;
			}
			UserIds_.Add(_1.UserIds_);
			if (_1.CompleteType != 0)
			{
				CompleteType = _1.CompleteType;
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
			case 16u:
				EntryId = _1.ReadInt32();
				break;
			case 24u:
				RType = _1.ReadInt32();
				break;
			case 34u:
				UserIds_.AddEntriesFrom(_1, _repeated_UserIds_codec);
				break;
			case 40u:
				CompleteType = _1.ReadInt32();
				break;
			}
		}
	}
}
