using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IAECLCFMGFI : FNJFJGIKAEC, IMessage<IAECLCFMGFI>, IMessage, IEquatable<IAECLCFMGFI>, IDeepCloneable<IAECLCFMGFI>
{
	private static readonly MessageParser<IAECLCFMGFI> MMNJJHHIGGP = new MessageParser<IAECLCFMGFI>(() => new IAECLCFMGFI());

	public const int MIEOHHEGMIH = 1;

	private int NAJBBPEDLOM;

	public const int AHHMKHEDDBB = 2;

	private JPKBLHJDOAI MKHJOKPMOGM;

	public const int ENKEAJJFBOI = 3;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int ECKECIBJHCI = 4;

	private string BJDMHGMOCKL = "";

	public const int NHHODFNMDPI = 5;

	private string MOGOBOFNLAN = "";

	public const int EBOHCBDFCEB = 6;

	private int BMMBHNMIMOH;

	public const int HFNEDOLDPOE = 7;

	private int JCJCNHJNLHA;

	public const int BPNOIPFBALI = 8;

	private int IMFNGJDFPGM;

	public const int FMGNKAJDPBA = 9;

	private static readonly FieldCodec<int> MMPKDEELKCB = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> OCIPLJODEJI = new RepeatedField<int>();

	public const int KIPNPFBMNBI = 10;

	private string EKHGAGHMJBF = "";

	public const int ODEAHHDGAJO = 11;

	private bool FJFFBMFHAJJ;

	[DebuggerNonUserCode]
	public static MessageParser<IAECLCFMGFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessBuffReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int BJHIGAPDGBP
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
	public JPKBLHJDOAI OCOOAOBGNGM
	{
		get
		{
			return MKHJOKPMOGM;
		}
		set
		{
			MKHJOKPMOGM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = value;
		}
	}

	[DebuggerNonUserCode]
	public string FJGEBJEBPJG
	{
		get
		{
			return BJDMHGMOCKL;
		}
		set
		{
			BJDMHGMOCKL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KNNLEEGHJAI
	{
		get
		{
			return MOGOBOFNLAN;
		}
		set
		{
			MOGOBOFNLAN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int AMJKFOBFANP
	{
		get
		{
			return BMMBHNMIMOH;
		}
		set
		{
			BMMBHNMIMOH = value;
		}
	}

	[DebuggerNonUserCode]
	public int BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public int HPIHCGIDDIL
	{
		get
		{
			return IMFNGJDFPGM;
		}
		set
		{
			IMFNGJDFPGM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> DIODKDCNOPM => OCIPLJODEJI;

	[DebuggerNonUserCode]
	public string JJKJECDMNJC
	{
		get
		{
			return EKHGAGHMJBF;
		}
		set
		{
			EKHGAGHMJBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool GJJNKLPFNPA
	{
		get
		{
			return FJFFBMFHAJJ;
		}
		set
		{
			FJFFBMFHAJJ = value;
		}
	}

	public int IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI NMINKOKIIGE => OCOOAOBGNGM;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public string LMPKNNDBFFF => FJGEBJEBPJG;

	public string AKPDMDMOEBL => KNNLEEGHJAI;

	public int NLANGODLLBN => AMJKFOBFANP;

	public int NLNIODAMACF => BJHCINKIEBB;

	public int PNENHJNNDGN => HPIHCGIDDIL;

	public RepeatedField<int> FOALNGBDNFN => DIODKDCNOPM;

	public string OBHALDKOFLJ => JJKJECDMNJC;

	public bool MHONCDIIHLG => GJJNKLPFNPA;

	[DebuggerNonUserCode]
	public bool Equals(IAECLCFMGFI FAGMGGJEEDO)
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
		if (!object.Equals(OCOOAOBGNGM, FAGMGGJEEDO.OCOOAOBGNGM))
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (FJGEBJEBPJG != FAGMGGJEEDO.FJGEBJEBPJG)
		{
			return false;
		}
		if (KNNLEEGHJAI != FAGMGGJEEDO.KNNLEEGHJAI)
		{
			return false;
		}
		if (AMJKFOBFANP != FAGMGGJEEDO.AMJKFOBFANP)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (HPIHCGIDDIL != FAGMGGJEEDO.HPIHCGIDDIL)
		{
			return false;
		}
		if (!OCIPLJODEJI.Equals(FAGMGGJEEDO.OCIPLJODEJI))
		{
			return false;
		}
		if (JJKJECDMNJC != FAGMGGJEEDO.JJKJECDMNJC)
		{
			return false;
		}
		if (GJJNKLPFNPA != FAGMGGJEEDO.GJJNKLPFNPA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHIGAPDGBP);
		}
		if (MKHJOKPMOGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OCOOAOBGNGM);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (FJGEBJEBPJG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FJGEBJEBPJG);
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNNLEEGHJAI);
		}
		if (AMJKFOBFANP != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AMJKFOBFANP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BJHCINKIEBB);
		}
		if (HPIHCGIDDIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPIHCGIDDIL);
		}
		num += OCIPLJODEJI.CalculateSize(MMPKDEELKCB);
		if (JJKJECDMNJC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJKJECDMNJC);
		}
		if (GJJNKLPFNPA)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BJHIGAPDGBP);
		}
		if (MKHJOKPMOGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OCOOAOBGNGM);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (FJGEBJEBPJG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(FJGEBJEBPJG);
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(KNNLEEGHJAI);
		}
		if (AMJKFOBFANP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(AMJKFOBFANP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(BJHCINKIEBB);
		}
		if (HPIHCGIDDIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt32(HPIHCGIDDIL);
		}
		OCIPLJODEJI.WriteTo(PIDKCNDGKEF, MMPKDEELKCB);
		if (JJKJECDMNJC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(JJKJECDMNJC);
		}
		if (GJJNKLPFNPA)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteBool(GJJNKLPFNPA);
		}
	}

	[DebuggerNonUserCode]
	public IAECLCFMGFI()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IAECLCFMGFI(IAECLCFMGFI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OCOOAOBGNGM = ((FAGMGGJEEDO.MKHJOKPMOGM != null) ? FAGMGGJEEDO.OCOOAOBGNGM.Clone() : null);
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		BJDMHGMOCKL = FAGMGGJEEDO.BJDMHGMOCKL;
		MOGOBOFNLAN = FAGMGGJEEDO.MOGOBOFNLAN;
		BMMBHNMIMOH = FAGMGGJEEDO.BMMBHNMIMOH;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		IMFNGJDFPGM = FAGMGGJEEDO.IMFNGJDFPGM;
		OCIPLJODEJI = FAGMGGJEEDO.OCIPLJODEJI.Clone();
		EKHGAGHMJBF = FAGMGGJEEDO.EKHGAGHMJBF;
		FJFFBMFHAJJ = FAGMGGJEEDO.FJFFBMFHAJJ;
	}

	[DebuggerNonUserCode]
	public IAECLCFMGFI Clone()
	{
		return new IAECLCFMGFI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MKHJOKPMOGM != null)
		{
			num ^= OCOOAOBGNGM.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (FJGEBJEBPJG.Length != 0)
		{
			num ^= FJGEBJEBPJG.GetHashCode();
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			num ^= KNNLEEGHJAI.GetHashCode();
		}
		if (AMJKFOBFANP != 0)
		{
			num ^= AMJKFOBFANP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (HPIHCGIDDIL != 0)
		{
			num ^= HPIHCGIDDIL.GetHashCode();
		}
		num ^= OCIPLJODEJI.GetHashCode();
		if (JJKJECDMNJC.Length != 0)
		{
			num ^= JJKJECDMNJC.GetHashCode();
		}
		if (GJJNKLPFNPA)
		{
			num ^= GJJNKLPFNPA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IAECLCFMGFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MKHJOKPMOGM != null)
		{
			if (MKHJOKPMOGM == null)
			{
				MKHJOKPMOGM = new JPKBLHJDOAI();
			}
			OCOOAOBGNGM.MergeFrom(FAGMGGJEEDO.OCOOAOBGNGM);
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.FJGEBJEBPJG.Length != 0)
		{
			FJGEBJEBPJG = FAGMGGJEEDO.FJGEBJEBPJG;
		}
		if (FAGMGGJEEDO.KNNLEEGHJAI.Length != 0)
		{
			KNNLEEGHJAI = FAGMGGJEEDO.KNNLEEGHJAI;
		}
		if (FAGMGGJEEDO.AMJKFOBFANP != 0)
		{
			AMJKFOBFANP = FAGMGGJEEDO.AMJKFOBFANP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.HPIHCGIDDIL != 0)
		{
			HPIHCGIDDIL = FAGMGGJEEDO.HPIHCGIDDIL;
		}
		OCIPLJODEJI.Add(FAGMGGJEEDO.OCIPLJODEJI);
		if (FAGMGGJEEDO.JJKJECDMNJC.Length != 0)
		{
			JJKJECDMNJC = FAGMGGJEEDO.JJKJECDMNJC;
		}
		if (FAGMGGJEEDO.GJJNKLPFNPA)
		{
			GJJNKLPFNPA = FAGMGGJEEDO.GJJNKLPFNPA;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAECLCFMGFI);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				if (MKHJOKPMOGM == null)
				{
					MKHJOKPMOGM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MKHJOKPMOGM);
				break;
			case 26u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 34u:
				FJGEBJEBPJG = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				KNNLEEGHJAI = NJLELAOLJLP.ReadString();
				break;
			case 48u:
				AMJKFOBFANP = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				BJHCINKIEBB = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				HPIHCGIDDIL = NJLELAOLJLP.ReadInt32();
				break;
			case 72u:
			case 74u:
				OCIPLJODEJI.AddEntriesFrom(NJLELAOLJLP, MMPKDEELKCB);
				break;
			case 82u:
				JJKJECDMNJC = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				GJJNKLPFNPA = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
