using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NOIEPNFADMM : FNJFJGIKAEC, IMessage<NOIEPNFADMM>, IMessage, IEquatable<NOIEPNFADMM>, IDeepCloneable<NOIEPNFADMM>
{
	private static readonly MessageParser<NOIEPNFADMM> MMNJJHHIGGP = new MessageParser<NOIEPNFADMM>(() => new NOIEPNFADMM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DGOOMCBIMKG = 2;

	private uint JNFMEJGKGBE;

	public const int MIIKKNFNMLB = 3;

	private JPKBLHJDOAI FHBIJFODJGJ;

	public const int OJLIFLGNILM = 4;

	private string BEGHDEMDALB = "";

	public const int DMILNIECDLE = 5;

	private JPKBLHJDOAI NINHNOGLCED;

	public const int BOLCAKKALOO = 6;

	private uint PJFNIJNFANE;

	public const int MFBADIPCOHA = 7;

	private uint OEBJGOJKNLF;

	public const int LKIKJNALNPD = 8;

	private uint ECAAMCMHMHH;

	public const int GJINHFPHNMG = 9;

	private string PIFPDBDCFKB = "";

	public const int BPGHPFIOLFJ = 10;

	private uint BLGFJPIEIEI;

	public const int HHFLOGLCONH = 11;

	private string BMIGOKMPGAI = "";

	public const int NBLEOLBNFKJ = 12;

	private uint BALMBFGHHHK;

	public const int KOKDELKPCPH = 13;

	private uint FMGABIGFDCE;

	public const int KOCMCOGKMKD = 14;

	private static readonly MapField<uint, uint>.Codec HBFDGEABNCK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 114u);

	private readonly MapField<uint, uint> AHBJIHIECJI = new MapField<uint, uint>();

	public const int DKEGACGGLPC = 15;

	private string LIHOHFDHKKK = "";

	[DebuggerNonUserCode]
	public static MessageParser<NOIEPNFADMM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDualInterReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CCDBPPIJCDF
	{
		get
		{
			return JNFMEJGKGBE;
		}
		set
		{
			JNFMEJGKGBE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI NCOPNCBIPHH
	{
		get
		{
			return FHBIJFODJGJ;
		}
		set
		{
			FHBIJFODJGJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string JDIFAAHDALI
	{
		get
		{
			return BEGHDEMDALB;
		}
		set
		{
			BEGHDEMDALB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AICBHBLGGFL
	{
		get
		{
			return NINHNOGLCED;
		}
		set
		{
			NINHNOGLCED = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHMICMDKMDB
	{
		get
		{
			return PJFNIJNFANE;
		}
		set
		{
			PJFNIJNFANE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KJIADDBDEOG
	{
		get
		{
			return OEBJGOJKNLF;
		}
		set
		{
			OEBJGOJKNLF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHHCOBCPGDK
	{
		get
		{
			return ECAAMCMHMHH;
		}
		set
		{
			ECAAMCMHMHH = value;
		}
	}

	[DebuggerNonUserCode]
	public string AFBKCJNPEDL
	{
		get
		{
			return PIFPDBDCFKB;
		}
		set
		{
			PIFPDBDCFKB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IEFEGJGGKMH
	{
		get
		{
			return BLGFJPIEIEI;
		}
		set
		{
			BLGFJPIEIEI = value;
		}
	}

	[DebuggerNonUserCode]
	public string ILEAEFODPBD
	{
		get
		{
			return BMIGOKMPGAI;
		}
		set
		{
			BMIGOKMPGAI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint PPELAJBDGDG
	{
		get
		{
			return BALMBFGHHHK;
		}
		set
		{
			BALMBFGHHHK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGDCIDANMCL
	{
		get
		{
			return FMGABIGFDCE;
		}
		set
		{
			FMGABIGFDCE = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> MALHEKFAAMK => AHBJIHIECJI;

	[DebuggerNonUserCode]
	public string ALAGKAGKKDN
	{
		get
		{
			return LIHOHFDHKKK;
		}
		set
		{
			LIHOHFDHKKK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ELICMKOKKFL => CCDBPPIJCDF;

	public JPKBLHJDOAI JIKLFKMPINJ => NCOPNCBIPHH;

	public string BJBJMGPBBIJ => JDIFAAHDALI;

	public JPKBLHJDOAI CAJMEGLAOPE => AICBHBLGGFL;

	public uint PFGFLECNPJF => LHMICMDKMDB;

	public uint PKKACPLBJDE => KJIADDBDEOG;

	public uint NONLFBHJEGI => LHHCOBCPGDK;

	public string GMEKACMMDLJ => AFBKCJNPEDL;

	public uint ENJFAHGNLKK => IEFEGJGGKMH;

	public string JINAAHHPJHO => ILEAEFODPBD;

	public uint OPCDNGHFMDE => PPELAJBDGDG;

	public uint ONFNKGIOIAH => HGDCIDANMCL;

	public MapField<uint, uint> GMPBGOIDFEN => MALHEKFAAMK;

	public string JPDPPELEEBB => ALAGKAGKKDN;

	[DebuggerNonUserCode]
	public void MergeFrom(NOIEPNFADMM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CCDBPPIJCDF != 0)
		{
			CCDBPPIJCDF = FAGMGGJEEDO.CCDBPPIJCDF;
		}
		if (FAGMGGJEEDO.FHBIJFODJGJ != null)
		{
			if (FHBIJFODJGJ == null)
			{
				FHBIJFODJGJ = new JPKBLHJDOAI();
			}
			NCOPNCBIPHH.MergeFrom(FAGMGGJEEDO.NCOPNCBIPHH);
		}
		if (FAGMGGJEEDO.JDIFAAHDALI.Length != 0)
		{
			JDIFAAHDALI = FAGMGGJEEDO.JDIFAAHDALI;
		}
		if (FAGMGGJEEDO.NINHNOGLCED != null)
		{
			if (NINHNOGLCED == null)
			{
				NINHNOGLCED = new JPKBLHJDOAI();
			}
			AICBHBLGGFL.MergeFrom(FAGMGGJEEDO.AICBHBLGGFL);
		}
		if (FAGMGGJEEDO.LHMICMDKMDB != 0)
		{
			LHMICMDKMDB = FAGMGGJEEDO.LHMICMDKMDB;
		}
		if (FAGMGGJEEDO.KJIADDBDEOG != 0)
		{
			KJIADDBDEOG = FAGMGGJEEDO.KJIADDBDEOG;
		}
		if (FAGMGGJEEDO.LHHCOBCPGDK != 0)
		{
			LHHCOBCPGDK = FAGMGGJEEDO.LHHCOBCPGDK;
		}
		if (FAGMGGJEEDO.AFBKCJNPEDL.Length != 0)
		{
			AFBKCJNPEDL = FAGMGGJEEDO.AFBKCJNPEDL;
		}
		if (FAGMGGJEEDO.IEFEGJGGKMH != 0)
		{
			IEFEGJGGKMH = FAGMGGJEEDO.IEFEGJGGKMH;
		}
		if (FAGMGGJEEDO.ILEAEFODPBD.Length != 0)
		{
			ILEAEFODPBD = FAGMGGJEEDO.ILEAEFODPBD;
		}
		if (FAGMGGJEEDO.PPELAJBDGDG != 0)
		{
			PPELAJBDGDG = FAGMGGJEEDO.PPELAJBDGDG;
		}
		if (FAGMGGJEEDO.HGDCIDANMCL != 0)
		{
			HGDCIDANMCL = FAGMGGJEEDO.HGDCIDANMCL;
		}
		AHBJIHIECJI.Add(FAGMGGJEEDO.AHBJIHIECJI);
		if (FAGMGGJEEDO.ALAGKAGKKDN.Length != 0)
		{
			ALAGKAGKKDN = FAGMGGJEEDO.ALAGKAGKKDN;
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
		if (CCDBPPIJCDF != 0)
		{
			num ^= CCDBPPIJCDF.GetHashCode();
		}
		if (FHBIJFODJGJ != null)
		{
			num ^= NCOPNCBIPHH.GetHashCode();
		}
		if (JDIFAAHDALI.Length != 0)
		{
			num ^= JDIFAAHDALI.GetHashCode();
		}
		if (NINHNOGLCED != null)
		{
			num ^= AICBHBLGGFL.GetHashCode();
		}
		if (LHMICMDKMDB != 0)
		{
			num ^= LHMICMDKMDB.GetHashCode();
		}
		if (KJIADDBDEOG != 0)
		{
			num ^= KJIADDBDEOG.GetHashCode();
		}
		if (LHHCOBCPGDK != 0)
		{
			num ^= LHHCOBCPGDK.GetHashCode();
		}
		if (AFBKCJNPEDL.Length != 0)
		{
			num ^= AFBKCJNPEDL.GetHashCode();
		}
		if (IEFEGJGGKMH != 0)
		{
			num ^= IEFEGJGGKMH.GetHashCode();
		}
		if (ILEAEFODPBD.Length != 0)
		{
			num ^= ILEAEFODPBD.GetHashCode();
		}
		if (PPELAJBDGDG != 0)
		{
			num ^= PPELAJBDGDG.GetHashCode();
		}
		if (HGDCIDANMCL != 0)
		{
			num ^= HGDCIDANMCL.GetHashCode();
		}
		num ^= MALHEKFAAMK.GetHashCode();
		if (ALAGKAGKKDN.Length != 0)
		{
			num ^= ALAGKAGKKDN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOIEPNFADMM);
	}

	[DebuggerNonUserCode]
	public NOIEPNFADMM(NOIEPNFADMM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JNFMEJGKGBE = FAGMGGJEEDO.JNFMEJGKGBE;
		NCOPNCBIPHH = ((FAGMGGJEEDO.FHBIJFODJGJ != null) ? FAGMGGJEEDO.NCOPNCBIPHH.Clone() : null);
		BEGHDEMDALB = FAGMGGJEEDO.BEGHDEMDALB;
		AICBHBLGGFL = ((FAGMGGJEEDO.NINHNOGLCED != null) ? FAGMGGJEEDO.AICBHBLGGFL.Clone() : null);
		PJFNIJNFANE = FAGMGGJEEDO.PJFNIJNFANE;
		OEBJGOJKNLF = FAGMGGJEEDO.OEBJGOJKNLF;
		ECAAMCMHMHH = FAGMGGJEEDO.ECAAMCMHMHH;
		PIFPDBDCFKB = FAGMGGJEEDO.PIFPDBDCFKB;
		BLGFJPIEIEI = FAGMGGJEEDO.BLGFJPIEIEI;
		BMIGOKMPGAI = FAGMGGJEEDO.BMIGOKMPGAI;
		BALMBFGHHHK = FAGMGGJEEDO.BALMBFGHHHK;
		FMGABIGFDCE = FAGMGGJEEDO.FMGABIGFDCE;
		AHBJIHIECJI = FAGMGGJEEDO.AHBJIHIECJI.Clone();
		LIHOHFDHKKK = FAGMGGJEEDO.LIHOHFDHKKK;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CCDBPPIJCDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCDBPPIJCDF);
		}
		if (FHBIJFODJGJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NCOPNCBIPHH);
		}
		if (JDIFAAHDALI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JDIFAAHDALI);
		}
		if (NINHNOGLCED != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AICBHBLGGFL);
		}
		if (LHMICMDKMDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHMICMDKMDB);
		}
		if (KJIADDBDEOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJIADDBDEOG);
		}
		if (LHHCOBCPGDK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHHCOBCPGDK);
		}
		if (AFBKCJNPEDL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AFBKCJNPEDL);
		}
		if (IEFEGJGGKMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEFEGJGGKMH);
		}
		if (ILEAEFODPBD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ILEAEFODPBD);
		}
		if (PPELAJBDGDG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPELAJBDGDG);
		}
		if (HGDCIDANMCL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGDCIDANMCL);
		}
		num += AHBJIHIECJI.CalculateSize(HBFDGEABNCK);
		if (ALAGKAGKKDN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ALAGKAGKKDN);
		}
		return num;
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
				CCDBPPIJCDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (FHBIJFODJGJ == null)
				{
					FHBIJFODJGJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FHBIJFODJGJ);
				break;
			case 34u:
				JDIFAAHDALI = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (NINHNOGLCED == null)
				{
					NINHNOGLCED = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NINHNOGLCED);
				break;
			case 48u:
				LHMICMDKMDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KJIADDBDEOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				LHHCOBCPGDK = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				AFBKCJNPEDL = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				IEFEGJGGKMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				ILEAEFODPBD = NJLELAOLJLP.ReadString();
				break;
			case 96u:
				PPELAJBDGDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				HGDCIDANMCL = NJLELAOLJLP.ReadUInt32();
				break;
			case 114u:
				AHBJIHIECJI.AddEntriesFrom(NJLELAOLJLP, HBFDGEABNCK);
				break;
			case 122u:
				ALAGKAGKKDN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public NOIEPNFADMM()
	{
	}

	[DebuggerNonUserCode]
	public NOIEPNFADMM Clone()
	{
		return new NOIEPNFADMM(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CCDBPPIJCDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CCDBPPIJCDF);
		}
		if (FHBIJFODJGJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(NCOPNCBIPHH);
		}
		if (JDIFAAHDALI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JDIFAAHDALI);
		}
		if (NINHNOGLCED != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(AICBHBLGGFL);
		}
		if (LHMICMDKMDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LHMICMDKMDB);
		}
		if (KJIADDBDEOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KJIADDBDEOG);
		}
		if (LHHCOBCPGDK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(LHHCOBCPGDK);
		}
		if (AFBKCJNPEDL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(AFBKCJNPEDL);
		}
		if (IEFEGJGGKMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(IEFEGJGGKMH);
		}
		if (ILEAEFODPBD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(ILEAEFODPBD);
		}
		if (PPELAJBDGDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(PPELAJBDGDG);
		}
		if (HGDCIDANMCL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(HGDCIDANMCL);
		}
		AHBJIHIECJI.WriteTo(PIDKCNDGKEF, HBFDGEABNCK);
		if (ALAGKAGKKDN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(ALAGKAGKKDN);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(NOIEPNFADMM FAGMGGJEEDO)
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
		if (CCDBPPIJCDF != FAGMGGJEEDO.CCDBPPIJCDF)
		{
			return false;
		}
		if (!object.Equals(NCOPNCBIPHH, FAGMGGJEEDO.NCOPNCBIPHH))
		{
			return false;
		}
		if (JDIFAAHDALI != FAGMGGJEEDO.JDIFAAHDALI)
		{
			return false;
		}
		if (!object.Equals(AICBHBLGGFL, FAGMGGJEEDO.AICBHBLGGFL))
		{
			return false;
		}
		if (LHMICMDKMDB != FAGMGGJEEDO.LHMICMDKMDB)
		{
			return false;
		}
		if (KJIADDBDEOG != FAGMGGJEEDO.KJIADDBDEOG)
		{
			return false;
		}
		if (LHHCOBCPGDK != FAGMGGJEEDO.LHHCOBCPGDK)
		{
			return false;
		}
		if (AFBKCJNPEDL != FAGMGGJEEDO.AFBKCJNPEDL)
		{
			return false;
		}
		if (IEFEGJGGKMH != FAGMGGJEEDO.IEFEGJGGKMH)
		{
			return false;
		}
		if (ILEAEFODPBD != FAGMGGJEEDO.ILEAEFODPBD)
		{
			return false;
		}
		if (PPELAJBDGDG != FAGMGGJEEDO.PPELAJBDGDG)
		{
			return false;
		}
		if (HGDCIDANMCL != FAGMGGJEEDO.HGDCIDANMCL)
		{
			return false;
		}
		if (!MALHEKFAAMK.Equals(FAGMGGJEEDO.MALHEKFAAMK))
		{
			return false;
		}
		if (ALAGKAGKKDN != FAGMGGJEEDO.ALAGKAGKKDN)
		{
			return false;
		}
		return true;
	}
}
