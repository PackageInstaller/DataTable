using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DPIALEGEHPC : FNJFJGIKAEC, IMessage<DPIALEGEHPC>, IMessage, IEquatable<DPIALEGEHPC>, IDeepCloneable<DPIALEGEHPC>
{
	private static readonly MessageParser<DPIALEGEHPC> MMNJJHHIGGP = new MessageParser<DPIALEGEHPC>(() => new DPIALEGEHPC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GKENLLFCAKE = 2;

	private uint FPLMBOGHIBO;

	public const int OFKJFHPCGIK = 3;

	private uint FLNBBFMKILD;

	public const int EHNAKONEFOC = 4;

	private uint OKPBJOFNPLG;

	public const int FDNKCIDOFKF = 5;

	private static readonly FieldCodec<uint> MCNIBLDGLFJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> PLPEKEPPGGP = new RepeatedField<uint>();

	public const int IBHAIMNPIDD = 6;

	private static readonly FieldCodec<uint> HPKHKLAHKBB = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> LEHBFOIFNDA = new RepeatedField<uint>();

	public const int AGIPADHJOJB = 7;

	private static readonly FieldCodec<uint> HOCMHAOJFBP = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> DLFFAMEGPMD = new RepeatedField<uint>();

	public const int DILIDNHOFLB = 8;

	private uint DIANBCICGAP;

	[DebuggerNonUserCode]
	public static MessageParser<DPIALEGEHPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeMapLayerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint LAGMHNMEDPF
	{
		get
		{
			return FPLMBOGHIBO;
		}
		set
		{
			FPLMBOGHIBO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HLONONMPEDJ
	{
		get
		{
			return FLNBBFMKILD;
		}
		set
		{
			FLNBBFMKILD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMLLHNECHED
	{
		get
		{
			return OKPBJOFNPLG;
		}
		set
		{
			OKPBJOFNPLG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> KNHKDNILIGG => PLPEKEPPGGP;

	[DebuggerNonUserCode]
	public RepeatedField<uint> HCPDJJPAONE => LEHBFOIFNDA;

	[DebuggerNonUserCode]
	public RepeatedField<uint> ACBADPHIJFI => DLFFAMEGPMD;

	[DebuggerNonUserCode]
	public uint BNMEHJLNEGJ
	{
		get
		{
			return DIANBCICGAP;
		}
		set
		{
			DIANBCICGAP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ICNDEIKBNGG => LAGMHNMEDPF;

	public uint GBPNKCPJGCJ => HLONONMPEDJ;

	public uint IFBNBJDBGCH => OMLLHNECHED;

	public RepeatedField<uint> DDDLFFNACGN => KNHKDNILIGG;

	public RepeatedField<uint> GDIJFKJKOPG => HCPDJJPAONE;

	public RepeatedField<uint> BMOGPBDKOGI => ACBADPHIJFI;

	public uint AGBKNNMGFIC => BNMEHJLNEGJ;

	[DebuggerNonUserCode]
	public bool Equals(DPIALEGEHPC FAGMGGJEEDO)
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
		if (LAGMHNMEDPF != FAGMGGJEEDO.LAGMHNMEDPF)
		{
			return false;
		}
		if (HLONONMPEDJ != FAGMGGJEEDO.HLONONMPEDJ)
		{
			return false;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (!PLPEKEPPGGP.Equals(FAGMGGJEEDO.PLPEKEPPGGP))
		{
			return false;
		}
		if (!LEHBFOIFNDA.Equals(FAGMGGJEEDO.LEHBFOIFNDA))
		{
			return false;
		}
		if (!DLFFAMEGPMD.Equals(FAGMGGJEEDO.DLFFAMEGPMD))
		{
			return false;
		}
		if (BNMEHJLNEGJ != FAGMGGJEEDO.BNMEHJLNEGJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPIALEGEHPC);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				LAGMHNMEDPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HLONONMPEDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				PLPEKEPPGGP.AddEntriesFrom(NJLELAOLJLP, MCNIBLDGLFJ);
				break;
			case 48u:
			case 50u:
				LEHBFOIFNDA.AddEntriesFrom(NJLELAOLJLP, HPKHKLAHKBB);
				break;
			case 56u:
			case 58u:
				DLFFAMEGPMD.AddEntriesFrom(NJLELAOLJLP, HOCMHAOJFBP);
				break;
			case 64u:
				BNMEHJLNEGJ = NJLELAOLJLP.ReadUInt32();
				break;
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
		if (LAGMHNMEDPF != 0)
		{
			num ^= LAGMHNMEDPF.GetHashCode();
		}
		if (HLONONMPEDJ != 0)
		{
			num ^= HLONONMPEDJ.GetHashCode();
		}
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		num ^= PLPEKEPPGGP.GetHashCode();
		num ^= LEHBFOIFNDA.GetHashCode();
		num ^= DLFFAMEGPMD.GetHashCode();
		if (BNMEHJLNEGJ != 0)
		{
			num ^= BNMEHJLNEGJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DPIALEGEHPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LAGMHNMEDPF != 0)
			{
				LAGMHNMEDPF = FAGMGGJEEDO.LAGMHNMEDPF;
			}
			if (FAGMGGJEEDO.HLONONMPEDJ != 0)
			{
				HLONONMPEDJ = FAGMGGJEEDO.HLONONMPEDJ;
			}
			if (FAGMGGJEEDO.OMLLHNECHED != 0)
			{
				OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
			}
			PLPEKEPPGGP.Add(FAGMGGJEEDO.PLPEKEPPGGP);
			LEHBFOIFNDA.Add(FAGMGGJEEDO.LEHBFOIFNDA);
			DLFFAMEGPMD.Add(FAGMGGJEEDO.DLFFAMEGPMD);
			if (FAGMGGJEEDO.BNMEHJLNEGJ != 0)
			{
				BNMEHJLNEGJ = FAGMGGJEEDO.BNMEHJLNEGJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public DPIALEGEHPC()
	{
	}

	[DebuggerNonUserCode]
	public DPIALEGEHPC(DPIALEGEHPC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FPLMBOGHIBO = FAGMGGJEEDO.FPLMBOGHIBO;
		FLNBBFMKILD = FAGMGGJEEDO.FLNBBFMKILD;
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		PLPEKEPPGGP = FAGMGGJEEDO.PLPEKEPPGGP.Clone();
		LEHBFOIFNDA = FAGMGGJEEDO.LEHBFOIFNDA.Clone();
		DLFFAMEGPMD = FAGMGGJEEDO.DLFFAMEGPMD.Clone();
		DIANBCICGAP = FAGMGGJEEDO.DIANBCICGAP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LAGMHNMEDPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LAGMHNMEDPF);
		}
		if (HLONONMPEDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HLONONMPEDJ);
		}
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		PLPEKEPPGGP.WriteTo(PIDKCNDGKEF, MCNIBLDGLFJ);
		LEHBFOIFNDA.WriteTo(PIDKCNDGKEF, HPKHKLAHKBB);
		DLFFAMEGPMD.WriteTo(PIDKCNDGKEF, HOCMHAOJFBP);
		if (BNMEHJLNEGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(BNMEHJLNEGJ);
		}
	}

	[DebuggerNonUserCode]
	public DPIALEGEHPC Clone()
	{
		return new DPIALEGEHPC(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LAGMHNMEDPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAGMHNMEDPF);
		}
		if (HLONONMPEDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLONONMPEDJ);
		}
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		num += PLPEKEPPGGP.CalculateSize(MCNIBLDGLFJ);
		num += LEHBFOIFNDA.CalculateSize(HPKHKLAHKBB);
		num += DLFFAMEGPMD.CalculateSize(HOCMHAOJFBP);
		if (BNMEHJLNEGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNMEHJLNEGJ);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
