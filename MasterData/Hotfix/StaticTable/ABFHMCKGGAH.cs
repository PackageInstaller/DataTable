using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ABFHMCKGGAH : FNJFJGIKAEC, IMessage<ABFHMCKGGAH>, IMessage, IEquatable<ABFHMCKGGAH>, IDeepCloneable<ABFHMCKGGAH>
{
	private static readonly MessageParser<ABFHMCKGGAH> MMNJJHHIGGP = new MessageParser<ABFHMCKGGAH>(() => new ABFHMCKGGAH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BMNCJIOLBFJ = 2;

	private uint GBANFAABBEP;

	public const int DEDLBMJNDGD = 3;

	private uint FBDAEMBJPLF;

	public const int GIEAIGOJGJL = 4;

	private uint PJIMHHHNNNO;

	[DebuggerNonUserCode]
	public static MessageParser<ABFHMCKGGAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageTypeClassReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IIBEEHBKFDG
	{
		get
		{
			return GBANFAABBEP;
		}
		set
		{
			GBANFAABBEP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EOIJGNMFBBG
	{
		get
		{
			return FBDAEMBJPLF;
		}
		set
		{
			FBDAEMBJPLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLCMEBDCNEK
	{
		get
		{
			return PJIMHHHNNNO;
		}
		set
		{
			PJIMHHHNNNO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IPMJLMKAEGL => IIBEEHBKFDG;

	public uint MBEHNBHLCFN => EOIJGNMFBBG;

	public uint KBJHJGLDBND => PLCMEBDCNEK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(ABFHMCKGGAH FAGMGGJEEDO)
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
		if (IIBEEHBKFDG != FAGMGGJEEDO.IIBEEHBKFDG)
		{
			return false;
		}
		if (EOIJGNMFBBG != FAGMGGJEEDO.EOIJGNMFBBG)
		{
			return false;
		}
		if (PLCMEBDCNEK != FAGMGGJEEDO.PLCMEBDCNEK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ABFHMCKGGAH()
	{
	}

	[DebuggerNonUserCode]
	public ABFHMCKGGAH(ABFHMCKGGAH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GBANFAABBEP = FAGMGGJEEDO.GBANFAABBEP;
		FBDAEMBJPLF = FAGMGGJEEDO.FBDAEMBJPLF;
		PJIMHHHNNNO = FAGMGGJEEDO.PJIMHHHNNNO;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IIBEEHBKFDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIBEEHBKFDG);
		}
		if (EOIJGNMFBBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOIJGNMFBBG);
		}
		if (PLCMEBDCNEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLCMEBDCNEK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABFHMCKGGAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IIBEEHBKFDG != 0)
			{
				IIBEEHBKFDG = FAGMGGJEEDO.IIBEEHBKFDG;
			}
			if (FAGMGGJEEDO.EOIJGNMFBBG != 0)
			{
				EOIJGNMFBBG = FAGMGGJEEDO.EOIJGNMFBBG;
			}
			if (FAGMGGJEEDO.PLCMEBDCNEK != 0)
			{
				PLCMEBDCNEK = FAGMGGJEEDO.PLCMEBDCNEK;
			}
		}
	}

	[DebuggerNonUserCode]
	public ABFHMCKGGAH Clone()
	{
		return new ABFHMCKGGAH(this);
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
				IIBEEHBKFDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EOIJGNMFBBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PLCMEBDCNEK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABFHMCKGGAH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IIBEEHBKFDG != 0)
		{
			num ^= IIBEEHBKFDG.GetHashCode();
		}
		if (EOIJGNMFBBG != 0)
		{
			num ^= EOIJGNMFBBG.GetHashCode();
		}
		if (PLCMEBDCNEK != 0)
		{
			num ^= PLCMEBDCNEK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IIBEEHBKFDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IIBEEHBKFDG);
		}
		if (EOIJGNMFBBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EOIJGNMFBBG);
		}
		if (PLCMEBDCNEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PLCMEBDCNEK);
		}
	}
}
