using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KNGCHDMCEAH : FNJFJGIKAEC, IMessage<KNGCHDMCEAH>, IMessage, IEquatable<KNGCHDMCEAH>, IDeepCloneable<KNGCHDMCEAH>
{
	private static readonly MessageParser<KNGCHDMCEAH> MMNJJHHIGGP = new MessageParser<KNGCHDMCEAH>(() => new KNGCHDMCEAH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BLKOCIHCPNH = 2;

	private static readonly FieldCodec<uint> HOCLOKPAMOD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LBHKIOLBMMO = new RepeatedField<uint>();

	public const int GJKKMIJAGPA = 3;

	private static readonly FieldCodec<uint> LDNBNBNEIKP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> ELILEBLFADC = new RepeatedField<uint>();

	public const int LDEFFPKEJPF = 4;

	private string HHHDJJEHJAA = "";

	public const int BAKNFKLNJEI = 5;

	private JPKBLHJDOAI JMIGJCDAHLI;

	public const int PNOCIIHCFNH = 6;

	private uint DLBEEGMHMLN;

	public const int FNIKGLJBINM = 7;

	private uint ANNPOJIIKJM;

	public const int ECNGNEFOOPM = 8;

	private uint PDGBEPKIJLN;

	public const int DPLNDEADNID = 9;

	private static readonly MapField<uint, uint>.Codec DAPMOOALLBA = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> KMMMKBNPNAI = new MapField<uint, uint>();

	public const int KJDFIGMLJAD = 10;

	private static readonly MapField<uint, uint>.Codec ACPDCLJFEAK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 82u);

	private readonly MapField<uint, uint> LKEEGJDMIOJ = new MapField<uint, uint>();

	public const int FAFGMOHLFHJ = 11;

	private static readonly MapField<uint, uint>.Codec EJOIACMKJCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> OGICNBJGEJK = new MapField<uint, uint>();

	public const int DDFDBNDJAMA = 12;

	private uint AJKNLAIIMND;

	public const int IPLBIMJHMNN = 13;

	private JPKBLHJDOAI ENEAIHKJFCJ;

	public const int HPNIFFEIAGI = 14;

	private string MIDMDNIAKIB = "";

	public const int IFFINPAEPGO = 15;

	private static readonly FieldCodec<uint> CBFEIGHDCAN = FieldCodec.ForUInt32(122u);

	private readonly RepeatedField<uint> DHIKDOOADLN = new RepeatedField<uint>();

	public const int ADCDEIPGOFK = 16;

	private static readonly MapField<uint, uint>.Codec HNHMGGNLLPD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 130u);

	private readonly MapField<uint, uint> JBHJJHGFIOP = new MapField<uint, uint>();

	public const int IIFHBCDBAGJ = 17;

	private static readonly FieldCodec<string> CGFLBKIBEDJ = FieldCodec.ForString(138u);

	private readonly RepeatedField<string> DHPBHAIKEMB = new RepeatedField<string>();

	public const int MKNAHJLHCGO = 18;

	private string JNAFDCFENFI = "";

	public const int GFGGCOFOEFD = 19;

	private uint LECBPAAJMLB;

	public const int CNDPFMCCFDN = 20;

	private bool IINPCPCGICA;

	public const int KBLEOHHBNNK = 21;

	private bool ILBODFMGKNL;

	public const int OBINEADKPKA = 22;

	private static readonly FieldCodec<uint> BIIOMBONHPJ = FieldCodec.ForUInt32(178u);

	private readonly RepeatedField<uint> EEPKKLFPLCJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KNGCHDMCEAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> IJCELCGLABK => LBHKIOLBMMO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LJMNGAFLDME => ELILEBLFADC;

	[DebuggerNonUserCode]
	public string PNFAMLODCCC
	{
		get
		{
			return HHHDJJEHJAA;
		}
		set
		{
			HHHDJJEHJAA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FPOOBNFFAHG
	{
		get
		{
			return JMIGJCDAHLI;
		}
		set
		{
			JMIGJCDAHLI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JFJMLFNJJIF
	{
		get
		{
			return DLBEEGMHMLN;
		}
		set
		{
			DLBEEGMHMLN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJFAPBMNDPB
	{
		get
		{
			return ANNPOJIIKJM;
		}
		set
		{
			ANNPOJIIKJM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHJOFONIFHN
	{
		get
		{
			return PDGBEPKIJLN;
		}
		set
		{
			PDGBEPKIJLN = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> DLJBAHAPEPH => KMMMKBNPNAI;

	[DebuggerNonUserCode]
	public MapField<uint, uint> GEHGMPEGIGK => LKEEGJDMIOJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> NEEGBCONOLO => OGICNBJGEJK;

	[DebuggerNonUserCode]
	public uint NHGJFHDBOKM
	{
		get
		{
			return AJKNLAIIMND;
		}
		set
		{
			AJKNLAIIMND = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ICNJCAACLLK
	{
		get
		{
			return ENEAIHKJFCJ;
		}
		set
		{
			ENEAIHKJFCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DKKONDICFJM
	{
		get
		{
			return MIDMDNIAKIB;
		}
		set
		{
			MIDMDNIAKIB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FDNNGMDMMLN => DHIKDOOADLN;

	[DebuggerNonUserCode]
	public MapField<uint, uint> EDGMBFKBMFN => JBHJJHGFIOP;

	[DebuggerNonUserCode]
	public RepeatedField<string> NHMNAJNEKON => DHPBHAIKEMB;

	[DebuggerNonUserCode]
	public string MGFKPCPLMCK
	{
		get
		{
			return JNAFDCFENFI;
		}
		set
		{
			JNAFDCFENFI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint JPBCIDJEJIH
	{
		get
		{
			return LECBPAAJMLB;
		}
		set
		{
			LECBPAAJMLB = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BDKJGAPLALO
	{
		get
		{
			return IINPCPCGICA;
		}
		set
		{
			IINPCPCGICA = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MDPMOCLIFMJ
	{
		get
		{
			return ILBODFMGKNL;
		}
		set
		{
			ILBODFMGKNL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CEIIOJGHBMB => EEPKKLFPLCJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> PKFBLNIGLFD => IJCELCGLABK;

	public RepeatedField<uint> OGLMKDHKPPB => LJMNGAFLDME;

	public string LPGGDAGEACI => PNFAMLODCCC;

	public JPKBLHJDOAI MJGFNLNAMIA => FPOOBNFFAHG;

	public uint NAFGBCMLMKL => JFJMLFNJJIF;

	public uint OAPGFKHAMJG => LJFAPBMNDPB;

	public uint HDNPFPONOMA => LHJOFONIFHN;

	public MapField<uint, uint> GECKOGPMLOJ => DLJBAHAPEPH;

	public MapField<uint, uint> EBCBACLDIMF => GEHGMPEGIGK;

	public MapField<uint, uint> MDJHILNNELL => NEEGBCONOLO;

	public uint KOHNNDEHHJJ => NHGJFHDBOKM;

	public JPKBLHJDOAI EOEGAAFJLHM => ICNJCAACLLK;

	public string CDNGFBGCNJH => DKKONDICFJM;

	public RepeatedField<uint> HCNAEHBEHEN => FDNNGMDMMLN;

	public MapField<uint, uint> BMKDJGIBHEL => EDGMBFKBMFN;

	public RepeatedField<string> KJPIMPBNGOE => NHMNAJNEKON;

	public string HCBAPKEPOKD => MGFKPCPLMCK;

	public uint KBCJCGAFNKB => JPBCIDJEJIH;

	public bool OJIJLJABNAF => BDKJGAPLALO;

	public bool PJAMBKHFEFN => MDPMOCLIFMJ;

	public RepeatedField<uint> PGKEDALCCNF => CEIIOJGHBMB;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= LBHKIOLBMMO.GetHashCode();
		num ^= ELILEBLFADC.GetHashCode();
		if (PNFAMLODCCC.Length != 0)
		{
			num ^= PNFAMLODCCC.GetHashCode();
		}
		if (JMIGJCDAHLI != null)
		{
			num ^= FPOOBNFFAHG.GetHashCode();
		}
		if (JFJMLFNJJIF != 0)
		{
			num ^= JFJMLFNJJIF.GetHashCode();
		}
		if (LJFAPBMNDPB != 0)
		{
			num ^= LJFAPBMNDPB.GetHashCode();
		}
		if (LHJOFONIFHN != 0)
		{
			num ^= LHJOFONIFHN.GetHashCode();
		}
		num ^= DLJBAHAPEPH.GetHashCode();
		num ^= GEHGMPEGIGK.GetHashCode();
		num ^= NEEGBCONOLO.GetHashCode();
		if (NHGJFHDBOKM != 0)
		{
			num ^= NHGJFHDBOKM.GetHashCode();
		}
		if (ENEAIHKJFCJ != null)
		{
			num ^= ICNJCAACLLK.GetHashCode();
		}
		if (DKKONDICFJM.Length != 0)
		{
			num ^= DKKONDICFJM.GetHashCode();
		}
		num ^= DHIKDOOADLN.GetHashCode();
		num ^= EDGMBFKBMFN.GetHashCode();
		num ^= DHPBHAIKEMB.GetHashCode();
		if (MGFKPCPLMCK.Length != 0)
		{
			num ^= MGFKPCPLMCK.GetHashCode();
		}
		if (JPBCIDJEJIH != 0)
		{
			num ^= JPBCIDJEJIH.GetHashCode();
		}
		if (BDKJGAPLALO)
		{
			num ^= BDKJGAPLALO.GetHashCode();
		}
		if (MDPMOCLIFMJ)
		{
			num ^= MDPMOCLIFMJ.GetHashCode();
		}
		return num ^ EEPKKLFPLCJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KNGCHDMCEAH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KNGCHDMCEAH FAGMGGJEEDO)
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
		if (!LBHKIOLBMMO.Equals(FAGMGGJEEDO.LBHKIOLBMMO))
		{
			return false;
		}
		if (!ELILEBLFADC.Equals(FAGMGGJEEDO.ELILEBLFADC))
		{
			return false;
		}
		if (PNFAMLODCCC != FAGMGGJEEDO.PNFAMLODCCC)
		{
			return false;
		}
		if (!object.Equals(FPOOBNFFAHG, FAGMGGJEEDO.FPOOBNFFAHG))
		{
			return false;
		}
		if (JFJMLFNJJIF != FAGMGGJEEDO.JFJMLFNJJIF)
		{
			return false;
		}
		if (LJFAPBMNDPB != FAGMGGJEEDO.LJFAPBMNDPB)
		{
			return false;
		}
		if (LHJOFONIFHN != FAGMGGJEEDO.LHJOFONIFHN)
		{
			return false;
		}
		if (!DLJBAHAPEPH.Equals(FAGMGGJEEDO.DLJBAHAPEPH))
		{
			return false;
		}
		if (!GEHGMPEGIGK.Equals(FAGMGGJEEDO.GEHGMPEGIGK))
		{
			return false;
		}
		if (!NEEGBCONOLO.Equals(FAGMGGJEEDO.NEEGBCONOLO))
		{
			return false;
		}
		if (NHGJFHDBOKM != FAGMGGJEEDO.NHGJFHDBOKM)
		{
			return false;
		}
		if (!object.Equals(ICNJCAACLLK, FAGMGGJEEDO.ICNJCAACLLK))
		{
			return false;
		}
		if (DKKONDICFJM != FAGMGGJEEDO.DKKONDICFJM)
		{
			return false;
		}
		if (!DHIKDOOADLN.Equals(FAGMGGJEEDO.DHIKDOOADLN))
		{
			return false;
		}
		if (!EDGMBFKBMFN.Equals(FAGMGGJEEDO.EDGMBFKBMFN))
		{
			return false;
		}
		if (!DHPBHAIKEMB.Equals(FAGMGGJEEDO.DHPBHAIKEMB))
		{
			return false;
		}
		if (MGFKPCPLMCK != FAGMGGJEEDO.MGFKPCPLMCK)
		{
			return false;
		}
		if (JPBCIDJEJIH != FAGMGGJEEDO.JPBCIDJEJIH)
		{
			return false;
		}
		if (BDKJGAPLALO != FAGMGGJEEDO.BDKJGAPLALO)
		{
			return false;
		}
		if (MDPMOCLIFMJ != FAGMGGJEEDO.MDPMOCLIFMJ)
		{
			return false;
		}
		if (!EEPKKLFPLCJ.Equals(FAGMGGJEEDO.EEPKKLFPLCJ))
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
			case 16u:
			case 18u:
				LBHKIOLBMMO.AddEntriesFrom(NJLELAOLJLP, HOCLOKPAMOD);
				break;
			case 24u:
			case 26u:
				ELILEBLFADC.AddEntriesFrom(NJLELAOLJLP, LDNBNBNEIKP);
				break;
			case 34u:
				PNFAMLODCCC = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (JMIGJCDAHLI == null)
				{
					JMIGJCDAHLI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JMIGJCDAHLI);
				break;
			case 48u:
				JFJMLFNJJIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LJFAPBMNDPB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LHJOFONIFHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				KMMMKBNPNAI.AddEntriesFrom(NJLELAOLJLP, DAPMOOALLBA);
				break;
			case 82u:
				LKEEGJDMIOJ.AddEntriesFrom(NJLELAOLJLP, ACPDCLJFEAK);
				break;
			case 90u:
				OGICNBJGEJK.AddEntriesFrom(NJLELAOLJLP, EJOIACMKJCL);
				break;
			case 96u:
				NHGJFHDBOKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 106u:
				if (ENEAIHKJFCJ == null)
				{
					ENEAIHKJFCJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ENEAIHKJFCJ);
				break;
			case 114u:
				DKKONDICFJM = NJLELAOLJLP.ReadString();
				break;
			case 120u:
			case 122u:
				DHIKDOOADLN.AddEntriesFrom(NJLELAOLJLP, CBFEIGHDCAN);
				break;
			case 130u:
				JBHJJHGFIOP.AddEntriesFrom(NJLELAOLJLP, HNHMGGNLLPD);
				break;
			case 138u:
				DHPBHAIKEMB.AddEntriesFrom(NJLELAOLJLP, CGFLBKIBEDJ);
				break;
			case 146u:
				MGFKPCPLMCK = NJLELAOLJLP.ReadString();
				break;
			case 152u:
				JPBCIDJEJIH = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				BDKJGAPLALO = NJLELAOLJLP.ReadBool();
				break;
			case 168u:
				MDPMOCLIFMJ = NJLELAOLJLP.ReadBool();
				break;
			case 176u:
			case 178u:
				EEPKKLFPLCJ.AddEntriesFrom(NJLELAOLJLP, BIIOMBONHPJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNGCHDMCEAH);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public KNGCHDMCEAH Clone()
	{
		return new KNGCHDMCEAH(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		LBHKIOLBMMO.WriteTo(PIDKCNDGKEF, HOCLOKPAMOD);
		ELILEBLFADC.WriteTo(PIDKCNDGKEF, LDNBNBNEIKP);
		if (PNFAMLODCCC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(PNFAMLODCCC);
		}
		if (JMIGJCDAHLI != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FPOOBNFFAHG);
		}
		if (JFJMLFNJJIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JFJMLFNJJIF);
		}
		if (LJFAPBMNDPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LJFAPBMNDPB);
		}
		if (LHJOFONIFHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LHJOFONIFHN);
		}
		KMMMKBNPNAI.WriteTo(PIDKCNDGKEF, DAPMOOALLBA);
		LKEEGJDMIOJ.WriteTo(PIDKCNDGKEF, ACPDCLJFEAK);
		OGICNBJGEJK.WriteTo(PIDKCNDGKEF, EJOIACMKJCL);
		if (NHGJFHDBOKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(NHGJFHDBOKM);
		}
		if (ENEAIHKJFCJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(ICNJCAACLLK);
		}
		if (DKKONDICFJM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(DKKONDICFJM);
		}
		DHIKDOOADLN.WriteTo(PIDKCNDGKEF, CBFEIGHDCAN);
		JBHJJHGFIOP.WriteTo(PIDKCNDGKEF, HNHMGGNLLPD);
		DHPBHAIKEMB.WriteTo(PIDKCNDGKEF, CGFLBKIBEDJ);
		if (MGFKPCPLMCK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(146, 1);
			PIDKCNDGKEF.WriteString(MGFKPCPLMCK);
		}
		if (JPBCIDJEJIH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(JPBCIDJEJIH);
		}
		if (BDKJGAPLALO)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteBool(BDKJGAPLALO);
		}
		if (MDPMOCLIFMJ)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteBool(MDPMOCLIFMJ);
		}
		EEPKKLFPLCJ.WriteTo(PIDKCNDGKEF, BIIOMBONHPJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KNGCHDMCEAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		LBHKIOLBMMO.Add(FAGMGGJEEDO.LBHKIOLBMMO);
		ELILEBLFADC.Add(FAGMGGJEEDO.ELILEBLFADC);
		if (FAGMGGJEEDO.PNFAMLODCCC.Length != 0)
		{
			PNFAMLODCCC = FAGMGGJEEDO.PNFAMLODCCC;
		}
		if (FAGMGGJEEDO.JMIGJCDAHLI != null)
		{
			if (JMIGJCDAHLI == null)
			{
				JMIGJCDAHLI = new JPKBLHJDOAI();
			}
			FPOOBNFFAHG.MergeFrom(FAGMGGJEEDO.FPOOBNFFAHG);
		}
		if (FAGMGGJEEDO.JFJMLFNJJIF != 0)
		{
			JFJMLFNJJIF = FAGMGGJEEDO.JFJMLFNJJIF;
		}
		if (FAGMGGJEEDO.LJFAPBMNDPB != 0)
		{
			LJFAPBMNDPB = FAGMGGJEEDO.LJFAPBMNDPB;
		}
		if (FAGMGGJEEDO.LHJOFONIFHN != 0)
		{
			LHJOFONIFHN = FAGMGGJEEDO.LHJOFONIFHN;
		}
		KMMMKBNPNAI.Add(FAGMGGJEEDO.KMMMKBNPNAI);
		LKEEGJDMIOJ.Add(FAGMGGJEEDO.LKEEGJDMIOJ);
		OGICNBJGEJK.Add(FAGMGGJEEDO.OGICNBJGEJK);
		if (FAGMGGJEEDO.NHGJFHDBOKM != 0)
		{
			NHGJFHDBOKM = FAGMGGJEEDO.NHGJFHDBOKM;
		}
		if (FAGMGGJEEDO.ENEAIHKJFCJ != null)
		{
			if (ENEAIHKJFCJ == null)
			{
				ENEAIHKJFCJ = new JPKBLHJDOAI();
			}
			ICNJCAACLLK.MergeFrom(FAGMGGJEEDO.ICNJCAACLLK);
		}
		if (FAGMGGJEEDO.DKKONDICFJM.Length != 0)
		{
			DKKONDICFJM = FAGMGGJEEDO.DKKONDICFJM;
		}
		DHIKDOOADLN.Add(FAGMGGJEEDO.DHIKDOOADLN);
		JBHJJHGFIOP.Add(FAGMGGJEEDO.JBHJJHGFIOP);
		DHPBHAIKEMB.Add(FAGMGGJEEDO.DHPBHAIKEMB);
		if (FAGMGGJEEDO.MGFKPCPLMCK.Length != 0)
		{
			MGFKPCPLMCK = FAGMGGJEEDO.MGFKPCPLMCK;
		}
		if (FAGMGGJEEDO.JPBCIDJEJIH != 0)
		{
			JPBCIDJEJIH = FAGMGGJEEDO.JPBCIDJEJIH;
		}
		if (FAGMGGJEEDO.BDKJGAPLALO)
		{
			BDKJGAPLALO = FAGMGGJEEDO.BDKJGAPLALO;
		}
		if (FAGMGGJEEDO.MDPMOCLIFMJ)
		{
			MDPMOCLIFMJ = FAGMGGJEEDO.MDPMOCLIFMJ;
		}
		EEPKKLFPLCJ.Add(FAGMGGJEEDO.EEPKKLFPLCJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += LBHKIOLBMMO.CalculateSize(HOCLOKPAMOD);
		num += ELILEBLFADC.CalculateSize(LDNBNBNEIKP);
		if (PNFAMLODCCC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PNFAMLODCCC);
		}
		if (JMIGJCDAHLI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FPOOBNFFAHG);
		}
		if (JFJMLFNJJIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFJMLFNJJIF);
		}
		if (LJFAPBMNDPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJFAPBMNDPB);
		}
		if (LHJOFONIFHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHJOFONIFHN);
		}
		num += KMMMKBNPNAI.CalculateSize(DAPMOOALLBA);
		num += LKEEGJDMIOJ.CalculateSize(ACPDCLJFEAK);
		num += OGICNBJGEJK.CalculateSize(EJOIACMKJCL);
		if (NHGJFHDBOKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHGJFHDBOKM);
		}
		if (ENEAIHKJFCJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICNJCAACLLK);
		}
		if (DKKONDICFJM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DKKONDICFJM);
		}
		num += DHIKDOOADLN.CalculateSize(CBFEIGHDCAN);
		num += JBHJJHGFIOP.CalculateSize(HNHMGGNLLPD);
		num += DHPBHAIKEMB.CalculateSize(CGFLBKIBEDJ);
		if (MGFKPCPLMCK.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(MGFKPCPLMCK);
		}
		if (JPBCIDJEJIH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JPBCIDJEJIH);
		}
		if (BDKJGAPLALO)
		{
			num += 3;
		}
		if (MDPMOCLIFMJ)
		{
			num += 3;
		}
		return num + EEPKKLFPLCJ.CalculateSize(BIIOMBONHPJ);
	}

	[DebuggerNonUserCode]
	public KNGCHDMCEAH(KNGCHDMCEAH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LBHKIOLBMMO = FAGMGGJEEDO.LBHKIOLBMMO.Clone();
		ELILEBLFADC = FAGMGGJEEDO.ELILEBLFADC.Clone();
		HHHDJJEHJAA = FAGMGGJEEDO.HHHDJJEHJAA;
		FPOOBNFFAHG = ((FAGMGGJEEDO.JMIGJCDAHLI != null) ? FAGMGGJEEDO.FPOOBNFFAHG.Clone() : null);
		DLBEEGMHMLN = FAGMGGJEEDO.DLBEEGMHMLN;
		ANNPOJIIKJM = FAGMGGJEEDO.ANNPOJIIKJM;
		PDGBEPKIJLN = FAGMGGJEEDO.PDGBEPKIJLN;
		KMMMKBNPNAI = FAGMGGJEEDO.KMMMKBNPNAI.Clone();
		LKEEGJDMIOJ = FAGMGGJEEDO.LKEEGJDMIOJ.Clone();
		OGICNBJGEJK = FAGMGGJEEDO.OGICNBJGEJK.Clone();
		AJKNLAIIMND = FAGMGGJEEDO.AJKNLAIIMND;
		ICNJCAACLLK = ((FAGMGGJEEDO.ENEAIHKJFCJ != null) ? FAGMGGJEEDO.ICNJCAACLLK.Clone() : null);
		MIDMDNIAKIB = FAGMGGJEEDO.MIDMDNIAKIB;
		DHIKDOOADLN = FAGMGGJEEDO.DHIKDOOADLN.Clone();
		JBHJJHGFIOP = FAGMGGJEEDO.JBHJJHGFIOP.Clone();
		DHPBHAIKEMB = FAGMGGJEEDO.DHPBHAIKEMB.Clone();
		JNAFDCFENFI = FAGMGGJEEDO.JNAFDCFENFI;
		LECBPAAJMLB = FAGMGGJEEDO.LECBPAAJMLB;
		IINPCPCGICA = FAGMGGJEEDO.IINPCPCGICA;
		ILBODFMGKNL = FAGMGGJEEDO.ILBODFMGKNL;
		EEPKKLFPLCJ = FAGMGGJEEDO.EEPKKLFPLCJ.Clone();
	}
}
