using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHINCIELGNC : FNJFJGIKAEC, IMessage<DHINCIELGNC>, IMessage, IEquatable<DHINCIELGNC>, IDeepCloneable<DHINCIELGNC>
{
	private static readonly MessageParser<DHINCIELGNC> MMNJJHHIGGP = new MessageParser<DHINCIELGNC>(() => new DHINCIELGNC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int KHJLDEGMBPK = 3;

	private uint NONADLJIBJH;

	public const int PAGGNOEIGEG = 4;

	private static readonly FieldCodec<uint> GBGCKHHECLH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> MCEKJAIGLKB = new RepeatedField<uint>();

	public const int GCDPNIAGFDI = 5;

	private string OFPHJABODPE = "";

	public const int ADPDJHAPKEB = 6;

	private static readonly FieldCodec<uint> HMLFHPEPKOI = FieldCodec.ForUInt32(50u);

	private readonly RepeatedField<uint> OCFEFLMNFDH = new RepeatedField<uint>();

	public const int FHOMIKCJDLO = 7;

	private uint GGHMKCDNIEI;

	public const int DOBONPOHPKE = 8;

	private long OLGEKMIJDJJ;

	public const int LIJHINFLEMJ = 9;

	private long ECIPABADPCL;

	public const int HJGAMILCFKD = 10;

	private uint PHKICILMGIO;

	public const int MINENHPEAEA = 11;

	private uint CBJCEKMGAIJ;

	public const int IIKELDLOOFM = 12;

	private uint IHHBEMMENOH;

	public const int NBMCDAMBFKJ = 13;

	private bool HCIJEDALKGB;

	public const int JFNANPCJLNG = 14;

	private bool KFDAFHPNCHD;

	public const int NJMEIAEBBNL = 15;

	private static readonly FieldCodec<uint> GGKNOKPFIGH = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> OKNNDAILMLM = new RepeatedField<uint>();

	public const int MBKDANLEPDK = 16;

	private uint GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public static MessageParser<DHINCIELGNC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StoreExchangeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PFMLOCBADPK => MCEKJAIGLKB;

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BBIPLPPPFFN => OCFEFLMNFDH;

	[DebuggerNonUserCode]
	public uint DDPHLCLMCJM
	{
		get
		{
			return GGHMKCDNIEI;
		}
		set
		{
			GGHMKCDNIEI = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	public long JIPCEGJDGIF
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
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public bool GMEFJJIBKEN
	{
		get
		{
			return HCIJEDALKGB;
		}
		set
		{
			HCIJEDALKGB = value;
		}
	}

	[DebuggerNonUserCode]
	public bool JLPMLKLBNLB
	{
		get
		{
			return KFDAFHPNCHD;
		}
		set
		{
			KFDAFHPNCHD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> IKEPJGDCMON => OKNNDAILMLM;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public RepeatedField<uint> LLBFMIEFJDF => PFMLOCBADPK;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public RepeatedField<uint> OIAPNLFMIFI => BBIPLPPPFFN;

	public uint DHIJGMHAHNM => DDPHLCLMCJM;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	public long EIDLLAIHCCC => JIPCEGJDGIF;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public bool LAGNDCAIEBK => GMEFJJIBKEN;

	public bool APAFKGPIGOB => JLPMLKLBNLB;

	public RepeatedField<uint> HONGMEBAJNC => IKEPJGDCMON;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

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
			case 24u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				MCEKJAIGLKB.AddEntriesFrom(NJLELAOLJLP, GBGCKHHECLH);
				break;
			case 42u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 48u:
			case 50u:
				OCFEFLMNFDH.AddEntriesFrom(NJLELAOLJLP, HMLFHPEPKOI);
				break;
			case 56u:
				DDPHLCLMCJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 72u:
				JIPCEGJDGIF = NJLELAOLJLP.ReadInt64();
				break;
			case 80u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				GMEFJJIBKEN = NJLELAOLJLP.ReadBool();
				break;
			case 112u:
				JLPMLKLBNLB = NJLELAOLJLP.ReadBool();
				break;
			case 120u:
			case 122u:
				OKNNDAILMLM.AddEntriesFrom(NJLELAOLJLP, GGKNOKPFIGH);
				break;
			case 128u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DHINCIELGNC(DHINCIELGNC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		MCEKJAIGLKB = FAGMGGJEEDO.MCEKJAIGLKB.Clone();
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		OCFEFLMNFDH = FAGMGGJEEDO.OCFEFLMNFDH.Clone();
		GGHMKCDNIEI = FAGMGGJEEDO.GGHMKCDNIEI;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		ECIPABADPCL = FAGMGGJEEDO.ECIPABADPCL;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		HCIJEDALKGB = FAGMGGJEEDO.HCIJEDALKGB;
		KFDAFHPNCHD = FAGMGGJEEDO.KFDAFHPNCHD;
		OKNNDAILMLM = FAGMGGJEEDO.OKNNDAILMLM.Clone();
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
	}

	[DebuggerNonUserCode]
	public DHINCIELGNC Clone()
	{
		return new DHINCIELGNC(this);
	}

	[DebuggerNonUserCode]
	public DHINCIELGNC()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(DHINCIELGNC FAGMGGJEEDO)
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
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!MCEKJAIGLKB.Equals(FAGMGGJEEDO.MCEKJAIGLKB))
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (!OCFEFLMNFDH.Equals(FAGMGGJEEDO.OCFEFLMNFDH))
		{
			return false;
		}
		if (DDPHLCLMCJM != FAGMGGJEEDO.DDPHLCLMCJM)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (JIPCEGJDGIF != FAGMGGJEEDO.JIPCEGJDGIF)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (GMEFJJIBKEN != FAGMGGJEEDO.GMEFJJIBKEN)
		{
			return false;
		}
		if (JLPMLKLBNLB != FAGMGGJEEDO.JLPMLKLBNLB)
		{
			return false;
		}
		if (!OKNNDAILMLM.Equals(FAGMGGJEEDO.OKNNDAILMLM))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return true;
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
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		MCEKJAIGLKB.WriteTo(PIDKCNDGKEF, GBGCKHHECLH);
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		OCFEFLMNFDH.WriteTo(PIDKCNDGKEF, HMLFHPEPKOI);
		if (DDPHLCLMCJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DDPHLCLMCJM);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteInt64(JIPCEGJDGIF);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (GMEFJJIBKEN)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteBool(GMEFJJIBKEN);
		}
		if (JLPMLKLBNLB)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteBool(JLPMLKLBNLB);
		}
		OKNNDAILMLM.WriteTo(PIDKCNDGKEF, GGKNOKPFIGH);
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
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
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		num ^= MCEKJAIGLKB.GetHashCode();
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		num ^= OCFEFLMNFDH.GetHashCode();
		if (DDPHLCLMCJM != 0)
		{
			num ^= DDPHLCLMCJM.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (JIPCEGJDGIF != 0L)
		{
			num ^= JIPCEGJDGIF.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (GMEFJJIBKEN)
		{
			num ^= GMEFJJIBKEN.GetHashCode();
		}
		if (JLPMLKLBNLB)
		{
			num ^= JLPMLKLBNLB.GetHashCode();
		}
		num ^= OKNNDAILMLM.GetHashCode();
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHINCIELGNC);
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
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		num += MCEKJAIGLKB.CalculateSize(GBGCKHHECLH);
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		num += OCFEFLMNFDH.CalculateSize(HMLFHPEPKOI);
		if (DDPHLCLMCJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDPHLCLMCJM);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (JIPCEGJDGIF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JIPCEGJDGIF);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (GMEFJJIBKEN)
		{
			num += 2;
		}
		if (JLPMLKLBNLB)
		{
			num += 2;
		}
		num += OKNNDAILMLM.CalculateSize(GGKNOKPFIGH);
		if (NLCEOGLCJCH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHINCIELGNC FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		MCEKJAIGLKB.Add(FAGMGGJEEDO.MCEKJAIGLKB);
		if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
		{
			BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
		}
		OCFEFLMNFDH.Add(FAGMGGJEEDO.OCFEFLMNFDH);
		if (FAGMGGJEEDO.DDPHLCLMCJM != 0)
		{
			DDPHLCLMCJM = FAGMGGJEEDO.DDPHLCLMCJM;
		}
		if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
		{
			OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
		}
		if (FAGMGGJEEDO.JIPCEGJDGIF != 0L)
		{
			JIPCEGJDGIF = FAGMGGJEEDO.JIPCEGJDGIF;
		}
		if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
		{
			NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.GMEFJJIBKEN)
		{
			GMEFJJIBKEN = FAGMGGJEEDO.GMEFJJIBKEN;
		}
		if (FAGMGGJEEDO.JLPMLKLBNLB)
		{
			JLPMLKLBNLB = FAGMGGJEEDO.JLPMLKLBNLB;
		}
		OKNNDAILMLM.Add(FAGMGGJEEDO.OKNNDAILMLM);
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
	}
}
