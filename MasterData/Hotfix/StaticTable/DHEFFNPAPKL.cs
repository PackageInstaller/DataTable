using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DHEFFNPAPKL : FNJFJGIKAEC, IMessage<DHEFFNPAPKL>, IMessage, IEquatable<DHEFFNPAPKL>, IDeepCloneable<DHEFFNPAPKL>
{
	private static readonly MessageParser<DHEFFNPAPKL> MMNJJHHIGGP = new MessageParser<DHEFFNPAPKL>(() => new DHEFFNPAPKL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int AIILPMAIHJC = 3;

	private uint LKGNADLMBDA;

	public const int ENKEAJJFBOI = 4;

	private JPKBLHJDOAI LMEHGECIPPP;

	public const int DIAPFIHDPNL = 5;

	private JHCFGJPMEPJ EGHLJKEBCGF;

	public const int KDNDIOKOEIB = 6;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	public const int OIABLCJADBA = 7;

	private JHCFGJPMEPJ BFHIEKHNAHI;

	public const int HJPJCABJBAA = 8;

	private uint AIKBMJOADJE;

	public const int HCPALBPKEBK = 9;

	private uint JDLPGPBPABO;

	public const int HMCENDHEBFN = 10;

	private string FEHKNDOEOBC = "";

	public const int MHMKHLLBLAG = 11;

	private JPKBLHJDOAI BBFMEGMPIEK;

	[DebuggerNonUserCode]
	public static MessageParser<DHEFFNPAPKL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildQuestCReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IDKCAJBPGAD
	{
		get
		{
			return LKGNADLMBDA;
		}
		set
		{
			LKGNADLMBDA = value;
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
	public JHCFGJPMEPJ CLCCFJJKABH
	{
		get
		{
			return EGHLJKEBCGF;
		}
		set
		{
			EGHLJKEBCGF = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ LDNHJOFIGAJ
	{
		get
		{
			return BFHIEKHNAHI;
		}
		set
		{
			BFHIEKHNAHI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EKBGBNOFHNN
	{
		get
		{
			return AIKBMJOADJE;
		}
		set
		{
			AIKBMJOADJE = value;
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
	public string JEEHHEAGIMJ
	{
		get
		{
			return FEHKNDOEOBC;
		}
		set
		{
			FEHKNDOEOBC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KKGEHCPMFDC
	{
		get
		{
			return BBFMEGMPIEK;
		}
		set
		{
			BBFMEGMPIEK = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint NDPDLEEFKFJ => IDKCAJBPGAD;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	public JHCFGJPMEPJ JJCKHEBKJNO => CLCCFJJKABH;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public JHCFGJPMEPJ DFOJDHPOEOD => LDNHJOFIGAJ;

	public uint EDGFFIAOKFP => EKBGBNOFHNN;

	public uint OPJCIJGPBFD => OMDOIKFEDDI;

	public string AJEDMHAAOKH => JEEHHEAGIMJ;

	public JPKBLHJDOAI IEELGIJIDAL => KKGEHCPMFDC;

	[DebuggerNonUserCode]
	public DHEFFNPAPKL Clone()
	{
		return new DHEFFNPAPKL(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(DHEFFNPAPKL FAGMGGJEEDO)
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
		if (IDKCAJBPGAD != FAGMGGJEEDO.IDKCAJBPGAD)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		if (!object.Equals(CLCCFJJKABH, FAGMGGJEEDO.CLCCFJJKABH))
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		if (!object.Equals(LDNHJOFIGAJ, FAGMGGJEEDO.LDNHJOFIGAJ))
		{
			return false;
		}
		if (EKBGBNOFHNN != FAGMGGJEEDO.EKBGBNOFHNN)
		{
			return false;
		}
		if (OMDOIKFEDDI != FAGMGGJEEDO.OMDOIKFEDDI)
		{
			return false;
		}
		if (JEEHHEAGIMJ != FAGMGGJEEDO.JEEHHEAGIMJ)
		{
			return false;
		}
		if (!object.Equals(KKGEHCPMFDC, FAGMGGJEEDO.KKGEHCPMFDC))
		{
			return false;
		}
		return true;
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
		if (IDKCAJBPGAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDKCAJBPGAD);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		if (EGHLJKEBCGF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CLCCFJJKABH);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (BFHIEKHNAHI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LDNHJOFIGAJ);
		}
		if (EKBGBNOFHNN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EKBGBNOFHNN);
		}
		if (OMDOIKFEDDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMDOIKFEDDI);
		}
		if (JEEHHEAGIMJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JEEHHEAGIMJ);
		}
		if (BBFMEGMPIEK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKGEHCPMFDC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public DHEFFNPAPKL(DHEFFNPAPKL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		LKGNADLMBDA = FAGMGGJEEDO.LKGNADLMBDA;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
		CLCCFJJKABH = ((FAGMGGJEEDO.EGHLJKEBCGF != null) ? FAGMGGJEEDO.CLCCFJJKABH.Clone() : null);
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		LDNHJOFIGAJ = ((FAGMGGJEEDO.BFHIEKHNAHI != null) ? FAGMGGJEEDO.LDNHJOFIGAJ.Clone() : null);
		AIKBMJOADJE = FAGMGGJEEDO.AIKBMJOADJE;
		JDLPGPBPABO = FAGMGGJEEDO.JDLPGPBPABO;
		FEHKNDOEOBC = FAGMGGJEEDO.FEHKNDOEOBC;
		KKGEHCPMFDC = ((FAGMGGJEEDO.BBFMEGMPIEK != null) ? FAGMGGJEEDO.KKGEHCPMFDC.Clone() : null);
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
				IDKCAJBPGAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
				break;
			case 42u:
				if (EGHLJKEBCGF == null)
				{
					EGHLJKEBCGF = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(EGHLJKEBCGF);
				break;
			case 50u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			case 58u:
				if (BFHIEKHNAHI == null)
				{
					BFHIEKHNAHI = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(BFHIEKHNAHI);
				break;
			case 64u:
				EKBGBNOFHNN = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				OMDOIKFEDDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				JEEHHEAGIMJ = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				if (BBFMEGMPIEK == null)
				{
					BBFMEGMPIEK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BBFMEGMPIEK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHEFFNPAPKL FAGMGGJEEDO)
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
		if (FAGMGGJEEDO.IDKCAJBPGAD != 0)
		{
			IDKCAJBPGAD = FAGMGGJEEDO.IDKCAJBPGAD;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
		if (FAGMGGJEEDO.EGHLJKEBCGF != null)
		{
			if (EGHLJKEBCGF == null)
			{
				EGHLJKEBCGF = new JHCFGJPMEPJ();
			}
			CLCCFJJKABH.MergeFrom(FAGMGGJEEDO.CLCCFJJKABH);
		}
		CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		if (FAGMGGJEEDO.BFHIEKHNAHI != null)
		{
			if (BFHIEKHNAHI == null)
			{
				BFHIEKHNAHI = new JHCFGJPMEPJ();
			}
			LDNHJOFIGAJ.MergeFrom(FAGMGGJEEDO.LDNHJOFIGAJ);
		}
		if (FAGMGGJEEDO.EKBGBNOFHNN != 0)
		{
			EKBGBNOFHNN = FAGMGGJEEDO.EKBGBNOFHNN;
		}
		if (FAGMGGJEEDO.OMDOIKFEDDI != 0)
		{
			OMDOIKFEDDI = FAGMGGJEEDO.OMDOIKFEDDI;
		}
		if (FAGMGGJEEDO.JEEHHEAGIMJ.Length != 0)
		{
			JEEHHEAGIMJ = FAGMGGJEEDO.JEEHHEAGIMJ;
		}
		if (FAGMGGJEEDO.BBFMEGMPIEK != null)
		{
			if (BBFMEGMPIEK == null)
			{
				BBFMEGMPIEK = new JPKBLHJDOAI();
			}
			KKGEHCPMFDC.MergeFrom(FAGMGGJEEDO.KKGEHCPMFDC);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHEFFNPAPKL);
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
		if (IDKCAJBPGAD != 0)
		{
			num ^= IDKCAJBPGAD.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
		}
		if (EGHLJKEBCGF != null)
		{
			num ^= CLCCFJJKABH.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (BFHIEKHNAHI != null)
		{
			num ^= LDNHJOFIGAJ.GetHashCode();
		}
		if (EKBGBNOFHNN != 0)
		{
			num ^= EKBGBNOFHNN.GetHashCode();
		}
		if (OMDOIKFEDDI != 0)
		{
			num ^= OMDOIKFEDDI.GetHashCode();
		}
		if (JEEHHEAGIMJ.Length != 0)
		{
			num ^= JEEHHEAGIMJ.GetHashCode();
		}
		if (BBFMEGMPIEK != null)
		{
			num ^= KKGEHCPMFDC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DHEFFNPAPKL()
	{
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
		if (IDKCAJBPGAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDKCAJBPGAD);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
		if (EGHLJKEBCGF != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CLCCFJJKABH);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
		if (BFHIEKHNAHI != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LDNHJOFIGAJ);
		}
		if (EKBGBNOFHNN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(EKBGBNOFHNN);
		}
		if (OMDOIKFEDDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(OMDOIKFEDDI);
		}
		if (JEEHHEAGIMJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(JEEHHEAGIMJ);
		}
		if (BBFMEGMPIEK != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(KKGEHCPMFDC);
		}
	}
}
