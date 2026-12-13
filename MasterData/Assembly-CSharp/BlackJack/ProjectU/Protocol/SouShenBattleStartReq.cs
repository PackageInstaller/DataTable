using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class SouShenBattleStartReq : IMessage<SouShenBattleStartReq>, IMessage, IEquatable<SouShenBattleStartReq>, IDeepCloneable<SouShenBattleStartReq>
{
	private static readonly MessageParser<SouShenBattleStartReq> _parser = new MessageParser<SouShenBattleStartReq>(() => new SouShenBattleStartReq());

	private UnknownFieldSet _unknownFields;

	public const int FromGuildHallFieldNumber = 10;

	private bool FromGuildHall_;

	public const int Param1FieldNumber = 11;

	private int Param1_;

	public const int Param2FieldNumber = 12;

	private int Param2_;

	[DebuggerNonUserCode]
	public static MessageParser<SouShenBattleStartReq> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => SouShenReflection.Descriptor.MessageTypes.get_Item(38);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public bool FromGuildHall
	{
		get
		{
			return FromGuildHall_;
		}
		set
		{
			FromGuildHall_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param1
	{
		get
		{
			return Param1_;
		}
		set
		{
			Param1_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Param2
	{
		get
		{
			return Param2_;
		}
		set
		{
			Param2_ = value;
		}
	}

	[DebuggerNonUserCode]
	public SouShenBattleStartReq()
	{
	}

	[DebuggerNonUserCode]
	public SouShenBattleStartReq(SouShenBattleStartReq _1)
		: this()
	{
		FromGuildHall_ = _1.FromGuildHall_;
		Param1_ = _1.Param1_;
		Param2_ = _1.Param2_;
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenBattleStartReq Clone()
	{
		return new SouShenBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as SouShenBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenBattleStartReq _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (FromGuildHall != _1.FromGuildHall)
		{
			return false;
		}
		if (Param1 != _1.Param1)
		{
			return false;
		}
		if (Param2 != _1.Param2)
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FromGuildHall)
		{
			num ^= FromGuildHall.GetHashCode();
		}
		if (Param1 != 0)
		{
			num ^= Param1.GetHashCode();
		}
		if (Param2 != 0)
		{
			num ^= Param2.GetHashCode();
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
		if (FromGuildHall)
		{
			_1.WriteRawTag(80);
			_1.WriteBool(FromGuildHall);
		}
		if (Param1 != 0)
		{
			_1.WriteRawTag(88);
			_1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			_1.WriteRawTag(96);
			_1.WriteInt32(Param2);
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
		if (FromGuildHall)
		{
			num += 2;
		}
		if (Param1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param1);
		}
		if (Param2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Param2);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(SouShenBattleStartReq _1)
	{
		if (_1 != null)
		{
			if (_1.FromGuildHall)
			{
				FromGuildHall = _1.FromGuildHall;
			}
			if (_1.Param1 != 0)
			{
				Param1 = _1.Param1;
			}
			if (_1.Param2 != 0)
			{
				Param2 = _1.Param2;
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
			case 80u:
				FromGuildHall = _1.ReadBool();
				break;
			case 88u:
				Param1 = _1.ReadInt32();
				break;
			case 96u:
				Param2 = _1.ReadInt32();
				break;
			}
		}
	}
}
