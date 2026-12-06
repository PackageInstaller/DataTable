using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBBJDCJPABD : FNJFJGIKAEC, IMessage<KBBJDCJPABD>, IMessage, IEquatable<KBBJDCJPABD>, IDeepCloneable<KBBJDCJPABD>
{
	private static readonly MessageParser<KBBJDCJPABD> MMNJJHHIGGP = new MessageParser<KBBJDCJPABD>(() => new KBBJDCJPABD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 3;

	private uint ECDFHGINCPC;

	public const int IHGOJFFEHHH = 4;

	private uint JMOGKPGKHCE;

	public const int KEJNLDEPMBC = 5;

	private uint GICHAMGINBJ;

	public const int HCPALBPKEBK = 6;

	private uint JDLPGPBPABO;

	public const int ENKEAJJFBOI = 7;

	private string LMEHGECIPPP = "";

	public const int NJJKKGFHHHB = 8;

	private JPKBLHJDOAI IGLOPHALBEO;

	public const int MBKDANLEPDK = 9;

	private uint GCMIOPOCHGH;

	public const int NFMCJPJJLHE = 10;

	private uint PPPHPMNPDLG;

	public const int KJDFIGMLJAD = 11;

	private static readonly MapField<uint, uint>.Codec ACPDCLJFEAK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 90u);

	private readonly MapField<uint, uint> LKEEGJDMIOJ = new MapField<uint, uint>();

	public const int NJCKOMDJIHA = 12;

	private static readonly MapField<uint, uint>.Codec CLKMOLFJNOH = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 98u);

	private readonly MapField<uint, uint> FHMGEMNCPNF = new MapField<uint, uint>();

	public const int HOPOJAIGNJP = 13;

	private static readonly FieldCodec<uint> EBLOPDFDJOC = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> BOEEKJHMFOF = new RepeatedField<uint>();

	public const int GPGNBJAHPNC = 14;

	private string HLDKDKBMCKP = "";

	public const int LLNEMIHKEFM = 15;

	private uint AMKAEGEGIGF;

	public const int AFOPCOOGAFJ = 16;

	private uint DHELOCBIACN;

	[DebuggerNonUserCode]
	public static MessageParser<KBBJDCJPABD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint ACEEEDMKNEL
	{
		get
		{
			return JMOGKPGKHCE;
		}
		set
		{
			JMOGKPGKHCE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFHIICLMBOA
	{
		get
		{
			return GICHAMGINBJ;
		}
		set
		{
			GICHAMGINBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMDOIKFEDDI
	{
		get
		{
			return JDLPGPBPABO;
		}
		set
		{
			JDLPGPBPABO = value;
		}
	}

	[DebuggerNonUserCode]
	public string LFGKLDPELDJ
	{
		get
		{
			return LMEHGECIPPP;
		}
		set
		{
			LMEHGECIPPP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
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
	public uint DILOLAPPCCD
	{
		get
		{
			return PPPHPMNPDLG;
		}
		set
		{
			PPPHPMNPDLG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GEHGMPEGIGK => LKEEGJDMIOJ;

	[DebuggerNonUserCode]
	public MapField<uint, uint> CANCEBCIDKF => FHMGEMNCPNF;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MIDAGELLOHM => BOEEKJHMFOF;

	[DebuggerNonUserCode]
	public string BJDKMKPAKCL
	{
		get
		{
			return HLDKDKBMCKP;
		}
		set
		{
			HLDKDKBMCKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint MIBKNKNEFFE
	{
		get
		{
			return AMKAEGEGIGF;
		}
		set
		{
			AMKAEGEGIGF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NFLGDGBNJID
	{
		get
		{
			return DHELOCBIACN;
		}
		set
		{
			DHELOCBIACN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint KGKLMFJLFGB => ACEEEDMKNEL;

	public uint GEIKNJKJKHK => HFHIICLMBOA;

	public uint OPJCIJGPBFD => OMDOIKFEDDI;

	public string BFMLOLHOLPC => LFGKLDPELDJ;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint LKIPAOCPCFF => DILOLAPPCCD;

	public MapField<uint, uint> EBCBACLDIMF => GEHGMPEGIGK;

	public MapField<uint, uint> LLJMMBJDEGM => CANCEBCIDKF;

	public RepeatedField<uint> NHMADBJMCAI => MIDAGELLOHM;

	public string AECBKAOPHBA => BJDKMKPAKCL;

	public uint FBDBKDEIHIH => MIBKNKNEFFE;

	public uint NLMCMPDOPEO => NFLGDGBNJID;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (ACEEEDMKNEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACEEEDMKNEL);
		}
		if (HFHIICLMBOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFHIICLMBOA);
		}
		if (OMDOIKFEDDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMDOIKFEDDI);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LFGKLDPELDJ);
		}
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (DILOLAPPCCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DILOLAPPCCD);
		}
		num += LKEEGJDMIOJ.CalculateSize(ACPDCLJFEAK);
		num += FHMGEMNCPNF.CalculateSize(CLKMOLFJNOH);
		num += BOEEKJHMFOF.CalculateSize(EBLOPDFDJOC);
		if (BJDKMKPAKCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJDKMKPAKCL);
		}
		if (MIBKNKNEFFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIBKNKNEFFE);
		}
		if (NFLGDGBNJID != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NFLGDGBNJID);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBBJDCJPABD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.ACEEEDMKNEL != 0)
		{
			ACEEEDMKNEL = FAGMGGJEEDO.ACEEEDMKNEL;
		}
		if (FAGMGGJEEDO.HFHIICLMBOA != 0)
		{
			HFHIICLMBOA = FAGMGGJEEDO.HFHIICLMBOA;
		}
		if (FAGMGGJEEDO.OMDOIKFEDDI != 0)
		{
			OMDOIKFEDDI = FAGMGGJEEDO.OMDOIKFEDDI;
		}
		if (FAGMGGJEEDO.LFGKLDPELDJ.Length != 0)
		{
			LFGKLDPELDJ = FAGMGGJEEDO.LFGKLDPELDJ;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.DILOLAPPCCD != 0)
		{
			DILOLAPPCCD = FAGMGGJEEDO.DILOLAPPCCD;
		}
		LKEEGJDMIOJ.Add(FAGMGGJEEDO.LKEEGJDMIOJ);
		FHMGEMNCPNF.Add(FAGMGGJEEDO.FHMGEMNCPNF);
		BOEEKJHMFOF.Add(FAGMGGJEEDO.BOEEKJHMFOF);
		if (FAGMGGJEEDO.BJDKMKPAKCL.Length != 0)
		{
			BJDKMKPAKCL = FAGMGGJEEDO.BJDKMKPAKCL;
		}
		if (FAGMGGJEEDO.MIBKNKNEFFE != 0)
		{
			MIBKNKNEFFE = FAGMGGJEEDO.MIBKNKNEFFE;
		}
		if (FAGMGGJEEDO.NFLGDGBNJID != 0)
		{
			NFLGDGBNJID = FAGMGGJEEDO.NFLGDGBNJID;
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
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (ACEEEDMKNEL != 0)
		{
			num ^= ACEEEDMKNEL.GetHashCode();
		}
		if (HFHIICLMBOA != 0)
		{
			num ^= HFHIICLMBOA.GetHashCode();
		}
		if (OMDOIKFEDDI != 0)
		{
			num ^= OMDOIKFEDDI.GetHashCode();
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (DILOLAPPCCD != 0)
		{
			num ^= DILOLAPPCCD.GetHashCode();
		}
		num ^= GEHGMPEGIGK.GetHashCode();
		num ^= CANCEBCIDKF.GetHashCode();
		num ^= BOEEKJHMFOF.GetHashCode();
		if (BJDKMKPAKCL.Length != 0)
		{
			num ^= BJDKMKPAKCL.GetHashCode();
		}
		if (MIBKNKNEFFE != 0)
		{
			num ^= MIBKNKNEFFE.GetHashCode();
		}
		if (NFLGDGBNJID != 0)
		{
			num ^= NFLGDGBNJID.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBBJDCJPABD FAGMGGJEEDO)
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
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (ACEEEDMKNEL != FAGMGGJEEDO.ACEEEDMKNEL)
		{
			return false;
		}
		if (HFHIICLMBOA != FAGMGGJEEDO.HFHIICLMBOA)
		{
			return false;
		}
		if (OMDOIKFEDDI != FAGMGGJEEDO.OMDOIKFEDDI)
		{
			return false;
		}
		if (LFGKLDPELDJ != FAGMGGJEEDO.LFGKLDPELDJ)
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (DILOLAPPCCD != FAGMGGJEEDO.DILOLAPPCCD)
		{
			return false;
		}
		if (!GEHGMPEGIGK.Equals(FAGMGGJEEDO.GEHGMPEGIGK))
		{
			return false;
		}
		if (!CANCEBCIDKF.Equals(FAGMGGJEEDO.CANCEBCIDKF))
		{
			return false;
		}
		if (!BOEEKJHMFOF.Equals(FAGMGGJEEDO.BOEEKJHMFOF))
		{
			return false;
		}
		if (BJDKMKPAKCL != FAGMGGJEEDO.BJDKMKPAKCL)
		{
			return false;
		}
		if (MIBKNKNEFFE != FAGMGGJEEDO.MIBKNKNEFFE)
		{
			return false;
		}
		if (NFLGDGBNJID != FAGMGGJEEDO.NFLGDGBNJID)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KBBJDCJPABD(KBBJDCJPABD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		JMOGKPGKHCE = FAGMGGJEEDO.JMOGKPGKHCE;
		GICHAMGINBJ = FAGMGGJEEDO.GICHAMGINBJ;
		JDLPGPBPABO = FAGMGGJEEDO.JDLPGPBPABO;
		LMEHGECIPPP = FAGMGGJEEDO.LMEHGECIPPP;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		PPPHPMNPDLG = FAGMGGJEEDO.PPPHPMNPDLG;
		LKEEGJDMIOJ = FAGMGGJEEDO.LKEEGJDMIOJ.Clone();
		FHMGEMNCPNF = FAGMGGJEEDO.FHMGEMNCPNF.Clone();
		BOEEKJHMFOF = FAGMGGJEEDO.BOEEKJHMFOF.Clone();
		HLDKDKBMCKP = FAGMGGJEEDO.HLDKDKBMCKP;
		AMKAEGEGIGF = FAGMGGJEEDO.AMKAEGEGIGF;
		DHELOCBIACN = FAGMGGJEEDO.DHELOCBIACN;
	}

	[DebuggerNonUserCode]
	public KBBJDCJPABD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBBJDCJPABD);
	}

	[DebuggerNonUserCode]
	public KBBJDCJPABD Clone()
	{
		return new KBBJDCJPABD(this);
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
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				ACEEEDMKNEL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HFHIICLMBOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OMDOIKFEDDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				LFGKLDPELDJ = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			case 72u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				DILOLAPPCCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 90u:
				LKEEGJDMIOJ.AddEntriesFrom(NJLELAOLJLP, ACPDCLJFEAK);
				break;
			case 98u:
				FHMGEMNCPNF.AddEntriesFrom(NJLELAOLJLP, CLKMOLFJNOH);
				break;
			case 104u:
			case 106u:
				BOEEKJHMFOF.AddEntriesFrom(NJLELAOLJLP, EBLOPDFDJOC);
				break;
			case 114u:
				BJDKMKPAKCL = NJLELAOLJLP.ReadString();
				break;
			case 120u:
				MIBKNKNEFFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				NFLGDGBNJID = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (ACEEEDMKNEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(ACEEEDMKNEL);
		}
		if (HFHIICLMBOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HFHIICLMBOA);
		}
		if (OMDOIKFEDDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OMDOIKFEDDI);
		}
		if (LFGKLDPELDJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(LFGKLDPELDJ);
		}
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (DILOLAPPCCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(DILOLAPPCCD);
		}
		LKEEGJDMIOJ.WriteTo(PIDKCNDGKEF, ACPDCLJFEAK);
		FHMGEMNCPNF.WriteTo(PIDKCNDGKEF, CLKMOLFJNOH);
		BOEEKJHMFOF.WriteTo(PIDKCNDGKEF, EBLOPDFDJOC);
		if (BJDKMKPAKCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(BJDKMKPAKCL);
		}
		if (MIBKNKNEFFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(MIBKNKNEFFE);
		}
		if (NFLGDGBNJID != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(NFLGDGBNJID);
		}
	}
}
