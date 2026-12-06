using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNAJOHABKEA : FNJFJGIKAEC, IMessage<BNAJOHABKEA>, IMessage, IEquatable<BNAJOHABKEA>, IDeepCloneable<BNAJOHABKEA>
{
	private static readonly MessageParser<BNAJOHABKEA> MMNJJHHIGGP = new MessageParser<BNAJOHABKEA>(() => new BNAJOHABKEA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int EHNAKONEFOC = 3;

	private uint OKPBJOFNPLG;

	public const int LMKLOFHGPLG = 4;

	private static readonly FieldCodec<uint> KJPKPCHEGOH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> JDLBOCGMHKA = new RepeatedField<uint>();

	public const int BKPHLGDFPCH = 5;

	private uint MJJOHABAGBH;

	public const int ACJOIOJCNFI = 6;

	private static readonly MapField<uint, int>.Codec OKIJNAADGFM = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<uint, int> OHHNPFCDMGA = new MapField<uint, int>();

	public const int GGOECJMOCLC = 7;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int MJKOOOBKBDP = 8;

	private JPKBLHJDOAI KCBCLDAGKAK;

	public const int HBGOFNHFGNK = 9;

	private string IJLNFFBALJC = "";

	public const int MHCJOJIKCNA = 10;

	private string PLFIAOIHLJK = "";

	public const int FFEIHCABDOP = 11;

	private uint BNJEOICBHOI;

	[DebuggerNonUserCode]
	public static MessageParser<BNAJOHABKEA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneTalentTreeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> DBNEDBKPLPN => JDLBOCGMHKA;

	[DebuggerNonUserCode]
	public uint LBMALCOBPLO
	{
		get
		{
			return MJJOHABAGBH;
		}
		set
		{
			MJJOHABAGBH = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> JINKPHMFNAN => OHHNPFCDMGA;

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
	public string MEAPJJCNAMJ
	{
		get
		{
			return PLFIAOIHLJK;
		}
		set
		{
			PLFIAOIHLJK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NGPHAJJLIMB
	{
		get
		{
			return BNJEOICBHOI;
		}
		set
		{
			BNJEOICBHOI = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint IFBNBJDBGCH => OMLLHNECHED;

	public RepeatedField<uint> BMFCPAMCBAJ => DBNEDBKPLPN;

	public uint DOOMPPCCIDO => LBMALCOBPLO;

	public MapField<uint, int> HJIEKEMOAPE => JINKPHMFNAN;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public JPKBLHJDOAI CKDEHPPKOEB => OMIBMHHMEMM;

	public string HJANMMINPGN => GPCAEFFCAME;

	public string IIINOMNLMOI => MEAPJJCNAMJ;

	public uint PJLOEAEJMFH => NGPHAJJLIMB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNAJOHABKEA);
	}

	[DebuggerNonUserCode]
	public bool Equals(BNAJOHABKEA FAGMGGJEEDO)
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
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (!JDLBOCGMHKA.Equals(FAGMGGJEEDO.JDLBOCGMHKA))
		{
			return false;
		}
		if (LBMALCOBPLO != FAGMGGJEEDO.LBMALCOBPLO)
		{
			return false;
		}
		if (!JINKPHMFNAN.Equals(FAGMGGJEEDO.JINKPHMFNAN))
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
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
		{
			return false;
		}
		if (MEAPJJCNAMJ != FAGMGGJEEDO.MEAPJJCNAMJ)
		{
			return false;
		}
		if (NGPHAJJLIMB != FAGMGGJEEDO.NGPHAJJLIMB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BNAJOHABKEA Clone()
	{
		return new BNAJOHABKEA(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		num ^= JDLBOCGMHKA.GetHashCode();
		if (LBMALCOBPLO != 0)
		{
			num ^= LBMALCOBPLO.GetHashCode();
		}
		num ^= JINKPHMFNAN.GetHashCode();
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (KCBCLDAGKAK != null)
		{
			num ^= OMIBMHHMEMM.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			num ^= MEAPJJCNAMJ.GetHashCode();
		}
		if (NGPHAJJLIMB != 0)
		{
			num ^= NGPHAJJLIMB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BNAJOHABKEA()
	{
	}

	[DebuggerNonUserCode]
	public BNAJOHABKEA(BNAJOHABKEA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		JDLBOCGMHKA = FAGMGGJEEDO.JDLBOCGMHKA.Clone();
		MJJOHABAGBH = FAGMGGJEEDO.MJJOHABAGBH;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA.Clone();
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OMIBMHHMEMM = ((FAGMGGJEEDO.KCBCLDAGKAK != null) ? FAGMGGJEEDO.OMIBMHHMEMM.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
		PLFIAOIHLJK = FAGMGGJEEDO.PLFIAOIHLJK;
		BNJEOICBHOI = FAGMGGJEEDO.BNJEOICBHOI;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		num += JDLBOCGMHKA.CalculateSize(KJPKPCHEGOH);
		if (LBMALCOBPLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LBMALCOBPLO);
		}
		num += OHHNPFCDMGA.CalculateSize(OKIJNAADGFM);
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OMIBMHHMEMM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MEAPJJCNAMJ);
		}
		if (NGPHAJJLIMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGPHAJJLIMB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNAJOHABKEA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.OMLLHNECHED != 0)
		{
			OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
		}
		JDLBOCGMHKA.Add(FAGMGGJEEDO.JDLBOCGMHKA);
		if (FAGMGGJEEDO.LBMALCOBPLO != 0)
		{
			LBMALCOBPLO = FAGMGGJEEDO.LBMALCOBPLO;
		}
		OHHNPFCDMGA.Add(FAGMGGJEEDO.OHHNPFCDMGA);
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
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
		if (FAGMGGJEEDO.MEAPJJCNAMJ.Length != 0)
		{
			MEAPJJCNAMJ = FAGMGGJEEDO.MEAPJJCNAMJ;
		}
		if (FAGMGGJEEDO.NGPHAJJLIMB != 0)
		{
			NGPHAJJLIMB = FAGMGGJEEDO.NGPHAJJLIMB;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		JDLBOCGMHKA.WriteTo(PIDKCNDGKEF, KJPKPCHEGOH);
		if (LBMALCOBPLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LBMALCOBPLO);
		}
		OHHNPFCDMGA.WriteTo(PIDKCNDGKEF, OKIJNAADGFM);
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (KCBCLDAGKAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(OMIBMHHMEMM);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
		if (MEAPJJCNAMJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(MEAPJJCNAMJ);
		}
		if (NGPHAJJLIMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(NGPHAJJLIMB);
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
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				JDLBOCGMHKA.AddEntriesFrom(NJLELAOLJLP, KJPKPCHEGOH);
				break;
			case 40u:
				LBMALCOBPLO = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				OHHNPFCDMGA.AddEntriesFrom(NJLELAOLJLP, OKIJNAADGFM);
				break;
			case 58u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 66u:
				if (KCBCLDAGKAK == null)
				{
					KCBCLDAGKAK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KCBCLDAGKAK);
				break;
			case 74u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				MEAPJJCNAMJ = NJLELAOLJLP.ReadString();
				break;
			case 88u:
				NGPHAJJLIMB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
