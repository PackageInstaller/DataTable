using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnityEngine;

public sealed class BMLDAMNKKHM : FNJFJGIKAEC, IMessage<BMLDAMNKKHM>, IMessage, IEquatable<BMLDAMNKKHM>, IDeepCloneable<BMLDAMNKKHM>, OCKHJIPBLAO
{
	public enum APKCKBMGOOI
	{
		None,
		RandomX,
		RandomY,
		RandomZ,
		RandomX90,
		RandomY90,
		RandomZ90,
		RandomPositionX1,
		RandomPositionY1,
		RandomPositionZ1,
		EnlargeX2,
		EnlargeY2,
		EnlargeZ2
	}

	private static readonly MessageParser<BMLDAMNKKHM> MMNJJHHIGGP = new MessageParser<BMLDAMNKKHM>(() => new BMLDAMNKKHM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JFGCFIKHGCG = 2;

	private string HOCPPMJILGA = "";

	public const int FJIDDKIDLDA = 3;

	private int IFCGKCDOGLE;

	public const int HKKKCBGPEBO = 4;

	private uint FEJJBALAEIF;

	public const int GGMKCMNNNHJ = 5;

	private static readonly FieldCodec<int> ENCALJDOJNJ = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> AMOLABNAOFP = new RepeatedField<int>();

	public const int IMMINKJHMLP = 6;

	private uint JMANDIBDEJD;

	public const int HEOJJBDEFCI = 7;

	private int EANEAENMEDK;

	public const int FHAEIPBAEPI = 8;

	private uint NMFONEJBCPI;

	public const int BNNAEJJDIHL = 9;

	private string CPALFLNIIDM = "";

	public const int JPFMPFLMNFN = 10;

	private string MAOCMNCLKDG = "";

	public const int BGKOLIOFAJK = 11;

	private string LFNJFGIMFHM = "";

	public const int GFMGNGMBMIB = 12;

	private int NAENOCHDNLB;

	public const int OIDGPEOPICO = 13;

	private string MCONJFCEHJI = "";

	public const int OJFLMNNMMEJ = 14;

	private string EOOHDOEIGLB = "";

	public const int FJNJOALAPFD = 15;

	private string JPFADGPHMBE = "";

	public const int MLECBKLPHBK = 16;

	private string EBFNJNEICAH = "";

	public const int AOEDIOIEHCO = 17;

	private uint CEKIGIPMONP;

	public const int CBOPACDILLB = 18;

	private uint MOBIOBAKOMK;

	public const int CDGKNKEOMCL = 19;

	private uint OEFHACHMPGO;

	public const int INMHFKCOHEI = 20;

	private uint LPEPJMJMIKI;

	public const int MNCDLLDMCMB = 21;

	private uint NIDOLAPCMPI;

	public const int JNLDCHIDJLA = 22;

	private bool PGHFIHAMKGA;

	public const int CLAKIDKBPPJ = 23;

	private string ALILOELFMAG = "";

	public const int BHKFLPPMJBG = 24;

	private int LHAPCOFPAHG;

	public const int KLKKDEJDHJN = 25;

	private uint PENPNMBMIPM;

	public const int DMNLHNDMPEE = 26;

	private string OBEHFIEPMOH = "";

	public const int IEDJDDGLJFN = 27;

	private int FEPILKPGOGJ;

	public const int DEHJGFKDHAB = 28;

	private bool ENDAMPEDPAF;

	public const int GHBAKAGKMGK = 29;

	private int ENMBGIJPDFI;

	public const int FNBHLPODKKJ = 30;

	private int HAMBKMIPPII;

	public const int NKDPCCEICGK = 31;

	private int AOKGOAGMFFI;

	public const int DKBMJIHOCCD = 32;

	private static readonly FieldCodec<int> GHBIBFBECDB = FieldCodec.ForInt32(258u);

	private readonly RepeatedField<int> EEAFMEIGPFA = new RepeatedField<int>();

	public const int ICCNOHHINJI = 33;

	private int AMOFCJKEJFB;

	public const int IFPFDHDOHOO = 34;

	private int BOMEMOOIJAL;

	public const int AJFJNNJNAKH = 35;

	private int MANCKNDCJBA;

	public const int MPJCJIEIOLD = 36;

	private uint FNCEPJBIGAO;

	public const int JIPFMCMPIDM = 37;

	private bool OHMHNDIPGEI;

	public const int PPPNPADKBKK = 38;

	private bool DEGPBPAEFBP;

	public Vector3 LNIPIAAHGHJ;

	public Vector3 KPJPDLBMBAA;

	public Vector3 LCOINMKAPGP;

	public Vector3 MKDJKAIKDHK;

	public List<APKCKBMGOOI> EAAMJKDOBMG;

	public MADPBOMAJEK EFCKECFGBJO;

	[DebuggerNonUserCode]
	public static MessageParser<BMLDAMNKKHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OPGMMCKPDLJ
	{
		get
		{
			return HOCPPMJILGA;
		}
		set
		{
			HOCPPMJILGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int BPELNDJEKII
	{
		get
		{
			return IFCGKCDOGLE;
		}
		set
		{
			IFCGKCDOGLE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMDDKGEFAI
	{
		get
		{
			return FEJJBALAEIF;
		}
		set
		{
			FEJJBALAEIF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KEGELOOBOPF => AMOLABNAOFP;

	[DebuggerNonUserCode]
	public uint GHBBPPICJHA
	{
		get
		{
			return JMANDIBDEJD;
		}
		set
		{
			JMANDIBDEJD = value;
		}
	}

	[DebuggerNonUserCode]
	public int GAIPMMFMELG
	{
		get
		{
			return EANEAENMEDK;
		}
		set
		{
			EANEAENMEDK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGIHEGJHEIK
	{
		get
		{
			return NMFONEJBCPI;
		}
		set
		{
			NMFONEJBCPI = value;
		}
	}

	[DebuggerNonUserCode]
	public string HNPBOFONNFC
	{
		get
		{
			return CPALFLNIIDM;
		}
		set
		{
			CPALFLNIIDM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ABOEABBNCMN
	{
		get
		{
			return MAOCMNCLKDG;
		}
		set
		{
			MAOCMNCLKDG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int MODCPPKNDHD
	{
		get
		{
			return NAENOCHDNLB;
		}
		set
		{
			NAENOCHDNLB = value;
		}
	}

	[DebuggerNonUserCode]
	public string FPHBDDEEAHC
	{
		get
		{
			return MCONJFCEHJI;
		}
		set
		{
			MCONJFCEHJI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LCBFIFCBNPD
	{
		get
		{
			return EOOHDOEIGLB;
		}
		set
		{
			EOOHDOEIGLB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IPNAPPLPNBD
	{
		get
		{
			return JPFADGPHMBE;
		}
		set
		{
			JPFADGPHMBE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string AHDFDBOCGDA
	{
		get
		{
			return EBFNJNEICAH;
		}
		set
		{
			EBFNJNEICAH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IENENFHEJMN
	{
		get
		{
			return CEKIGIPMONP;
		}
		set
		{
			CEKIGIPMONP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBIAGDNBLAC
	{
		get
		{
			return MOBIOBAKOMK;
		}
		set
		{
			MOBIOBAKOMK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BAGKFHBKMDF
	{
		get
		{
			return OEFHACHMPGO;
		}
		set
		{
			OEFHACHMPGO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OHKHNHBAOLC
	{
		get
		{
			return LPEPJMJMIKI;
		}
		set
		{
			LPEPJMJMIKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLPAGOFNBLN
	{
		get
		{
			return NIDOLAPCMPI;
		}
		set
		{
			NIDOLAPCMPI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool EODOIEHBGFK
	{
		get
		{
			return PGHFIHAMKGA;
		}
		set
		{
			PGHFIHAMKGA = value;
		}
	}

	[DebuggerNonUserCode]
	public string IOFHOHAHNIC
	{
		get
		{
			return ALILOELFMAG;
		}
		set
		{
			ALILOELFMAG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int GPNOIMHFCOE
	{
		get
		{
			return LHAPCOFPAHG;
		}
		set
		{
			LHAPCOFPAHG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFMEINEPBBE
	{
		get
		{
			return PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = value;
		}
	}

	[DebuggerNonUserCode]
	public string GCMPOAKJKEI
	{
		get
		{
			return OBEHFIEPMOH;
		}
		set
		{
			OBEHFIEPMOH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public int MNJOIOEHOLD
	{
		get
		{
			return FEPILKPGOGJ;
		}
		set
		{
			FEPILKPGOGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool DIEKGDAAICH
	{
		get
		{
			return ENDAMPEDPAF;
		}
		set
		{
			ENDAMPEDPAF = value;
		}
	}

	[DebuggerNonUserCode]
	public int ENHNPJCNKNH
	{
		get
		{
			return ENMBGIJPDFI;
		}
		set
		{
			ENMBGIJPDFI = value;
		}
	}

	[DebuggerNonUserCode]
	public int JBCLBDAJHFL
	{
		get
		{
			return HAMBKMIPPII;
		}
		set
		{
			HAMBKMIPPII = value;
		}
	}

	[DebuggerNonUserCode]
	public int MBCDEJAFMNN
	{
		get
		{
			return AOKGOAGMFFI;
		}
		set
		{
			AOKGOAGMFFI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> GOFJPACIEED => EEAFMEIGPFA;

	[DebuggerNonUserCode]
	public int MNEJBMHHEDO
	{
		get
		{
			return AMOFCJKEJFB;
		}
		set
		{
			AMOFCJKEJFB = value;
		}
	}

	[DebuggerNonUserCode]
	public int HJEFBOAFNIN
	{
		get
		{
			return BOMEMOOIJAL;
		}
		set
		{
			BOMEMOOIJAL = value;
		}
	}

	[DebuggerNonUserCode]
	public int DMNIGIMBFOE
	{
		get
		{
			return MANCKNDCJBA;
		}
		set
		{
			MANCKNDCJBA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLPLIAMDMAH
	{
		get
		{
			return FNCEPJBIGAO;
		}
		set
		{
			FNCEPJBIGAO = value;
		}
	}

	[DebuggerNonUserCode]
	public bool MIJOFLNJDNH
	{
		get
		{
			return OHMHNDIPGEI;
		}
		set
		{
			OHMHNDIPGEI = value;
		}
	}

	[DebuggerNonUserCode]
	public bool AFEOOCKIAED
	{
		get
		{
			return DEGPBPAEFBP;
		}
		set
		{
			DEGPBPAEFBP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FGKOPCBALLI => OPGMMCKPDLJ;

	public int EKNONIGBGPK => BPELNDJEKII;

	public uint OFEAMDIDEMG => GMMDDKGEFAI;

	public RepeatedField<int> CGJPFOCBHNB => KEGELOOBOPF;

	public uint KGLHBNLBMMA => GHBBPPICJHA;

	public int NIFHCJMBDKL => GAIPMMFMELG;

	public uint AHCAJEFIHNP => HGIHEGJHEIK;

	public string JFOJBCKGMCN => HNPBOFONNFC;

	public string CIJPFKKLJFB => ABOEABBNCMN;

	public string LLKOLAIIBDB => MBBACMGANGM;

	public int IBLHMKKPHGK => MODCPPKNDHD;

	public string OMIBMKBPPEA => FPHBDDEEAHC;

	public string PDFOPHIHPHK => LCBFIFCBNPD;

	public string MLNKFAALANJ => IPNAPPLPNBD;

	public string LNJCOEIEGPF => AHDFDBOCGDA;

	public uint POEDLCPEKOK => IENENFHEJMN;

	public uint OOKBNCIFJOM => BBIAGDNBLAC;

	public uint JEFNBMHEFID => BAGKFHBKMDF;

	public uint OEJAKHMGNKM => OHKHNHBAOLC;

	public uint DGHJJIHBDHE => BLPAGOFNBLN;

	public bool HNHGJPLCJOJ => EODOIEHBGFK;

	public string ILFNPEAAJKC => IOFHOHAHNIC;

	public int OIAEPCCCOBP => GPNOIMHFCOE;

	public uint FJGNLLKNIHD => HFMEINEPBBE;

	public string AKBCMAECIMG => GCMPOAKJKEI;

	public int ANJJMECMLCM => MNJOIOEHOLD;

	public bool IAGECKIEJGE => DIEKGDAAICH;

	public int PIEFHBLPANI => ENHNPJCNKNH;

	public int HFHBFBOPJGJ => JBCLBDAJHFL;

	public int KOLAJNKICHH => MBCDEJAFMNN;

	public RepeatedField<int> FKADAPOADAL => GOFJPACIEED;

	public int KFHIKGEBEJI => MNEJBMHHEDO;

	public int KCFJGFCBOFL => HJEFBOAFNIN;

	public int FEJEPFNHNHE => DMNIGIMBFOE;

	public uint LHFOHLELHDM => PLPLIAMDMAH;

	public bool EMJCDCIPIOJ => MIJOFLNJDNH;

	public bool MPFCJIADOJP => AFEOOCKIAED;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPGMMCKPDLJ);
		}
		if (BPELNDJEKII != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BPELNDJEKII);
		}
		if (GMMDDKGEFAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMDDKGEFAI);
		}
		num += AMOLABNAOFP.CalculateSize(ENCALJDOJNJ);
		if (GHBBPPICJHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHBBPPICJHA);
		}
		if (GAIPMMFMELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GAIPMMFMELG);
		}
		if (HGIHEGJHEIK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGIHEGJHEIK);
		}
		if (HNPBOFONNFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HNPBOFONNFC);
		}
		if (ABOEABBNCMN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ABOEABBNCMN);
		}
		if (MBBACMGANGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBBACMGANGM);
		}
		if (MODCPPKNDHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MODCPPKNDHD);
		}
		if (FPHBDDEEAHC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FPHBDDEEAHC);
		}
		if (LCBFIFCBNPD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LCBFIFCBNPD);
		}
		if (IPNAPPLPNBD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IPNAPPLPNBD);
		}
		if (AHDFDBOCGDA.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AHDFDBOCGDA);
		}
		if (IENENFHEJMN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(IENENFHEJMN);
		}
		if (BBIAGDNBLAC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BBIAGDNBLAC);
		}
		if (BAGKFHBKMDF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BAGKFHBKMDF);
		}
		if (OHKHNHBAOLC != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(OHKHNHBAOLC);
		}
		if (BLPAGOFNBLN != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(BLPAGOFNBLN);
		}
		if (EODOIEHBGFK)
		{
			num += 3;
		}
		if (IOFHOHAHNIC.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(IOFHOHAHNIC);
		}
		if (GPNOIMHFCOE != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(GPNOIMHFCOE);
		}
		if (HFMEINEPBBE != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(GCMPOAKJKEI);
		}
		if (MNJOIOEHOLD != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MNJOIOEHOLD);
		}
		if (DIEKGDAAICH)
		{
			num += 3;
		}
		if (ENHNPJCNKNH != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ENHNPJCNKNH);
		}
		if (JBCLBDAJHFL != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(JBCLBDAJHFL);
		}
		if (MBCDEJAFMNN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MBCDEJAFMNN);
		}
		num += EEAFMEIGPFA.CalculateSize(GHBIBFBECDB);
		if (MNEJBMHHEDO != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(MNEJBMHHEDO);
		}
		if (HJEFBOAFNIN != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HJEFBOAFNIN);
		}
		if (DMNIGIMBFOE != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DMNIGIMBFOE);
		}
		if (PLPLIAMDMAH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PLPLIAMDMAH);
		}
		if (MIJOFLNJDNH)
		{
			num += 3;
		}
		if (AFEOOCKIAED)
		{
			num += 3;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BMLDAMNKKHM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num ^= OPGMMCKPDLJ.GetHashCode();
		}
		if (BPELNDJEKII != 0)
		{
			num ^= BPELNDJEKII.GetHashCode();
		}
		if (GMMDDKGEFAI != 0)
		{
			num ^= GMMDDKGEFAI.GetHashCode();
		}
		num ^= AMOLABNAOFP.GetHashCode();
		if (GHBBPPICJHA != 0)
		{
			num ^= GHBBPPICJHA.GetHashCode();
		}
		if (GAIPMMFMELG != 0)
		{
			num ^= GAIPMMFMELG.GetHashCode();
		}
		if (HGIHEGJHEIK != 0)
		{
			num ^= HGIHEGJHEIK.GetHashCode();
		}
		if (HNPBOFONNFC.Length != 0)
		{
			num ^= HNPBOFONNFC.GetHashCode();
		}
		if (ABOEABBNCMN.Length != 0)
		{
			num ^= ABOEABBNCMN.GetHashCode();
		}
		if (MBBACMGANGM.Length != 0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		if (MODCPPKNDHD != 0)
		{
			num ^= MODCPPKNDHD.GetHashCode();
		}
		if (FPHBDDEEAHC.Length != 0)
		{
			num ^= FPHBDDEEAHC.GetHashCode();
		}
		if (LCBFIFCBNPD.Length != 0)
		{
			num ^= LCBFIFCBNPD.GetHashCode();
		}
		if (IPNAPPLPNBD.Length != 0)
		{
			num ^= IPNAPPLPNBD.GetHashCode();
		}
		if (AHDFDBOCGDA.Length != 0)
		{
			num ^= AHDFDBOCGDA.GetHashCode();
		}
		if (IENENFHEJMN != 0)
		{
			num ^= IENENFHEJMN.GetHashCode();
		}
		if (BBIAGDNBLAC != 0)
		{
			num ^= BBIAGDNBLAC.GetHashCode();
		}
		if (BAGKFHBKMDF != 0)
		{
			num ^= BAGKFHBKMDF.GetHashCode();
		}
		if (OHKHNHBAOLC != 0)
		{
			num ^= OHKHNHBAOLC.GetHashCode();
		}
		if (BLPAGOFNBLN != 0)
		{
			num ^= BLPAGOFNBLN.GetHashCode();
		}
		if (EODOIEHBGFK)
		{
			num ^= EODOIEHBGFK.GetHashCode();
		}
		if (IOFHOHAHNIC.Length != 0)
		{
			num ^= IOFHOHAHNIC.GetHashCode();
		}
		if (GPNOIMHFCOE != 0)
		{
			num ^= GPNOIMHFCOE.GetHashCode();
		}
		if (HFMEINEPBBE != 0)
		{
			num ^= HFMEINEPBBE.GetHashCode();
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			num ^= GCMPOAKJKEI.GetHashCode();
		}
		if (MNJOIOEHOLD != 0)
		{
			num ^= MNJOIOEHOLD.GetHashCode();
		}
		if (DIEKGDAAICH)
		{
			num ^= DIEKGDAAICH.GetHashCode();
		}
		if (ENHNPJCNKNH != 0)
		{
			num ^= ENHNPJCNKNH.GetHashCode();
		}
		if (JBCLBDAJHFL != 0)
		{
			num ^= JBCLBDAJHFL.GetHashCode();
		}
		if (MBCDEJAFMNN != 0)
		{
			num ^= MBCDEJAFMNN.GetHashCode();
		}
		num ^= EEAFMEIGPFA.GetHashCode();
		if (MNEJBMHHEDO != 0)
		{
			num ^= MNEJBMHHEDO.GetHashCode();
		}
		if (HJEFBOAFNIN != 0)
		{
			num ^= HJEFBOAFNIN.GetHashCode();
		}
		if (DMNIGIMBFOE != 0)
		{
			num ^= DMNIGIMBFOE.GetHashCode();
		}
		if (PLPLIAMDMAH != 0)
		{
			num ^= PLPLIAMDMAH.GetHashCode();
		}
		if (MIJOFLNJDNH)
		{
			num ^= MIJOFLNJDNH.GetHashCode();
		}
		if (AFEOOCKIAED)
		{
			num ^= AFEOOCKIAED.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	public void Init()
	{
		EAAMJKDOBMG = new List<APKCKBMGOOI>();
		LNIPIAAHGHJ = CICBDNJLIBA.OKHGMPLBBNJ(OMIBMKBPPEA, ',');
		KPJPDLBMBAA = CICBDNJLIBA.OKHGMPLBBNJ(PDFOPHIHPHK, ',');
		LCOINMKAPGP = CICBDNJLIBA.OKHGMPLBBNJ(MLNKFAALANJ, ',');
		MKDJKAIKDHK = CICBDNJLIBA.OKHGMPLBBNJ(LNJCOEIEGPF, ',');
		EFCKECFGBJO = new MADPBOMAJEK((byte)FJGNLLKNIHD, AKBCMAECIMG);
		if (!EFCKECFGBJO.AFFJPPPMDLD)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"BattleSkill:{BJHIGAPDGBP},shape_param 解析Shape无效");
		}
		if (!string.IsNullOrEmpty(ILFNPEAAJKC))
		{
			int[] array = CICBDNJLIBA.KPHHGDBFBEB(ILFNPEAAJKC.Split(FOLNGIKNDAM.BBGAPLBKDPF)[0]);
			for (int i = 0; i < array.Length; i++)
			{
				APKCKBMGOOI item = (APKCKBMGOOI)array[i];
				EAAMJKDOBMG.Add(item);
			}
			string text = ILFNPEAAJKC.Split(FOLNGIKNDAM.BBGAPLBKDPF)[1];
			if (!string.IsNullOrEmpty(text) && CICBDNJLIBA.KPHHGDBFBEB(text).Length == 2)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"BattleEffectData:{BJHIGAPDGBP},birth_rule特效配置的淡入淡出格式出错！！");
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BMLDAMNKKHM FAGMGGJEEDO)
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
		if (OPGMMCKPDLJ != FAGMGGJEEDO.OPGMMCKPDLJ)
		{
			return false;
		}
		if (BPELNDJEKII != FAGMGGJEEDO.BPELNDJEKII)
		{
			return false;
		}
		if (GMMDDKGEFAI != FAGMGGJEEDO.GMMDDKGEFAI)
		{
			return false;
		}
		if (!AMOLABNAOFP.Equals(FAGMGGJEEDO.AMOLABNAOFP))
		{
			return false;
		}
		if (GHBBPPICJHA != FAGMGGJEEDO.GHBBPPICJHA)
		{
			return false;
		}
		if (GAIPMMFMELG != FAGMGGJEEDO.GAIPMMFMELG)
		{
			return false;
		}
		if (HGIHEGJHEIK != FAGMGGJEEDO.HGIHEGJHEIK)
		{
			return false;
		}
		if (HNPBOFONNFC != FAGMGGJEEDO.HNPBOFONNFC)
		{
			return false;
		}
		if (ABOEABBNCMN != FAGMGGJEEDO.ABOEABBNCMN)
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		if (MODCPPKNDHD != FAGMGGJEEDO.MODCPPKNDHD)
		{
			return false;
		}
		if (FPHBDDEEAHC != FAGMGGJEEDO.FPHBDDEEAHC)
		{
			return false;
		}
		if (LCBFIFCBNPD != FAGMGGJEEDO.LCBFIFCBNPD)
		{
			return false;
		}
		if (IPNAPPLPNBD != FAGMGGJEEDO.IPNAPPLPNBD)
		{
			return false;
		}
		if (AHDFDBOCGDA != FAGMGGJEEDO.AHDFDBOCGDA)
		{
			return false;
		}
		if (IENENFHEJMN != FAGMGGJEEDO.IENENFHEJMN)
		{
			return false;
		}
		if (BBIAGDNBLAC != FAGMGGJEEDO.BBIAGDNBLAC)
		{
			return false;
		}
		if (BAGKFHBKMDF != FAGMGGJEEDO.BAGKFHBKMDF)
		{
			return false;
		}
		if (OHKHNHBAOLC != FAGMGGJEEDO.OHKHNHBAOLC)
		{
			return false;
		}
		if (BLPAGOFNBLN != FAGMGGJEEDO.BLPAGOFNBLN)
		{
			return false;
		}
		if (EODOIEHBGFK != FAGMGGJEEDO.EODOIEHBGFK)
		{
			return false;
		}
		if (IOFHOHAHNIC != FAGMGGJEEDO.IOFHOHAHNIC)
		{
			return false;
		}
		if (GPNOIMHFCOE != FAGMGGJEEDO.GPNOIMHFCOE)
		{
			return false;
		}
		if (HFMEINEPBBE != FAGMGGJEEDO.HFMEINEPBBE)
		{
			return false;
		}
		if (GCMPOAKJKEI != FAGMGGJEEDO.GCMPOAKJKEI)
		{
			return false;
		}
		if (MNJOIOEHOLD != FAGMGGJEEDO.MNJOIOEHOLD)
		{
			return false;
		}
		if (DIEKGDAAICH != FAGMGGJEEDO.DIEKGDAAICH)
		{
			return false;
		}
		if (ENHNPJCNKNH != FAGMGGJEEDO.ENHNPJCNKNH)
		{
			return false;
		}
		if (JBCLBDAJHFL != FAGMGGJEEDO.JBCLBDAJHFL)
		{
			return false;
		}
		if (MBCDEJAFMNN != FAGMGGJEEDO.MBCDEJAFMNN)
		{
			return false;
		}
		if (!EEAFMEIGPFA.Equals(FAGMGGJEEDO.EEAFMEIGPFA))
		{
			return false;
		}
		if (MNEJBMHHEDO != FAGMGGJEEDO.MNEJBMHHEDO)
		{
			return false;
		}
		if (HJEFBOAFNIN != FAGMGGJEEDO.HJEFBOAFNIN)
		{
			return false;
		}
		if (DMNIGIMBFOE != FAGMGGJEEDO.DMNIGIMBFOE)
		{
			return false;
		}
		if (PLPLIAMDMAH != FAGMGGJEEDO.PLPLIAMDMAH)
		{
			return false;
		}
		if (MIJOFLNJDNH != FAGMGGJEEDO.MIJOFLNJDNH)
		{
			return false;
		}
		if (AFEOOCKIAED != FAGMGGJEEDO.AFEOOCKIAED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMLDAMNKKHM);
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
				OPGMMCKPDLJ = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				BPELNDJEKII = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				GMMDDKGEFAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				AMOLABNAOFP.AddEntriesFrom(NJLELAOLJLP, ENCALJDOJNJ);
				break;
			case 48u:
				GHBBPPICJHA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GAIPMMFMELG = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				HGIHEGJHEIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				HNPBOFONNFC = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				ABOEABBNCMN = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				MBBACMGANGM = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				MODCPPKNDHD = NJLELAOLJLP.ReadInt32();
				break;
			case 106u:
				FPHBDDEEAHC = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				LCBFIFCBNPD = NJLELAOLJLP.ReadString();
				break;
			case 122u:
				IPNAPPLPNBD = NJLELAOLJLP.ReadString();
				break;
			case 130u:
				AHDFDBOCGDA = NJLELAOLJLP.ReadString();
				break;
			case 136u:
				IENENFHEJMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				BBIAGDNBLAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				BAGKFHBKMDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 160u:
				OHKHNHBAOLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				BLPAGOFNBLN = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
				EODOIEHBGFK = NJLELAOLJLP.ReadBool();
				break;
			case 186u:
				IOFHOHAHNIC = NJLELAOLJLP.ReadString();
				break;
			case 192u:
				GPNOIMHFCOE = NJLELAOLJLP.ReadInt32();
				break;
			case 200u:
				HFMEINEPBBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 210u:
				GCMPOAKJKEI = NJLELAOLJLP.ReadString();
				break;
			case 216u:
				MNJOIOEHOLD = NJLELAOLJLP.ReadInt32();
				break;
			case 224u:
				DIEKGDAAICH = NJLELAOLJLP.ReadBool();
				break;
			case 232u:
				ENHNPJCNKNH = NJLELAOLJLP.ReadInt32();
				break;
			case 240u:
				JBCLBDAJHFL = NJLELAOLJLP.ReadInt32();
				break;
			case 248u:
				MBCDEJAFMNN = NJLELAOLJLP.ReadInt32();
				break;
			case 256u:
			case 258u:
				EEAFMEIGPFA.AddEntriesFrom(NJLELAOLJLP, GHBIBFBECDB);
				break;
			case 264u:
				MNEJBMHHEDO = NJLELAOLJLP.ReadInt32();
				break;
			case 272u:
				HJEFBOAFNIN = NJLELAOLJLP.ReadInt32();
				break;
			case 280u:
				DMNIGIMBFOE = NJLELAOLJLP.ReadInt32();
				break;
			case 288u:
				PLPLIAMDMAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 296u:
				MIJOFLNJDNH = NJLELAOLJLP.ReadBool();
				break;
			case 304u:
				AFEOOCKIAED = NJLELAOLJLP.ReadBool();
				break;
			}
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
		if (OPGMMCKPDLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OPGMMCKPDLJ);
		}
		if (BPELNDJEKII != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(BPELNDJEKII);
		}
		if (GMMDDKGEFAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GMMDDKGEFAI);
		}
		AMOLABNAOFP.WriteTo(PIDKCNDGKEF, ENCALJDOJNJ);
		if (GHBBPPICJHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GHBBPPICJHA);
		}
		if (GAIPMMFMELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(GAIPMMFMELG);
		}
		if (HGIHEGJHEIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(HGIHEGJHEIK);
		}
		if (HNPBOFONNFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(HNPBOFONNFC);
		}
		if (ABOEABBNCMN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(ABOEABBNCMN);
		}
		if (MBBACMGANGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(MBBACMGANGM);
		}
		if (MODCPPKNDHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteInt32(MODCPPKNDHD);
		}
		if (FPHBDDEEAHC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(FPHBDDEEAHC);
		}
		if (LCBFIFCBNPD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(LCBFIFCBNPD);
		}
		if (IPNAPPLPNBD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(IPNAPPLPNBD);
		}
		if (AHDFDBOCGDA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(130, 1);
			PIDKCNDGKEF.WriteString(AHDFDBOCGDA);
		}
		if (IENENFHEJMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(IENENFHEJMN);
		}
		if (BBIAGDNBLAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(BBIAGDNBLAC);
		}
		if (BAGKFHBKMDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteUInt32(BAGKFHBKMDF);
		}
		if (OHKHNHBAOLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(OHKHNHBAOLC);
		}
		if (BLPAGOFNBLN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(BLPAGOFNBLN);
		}
		if (EODOIEHBGFK)
		{
			PIDKCNDGKEF.WriteRawTag(176, 1);
			PIDKCNDGKEF.WriteBool(EODOIEHBGFK);
		}
		if (IOFHOHAHNIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(186, 1);
			PIDKCNDGKEF.WriteString(IOFHOHAHNIC);
		}
		if (GPNOIMHFCOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(192, 1);
			PIDKCNDGKEF.WriteInt32(GPNOIMHFCOE);
		}
		if (HFMEINEPBBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(200, 1);
			PIDKCNDGKEF.WriteUInt32(HFMEINEPBBE);
		}
		if (GCMPOAKJKEI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(210, 1);
			PIDKCNDGKEF.WriteString(GCMPOAKJKEI);
		}
		if (MNJOIOEHOLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteInt32(MNJOIOEHOLD);
		}
		if (DIEKGDAAICH)
		{
			PIDKCNDGKEF.WriteRawTag(224, 1);
			PIDKCNDGKEF.WriteBool(DIEKGDAAICH);
		}
		if (ENHNPJCNKNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(232, 1);
			PIDKCNDGKEF.WriteInt32(ENHNPJCNKNH);
		}
		if (JBCLBDAJHFL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(240, 1);
			PIDKCNDGKEF.WriteInt32(JBCLBDAJHFL);
		}
		if (MBCDEJAFMNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteInt32(MBCDEJAFMNN);
		}
		EEAFMEIGPFA.WriteTo(PIDKCNDGKEF, GHBIBFBECDB);
		if (MNEJBMHHEDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteInt32(MNEJBMHHEDO);
		}
		if (HJEFBOAFNIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 2);
			PIDKCNDGKEF.WriteInt32(HJEFBOAFNIN);
		}
		if (DMNIGIMBFOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(152, 2);
			PIDKCNDGKEF.WriteInt32(DMNIGIMBFOE);
		}
		if (PLPLIAMDMAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 2);
			PIDKCNDGKEF.WriteUInt32(PLPLIAMDMAH);
		}
		if (MIJOFLNJDNH)
		{
			PIDKCNDGKEF.WriteRawTag(168, 2);
			PIDKCNDGKEF.WriteBool(MIJOFLNJDNH);
		}
		if (AFEOOCKIAED)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteBool(AFEOOCKIAED);
		}
	}

	[DebuggerNonUserCode]
	public BMLDAMNKKHM Clone()
	{
		return new BMLDAMNKKHM(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMLDAMNKKHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OPGMMCKPDLJ.Length != 0)
			{
				OPGMMCKPDLJ = FAGMGGJEEDO.OPGMMCKPDLJ;
			}
			if (FAGMGGJEEDO.BPELNDJEKII != 0)
			{
				BPELNDJEKII = FAGMGGJEEDO.BPELNDJEKII;
			}
			if (FAGMGGJEEDO.GMMDDKGEFAI != 0)
			{
				GMMDDKGEFAI = FAGMGGJEEDO.GMMDDKGEFAI;
			}
			AMOLABNAOFP.Add(FAGMGGJEEDO.AMOLABNAOFP);
			if (FAGMGGJEEDO.GHBBPPICJHA != 0)
			{
				GHBBPPICJHA = FAGMGGJEEDO.GHBBPPICJHA;
			}
			if (FAGMGGJEEDO.GAIPMMFMELG != 0)
			{
				GAIPMMFMELG = FAGMGGJEEDO.GAIPMMFMELG;
			}
			if (FAGMGGJEEDO.HGIHEGJHEIK != 0)
			{
				HGIHEGJHEIK = FAGMGGJEEDO.HGIHEGJHEIK;
			}
			if (FAGMGGJEEDO.HNPBOFONNFC.Length != 0)
			{
				HNPBOFONNFC = FAGMGGJEEDO.HNPBOFONNFC;
			}
			if (FAGMGGJEEDO.ABOEABBNCMN.Length != 0)
			{
				ABOEABBNCMN = FAGMGGJEEDO.ABOEABBNCMN;
			}
			if (FAGMGGJEEDO.MBBACMGANGM.Length != 0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
			if (FAGMGGJEEDO.MODCPPKNDHD != 0)
			{
				MODCPPKNDHD = FAGMGGJEEDO.MODCPPKNDHD;
			}
			if (FAGMGGJEEDO.FPHBDDEEAHC.Length != 0)
			{
				FPHBDDEEAHC = FAGMGGJEEDO.FPHBDDEEAHC;
			}
			if (FAGMGGJEEDO.LCBFIFCBNPD.Length != 0)
			{
				LCBFIFCBNPD = FAGMGGJEEDO.LCBFIFCBNPD;
			}
			if (FAGMGGJEEDO.IPNAPPLPNBD.Length != 0)
			{
				IPNAPPLPNBD = FAGMGGJEEDO.IPNAPPLPNBD;
			}
			if (FAGMGGJEEDO.AHDFDBOCGDA.Length != 0)
			{
				AHDFDBOCGDA = FAGMGGJEEDO.AHDFDBOCGDA;
			}
			if (FAGMGGJEEDO.IENENFHEJMN != 0)
			{
				IENENFHEJMN = FAGMGGJEEDO.IENENFHEJMN;
			}
			if (FAGMGGJEEDO.BBIAGDNBLAC != 0)
			{
				BBIAGDNBLAC = FAGMGGJEEDO.BBIAGDNBLAC;
			}
			if (FAGMGGJEEDO.BAGKFHBKMDF != 0)
			{
				BAGKFHBKMDF = FAGMGGJEEDO.BAGKFHBKMDF;
			}
			if (FAGMGGJEEDO.OHKHNHBAOLC != 0)
			{
				OHKHNHBAOLC = FAGMGGJEEDO.OHKHNHBAOLC;
			}
			if (FAGMGGJEEDO.BLPAGOFNBLN != 0)
			{
				BLPAGOFNBLN = FAGMGGJEEDO.BLPAGOFNBLN;
			}
			if (FAGMGGJEEDO.EODOIEHBGFK)
			{
				EODOIEHBGFK = FAGMGGJEEDO.EODOIEHBGFK;
			}
			if (FAGMGGJEEDO.IOFHOHAHNIC.Length != 0)
			{
				IOFHOHAHNIC = FAGMGGJEEDO.IOFHOHAHNIC;
			}
			if (FAGMGGJEEDO.GPNOIMHFCOE != 0)
			{
				GPNOIMHFCOE = FAGMGGJEEDO.GPNOIMHFCOE;
			}
			if (FAGMGGJEEDO.HFMEINEPBBE != 0)
			{
				HFMEINEPBBE = FAGMGGJEEDO.HFMEINEPBBE;
			}
			if (FAGMGGJEEDO.GCMPOAKJKEI.Length != 0)
			{
				GCMPOAKJKEI = FAGMGGJEEDO.GCMPOAKJKEI;
			}
			if (FAGMGGJEEDO.MNJOIOEHOLD != 0)
			{
				MNJOIOEHOLD = FAGMGGJEEDO.MNJOIOEHOLD;
			}
			if (FAGMGGJEEDO.DIEKGDAAICH)
			{
				DIEKGDAAICH = FAGMGGJEEDO.DIEKGDAAICH;
			}
			if (FAGMGGJEEDO.ENHNPJCNKNH != 0)
			{
				ENHNPJCNKNH = FAGMGGJEEDO.ENHNPJCNKNH;
			}
			if (FAGMGGJEEDO.JBCLBDAJHFL != 0)
			{
				JBCLBDAJHFL = FAGMGGJEEDO.JBCLBDAJHFL;
			}
			if (FAGMGGJEEDO.MBCDEJAFMNN != 0)
			{
				MBCDEJAFMNN = FAGMGGJEEDO.MBCDEJAFMNN;
			}
			EEAFMEIGPFA.Add(FAGMGGJEEDO.EEAFMEIGPFA);
			if (FAGMGGJEEDO.MNEJBMHHEDO != 0)
			{
				MNEJBMHHEDO = FAGMGGJEEDO.MNEJBMHHEDO;
			}
			if (FAGMGGJEEDO.HJEFBOAFNIN != 0)
			{
				HJEFBOAFNIN = FAGMGGJEEDO.HJEFBOAFNIN;
			}
			if (FAGMGGJEEDO.DMNIGIMBFOE != 0)
			{
				DMNIGIMBFOE = FAGMGGJEEDO.DMNIGIMBFOE;
			}
			if (FAGMGGJEEDO.PLPLIAMDMAH != 0)
			{
				PLPLIAMDMAH = FAGMGGJEEDO.PLPLIAMDMAH;
			}
			if (FAGMGGJEEDO.MIJOFLNJDNH)
			{
				MIJOFLNJDNH = FAGMGGJEEDO.MIJOFLNJDNH;
			}
			if (FAGMGGJEEDO.AFEOOCKIAED)
			{
				AFEOOCKIAED = FAGMGGJEEDO.AFEOOCKIAED;
			}
		}
	}

	[DebuggerNonUserCode]
	public BMLDAMNKKHM(BMLDAMNKKHM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HOCPPMJILGA = FAGMGGJEEDO.HOCPPMJILGA;
		IFCGKCDOGLE = FAGMGGJEEDO.IFCGKCDOGLE;
		FEJJBALAEIF = FAGMGGJEEDO.FEJJBALAEIF;
		AMOLABNAOFP = FAGMGGJEEDO.AMOLABNAOFP.Clone();
		JMANDIBDEJD = FAGMGGJEEDO.JMANDIBDEJD;
		EANEAENMEDK = FAGMGGJEEDO.EANEAENMEDK;
		NMFONEJBCPI = FAGMGGJEEDO.NMFONEJBCPI;
		CPALFLNIIDM = FAGMGGJEEDO.CPALFLNIIDM;
		MAOCMNCLKDG = FAGMGGJEEDO.MAOCMNCLKDG;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		NAENOCHDNLB = FAGMGGJEEDO.NAENOCHDNLB;
		MCONJFCEHJI = FAGMGGJEEDO.MCONJFCEHJI;
		EOOHDOEIGLB = FAGMGGJEEDO.EOOHDOEIGLB;
		JPFADGPHMBE = FAGMGGJEEDO.JPFADGPHMBE;
		EBFNJNEICAH = FAGMGGJEEDO.EBFNJNEICAH;
		CEKIGIPMONP = FAGMGGJEEDO.CEKIGIPMONP;
		MOBIOBAKOMK = FAGMGGJEEDO.MOBIOBAKOMK;
		OEFHACHMPGO = FAGMGGJEEDO.OEFHACHMPGO;
		LPEPJMJMIKI = FAGMGGJEEDO.LPEPJMJMIKI;
		NIDOLAPCMPI = FAGMGGJEEDO.NIDOLAPCMPI;
		PGHFIHAMKGA = FAGMGGJEEDO.PGHFIHAMKGA;
		ALILOELFMAG = FAGMGGJEEDO.ALILOELFMAG;
		LHAPCOFPAHG = FAGMGGJEEDO.LHAPCOFPAHG;
		PENPNMBMIPM = FAGMGGJEEDO.PENPNMBMIPM;
		OBEHFIEPMOH = FAGMGGJEEDO.OBEHFIEPMOH;
		FEPILKPGOGJ = FAGMGGJEEDO.FEPILKPGOGJ;
		ENDAMPEDPAF = FAGMGGJEEDO.ENDAMPEDPAF;
		ENMBGIJPDFI = FAGMGGJEEDO.ENMBGIJPDFI;
		HAMBKMIPPII = FAGMGGJEEDO.HAMBKMIPPII;
		AOKGOAGMFFI = FAGMGGJEEDO.AOKGOAGMFFI;
		EEAFMEIGPFA = FAGMGGJEEDO.EEAFMEIGPFA.Clone();
		AMOFCJKEJFB = FAGMGGJEEDO.AMOFCJKEJFB;
		BOMEMOOIJAL = FAGMGGJEEDO.BOMEMOOIJAL;
		MANCKNDCJBA = FAGMGGJEEDO.MANCKNDCJBA;
		FNCEPJBIGAO = FAGMGGJEEDO.FNCEPJBIGAO;
		OHMHNDIPGEI = FAGMGGJEEDO.OHMHNDIPGEI;
		DEGPBPAEFBP = FAGMGGJEEDO.DEGPBPAEFBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
