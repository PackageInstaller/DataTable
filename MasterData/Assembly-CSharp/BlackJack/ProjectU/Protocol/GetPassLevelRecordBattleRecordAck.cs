using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class GetPassLevelRecordBattleRecordAck : IMessage<GetPassLevelRecordBattleRecordAck>, IMessage, IEquatable<GetPassLevelRecordBattleRecordAck>, IDeepCloneable<GetPassLevelRecordBattleRecordAck>
{
	private static readonly MessageParser<GetPassLevelRecordBattleRecordAck> _parser = new MessageParser<GetPassLevelRecordBattleRecordAck>(() => new GetPassLevelRecordBattleRecordAck());

	private UnknownFieldSet _unknownFields;

	public const int ResultFieldNumber = 1;

	private int Result_;

	public const int BattleTypeFieldNumber = 2;

	private int BattleType_;

	public const int BattleSceneIdFieldNumber = 3;

	private int BattleSceneId_;

	public const int InstanceIdFieldNumber = 4;

	private ulong InstanceId_;

	public const int BattleRecordFieldNumber = 5;

	private ProBattleRecord BattleRecord_;

	[DebuggerNonUserCode]
	public static MessageParser<GetPassLevelRecordBattleRecordAck> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => PassLevelRecordReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int Result
	{
		get
		{
			return Result_;
		}
		set
		{
			Result_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleType
	{
		get
		{
			return BattleType_;
		}
		set
		{
			BattleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int BattleSceneId
	{
		get
		{
			return BattleSceneId_;
		}
		set
		{
			BattleSceneId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ulong InstanceId
	{
		get
		{
			return InstanceId_;
		}
		set
		{
			InstanceId_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleRecord BattleRecord
	{
		get
		{
			return BattleRecord_;
		}
		set
		{
			BattleRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordBattleRecordAck()
	{
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordBattleRecordAck(GetPassLevelRecordBattleRecordAck _1)
		: this()
	{
		Result_ = _1.Result_;
		BattleType_ = _1.BattleType_;
		BattleSceneId_ = _1.BattleSceneId_;
		InstanceId_ = _1.InstanceId_;
		BattleRecord_ = ((_1.BattleRecord_ != null) ? _1.BattleRecord_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public GetPassLevelRecordBattleRecordAck Clone()
	{
		return new GetPassLevelRecordBattleRecordAck(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as GetPassLevelRecordBattleRecordAck);
	}

	[DebuggerNonUserCode]
	public bool Equals(GetPassLevelRecordBattleRecordAck _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (Result != _1.Result)
		{
			return false;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (BattleSceneId != _1.BattleSceneId)
		{
			return false;
		}
		if (InstanceId != _1.InstanceId)
		{
			return false;
		}
		if (!object.Equals(BattleRecord, _1.BattleRecord))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (Result != 0)
		{
			num ^= Result.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleSceneId != 0)
		{
			num ^= BattleSceneId.GetHashCode();
		}
		if (InstanceId != 0L)
		{
			num ^= InstanceId.GetHashCode();
		}
		if (BattleRecord_ != null)
		{
			num ^= BattleRecord.GetHashCode();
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
		if (Result != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(Result);
		}
		if (BattleType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleType);
		}
		if (BattleSceneId != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(BattleSceneId);
		}
		if (InstanceId != 0L)
		{
			_1.WriteRawTag(32);
			_1.WriteUInt64(InstanceId);
		}
		if (BattleRecord_ != null)
		{
			_1.WriteRawTag(42);
			_1.WriteMessage(BattleRecord);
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
		if (Result != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Result);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleSceneId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleSceneId);
		}
		if (InstanceId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(InstanceId);
		}
		if (BattleRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleRecord);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GetPassLevelRecordBattleRecordAck _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.Result != 0)
		{
			Result = _1.Result;
		}
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		if (_1.BattleSceneId != 0)
		{
			BattleSceneId = _1.BattleSceneId;
		}
		if (_1.InstanceId != 0L)
		{
			InstanceId = _1.InstanceId;
		}
		if (_1.BattleRecord_ != null)
		{
			if (BattleRecord_ == null)
			{
				BattleRecord_ = new ProBattleRecord();
			}
			BattleRecord.MergeFrom(_1.BattleRecord);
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
			case 8u:
				Result = _1.ReadInt32();
				break;
			case 16u:
				BattleType = _1.ReadInt32();
				break;
			case 24u:
				BattleSceneId = _1.ReadInt32();
				break;
			case 32u:
				InstanceId = _1.ReadUInt64();
				break;
			case 42u:
				if (BattleRecord_ == null)
				{
					BattleRecord_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleRecord_);
				break;
			}
		}
	}
}
