using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GIOEHLHFHJL : FNJFJGIKAEC, IMessage<GIOEHLHFHJL>, IMessage, IEquatable<GIOEHLHFHJL>, IDeepCloneable<GIOEHLHFHJL>
{
	private static readonly MessageParser<GIOEHLHFHJL> MMNJJHHIGGP = new MessageParser<GIOEHLHFHJL>(() => new GIOEHLHFHJL());

	public const int MOHCBNDGIGJ = 1;

	private uint BMCMMKBLOFF;

	public const int CIOKIEPMAJH = 2;

	private uint JAAHJDNCLKI;

	public const int OBGPLJKCBBK = 3;

	private uint CAOOLGLEPAC;

	public const int PHMGLEIMKMJ = 4;

	private uint ELAIDKNLDKH;

	public const int FCDPCJIGOAD = 5;

	private uint NLAMDFDEEMP;

	public const int EBHCOIEKMLD = 6;

	private uint PDIFHAIFFBN;

	public const int MJMDEPPPAFP = 7;

	private uint HLKEJCCJFLH;

	[DebuggerNonUserCode]
	public static MessageParser<GIOEHLHFHJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerValueReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public uint JANPDMJEMHJ
	{
		get
		{
			return ELAIDKNLDKH;
		}
		set
		{
			ELAIDKNLDKH = value;
		}
	}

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
	public uint HGJGEMBKLLL
	{
		get
		{
			return PDIFHAIFFBN;
		}
		set
		{
			PDIFHAIFFBN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JHIFNEKKIKN
	{
		get
		{
			return HLKEJCCJFLH;
		}
		set
		{
			HLKEJCCJFLH = value;
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIOEHLHFHJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PPCODFJMILD != 0)
			{
				PPCODFJMILD = FAGMGGJEEDO.PPCODFJMILD;
			}
			if (FAGMGGJEEDO.MGOOPEMIPCH != 0)
			{
				MGOOPEMIPCH = FAGMGGJEEDO.MGOOPEMIPCH;
			}
			if (FAGMGGJEEDO.HGGHMBJJJKG != 0)
			{
				HGGHMBJJJKG = FAGMGGJEEDO.HGGHMBJJJKG;
			}
			if (FAGMGGJEEDO.JANPDMJEMHJ != 0)
			{
				JANPDMJEMHJ = FAGMGGJEEDO.JANPDMJEMHJ;
			}
			if (FAGMGGJEEDO.IPMJINLJFPD != 0)
			{
				IPMJINLJFPD = FAGMGGJEEDO.IPMJINLJFPD;
			}
			if (FAGMGGJEEDO.HGJGEMBKLLL != 0)
			{
				HGJGEMBKLLL = FAGMGGJEEDO.HGJGEMBKLLL;
			}
			if (FAGMGGJEEDO.JHIFNEKKIKN != 0)
			{
				JHIFNEKKIKN = FAGMGGJEEDO.JHIFNEKKIKN;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PPCODFJMILD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PPCODFJMILD);
		}
		if (MGOOPEMIPCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGOOPEMIPCH);
		}
		if (HGGHMBJJJKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGGHMBJJJKG);
		}
		if (JANPDMJEMHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JANPDMJEMHJ);
		}
		if (IPMJINLJFPD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IPMJINLJFPD);
		}
		if (HGJGEMBKLLL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGJGEMBKLLL);
		}
		if (JHIFNEKKIKN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHIFNEKKIKN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(GIOEHLHFHJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PPCODFJMILD != FAGMGGJEEDO.PPCODFJMILD)
		{
			return false;
		}
		if (MGOOPEMIPCH != FAGMGGJEEDO.MGOOPEMIPCH)
		{
			return false;
		}
		if (HGGHMBJJJKG != FAGMGGJEEDO.HGGHMBJJJKG)
		{
			return false;
		}
		if (JANPDMJEMHJ != FAGMGGJEEDO.JANPDMJEMHJ)
		{
			return false;
		}
		if (IPMJINLJFPD != FAGMGGJEEDO.IPMJINLJFPD)
		{
			return false;
		}
		if (HGJGEMBKLLL != FAGMGGJEEDO.HGJGEMBKLLL)
		{
			return false;
		}
		if (JHIFNEKKIKN != FAGMGGJEEDO.JHIFNEKKIKN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GIOEHLHFHJL Clone()
	{
		return new GIOEHLHFHJL(this);
	}

	[DebuggerNonUserCode]
	public GIOEHLHFHJL()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PPCODFJMILD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PPCODFJMILD);
		}
		if (MGOOPEMIPCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MGOOPEMIPCH);
		}
		if (HGGHMBJJJKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HGGHMBJJJKG);
		}
		if (JANPDMJEMHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JANPDMJEMHJ);
		}
		if (IPMJINLJFPD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(IPMJINLJFPD);
		}
		if (HGJGEMBKLLL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HGJGEMBKLLL);
		}
		if (JHIFNEKKIKN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JHIFNEKKIKN);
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
				PPCODFJMILD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MGOOPEMIPCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HGGHMBJJJKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JANPDMJEMHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				IPMJINLJFPD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HGJGEMBKLLL = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JHIFNEKKIKN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PPCODFJMILD != 0)
		{
			num ^= PPCODFJMILD.GetHashCode();
		}
		if (MGOOPEMIPCH != 0)
		{
			num ^= MGOOPEMIPCH.GetHashCode();
		}
		if (HGGHMBJJJKG != 0)
		{
			num ^= HGGHMBJJJKG.GetHashCode();
		}
		if (JANPDMJEMHJ != 0)
		{
			num ^= JANPDMJEMHJ.GetHashCode();
		}
		if (IPMJINLJFPD != 0)
		{
			num ^= IPMJINLJFPD.GetHashCode();
		}
		if (HGJGEMBKLLL != 0)
		{
			num ^= HGJGEMBKLLL.GetHashCode();
		}
		if (JHIFNEKKIKN != 0)
		{
			num ^= JHIFNEKKIKN.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return 0L;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIOEHLHFHJL);
	}

	[DebuggerNonUserCode]
	public GIOEHLHFHJL(GIOEHLHFHJL FAGMGGJEEDO)
		: this()
	{
		BMCMMKBLOFF = FAGMGGJEEDO.BMCMMKBLOFF;
		JAAHJDNCLKI = FAGMGGJEEDO.JAAHJDNCLKI;
		CAOOLGLEPAC = FAGMGGJEEDO.CAOOLGLEPAC;
		ELAIDKNLDKH = FAGMGGJEEDO.ELAIDKNLDKH;
		NLAMDFDEEMP = FAGMGGJEEDO.NLAMDFDEEMP;
		PDIFHAIFFBN = FAGMGGJEEDO.PDIFHAIFFBN;
		HLKEJCCJFLH = FAGMGGJEEDO.HLKEJCCJFLH;
	}
}
