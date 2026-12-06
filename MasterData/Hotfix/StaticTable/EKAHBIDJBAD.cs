using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EKAHBIDJBAD : FNJFJGIKAEC, IMessage<EKAHBIDJBAD>, IMessage, IEquatable<EKAHBIDJBAD>, IDeepCloneable<EKAHBIDJBAD>
{
	private static readonly MessageParser<EKAHBIDJBAD> MMNJJHHIGGP = new MessageParser<EKAHBIDJBAD>(() => new EKAHBIDJBAD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PONOKGEPKOG = 2;

	private uint ANKENFMPIKA;

	public const int GEBLPNAPFLF = 3;

	private uint DDEBCNCLPHI;

	public const int OIJLNLBIEJP = 4;

	private uint HJBEGHJDDOO;

	public const int LBBAEKIPIIC = 5;

	private uint MKHLEKOOBDA;

	[DebuggerNonUserCode]
	public static MessageParser<EKAHBIDJBAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlAiReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKKCENBMFKI
	{
		get
		{
			return ANKENFMPIKA;
		}
		set
		{
			ANKENFMPIKA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OAAMLLMPFEG
	{
		get
		{
			return DDEBCNCLPHI;
		}
		set
		{
			DDEBCNCLPHI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LIGOMHAEAJE
	{
		get
		{
			return HJBEGHJDDOO;
		}
		set
		{
			HJBEGHJDDOO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MLKAFMJFEAN
	{
		get
		{
			return MKHLEKOOBDA;
		}
		set
		{
			MKHLEKOOBDA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HOLGLJJKALN => KKKCENBMFKI;

	public uint KANELBCBFDM => OAAMLLMPFEG;

	public uint KHOPJJMFGHI => LIGOMHAEAJE;

	public uint IOKDJIBBDGB => MLKAFMJFEAN;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KKKCENBMFKI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKKCENBMFKI);
		}
		if (OAAMLLMPFEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAAMLLMPFEG);
		}
		if (LIGOMHAEAJE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LIGOMHAEAJE);
		}
		if (MLKAFMJFEAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLKAFMJFEAN);
		}
		return num;
	}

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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KKKCENBMFKI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OAAMLLMPFEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LIGOMHAEAJE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MLKAFMJFEAN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EKAHBIDJBAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (KKKCENBMFKI != FAGMGGJEEDO.KKKCENBMFKI)
		{
			return false;
		}
		if (OAAMLLMPFEG != FAGMGGJEEDO.OAAMLLMPFEG)
		{
			return false;
		}
		if (LIGOMHAEAJE != FAGMGGJEEDO.LIGOMHAEAJE)
		{
			return false;
		}
		if (MLKAFMJFEAN != FAGMGGJEEDO.MLKAFMJFEAN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public EKAHBIDJBAD()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public EKAHBIDJBAD Clone()
	{
		return new EKAHBIDJBAD(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKAHBIDJBAD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (KKKCENBMFKI != 0)
		{
			num ^= KKKCENBMFKI.GetHashCode();
		}
		if (OAAMLLMPFEG != 0)
		{
			num ^= OAAMLLMPFEG.GetHashCode();
		}
		if (LIGOMHAEAJE != 0)
		{
			num ^= LIGOMHAEAJE.GetHashCode();
		}
		if (MLKAFMJFEAN != 0)
		{
			num ^= MLKAFMJFEAN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EKAHBIDJBAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KKKCENBMFKI != 0)
			{
				KKKCENBMFKI = FAGMGGJEEDO.KKKCENBMFKI;
			}
			if (FAGMGGJEEDO.OAAMLLMPFEG != 0)
			{
				OAAMLLMPFEG = FAGMGGJEEDO.OAAMLLMPFEG;
			}
			if (FAGMGGJEEDO.LIGOMHAEAJE != 0)
			{
				LIGOMHAEAJE = FAGMGGJEEDO.LIGOMHAEAJE;
			}
			if (FAGMGGJEEDO.MLKAFMJFEAN != 0)
			{
				MLKAFMJFEAN = FAGMGGJEEDO.MLKAFMJFEAN;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EKAHBIDJBAD(EKAHBIDJBAD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANKENFMPIKA = FAGMGGJEEDO.ANKENFMPIKA;
		DDEBCNCLPHI = FAGMGGJEEDO.DDEBCNCLPHI;
		HJBEGHJDDOO = FAGMGGJEEDO.HJBEGHJDDOO;
		MKHLEKOOBDA = FAGMGGJEEDO.MKHLEKOOBDA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KKKCENBMFKI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KKKCENBMFKI);
		}
		if (OAAMLLMPFEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OAAMLLMPFEG);
		}
		if (LIGOMHAEAJE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LIGOMHAEAJE);
		}
		if (MLKAFMJFEAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MLKAFMJFEAN);
		}
	}
}
