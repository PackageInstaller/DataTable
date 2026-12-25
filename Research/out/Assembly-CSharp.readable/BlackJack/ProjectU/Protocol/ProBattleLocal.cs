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
	public ProBattleLocal(ProBattleLocal p1)
		: this()
	{
		SaveDateTime_ = p1.SaveDateTime_;
		BattleType_ = p1.BattleType_;
		BattleRecord_ = ((p1.BattleRecord_ != null) ? p1.BattleRecord_.Clone() : null);
		ArenaLocalParams_ = ((p1.ArenaLocalParams_ != null) ? p1.ArenaLocalParams_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProBattleLocal Clone()
	{
		return new ProBattleLocal(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ProBattleLocal);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProBattleLocal p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (SaveDateTime != p1.SaveDateTime)
		{
			return false;
		}
		if (BattleType != p1.BattleType)
		{
			return false;
		}
		if (!object.Equals(BattleRecord, p1.BattleRecord))
		{
			return false;
		}
		if (!object.Equals(ArenaLocalParams, p1.ArenaLocalParams))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (SaveDateTime != 0L)
		{
			p1.WriteRawTag(8);
			p1.WriteInt64(SaveDateTime);
		}
		if (BattleType != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(BattleType);
		}
		if (BattleRecord_ != null)
		{
			p1.WriteRawTag(26);
			p1.WriteMessage(BattleRecord);
		}
		if (ArenaLocalParams_ != null)
		{
			p1.WriteRawTag(34);
			p1.WriteMessage(ArenaLocalParams);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ProBattleLocal p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.SaveDateTime != 0L)
		{
			SaveDateTime = p1.SaveDateTime;
		}
		if (p1.BattleType != 0)
		{
			BattleType = p1.BattleType;
		}
		if (p1.BattleRecord_ != null)
		{
			if (BattleRecord_ == null)
			{
				BattleRecord_ = new ProBattleRecord();
			}
			BattleRecord.MergeFrom(p1.BattleRecord);
		}
		if (p1.ArenaLocalParams_ != null)
		{
			if (ArenaLocalParams_ == null)
			{
				ArenaLocalParams_ = new ProBattlePVE4ArenaLocalParams();
			}
			ArenaLocalParams.MergeFrom(p1.ArenaLocalParams);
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
			case 8u:
				SaveDateTime = p1.ReadInt64();
				break;
			case 16u:
				BattleType = p1.ReadInt32();
				break;
			case 26u:
				if (BattleRecord_ == null)
				{
					BattleRecord_ = new ProBattleRecord();
				}
				p1.ReadMessage(BattleRecord_);
				break;
			case 34u:
				if (ArenaLocalParams_ == null)
				{
					ArenaLocalParams_ = new ProBattlePVE4ArenaLocalParams();
				}
				p1.ReadMessage(ArenaLocalParams_);
				break;
			}
		}
	}
}
