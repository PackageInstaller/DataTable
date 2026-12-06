using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LKFOLKBOGIO : FNJFJGIKAEC, IMessage<LKFOLKBOGIO>, IMessage, IEquatable<LKFOLKBOGIO>, IDeepCloneable<LKFOLKBOGIO>
{
	private static readonly MessageParser<LKFOLKBOGIO> MMNJJHHIGGP = new MessageParser<LKFOLKBOGIO>(() => new LKFOLKBOGIO());

	public const int OEBIIDBBNPF = 1;

	private uint MFILALJJJKA;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LKFOLKBOGIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityBingoTaskReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ELGIOJOHDDO
	{
		get
		{
			return MFILALJJJKA;
		}
		set
		{
			MFILALJJJKA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				ELGIOJOHDDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ELGIOJOHDDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ELGIOJOHDDO);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LKFOLKBOGIO Clone()
	{
		return new LKFOLKBOGIO(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKFOLKBOGIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ELGIOJOHDDO != 0)
			{
				ELGIOJOHDDO = FAGMGGJEEDO.ELGIOJOHDDO;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ELGIOJOHDDO != 0)
		{
			num ^= ELGIOJOHDDO.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LKFOLKBOGIO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LKFOLKBOGIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ELGIOJOHDDO != FAGMGGJEEDO.ELGIOJOHDDO)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKFOLKBOGIO);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ELGIOJOHDDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ELGIOJOHDDO);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LKFOLKBOGIO(LKFOLKBOGIO FAGMGGJEEDO)
		: this()
	{
		MFILALJJJKA = FAGMGGJEEDO.MFILALJJJKA;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return ELGIOJOHDDO;
	}
}
