using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProBattleLocal : IMessage<ProBattleLocal>, IMessage, IEquatable<ProBattleLocal>, IDeepCloneable<ProBattleLocal>
{
	private static readonly MessageParser<ProBattleLocal> _parser = new MessageParser<ProBattleLocal>(() => new ProBattleLocal());

	private UnknownFieldSet _unknownFields;

	public const int SaveDateTimeFieldNumber = 1;

	private long SaveDateTime_;

	public const int BattleTypeFieldNumber = 2;

	private int BattleType_;

	public const int BattleRecordFieldNumber = 3;

	private ProBattleRecord BattleRecord_;

	public const int ArenaLocalParamsFieldNumber = 4;

	private ProBattlePVE4ArenaLocalParams ArenaLocalParams_;

	[DebuggerNonUserCode]
	public static MessageParser<ProBattleLocal> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(129);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public long SaveDateTime
	{
		get
		{
			return SaveDateTime_;
		}
		set
		{
			SaveDateTime_ = value;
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
	public ProBattlePVE4ArenaLocalParams ArenaLocalParams
	{
		get
		{
			return ArenaLocalParams_;
		}
		set
		{
			ArenaLocalParams_ = value;
		}
	}

	[DebuggerNonUserCode]
	public ProBattleLocal()
	{
	}

	[DebuggerNonUserCode]
	public ProBattleLocal(ProBattleLocal _1)
		: this()
	{
		SaveDateTime_ = _1.SaveDateTime_;
		BattleType_ = _1.BattleType_;
		BattleRecord_ = ((_1.BattleRecord_ != null) ? _1.BattleRecord_.Clone() : null);
		ArenaLocalParams_ = ((_1.ArenaLocalParams_ != null) ? _1.ArenaLocalParams_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleLocal Clone()
	{
		return new ProBattleLocal(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProBattleLocal);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleLocal _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (SaveDateTime != _1.SaveDateTime)
		{
			return false;
		}
		if (BattleType != _1.BattleType)
		{
			return false;
		}
		if (!object.Equals(BattleRecord, _1.BattleRecord))
		{
			return false;
		}
		if (!object.Equals(ArenaLocalParams, _1.ArenaLocalParams))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (SaveDateTime != 0L)
		{
			num ^= SaveDateTime.GetHashCode();
		}
		if (BattleType != 0)
		{
			num ^= BattleType.GetHashCode();
		}
		if (BattleRecord_ != null)
		{
			num ^= BattleRecord.GetHashCode();
		}
		if (ArenaLocalParams_ != null)
		{
			num ^= ArenaLocalParams.GetHashCode();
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
		if (SaveDateTime != 0L)
		{
			_1.WriteRawTag(8);
			_1.WriteInt64(SaveDateTime);
		}
		if (BattleType != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(BattleType);
		}
		if (BattleRecord_ != null)
		{
			_1.WriteRawTag(26);
			_1.WriteMessage(BattleRecord);
		}
		if (ArenaLocalParams_ != null)
		{
			_1.WriteRawTag(34);
			_1.WriteMessage(ArenaLocalParams);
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
		if (SaveDateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SaveDateTime);
		}
		if (BattleType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BattleType);
		}
		if (BattleRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BattleRecord);
		}
		if (ArenaLocalParams_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ArenaLocalParams);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProBattleLocal _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.SaveDateTime != 0L)
		{
			SaveDateTime = _1.SaveDateTime;
		}
		if (_1.BattleType != 0)
		{
			BattleType = _1.BattleType;
		}
		if (_1.BattleRecord_ != null)
		{
			if (BattleRecord_ == null)
			{
				BattleRecord_ = new ProBattleRecord();
			}
			BattleRecord.MergeFrom(_1.BattleRecord);
		}
		if (_1.ArenaLocalParams_ != null)
		{
			if (ArenaLocalParams_ == null)
			{
				ArenaLocalParams_ = new ProBattlePVE4ArenaLocalParams();
			}
			ArenaLocalParams.MergeFrom(_1.ArenaLocalParams);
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
				SaveDateTime = _1.ReadInt64();
				break;
			case 16u:
				BattleType = _1.ReadInt32();
				break;
			case 26u:
				if (BattleRecord_ == null)
				{
					BattleRecord_ = new ProBattleRecord();
				}
				_1.ReadMessage(BattleRecord_);
				break;
			case 34u:
				if (ArenaLocalParams_ == null)
				{
					ArenaLocalParams_ = new ProBattlePVE4ArenaLocalParams();
				}
				_1.ReadMessage(ArenaLocalParams_);
				break;
			}
		}
	}
}
