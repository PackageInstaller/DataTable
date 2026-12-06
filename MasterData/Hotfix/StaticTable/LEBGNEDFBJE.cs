using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LEBGNEDFBJE : FNJFJGIKAEC, IMessage<LEBGNEDFBJE>, IMessage, IEquatable<LEBGNEDFBJE>, IDeepCloneable<LEBGNEDFBJE>
{
	private static readonly MessageParser<LEBGNEDFBJE> MMNJJHHIGGP = new MessageParser<LEBGNEDFBJE>(() => new LEBGNEDFBJE());

	public const int KKCPMPJHIHD = 1;

	private uint PCEHGOOFLFJ;

	public const int JMNKGHOJNLC = 2;

	private uint MFPJGEIANHH;

	public const int IACLIAMGPEI = 3;

	private uint ILJDDGHDDEL;

	public const int JKHNJNIHHPO = 4;

	private static readonly MapField<uint, uint>.Codec EAHOIDFNEGP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> MPPNGKEEICD = new MapField<uint, uint>();

	public const int FCDPCJIGOAD = 5;

	private uint NLAMDFDEEMP;

	public const int MOHCBNDGIGJ = 6;

	private uint BMCMMKBLOFF;

	public const int CIOKIEPMAJH = 7;

	private uint JAAHJDNCLKI;

	public const int INBGBGGPBCM = 8;

	private uint CLEBKDNEFPF;

	public const int OBGPLJKCBBK = 9;

	private uint CAOOLGLEPAC;

	public const int ILNAEJGCGPC = 10;

	private uint NGLGAOLLFJD;

	[DebuggerNonUserCode]
	public static MessageParser<LEBGNEDFBJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventWorldbossValueReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LCHHAACDKPI
	{
		get
		{
			return PCEHGOOFLFJ;
		}
		set
		{
			PCEHGOOFLFJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDDAEANEAIF
	{
		get
		{
			return MFPJGEIANHH;
		}
		set
		{
			MFPJGEIANHH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HOEKEFBFKGP
	{
		get
		{
			return ILJDDGHDDEL;
		}
		set
		{
			ILJDDGHDDEL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> GCPBCOCLBAN => MPPNGKEEICD;

	[DebuggerNonUserCode]
	public uint IPMJINLJFPD
	{
		get
		{
			return NLAMDFDEEMP;
		}
		set
		{
			NLAMDFDEEMP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PPCODFJMILD
	{
		get
		{
			return BMCMMKBLOFF;
		}
		set
		{
			BMCMMKBLOFF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MGOOPEMIPCH
	{
		get
		{
			return JAAHJDNCLKI;
		}
		set
		{
			JAAHJDNCLKI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PLBMDLFMEJO
	{
		get
		{
			return CLEBKDNEFPF;
		}
		set
		{
			CLEBKDNEFPF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HGGHMBJJJKG
	{
		get
		{
			return CAOOLGLEPAC;
		}
		set
		{
			CAOOLGLEPAC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FODIMLBPFPP
	{
		get
		{
			return NGLGAOLLFJD;
		}
		set
		{
			NGLGAOLLFJD = value;
		}
	}

	[DebuggerNonUserCode]
	public LEBGNEDFBJE(LEBGNEDFBJE FAGMGGJEEDO)
		: this()
	{
		PCEHGOOFLFJ = FAGMGGJEEDO.PCEHGOOFLFJ;
		MFPJGEIANHH = FAGMGGJEEDO.MFPJGEIANHH;
		ILJDDGHDDEL = FAGMGGJEEDO.ILJDDGHDDEL;
		MPPNGKEEICD = FAGMGGJEEDO.MPPNGKEEICD.Clone();
		NLAMDFDEEMP = FAGMGGJEEDO.NLAMDFDEEMP;
		BMCMMKBLOFF = FAGMGGJEEDO.BMCMMKBLOFF;
		JAAHJDNCLKI = FAGMGGJEEDO.JAAHJDNCLKI;
		CLEBKDNEFPF = FAGMGGJEEDO.CLEBKDNEFPF;
		CAOOLGLEPAC = FAGMGGJEEDO.CAOOLGLEPAC;
		NGLGAOLLFJD = FAGMGGJEEDO.NGLGAOLLFJD;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LCHHAACDKPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LCHHAACDKPI);
		}
		if (DDDAEANEAIF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DDDAEANEAIF);
		}
		if (HOEKEFBFKGP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HOEKEFBFKGP);
		}
		MPPNGKEEICD.WriteTo(PIDKCNDGKEF, EAHOIDFNEGP);
		if (IPMJINLJFPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IPMJINLJFPD);
		}
		if (PPCODFJMILD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(PPCODFJMILD);
		}
		if (MGOOPEMIPCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(MGOOPEMIPCH);
		}
		if (PLBMDLFMEJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PLBMDLFMEJO);
		}
		if (HGGHMBJJJKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HGGHMBJJJKG);
		}
		if (FODIMLBPFPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FODIMLBPFPP);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LEBGNEDFBJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LCHHAACDKPI != 0)
			{
				LCHHAACDKPI = FAGMGGJEEDO.LCHHAACDKPI;
			}
			if (FAGMGGJEEDO.DDDAEANEAIF != 0)
			{
				DDDAEANEAIF = FAGMGGJEEDO.DDDAEANEAIF;
			}
			if (FAGMGGJEEDO.HOEKEFBFKGP != 0)
			{
				HOEKEFBFKGP = FAGMGGJEEDO.HOEKEFBFKGP;
			}
			MPPNGKEEICD.Add(FAGMGGJEEDO.MPPNGKEEICD);
			if (FAGMGGJEEDO.IPMJINLJFPD != 0)
			{
				IPMJINLJFPD = FAGMGGJEEDO.IPMJINLJFPD;
			}
			if (FAGMGGJEEDO.PPCODFJMILD != 0)
			{
				PPCODFJMILD = FAGMGGJEEDO.PPCODFJMILD;
			}
			if (FAGMGGJEEDO.MGOOPEMIPCH != 0)
			{
				MGOOPEMIPCH = FAGMGGJEEDO.MGOOPEMIPCH;
			}
			if (FAGMGGJEEDO.PLBMDLFMEJO != 0)
			{
				PLBMDLFMEJO = FAGMGGJEEDO.PLBMDLFMEJO;
			}
			if (FAGMGGJEEDO.HGGHMBJJJKG != 0)
			{
				HGGHMBJJJKG = FAGMGGJEEDO.HGGHMBJJJKG;
			}
			if (FAGMGGJEEDO.FODIMLBPFPP != 0)
			{
				FODIMLBPFPP = FAGMGGJEEDO.FODIMLBPFPP;
			}
		}
	}

	public override long GetID()
	{
		return 0L;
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
				LCHHAACDKPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DDDAEANEAIF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HOEKEFBFKGP = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				MPPNGKEEICD.AddEntriesFrom(NJLELAOLJLP, EAHOIDFNEGP);
				break;
			case 40u:
				IPMJINLJFPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				PPCODFJMILD = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MGOOPEMIPCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PLBMDLFMEJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HGGHMBJJJKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				FODIMLBPFPP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LCHHAACDKPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LCHHAACDKPI);
		}
		if (DDDAEANEAIF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDDAEANEAIF);
		}
		if (HOEKEFBFKGP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HOEKEFBFKGP);
		}
		num += MPPNGKEEICD.CalculateSize(EAHOIDFNEGP);
		if (IPMJINLJFPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPMJINLJFPD);
		}
		if (PPCODFJMILD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPCODFJMILD);
		}
		if (MGOOPEMIPCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGOOPEMIPCH);
		}
		if (PLBMDLFMEJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLBMDLFMEJO);
		}
		if (HGGHMBJJJKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGGHMBJJJKG);
		}
		if (FODIMLBPFPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FODIMLBPFPP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(LEBGNEDFBJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LCHHAACDKPI != FAGMGGJEEDO.LCHHAACDKPI)
		{
			return false;
		}
		if (DDDAEANEAIF != FAGMGGJEEDO.DDDAEANEAIF)
		{
			return false;
		}
		if (HOEKEFBFKGP != FAGMGGJEEDO.HOEKEFBFKGP)
		{
			return false;
		}
		if (!GCPBCOCLBAN.Equals(FAGMGGJEEDO.GCPBCOCLBAN))
		{
			return false;
		}
		if (IPMJINLJFPD != FAGMGGJEEDO.IPMJINLJFPD)
		{
			return false;
		}
		if (PPCODFJMILD != FAGMGGJEEDO.PPCODFJMILD)
		{
			return false;
		}
		if (MGOOPEMIPCH != FAGMGGJEEDO.MGOOPEMIPCH)
		{
			return false;
		}
		if (PLBMDLFMEJO != FAGMGGJEEDO.PLBMDLFMEJO)
		{
			return false;
		}
		if (HGGHMBJJJKG != FAGMGGJEEDO.HGGHMBJJJKG)
		{
			return false;
		}
		if (FODIMLBPFPP != FAGMGGJEEDO.FODIMLBPFPP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LEBGNEDFBJE Clone()
	{
		return new LEBGNEDFBJE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LEBGNEDFBJE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LCHHAACDKPI != 0)
		{
			num ^= LCHHAACDKPI.GetHashCode();
		}
		if (DDDAEANEAIF != 0)
		{
			num ^= DDDAEANEAIF.GetHashCode();
		}
		if (HOEKEFBFKGP != 0)
		{
			num ^= HOEKEFBFKGP.GetHashCode();
		}
		num ^= GCPBCOCLBAN.GetHashCode();
		if (IPMJINLJFPD != 0)
		{
			num ^= IPMJINLJFPD.GetHashCode();
		}
		if (PPCODFJMILD != 0)
		{
			num ^= PPCODFJMILD.GetHashCode();
		}
		if (MGOOPEMIPCH != 0)
		{
			num ^= MGOOPEMIPCH.GetHashCode();
		}
		if (PLBMDLFMEJO != 0)
		{
			num ^= PLBMDLFMEJO.GetHashCode();
		}
		if (HGGHMBJJJKG != 0)
		{
			num ^= HGGHMBJJJKG.GetHashCode();
		}
		if (FODIMLBPFPP != 0)
		{
			num ^= FODIMLBPFPP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LEBGNEDFBJE()
	{
	}
}
