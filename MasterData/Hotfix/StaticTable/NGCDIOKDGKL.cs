using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NGCDIOKDGKL : FNJFJGIKAEC, IMessage<NGCDIOKDGKL>, IMessage, IEquatable<NGCDIOKDGKL>, IDeepCloneable<NGCDIOKDGKL>
{
	private static readonly MessageParser<NGCDIOKDGKL> MMNJJHHIGGP = new MessageParser<NGCDIOKDGKL>(() => new NGCDIOKDGKL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GKEEHMAHCEP = 2;

	private double NMDICKOJJBA;

	public const int DANLLJGIAFD = 3;

	private double HHBPAEILMKC;

	public const int IBDANEAIKPI = 4;

	private double JFCMEMECAFO;

	public const int GDKHBOOJABM = 5;

	private int AGOIOPCCHFG;

	public const int IOCFAEIJOPK = 6;

	private double BCOLDFEMGLB;

	public const int PFKHBLIHFIN = 7;

	private int AKJKFMODNLK;

	[DebuggerNonUserCode]
	public static MessageParser<NGCDIOKDGKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MnShootMonsterInfoReflection.Descriptor.MessageTypes.get_Item(0);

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
	public double BFBEDEJDKAE
	{
		get
		{
			return NMDICKOJJBA;
		}
		set
		{
			NMDICKOJJBA = value;
		}
	}

	[DebuggerNonUserCode]
	public double BNDJMBCILGP
	{
		get
		{
			return HHBPAEILMKC;
		}
		set
		{
			HHBPAEILMKC = value;
		}
	}

	[DebuggerNonUserCode]
	public double JENMMJFKBCO
	{
		get
		{
			return JFCMEMECAFO;
		}
		set
		{
			JFCMEMECAFO = value;
		}
	}

	[DebuggerNonUserCode]
	public int FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	public double EMMCGCDJMGK
	{
		get
		{
			return BCOLDFEMGLB;
		}
		set
		{
			BCOLDFEMGLB = value;
		}
	}

	[DebuggerNonUserCode]
	public int ABPLNFNDJMJ
	{
		get
		{
			return AKJKFMODNLK;
		}
		set
		{
			AKJKFMODNLK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public double OMDAFKKJAKF => BFBEDEJDKAE;

	public double EHALGDLILPD => BNDJMBCILGP;

	public double GMLNMKJCLGK => JENMMJFKBCO;

	public int DFEOLOMNKLF => FNLEFMLEHNK;

	public double DANDNFKPJKD => EMMCGCDJMGK;

	public int ONLCJJECAOJ => ABPLNFNDJMJ;

	[DebuggerNonUserCode]
	public void MergeFrom(NGCDIOKDGKL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BFBEDEJDKAE != 0.0)
			{
				BFBEDEJDKAE = FAGMGGJEEDO.BFBEDEJDKAE;
			}
			if (FAGMGGJEEDO.BNDJMBCILGP != 0.0)
			{
				BNDJMBCILGP = FAGMGGJEEDO.BNDJMBCILGP;
			}
			if (FAGMGGJEEDO.JENMMJFKBCO != 0.0)
			{
				JENMMJFKBCO = FAGMGGJEEDO.JENMMJFKBCO;
			}
			if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
			{
				FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
			}
			if (FAGMGGJEEDO.EMMCGCDJMGK != 0.0)
			{
				EMMCGCDJMGK = FAGMGGJEEDO.EMMCGCDJMGK;
			}
			if (FAGMGGJEEDO.ABPLNFNDJMJ != 0)
			{
				ABPLNFNDJMJ = FAGMGGJEEDO.ABPLNFNDJMJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public NGCDIOKDGKL()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGCDIOKDGKL);
	}

	[DebuggerNonUserCode]
	public bool Equals(NGCDIOKDGKL FAGMGGJEEDO)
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
		if (BFBEDEJDKAE != FAGMGGJEEDO.BFBEDEJDKAE)
		{
			return false;
		}
		if (BNDJMBCILGP != FAGMGGJEEDO.BNDJMBCILGP)
		{
			return false;
		}
		if (JENMMJFKBCO != FAGMGGJEEDO.JENMMJFKBCO)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (EMMCGCDJMGK != FAGMGGJEEDO.EMMCGCDJMGK)
		{
			return false;
		}
		if (ABPLNFNDJMJ != FAGMGGJEEDO.ABPLNFNDJMJ)
		{
			return false;
		}
		return true;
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
			case 17u:
				BFBEDEJDKAE = NJLELAOLJLP.ReadDouble();
				break;
			case 25u:
				BNDJMBCILGP = NJLELAOLJLP.ReadDouble();
				break;
			case 33u:
				JENMMJFKBCO = NJLELAOLJLP.ReadDouble();
				break;
			case 40u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadInt32();
				break;
			case 49u:
				EMMCGCDJMGK = NJLELAOLJLP.ReadDouble();
				break;
			case 56u:
				ABPLNFNDJMJ = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NGCDIOKDGKL Clone()
	{
		return new NGCDIOKDGKL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BFBEDEJDKAE != 0.0)
		{
			num += 9;
		}
		if (BNDJMBCILGP != 0.0)
		{
			num += 9;
		}
		if (JENMMJFKBCO != 0.0)
		{
			num += 9;
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FNLEFMLEHNK);
		}
		if (EMMCGCDJMGK != 0.0)
		{
			num += 9;
		}
		if (ABPLNFNDJMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ABPLNFNDJMJ);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BFBEDEJDKAE != 0.0)
		{
			num ^= BFBEDEJDKAE.GetHashCode();
		}
		if (BNDJMBCILGP != 0.0)
		{
			num ^= BNDJMBCILGP.GetHashCode();
		}
		if (JENMMJFKBCO != 0.0)
		{
			num ^= JENMMJFKBCO.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (EMMCGCDJMGK != 0.0)
		{
			num ^= EMMCGCDJMGK.GetHashCode();
		}
		if (ABPLNFNDJMJ != 0)
		{
			num ^= ABPLNFNDJMJ.GetHashCode();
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
		if (BFBEDEJDKAE != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(17);
			PIDKCNDGKEF.WriteDouble(BFBEDEJDKAE);
		}
		if (BNDJMBCILGP != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(25);
			PIDKCNDGKEF.WriteDouble(BNDJMBCILGP);
		}
		if (JENMMJFKBCO != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(33);
			PIDKCNDGKEF.WriteDouble(JENMMJFKBCO);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(FNLEFMLEHNK);
		}
		if (EMMCGCDJMGK != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(49);
			PIDKCNDGKEF.WriteDouble(EMMCGCDJMGK);
		}
		if (ABPLNFNDJMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(ABPLNFNDJMJ);
		}
	}

	[DebuggerNonUserCode]
	public NGCDIOKDGKL(NGCDIOKDGKL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NMDICKOJJBA = FAGMGGJEEDO.NMDICKOJJBA;
		HHBPAEILMKC = FAGMGGJEEDO.HHBPAEILMKC;
		JFCMEMECAFO = FAGMGGJEEDO.JFCMEMECAFO;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		BCOLDFEMGLB = FAGMGGJEEDO.BCOLDFEMGLB;
		AKJKFMODNLK = FAGMGGJEEDO.AKJKFMODNLK;
	}
}
