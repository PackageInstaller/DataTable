using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NEFEGBEILOI : FNJFJGIKAEC, IMessage<NEFEGBEILOI>, IMessage, IEquatable<NEFEGBEILOI>, IDeepCloneable<NEFEGBEILOI>
{
	private static readonly MessageParser<NEFEGBEILOI> MMNJJHHIGGP = new MessageParser<NEFEGBEILOI>(() => new NEFEGBEILOI());

	public const int MBKDANLEPDK = 1;

	private uint GCMIOPOCHGH;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	public const int APIBCBIAAGK = 4;

	private static readonly FieldCodec<uint> LLBPJCABHPG = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> FGFGGBCJABB = new RepeatedField<uint>();

	public const int MNDKGPGFEIH = 5;

	private static readonly FieldCodec<uint> FHCBNHAPLGH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CJAABEBGPPB = new RepeatedField<uint>();

	public const int CHBIJOLAIHG = 6;

	private uint PGPJICNIKLI;

	[DebuggerNonUserCode]
	public static MessageParser<NEFEGBEILOI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AutoLockReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> DIBGGMDKABI => FGFGGBCJABB;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IBMDJBHLJBM => CJAABEBGPPB;

	[DebuggerNonUserCode]
	public uint FPKMLNMLAIN
	{
		get
		{
			return PGPJICNIKLI;
		}
		set
		{
			PGPJICNIKLI = value;
		}
	}

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string HJANMMINPGN => GPCAEFFCAME;

	public RepeatedField<uint> NLNLMMJKFDF => DIBGGMDKABI;

	public RepeatedField<uint> DMPHJPKPKDO => IBMDJBHLJBM;

	public uint NIBMIHMLJGD => FPKMLNMLAIN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(NEFEGBEILOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (!FGFGGBCJABB.Equals(FAGMGGJEEDO.FGFGGBCJABB))
		{
			return false;
		}
		if (!CJAABEBGPPB.Equals(FAGMGGJEEDO.CJAABEBGPPB))
		{
			return false;
		}
		if (FPKMLNMLAIN != FAGMGGJEEDO.FPKMLNMLAIN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		num += FGFGGBCJABB.CalculateSize(LLBPJCABHPG);
		num += CJAABEBGPPB.CalculateSize(FHCBNHAPLGH);
		if (FPKMLNMLAIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FPKMLNMLAIN);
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
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 32u:
			case 34u:
				FGFGGBCJABB.AddEntriesFrom(NJLELAOLJLP, LLBPJCABHPG);
				break;
			case 40u:
			case 42u:
				CJAABEBGPPB.AddEntriesFrom(NJLELAOLJLP, FHCBNHAPLGH);
				break;
			case 48u:
				FPKMLNMLAIN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NEFEGBEILOI(NEFEGBEILOI FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		FGFGGBCJABB = FAGMGGJEEDO.FGFGGBCJABB.Clone();
		CJAABEBGPPB = FAGMGGJEEDO.CJAABEBGPPB.Clone();
		PGPJICNIKLI = FAGMGGJEEDO.PGPJICNIKLI;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		FGFGGBCJABB.WriteTo(PIDKCNDGKEF, LLBPJCABHPG);
		CJAABEBGPPB.WriteTo(PIDKCNDGKEF, FHCBNHAPLGH);
		if (FPKMLNMLAIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FPKMLNMLAIN);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		num ^= FGFGGBCJABB.GetHashCode();
		num ^= CJAABEBGPPB.GetHashCode();
		if (FPKMLNMLAIN != 0)
		{
			num ^= FPKMLNMLAIN.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return NLCEOGLCJCH;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEFEGBEILOI);
	}

	[DebuggerNonUserCode]
	public NEFEGBEILOI()
	{
	}

	[DebuggerNonUserCode]
	public NEFEGBEILOI Clone()
	{
		return new NEFEGBEILOI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NEFEGBEILOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
			{
				GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
			}
			FGFGGBCJABB.Add(FAGMGGJEEDO.FGFGGBCJABB);
			CJAABEBGPPB.Add(FAGMGGJEEDO.CJAABEBGPPB);
			if (FAGMGGJEEDO.FPKMLNMLAIN != 0)
			{
				FPKMLNMLAIN = FAGMGGJEEDO.FPKMLNMLAIN;
			}
		}
	}
}
