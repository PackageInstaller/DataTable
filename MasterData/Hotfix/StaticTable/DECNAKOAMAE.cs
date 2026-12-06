using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DECNAKOAMAE : FNJFJGIKAEC, IMessage<DECNAKOAMAE>, IMessage, IEquatable<DECNAKOAMAE>, IDeepCloneable<DECNAKOAMAE>
{
	private static readonly MessageParser<DECNAKOAMAE> MMNJJHHIGGP = new MessageParser<DECNAKOAMAE>(() => new DECNAKOAMAE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int DLGLBLBPFNP = 5;

	private uint HLOHLCDGMDN;

	public const int IIKELDLOOFM = 6;

	private string IHHBEMMENOH = "";

	public const int OBIJNEEFBCA = 7;

	private uint JOOMKMPGJND;

	public const int GHLPKIEFHPD = 8;

	private static readonly FieldCodec<uint> PDDIMCDHDGF = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> ECMJANJOEBN = new RepeatedField<uint>();

	public const int DOGNGHCJEIM = 9;

	private string JKHGLFBGMDF = "";

	public const int POMINPECMHH = 10;

	private uint EMKILFDHLIC;

	public const int PFMNOFDCMLC = 11;

	private uint GIHLBBJECCK;

	public const int NHPBLCMNJDF = 12;

	private uint HHMKGJEHDFJ;

	public const int ACKFOPJOGNF = 13;

	private uint LMHGCJFGOPG;

	public const int LGJGEALGIBK = 14;

	private uint JCGGNJMJEHE;

	public const int IJCMNFHNIKP = 15;

	private static readonly FieldCodec<uint> NIJMLJELMAK = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> MAAOHANENIJ = new RepeatedField<uint>();

	public const int CMDGDFABKAM = 16;

	private uint BKPFJCPBJMM;

	public const int ODMLCPHIJOB = 17;

	private uint GBKLACOMLBN;

	public const int OAGMJJIGLHF = 18;

	private static readonly FieldCodec<uint> HCEKGPLPKOF = FieldCodec.ForUInt32(146u);

	private readonly RepeatedField<uint> EMPOALIKOMG = new RepeatedField<uint>();

	public const int GCNOIENAAJN = 19;

	private uint IPGOBLJLKFN;

	public const int JJPCGMOCPEN = 20;

	private string HHBILMIFPBH = "";

	public const int FACNMEHNNIN = 21;

	private string PDPDBEDNMKN = "";

	[DebuggerNonUserCode]
	public static MessageParser<DECNAKOAMAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessChapterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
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
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	public string IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MHIPNKFNHAM => ECMJANJOEBN;

	[DebuggerNonUserCode]
	public string NPPAMLKFKNA
	{
		get
		{
			return JKHGLFBGMDF;
		}
		set
		{
			JKHGLFBGMDF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint EKFCDGMHENL
	{
		get
		{
			return EMKILFDHLIC;
		}
		set
		{
			EMKILFDHLIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGIJEMLPEDM
	{
		get
		{
			return GIHLBBJECCK;
		}
		set
		{
			GIHLBBJECCK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHFPMAOAGAN
	{
		get
		{
			return HHMKGJEHDFJ;
		}
		set
		{
			HHMKGJEHDFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint POIHFBBIILO
	{
		get
		{
			return LMHGCJFGOPG;
		}
		set
		{
			LMHGCJFGOPG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> AFALBEJNOGK => MAAOHANENIJ;

	[DebuggerNonUserCode]
	public uint LAGFNJMCMNG
	{
		get
		{
			return BKPFJCPBJMM;
		}
		set
		{
			BKPFJCPBJMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GBJCGLDIBON
	{
		get
		{
			return GBKLACOMLBN;
		}
		set
		{
			GBKLACOMLBN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MCECGOJNAPA => EMPOALIKOMG;

	[DebuggerNonUserCode]
	public uint IBBBEDJLKKJ
	{
		get
		{
			return IPGOBLJLKFN;
		}
		set
		{
			IPGOBLJLKFN = value;
		}
	}

	[DebuggerNonUserCode]
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FEHGIHHNEBH
	{
		get
		{
			return PDPDBEDNMKN;
		}
		set
		{
			PDPDBEDNMKN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint CNIAKPFKFJF => MMDABBJGEAC;

	public string AKJFLNJEBCF => IDHNKHMOEHN;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public RepeatedField<uint> CENIHJNJHLI => MHIPNKFNHAM;

	public string OLNCLMIIDAK => NPPAMLKFKNA;

	public uint FNGFCBFJOOE => EKFCDGMHENL;

	public uint DDPFDFCOGPG => MGIJEMLPEDM;

	public uint LLOHBGOPOMH => DHFPMAOAGAN;

	public uint LAAJIGEPMFG => POIHFBBIILO;

	public uint CFPDINLKEEA => OOPCDMFNNIE;

	public RepeatedField<uint> AHIMLLJCLLP => AFALBEJNOGK;

	public uint GAKNJLEKKNA => LAGFNJMCMNG;

	public uint NNOIDBNBAEH => GBJCGLDIBON;

	public RepeatedField<uint> MOELFJNGPDD => MCECGOJNAPA;

	public uint NLDOGOCPLCI => IBBBEDJLKKJ;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	public string HIBEBMKDCCD => FEHGIHHNEBH;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DECNAKOAMAE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DECNAKOAMAE FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.MMDABBJGEAC != 0)
		{
			MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN.Length != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		ECMJANJOEBN.Add(FAGMGGJEEDO.ECMJANJOEBN);
		if (FAGMGGJEEDO.NPPAMLKFKNA.Length != 0)
		{
			NPPAMLKFKNA = FAGMGGJEEDO.NPPAMLKFKNA;
		}
		if (FAGMGGJEEDO.EKFCDGMHENL != 0)
		{
			EKFCDGMHENL = FAGMGGJEEDO.EKFCDGMHENL;
		}
		if (FAGMGGJEEDO.MGIJEMLPEDM != 0)
		{
			MGIJEMLPEDM = FAGMGGJEEDO.MGIJEMLPEDM;
		}
		if (FAGMGGJEEDO.DHFPMAOAGAN != 0)
		{
			DHFPMAOAGAN = FAGMGGJEEDO.DHFPMAOAGAN;
		}
		if (FAGMGGJEEDO.POIHFBBIILO != 0)
		{
			POIHFBBIILO = FAGMGGJEEDO.POIHFBBIILO;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		MAAOHANENIJ.Add(FAGMGGJEEDO.MAAOHANENIJ);
		if (FAGMGGJEEDO.LAGFNJMCMNG != 0)
		{
			LAGFNJMCMNG = FAGMGGJEEDO.LAGFNJMCMNG;
		}
		if (FAGMGGJEEDO.GBJCGLDIBON != 0)
		{
			GBJCGLDIBON = FAGMGGJEEDO.GBJCGLDIBON;
		}
		EMPOALIKOMG.Add(FAGMGGJEEDO.EMPOALIKOMG);
		if (FAGMGGJEEDO.IBBBEDJLKKJ != 0)
		{
			IBBBEDJLKKJ = FAGMGGJEEDO.IBBBEDJLKKJ;
		}
		if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
		{
			PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
		}
		if (FAGMGGJEEDO.FEHGIHHNEBH.Length != 0)
		{
			FEHGIHHNEBH = FAGMGGJEEDO.FEHGIHHNEBH;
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (IDHNKHMOEHN.Length != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		num ^= ECMJANJOEBN.GetHashCode();
		if (NPPAMLKFKNA.Length != 0)
		{
			num ^= NPPAMLKFKNA.GetHashCode();
		}
		if (EKFCDGMHENL != 0)
		{
			num ^= EKFCDGMHENL.GetHashCode();
		}
		if (MGIJEMLPEDM != 0)
		{
			num ^= MGIJEMLPEDM.GetHashCode();
		}
		if (DHFPMAOAGAN != 0)
		{
			num ^= DHFPMAOAGAN.GetHashCode();
		}
		if (POIHFBBIILO != 0)
		{
			num ^= POIHFBBIILO.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= MAAOHANENIJ.GetHashCode();
		if (LAGFNJMCMNG != 0)
		{
			num ^= LAGFNJMCMNG.GetHashCode();
		}
		if (GBJCGLDIBON != 0)
		{
			num ^= GBJCGLDIBON.GetHashCode();
		}
		num ^= EMPOALIKOMG.GetHashCode();
		if (IBBBEDJLKKJ != 0)
		{
			num ^= IBBBEDJLKKJ.GetHashCode();
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (FEHGIHHNEBH.Length != 0)
		{
			num ^= FEHGIHHNEBH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DECNAKOAMAE FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (!ECMJANJOEBN.Equals(FAGMGGJEEDO.ECMJANJOEBN))
		{
			return false;
		}
		if (NPPAMLKFKNA != FAGMGGJEEDO.NPPAMLKFKNA)
		{
			return false;
		}
		if (EKFCDGMHENL != FAGMGGJEEDO.EKFCDGMHENL)
		{
			return false;
		}
		if (MGIJEMLPEDM != FAGMGGJEEDO.MGIJEMLPEDM)
		{
			return false;
		}
		if (DHFPMAOAGAN != FAGMGGJEEDO.DHFPMAOAGAN)
		{
			return false;
		}
		if (POIHFBBIILO != FAGMGGJEEDO.POIHFBBIILO)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!MAAOHANENIJ.Equals(FAGMGGJEEDO.MAAOHANENIJ))
		{
			return false;
		}
		if (LAGFNJMCMNG != FAGMGGJEEDO.LAGFNJMCMNG)
		{
			return false;
		}
		if (GBJCGLDIBON != FAGMGGJEEDO.GBJCGLDIBON)
		{
			return false;
		}
		if (!EMPOALIKOMG.Equals(FAGMGGJEEDO.EMPOALIKOMG))
		{
			return false;
		}
		if (IBBBEDJLKKJ != FAGMGGJEEDO.IBBBEDJLKKJ)
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (FEHGIHHNEBH != FAGMGGJEEDO.FEHGIHHNEBH)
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
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		if (IDHNKHMOEHN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(IDHNKHMOEHN);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		ECMJANJOEBN.WriteTo(PIDKCNDGKEF, PDDIMCDHDGF);
		if (NPPAMLKFKNA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(NPPAMLKFKNA);
		}
		if (EKFCDGMHENL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(EKFCDGMHENL);
		}
		if (MGIJEMLPEDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MGIJEMLPEDM);
		}
		if (DHFPMAOAGAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DHFPMAOAGAN);
		}
		if (POIHFBBIILO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(POIHFBBIILO);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		MAAOHANENIJ.WriteTo(PIDKCNDGKEF, NIJMLJELMAK);
		if (LAGFNJMCMNG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(LAGFNJMCMNG);
		}
		if (GBJCGLDIBON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(GBJCGLDIBON);
		}
		EMPOALIKOMG.WriteTo(PIDKCNDGKEF, HCEKGPLPKOF);
		if (IBBBEDJLKKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(IBBBEDJLKKJ);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(162, 1);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
		if (FEHGIHHNEBH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(170, 1);
			PIDKCNDGKEF.WriteString(FEHGIHHNEBH);
		}
	}

	[DebuggerNonUserCode]
	public DECNAKOAMAE Clone()
	{
		return new DECNAKOAMAE(this);
	}

	[DebuggerNonUserCode]
	public DECNAKOAMAE(DECNAKOAMAE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		ECMJANJOEBN = FAGMGGJEEDO.ECMJANJOEBN.Clone();
		JKHGLFBGMDF = FAGMGGJEEDO.JKHGLFBGMDF;
		EMKILFDHLIC = FAGMGGJEEDO.EMKILFDHLIC;
		GIHLBBJECCK = FAGMGGJEEDO.GIHLBBJECCK;
		HHMKGJEHDFJ = FAGMGGJEEDO.HHMKGJEHDFJ;
		LMHGCJFGOPG = FAGMGGJEEDO.LMHGCJFGOPG;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		MAAOHANENIJ = FAGMGGJEEDO.MAAOHANENIJ.Clone();
		BKPFJCPBJMM = FAGMGGJEEDO.BKPFJCPBJMM;
		GBKLACOMLBN = FAGMGGJEEDO.GBKLACOMLBN;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG.Clone();
		IPGOBLJLKFN = FAGMGGJEEDO.IPGOBLJLKFN;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		PDPDBEDNMKN = FAGMGGJEEDO.PDPDBEDNMKN;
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		if (IDHNKHMOEHN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IDHNKHMOEHN);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		num += ECMJANJOEBN.CalculateSize(PDDIMCDHDGF);
		if (NPPAMLKFKNA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NPPAMLKFKNA);
		}
		if (EKFCDGMHENL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKFCDGMHENL);
		}
		if (MGIJEMLPEDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGIJEMLPEDM);
		}
		if (DHFPMAOAGAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHFPMAOAGAN);
		}
		if (POIHFBBIILO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(POIHFBBIILO);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += MAAOHANENIJ.CalculateSize(NIJMLJELMAK);
		if (LAGFNJMCMNG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LAGFNJMCMNG);
		}
		if (GBJCGLDIBON != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GBJCGLDIBON);
		}
		num += EMPOALIKOMG.CalculateSize(HCEKGPLPKOF);
		if (IBBBEDJLKKJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IBBBEDJLKKJ);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		if (FEHGIHHNEBH.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(FEHGIHHNEBH);
		}
		return num;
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
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				IDHNKHMOEHN = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
			case 66u:
				ECMJANJOEBN.AddEntriesFrom(NJLELAOLJLP, PDDIMCDHDGF);
				break;
			case 74u:
				NPPAMLKFKNA = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				EKFCDGMHENL = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MGIJEMLPEDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				DHFPMAOAGAN = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				POIHFBBIILO = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
			case 122u:
				MAAOHANENIJ.AddEntriesFrom(NJLELAOLJLP, NIJMLJELMAK);
				break;
			case 128u:
				LAGFNJMCMNG = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				GBJCGLDIBON = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
			case 146u:
				EMPOALIKOMG.AddEntriesFrom(NJLELAOLJLP, HCEKGPLPKOF);
				break;
			case 152u:
				IBBBEDJLKKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 162u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			case 170u:
				FEHGIHHNEBH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public DECNAKOAMAE()
	{
	}
}
