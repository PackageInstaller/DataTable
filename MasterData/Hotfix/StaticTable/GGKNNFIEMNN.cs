using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GGKNNFIEMNN : FNJFJGIKAEC, IMessage<GGKNNFIEMNN>, IMessage, IEquatable<GGKNNFIEMNN>, IDeepCloneable<GGKNNFIEMNN>
{
	private static readonly MessageParser<GGKNNFIEMNN> MMNJJHHIGGP = new MessageParser<GGKNNFIEMNN>(() => new GGKNNFIEMNN());

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int MJKOOOBKBDP = 2;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int NJDEIOOJMFH = 3;

	private string PNPIOCLPHAB = "";

	public const int LOKJDLNMGME = 4;

	private string FAPELGCMILD = "";

	public const int AAHNNJBGIPJ = 5;

	private string GEGBNPLJBPK = "";

	public const int EKKEPAECDJJ = 6;

	private string MECFNKCOKOP = "";

	[DebuggerNonUserCode]
	public static MessageParser<GGKNNFIEMNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExplorationMapReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI OMIBMHHMEMM
	{
		get
		{
			return KCBCLDAGKAK;
		}
		set
		{
			KCBCLDAGKAK = value;
		}
	}

	[DebuggerNonUserCode]
	public string BHCLGMLKKGF
	{
		get
		{
			return PNPIOCLPHAB;
		}
		set
		{
			PNPIOCLPHAB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DLDENPJKBFL
	{
		get
		{
			return FAPELGCMILD;
		}
		set
		{
			FAPELGCMILD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BJJGDPCHOAM
	{
		get
		{
			return GEGBNPLJBPK;
		}
		set
		{
			GEGBNPLJBPK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LODJPCBAHLH
	{
		get
		{
			return MECFNKCOKOP;
		}
		set
		{
			MECFNKCOKOP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string OFCGONAHHGK => BHCLGMLKKGF;

	public string GKGCJCCEELN => DLDENPJKBFL;

	public string CFBHJKEPCKK => BJJGDPCHOAM;

	public string KAEADHJHHAF => LODJPCBAHLH;

	[DebuggerNonUserCode]
	public GGKNNFIEMNN Clone()
	{
		return new GGKNNFIEMNN(this);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 26u:
				BHCLGMLKKGF = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				DLDENPJKBFL = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BJJGDPCHOAM = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				LODJPCBAHLH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BHCLGMLKKGF);
		}
		if (DLDENPJKBFL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DLDENPJKBFL);
		}
		if (BJJGDPCHOAM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BJJGDPCHOAM);
		}
		if (LODJPCBAHLH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(LODJPCBAHLH);
		}
	}

	public override long GetID()
	{
		return GICFPAGICGE;
	}

	[DebuggerNonUserCode]
	public bool Equals(GGKNNFIEMNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (BHCLGMLKKGF != FAGMGGJEEDO.BHCLGMLKKGF)
		{
			return false;
		}
		if (DLDENPJKBFL != FAGMGGJEEDO.DLDENPJKBFL)
		{
			return false;
		}
		if (BJJGDPCHOAM != FAGMGGJEEDO.BJJGDPCHOAM)
		{
			return false;
		}
		if (LODJPCBAHLH != FAGMGGJEEDO.LODJPCBAHLH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGKNNFIEMNN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GGKNNFIEMNN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.BHCLGMLKKGF.Length != 0)
		{
			BHCLGMLKKGF = FAGMGGJEEDO.BHCLGMLKKGF;
		}
		if (FAGMGGJEEDO.DLDENPJKBFL.Length != 0)
		{
			DLDENPJKBFL = FAGMGGJEEDO.DLDENPJKBFL;
		}
		if (FAGMGGJEEDO.BJJGDPCHOAM.Length != 0)
		{
			BJJGDPCHOAM = FAGMGGJEEDO.BJJGDPCHOAM;
		}
		if (FAGMGGJEEDO.LODJPCBAHLH.Length != 0)
		{
			LODJPCBAHLH = FAGMGGJEEDO.LODJPCBAHLH;
		}
	}

	[DebuggerNonUserCode]
	public GGKNNFIEMNN(GGKNNFIEMNN FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		PNPIOCLPHAB = FAGMGGJEEDO.PNPIOCLPHAB;
		FAPELGCMILD = FAGMGGJEEDO.FAPELGCMILD;
		GEGBNPLJBPK = FAGMGGJEEDO.GEGBNPLJBPK;
		MECFNKCOKOP = FAGMGGJEEDO.MECFNKCOKOP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num ^= BHCLGMLKKGF.GetHashCode();
		}
		if (DLDENPJKBFL.Length != 0)
		{
			num ^= DLDENPJKBFL.GetHashCode();
		}
		if (BJJGDPCHOAM.Length != 0)
		{
			num ^= BJJGDPCHOAM.GetHashCode();
		}
		if (LODJPCBAHLH.Length != 0)
		{
			num ^= LODJPCBAHLH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (BHCLGMLKKGF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BHCLGMLKKGF);
		}
		if (DLDENPJKBFL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DLDENPJKBFL);
		}
		if (BJJGDPCHOAM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJJGDPCHOAM);
		}
		if (LODJPCBAHLH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LODJPCBAHLH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public GGKNNFIEMNN()
	{
	}
}
