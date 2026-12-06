using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FIIHKPPPKLA : FNJFJGIKAEC, IMessage<FIIHKPPPKLA>, IMessage, IEquatable<FIIHKPPPKLA>, IDeepCloneable<FIIHKPPPKLA>
{
	private static readonly MessageParser<FIIHKPPPKLA> MMNJJHHIGGP = new MessageParser<FIIHKPPPKLA>(() => new FIIHKPPPKLA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CAPHNECNMFL = 2;

	private uint NALAPEHBBNJ;

	public const int FOMHOHMPEDJ = 3;

	private EAOCDGOHLLM PHJBIGNKLGG;

	public const int ALLFMMKEGPC = 4;

	private long OLGJPOIBPMM;

	public const int PGMKJJLIDKN = 5;

	private long NCMKPEIOGBH;

	public const int KPKNHBOFNKJ = 6;

	private static readonly FieldCodec<uint> MDGGMFNOPBC = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> ICBMAKDANBF = new RepeatedField<uint>();

	public const int MOINEAANIEF = 7;

	private string EJAAPEFDGPF = "";

	public const int PLPNALNNPLA = 8;

	private long NJIPGFCPGPA;

	public const int JNNNKFKKBFP = 9;

	private long DANDOIBLDHN;

	[DebuggerNonUserCode]
	public static MessageParser<FIIHKPPPKLA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJFDOJOFELG
	{
		get
		{
			return NALAPEHBBNJ;
		}
		set
		{
			NALAPEHBBNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public EAOCDGOHLLM DAHIJIONOOD
	{
		get
		{
			return PHJBIGNKLGG;
		}
		set
		{
			PHJBIGNKLGG = value;
		}
	}

	[DebuggerNonUserCode]
	public long INGKKACELNO
	{
		get
		{
			return OLGJPOIBPMM;
		}
		set
		{
			OLGJPOIBPMM = value;
		}
	}

	[DebuggerNonUserCode]
	public long ONICPOLHFEP
	{
		get
		{
			return NCMKPEIOGBH;
		}
		set
		{
			NCMKPEIOGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JJJJFNFNCAI => ICBMAKDANBF;

	[DebuggerNonUserCode]
	public string KECGDIPOJIG
	{
		get
		{
			return EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public long PLIJGMOFBKP
	{
		get
		{
			return NJIPGFCPGPA;
		}
		set
		{
			NJIPGFCPGPA = value;
		}
	}

	[DebuggerNonUserCode]
	public long DOBAMINNGDG
	{
		get
		{
			return DANDOIBLDHN;
		}
		set
		{
			DANDOIBLDHN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HLIPHBIPNJE => BJFDOJOFELG;

	public EAOCDGOHLLM HBGJFAHPLDI => DAHIJIONOOD;

	public long PJGLDKEOBNI => INGKKACELNO;

	public long DPNEGCDHJHI => ONICPOLHFEP;

	public RepeatedField<uint> FJOHFBDLKDH => JJJJFNFNCAI;

	public string LGOIJLLEAIE => KECGDIPOJIG;

	public long GBFJGFJLHEG => PLIJGMOFBKP;

	public long ACBLKCMNIKN => DOBAMINNGDG;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FIIHKPPPKLA);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJFDOJOFELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJFDOJOFELG);
		}
		if (DAHIJIONOOD != EAOCDGOHLLM.None)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)DAHIJIONOOD);
		}
		if (INGKKACELNO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(INGKKACELNO);
		}
		if (ONICPOLHFEP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt64(ONICPOLHFEP);
		}
		ICBMAKDANBF.WriteTo(PIDKCNDGKEF, MDGGMFNOPBC);
		if (KECGDIPOJIG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(KECGDIPOJIG);
		}
		if (PLIJGMOFBKP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(PLIJGMOFBKP);
		}
		if (DOBAMINNGDG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(DOBAMINNGDG);
		}
	}

	[DebuggerNonUserCode]
	public FIIHKPPPKLA()
	{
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
				BJFDOJOFELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PHJBIGNKLGG = (EAOCDGOHLLM)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
				INGKKACELNO = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				ONICPOLHFEP = NJLELAOLJLP.ReadInt64();
				break;
			case 48u:
			case 50u:
				ICBMAKDANBF.AddEntriesFrom(NJLELAOLJLP, MDGGMFNOPBC);
				break;
			case 58u:
				KECGDIPOJIG = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				PLIJGMOFBKP = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				DOBAMINNGDG = NJLELAOLJLP.ReadInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FIIHKPPPKLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJFDOJOFELG != 0)
			{
				BJFDOJOFELG = FAGMGGJEEDO.BJFDOJOFELG;
			}
			if (FAGMGGJEEDO.DAHIJIONOOD != EAOCDGOHLLM.None)
			{
				DAHIJIONOOD = FAGMGGJEEDO.DAHIJIONOOD;
			}
			if (FAGMGGJEEDO.INGKKACELNO != 0L)
			{
				INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
			}
			if (FAGMGGJEEDO.ONICPOLHFEP != 0L)
			{
				ONICPOLHFEP = FAGMGGJEEDO.ONICPOLHFEP;
			}
			ICBMAKDANBF.Add(FAGMGGJEEDO.ICBMAKDANBF);
			if (FAGMGGJEEDO.KECGDIPOJIG.Length != 0)
			{
				KECGDIPOJIG = FAGMGGJEEDO.KECGDIPOJIG;
			}
			if (FAGMGGJEEDO.PLIJGMOFBKP != 0L)
			{
				PLIJGMOFBKP = FAGMGGJEEDO.PLIJGMOFBKP;
			}
			if (FAGMGGJEEDO.DOBAMINNGDG != 0L)
			{
				DOBAMINNGDG = FAGMGGJEEDO.DOBAMINNGDG;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJFDOJOFELG != 0)
		{
			num ^= BJFDOJOFELG.GetHashCode();
		}
		if (DAHIJIONOOD != EAOCDGOHLLM.None)
		{
			num ^= DAHIJIONOOD.GetHashCode();
		}
		if (INGKKACELNO != 0L)
		{
			num ^= INGKKACELNO.GetHashCode();
		}
		if (ONICPOLHFEP != 0L)
		{
			num ^= ONICPOLHFEP.GetHashCode();
		}
		num ^= ICBMAKDANBF.GetHashCode();
		if (KECGDIPOJIG.Length != 0)
		{
			num ^= KECGDIPOJIG.GetHashCode();
		}
		if (PLIJGMOFBKP != 0L)
		{
			num ^= PLIJGMOFBKP.GetHashCode();
		}
		if (DOBAMINNGDG != 0L)
		{
			num ^= DOBAMINNGDG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJFDOJOFELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJFDOJOFELG);
		}
		if (DAHIJIONOOD != EAOCDGOHLLM.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DAHIJIONOOD);
		}
		if (INGKKACELNO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(INGKKACELNO);
		}
		if (ONICPOLHFEP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ONICPOLHFEP);
		}
		num += ICBMAKDANBF.CalculateSize(MDGGMFNOPBC);
		if (KECGDIPOJIG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KECGDIPOJIG);
		}
		if (PLIJGMOFBKP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PLIJGMOFBKP);
		}
		if (DOBAMINNGDG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DOBAMINNGDG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FIIHKPPPKLA FAGMGGJEEDO)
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
		if (BJFDOJOFELG != FAGMGGJEEDO.BJFDOJOFELG)
		{
			return false;
		}
		if (DAHIJIONOOD != FAGMGGJEEDO.DAHIJIONOOD)
		{
			return false;
		}
		if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
		{
			return false;
		}
		if (ONICPOLHFEP != FAGMGGJEEDO.ONICPOLHFEP)
		{
			return false;
		}
		if (!ICBMAKDANBF.Equals(FAGMGGJEEDO.ICBMAKDANBF))
		{
			return false;
		}
		if (KECGDIPOJIG != FAGMGGJEEDO.KECGDIPOJIG)
		{
			return false;
		}
		if (PLIJGMOFBKP != FAGMGGJEEDO.PLIJGMOFBKP)
		{
			return false;
		}
		if (DOBAMINNGDG != FAGMGGJEEDO.DOBAMINNGDG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FIIHKPPPKLA(FIIHKPPPKLA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NALAPEHBBNJ = FAGMGGJEEDO.NALAPEHBBNJ;
		PHJBIGNKLGG = FAGMGGJEEDO.PHJBIGNKLGG;
		OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
		NCMKPEIOGBH = FAGMGGJEEDO.NCMKPEIOGBH;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF.Clone();
		EJAAPEFDGPF = FAGMGGJEEDO.EJAAPEFDGPF;
		NJIPGFCPGPA = FAGMGGJEEDO.NJIPGFCPGPA;
		DANDOIBLDHN = FAGMGGJEEDO.DANDOIBLDHN;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FIIHKPPPKLA Clone()
	{
		return new FIIHKPPPKLA(this);
	}
}
