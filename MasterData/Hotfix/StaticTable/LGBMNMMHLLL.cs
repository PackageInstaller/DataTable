using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LGBMNMMHLLL : FNJFJGIKAEC, IMessage<LGBMNMMHLLL>, IMessage, IEquatable<LGBMNMMHLLL>, IDeepCloneable<LGBMNMMHLLL>
{
	private static readonly MessageParser<LGBMNMMHLLL> MMNJJHHIGGP = new MessageParser<LGBMNMMHLLL>(() => new LGBMNMMHLLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 3;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int HKIJJBNDHKO = 4;

	private string AFAGGBHAJIO = "";

	public const int HCLLKDMIALL = 5;

	private string LGFKGBCOFNK = "";

	public const int PMGLGJONDDL = 6;

	private string CAMFBFHHGNC = "";

	public const int BEADHDCEFCG = 7;

	private uint LLDMEAIHFPP;

	public const int FMHMCJBHDFE = 8;

	private uint LOCEMOIDIOG;

	public const int OIOIAIJKDPD = 9;

	private static readonly MapField<uint, uint>.Codec DJPIEEKCEPK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> PBIAOLFIJOP = new MapField<uint, uint>();

	public const int KPHJOBLJHIM = 10;

	private uint CJBLIGJLKBJ;

	[DebuggerNonUserCode]
	public static MessageParser<LGBMNMMHLLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySpReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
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
	public string AENOJIHDIHG
	{
		get
		{
			return AFAGGBHAJIO;
		}
		set
		{
			AFAGGBHAJIO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DCKHJEPAPOG
	{
		get
		{
			return LGFKGBCOFNK;
		}
		set
		{
			LGFKGBCOFNK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BLGJOIBGMKI
	{
		get
		{
			return CAMFBFHHGNC;
		}
		set
		{
			CAMFBFHHGNC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PMHNCLKBNPG
	{
		get
		{
			return LLDMEAIHFPP;
		}
		set
		{
			LLDMEAIHFPP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMJOOFNCDFA
	{
		get
		{
			return LOCEMOIDIOG;
		}
		set
		{
			LOCEMOIDIOG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> HFECNFHCGGM => PBIAOLFIJOP;

	[DebuggerNonUserCode]
	public uint IEGNMKMDGJG
	{
		get
		{
			return CJBLIGJLKBJ;
		}
		set
		{
			CJBLIGJLKBJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string IPKGNOECFHL => AENOJIHDIHG;

	public string BJCLDOAMCNB => DCKHJEPAPOG;

	public string CKHEDPKDDPC => BLGJOIBGMKI;

	public uint CMNEKKIPHJM => PMHNCLKBNPG;

	public uint CMAEJDFPKHC => PMJOOFNCDFA;

	public MapField<uint, uint> CICBJAGANKJ => HFECNFHCGGM;

	public uint BBIPMHEICGL => IEGNMKMDGJG;

	[DebuggerNonUserCode]
	public bool Equals(LGBMNMMHLLL FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!object.Equals(OMIBMHHMEMM, FAGMGGJEEDO.OMIBMHHMEMM))
		{
			return false;
		}
		if (AENOJIHDIHG != FAGMGGJEEDO.AENOJIHDIHG)
		{
			return false;
		}
		if (DCKHJEPAPOG != FAGMGGJEEDO.DCKHJEPAPOG)
		{
			return false;
		}
		if (BLGJOIBGMKI != FAGMGGJEEDO.BLGJOIBGMKI)
		{
			return false;
		}
		if (PMHNCLKBNPG != FAGMGGJEEDO.PMHNCLKBNPG)
		{
			return false;
		}
		if (PMJOOFNCDFA != FAGMGGJEEDO.PMJOOFNCDFA)
		{
			return false;
		}
		if (!HFECNFHCGGM.Equals(FAGMGGJEEDO.HFECNFHCGGM))
		{
			return false;
		}
		if (IEGNMKMDGJG != FAGMGGJEEDO.IEGNMKMDGJG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LGBMNMMHLLL Clone()
	{
		return new LGBMNMMHLLL(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (AENOJIHDIHG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(AENOJIHDIHG);
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(DCKHJEPAPOG);
		}
		if (BLGJOIBGMKI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(BLGJOIBGMKI);
		}
		if (PMHNCLKBNPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PMHNCLKBNPG);
		}
		if (PMJOOFNCDFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PMJOOFNCDFA);
		}
		PBIAOLFIJOP.WriteTo(PIDKCNDGKEF, DJPIEEKCEPK);
		if (IEGNMKMDGJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IEGNMKMDGJG);
		}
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 34u:
				AENOJIHDIHG = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				DCKHJEPAPOG = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				BLGJOIBGMKI = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				PMHNCLKBNPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PMJOOFNCDFA = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				PBIAOLFIJOP.AddEntriesFrom(NJLELAOLJLP, DJPIEEKCEPK);
				break;
			case 80u:
				IEGNMKMDGJG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LGBMNMMHLLL()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGBMNMMHLLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.KCBCLDAGKAK != null)
		{
			if (KCBCLDAGKAK == null)
			{
				KCBCLDAGKAK = new JPKBLHJDOAI();
			}
			OMIBMHHMEMM.MergeFrom(FAGMGGJEEDO.OMIBMHHMEMM);
		}
		if (FAGMGGJEEDO.AENOJIHDIHG.Length != 0)
		{
			AENOJIHDIHG = FAGMGGJEEDO.AENOJIHDIHG;
		}
		if (FAGMGGJEEDO.DCKHJEPAPOG.Length != 0)
		{
			DCKHJEPAPOG = FAGMGGJEEDO.DCKHJEPAPOG;
		}
		if (FAGMGGJEEDO.BLGJOIBGMKI.Length != 0)
		{
			BLGJOIBGMKI = FAGMGGJEEDO.BLGJOIBGMKI;
		}
		if (FAGMGGJEEDO.PMHNCLKBNPG != 0)
		{
			PMHNCLKBNPG = FAGMGGJEEDO.PMHNCLKBNPG;
		}
		if (FAGMGGJEEDO.PMJOOFNCDFA != 0)
		{
			PMJOOFNCDFA = FAGMGGJEEDO.PMJOOFNCDFA;
		}
		PBIAOLFIJOP.Add(FAGMGGJEEDO.PBIAOLFIJOP);
		if (FAGMGGJEEDO.IEGNMKMDGJG != 0)
		{
			IEGNMKMDGJG = FAGMGGJEEDO.IEGNMKMDGJG;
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
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (AENOJIHDIHG.Length != 0)
		{
			num ^= AENOJIHDIHG.GetHashCode();
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			num ^= DCKHJEPAPOG.GetHashCode();
		}
		if (BLGJOIBGMKI.Length != 0)
		{
			num ^= BLGJOIBGMKI.GetHashCode();
		}
		if (PMHNCLKBNPG != 0)
		{
			num ^= PMHNCLKBNPG.GetHashCode();
		}
		if (PMJOOFNCDFA != 0)
		{
			num ^= PMJOOFNCDFA.GetHashCode();
		}
		num ^= HFECNFHCGGM.GetHashCode();
		if (IEGNMKMDGJG != 0)
		{
			num ^= IEGNMKMDGJG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LGBMNMMHLLL(LGBMNMMHLLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		AFAGGBHAJIO = FAGMGGJEEDO.AFAGGBHAJIO;
		LGFKGBCOFNK = FAGMGGJEEDO.LGFKGBCOFNK;
		CAMFBFHHGNC = FAGMGGJEEDO.CAMFBFHHGNC;
		LLDMEAIHFPP = FAGMGGJEEDO.LLDMEAIHFPP;
		LOCEMOIDIOG = FAGMGGJEEDO.LOCEMOIDIOG;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP.Clone();
		CJBLIGJLKBJ = FAGMGGJEEDO.CJBLIGJLKBJ;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGBMNMMHLLL);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (AENOJIHDIHG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AENOJIHDIHG);
		}
		if (DCKHJEPAPOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCKHJEPAPOG);
		}
		if (BLGJOIBGMKI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BLGJOIBGMKI);
		}
		if (PMHNCLKBNPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMHNCLKBNPG);
		}
		if (PMJOOFNCDFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMJOOFNCDFA);
		}
		num += PBIAOLFIJOP.CalculateSize(DJPIEEKCEPK);
		if (IEGNMKMDGJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEGNMKMDGJG);
		}
		return num;
	}
}
