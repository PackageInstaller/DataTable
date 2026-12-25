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
	public SouShenBattleStartReq(SouShenBattleStartReq p1)
		: this()
	{
		FromGuildHall_ = p1.FromGuildHall_;
		Param1_ = p1.Param1_;
		Param2_ = p1.Param2_;
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public SouShenBattleStartReq Clone()
	{
		return new SouShenBattleStartReq(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as SouShenBattleStartReq);
	}

	[DebuggerNonUserCode]
	public bool Equals(SouShenBattleStartReq p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (FromGuildHall != p1.FromGuildHall)
		{
			return false;
		}
		if (Param1 != p1.Param1)
		{
			return false;
		}
		if (Param2 != p1.Param2)
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (FromGuildHall)
		{
			p1.WriteRawTag(80);
			p1.WriteBool(FromGuildHall);
		}
		if (Param1 != 0)
		{
			p1.WriteRawTag(88);
			p1.WriteInt32(Param1);
		}
		if (Param2 != 0)
		{
			p1.WriteRawTag(96);
			p1.WriteInt32(Param2);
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
	public void MergeFrom(SouShenBattleStartReq p1)
	{
		if (p1 != null)
		{
			if (p1.FromGuildHall)
			{
				FromGuildHall = p1.FromGuildHall;
			}
			if (p1.Param1 != 0)
			{
				Param1 = p1.Param1;
			}
			if (p1.Param2 != 0)
			{
				Param2 = p1.Param2;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
		}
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
			case 80u:
				FromGuildHall = p1.ReadBool();
				break;
			case 88u:
				Param1 = p1.ReadInt32();
				break;
			case 96u:
				Param2 = p1.ReadInt32();
				break;
			}
		}
	}
}
