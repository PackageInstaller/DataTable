using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CAHCJNLEOII : FNJFJGIKAEC, IMessage<CAHCJNLEOII>, IMessage, IEquatable<CAHCJNLEOII>, IDeepCloneable<CAHCJNLEOII>
{
	private static readonly MessageParser<CAHCJNLEOII> MMNJJHHIGGP = new MessageParser<CAHCJNLEOII>(() => new CAHCJNLEOII());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CMCCFDCPPBE = 2;

	private uint JMGIEHICMJF;

	public const int FDKHLMIMDFN = 3;

	private uint KNMOEHPGIFE;

	public const int HGDPAEDOMCG = 4;

	private uint NPLJLMHKGDE;

	public const int LIJHINFLEMJ = 5;

	private uint ECIPABADPCL;

	public const int MJCJLOAFPFI = 6;

	private uint AOMKBPKBIDH;

	public const int KKBKBBKKLKA = 7;

	private uint EEFAPAHAGDB;

	public const int IFLOEGGMMKO = 8;

	private uint IGMLLCNPGGA;

	[DebuggerNonUserCode]
	public static MessageParser<CAHCJNLEOII> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameGReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NCOMDIFMKLO
	{
		get
		{
			return JMGIEHICMJF;
		}
		set
		{
			JMGIEHICMJF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JIPCEGJDGIF
	{
		get
		{
			return ECIPABADPCL;
		}
		set
		{
			ECIPABADPCL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ENNDLHPAPOI
	{
		get
		{
			return AOMKBPKBIDH;
		}
		set
		{
			AOMKBPKBIDH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHHLABLAJLG
	{
		get
		{
			return EEFAPAHAGDB;
		}
		set
		{
			EEFAPAHAGDB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CPHLGNJGCEM
	{
		get
		{
			return IGMLLCNPGGA;
		}
		set
		{
			IGMLLCNPGGA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLKCKALJPPC => NCOMDIFMKLO;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint HKBKMKOIBMD => OIHOGHDOJED;

	public uint EIDLLAIHCCC => JIPCEGJDGIF;

	public uint NBCMIIHIEAJ => ENNDLHPAPOI;

	public uint HAGJPPHPKDO => NHHLABLAJLG;

	public uint GGFDJIOBLGG => CPHLGNJGCEM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NCOMDIFMKLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NCOMDIFMKLO);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (OIHOGHDOJED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIHOGHDOJED);
		}
		if (JIPCEGJDGIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JIPCEGJDGIF);
		}
		if (ENNDLHPAPOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENNDLHPAPOI);
		}
		if (NHHLABLAJLG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHHLABLAJLG);
		}
		if (CPHLGNJGCEM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CPHLGNJGCEM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(CAHCJNLEOII FAGMGGJEEDO)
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
		if (NCOMDIFMKLO != FAGMGGJEEDO.NCOMDIFMKLO)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		if (JIPCEGJDGIF != FAGMGGJEEDO.JIPCEGJDGIF)
		{
			return false;
		}
		if (ENNDLHPAPOI != FAGMGGJEEDO.ENNDLHPAPOI)
		{
			return false;
		}
		if (NHHLABLAJLG != FAGMGGJEEDO.NHHLABLAJLG)
		{
			return false;
		}
		if (CPHLGNJGCEM != FAGMGGJEEDO.CPHLGNJGCEM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public CAHCJNLEOII Clone()
	{
		return new CAHCJNLEOII(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NCOMDIFMKLO != 0)
		{
			num ^= NCOMDIFMKLO.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (OIHOGHDOJED != 0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		if (JIPCEGJDGIF != 0)
		{
			num ^= JIPCEGJDGIF.GetHashCode();
		}
		if (ENNDLHPAPOI != 0)
		{
			num ^= ENNDLHPAPOI.GetHashCode();
		}
		if (NHHLABLAJLG != 0)
		{
			num ^= NHHLABLAJLG.GetHashCode();
		}
		if (CPHLGNJGCEM != 0)
		{
			num ^= CPHLGNJGCEM.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				NCOMDIFMKLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OIHOGHDOJED = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				JIPCEGJDGIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ENNDLHPAPOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				NHHLABLAJLG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				CPHLGNJGCEM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public CAHCJNLEOII(CAHCJNLEOII FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JMGIEHICMJF = FAGMGGJEEDO.JMGIEHICMJF;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
		ECIPABADPCL = FAGMGGJEEDO.ECIPABADPCL;
		AOMKBPKBIDH = FAGMGGJEEDO.AOMKBPKBIDH;
		EEFAPAHAGDB = FAGMGGJEEDO.EEFAPAHAGDB;
		IGMLLCNPGGA = FAGMGGJEEDO.IGMLLCNPGGA;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NCOMDIFMKLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NCOMDIFMKLO);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (OIHOGHDOJED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OIHOGHDOJED);
		}
		if (JIPCEGJDGIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JIPCEGJDGIF);
		}
		if (ENNDLHPAPOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(ENNDLHPAPOI);
		}
		if (NHHLABLAJLG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NHHLABLAJLG);
		}
		if (CPHLGNJGCEM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CPHLGNJGCEM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAHCJNLEOII);
	}

	[DebuggerNonUserCode]
	public CAHCJNLEOII()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CAHCJNLEOII FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NCOMDIFMKLO != 0)
			{
				NCOMDIFMKLO = FAGMGGJEEDO.NCOMDIFMKLO;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
			}
			if (FAGMGGJEEDO.JIPCEGJDGIF != 0)
			{
				JIPCEGJDGIF = FAGMGGJEEDO.JIPCEGJDGIF;
			}
			if (FAGMGGJEEDO.ENNDLHPAPOI != 0)
			{
				ENNDLHPAPOI = FAGMGGJEEDO.ENNDLHPAPOI;
			}
			if (FAGMGGJEEDO.NHHLABLAJLG != 0)
			{
				NHHLABLAJLG = FAGMGGJEEDO.NHHLABLAJLG;
			}
			if (FAGMGGJEEDO.CPHLGNJGCEM != 0)
			{
				CPHLGNJGCEM = FAGMGGJEEDO.CPHLGNJGCEM;
			}
		}
	}
}
