using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JANPHCABLFB : FNJFJGIKAEC, IMessage<JANPHCABLFB>, IMessage, IEquatable<JANPHCABLFB>, IDeepCloneable<JANPHCABLFB>
{
	private static readonly MessageParser<JANPHCABLFB> MMNJJHHIGGP = new MessageParser<JANPHCABLFB>(() => new JANPHCABLFB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GLGEJMGCMBC = 2;

	private uint GJBPHABIFOJ;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int IBBIHMDJMON = 4;

	private uint PCFPMIJGFPO;

	public const int IFDGBIKAIDP = 5;

	private uint ECGNGHNHPJI;

	public const int OIOIAIJKDPD = 6;

	private uint PBIAOLFIJOP;

	public const int JJAJNGGCOMA = 7;

	private string ACPEIBFKJME = "";

	public const int DABHAAKABIE = 8;

	private uint DPIPNLNBOKA;

	public const int ACJOIOJCNFI = 9;

	private static readonly MapField<uint, uint>.Codec OKIJNAADGFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 74u);

	private readonly MapField<uint, uint> OHHNPFCDMGA = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JANPHCABLFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GroupTalentEffectGeneReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EINNMEAJECF
	{
		get
		{
			return GJBPHABIFOJ;
		}
		set
		{
			GJBPHABIFOJ = value;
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
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public string PFBIJLHDMBI
	{
		get
		{
			return ACPEIBFKJME;
		}
		set
		{
			ACPEIBFKJME = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CMJPAJMEKPD
	{
		get
		{
			return DPIPNLNBOKA;
		}
		set
		{
			DPIPNLNBOKA = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> JINKPHMFNAN => OHHNPFCDMGA;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NMGACIFOFIH => EINNMEAJECF;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public uint EOCGNKMMAPK => BOEJKPDMCBH;

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public string ABDBOLPNICF => PFBIJLHDMBI;

	public uint GIIFELOFDKH => CMJPAJMEKPD;

	public MapField<uint, uint> HJIEKEMOAPE => JINKPHMFNAN;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JANPHCABLFB FAGMGGJEEDO)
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
		if (EINNMEAJECF != FAGMGGJEEDO.EINNMEAJECF)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (PFBIJLHDMBI != FAGMGGJEEDO.PFBIJLHDMBI)
		{
			return false;
		}
		if (CMJPAJMEKPD != FAGMGGJEEDO.CMJPAJMEKPD)
		{
			return false;
		}
		if (!JINKPHMFNAN.Equals(FAGMGGJEEDO.JINKPHMFNAN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JANPHCABLFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.EINNMEAJECF != 0)
			{
				EINNMEAJECF = FAGMGGJEEDO.EINNMEAJECF;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
			{
				NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
			}
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			if (FAGMGGJEEDO.PFBIJLHDMBI.Length != 0)
			{
				PFBIJLHDMBI = FAGMGGJEEDO.PFBIJLHDMBI;
			}
			if (FAGMGGJEEDO.CMJPAJMEKPD != 0)
			{
				CMJPAJMEKPD = FAGMGGJEEDO.CMJPAJMEKPD;
			}
			OHHNPFCDMGA.Add(FAGMGGJEEDO.OHHNPFCDMGA);
		}
	}

	[DebuggerNonUserCode]
	public JANPHCABLFB(JANPHCABLFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GJBPHABIFOJ = FAGMGGJEEDO.GJBPHABIFOJ;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		ACPEIBFKJME = FAGMGGJEEDO.ACPEIBFKJME;
		DPIPNLNBOKA = FAGMGGJEEDO.DPIPNLNBOKA;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JANPHCABLFB);
	}

	[DebuggerNonUserCode]
	public JANPHCABLFB Clone()
	{
		return new JANPHCABLFB(this);
	}

	[DebuggerNonUserCode]
	public JANPHCABLFB()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EINNMEAJECF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EINNMEAJECF);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		if (PFBIJLHDMBI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PFBIJLHDMBI);
		}
		if (CMJPAJMEKPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMJPAJMEKPD);
		}
		return num + OHHNPFCDMGA.CalculateSize(OKIJNAADGFM);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EINNMEAJECF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EINNMEAJECF);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		if (PFBIJLHDMBI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(PFBIJLHDMBI);
		}
		if (CMJPAJMEKPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(CMJPAJMEKPD);
		}
		OHHNPFCDMGA.WriteTo(PIDKCNDGKEF, OKIJNAADGFM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EINNMEAJECF != 0)
		{
			num ^= EINNMEAJECF.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		if (PFBIJLHDMBI.Length != 0)
		{
			num ^= PFBIJLHDMBI.GetHashCode();
		}
		if (CMJPAJMEKPD != 0)
		{
			num ^= CMJPAJMEKPD.GetHashCode();
		}
		return num ^ JINKPHMFNAN.GetHashCode();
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
				EINNMEAJECF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				PFBIJLHDMBI = NJLELAOLJLP.ReadString();
				break;
			case 64u:
				CMJPAJMEKPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				OHHNPFCDMGA.AddEntriesFrom(NJLELAOLJLP, OKIJNAADGFM);
				break;
			}
		}
	}
}
