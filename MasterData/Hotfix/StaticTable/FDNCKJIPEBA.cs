using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FDNCKJIPEBA : FNJFJGIKAEC, IMessage<FDNCKJIPEBA>, IMessage, IEquatable<FDNCKJIPEBA>, IDeepCloneable<FDNCKJIPEBA>
{
	private static readonly MessageParser<FDNCKJIPEBA> MMNJJHHIGGP = new MessageParser<FDNCKJIPEBA>(() => new FDNCKJIPEBA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AMGIDAHLJPF = 2;

	private uint LICIPODLFKN;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int ACJOIOJCNFI = 4;

	private string OHHNPFCDMGA = "";

	public const int GMNHGABNBEF = 5;

	private uint EAEMBLJMOIH;

	public const int HOHPHHBGKMC = 6;

	private uint JDJDNMGBIGL;

	public const int KCBANLNJDBM = 7;

	private uint GMAPOONEDLK;

	public const int KGGMKBIEAIE = 8;

	private uint KCEBGPGJLCD;

	[DebuggerNonUserCode]
	public static MessageParser<FDNCKJIPEBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SpTalentKeyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JFIFEFPEBFB
	{
		get
		{
			return LICIPODLFKN;
		}
		set
		{
			LICIPODLFKN = value;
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
	public string JINKPHMFNAN
	{
		get
		{
			return OHHNPFCDMGA;
		}
		set
		{
			OHHNPFCDMGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint BCLPJLOHLBP
	{
		get
		{
			return EAEMBLJMOIH;
		}
		set
		{
			EAEMBLJMOIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OGGEICGJACC
	{
		get
		{
			return JDJDNMGBIGL;
		}
		set
		{
			JDJDNMGBIGL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KBGGPIJJGJO
	{
		get
		{
			return GMAPOONEDLK;
		}
		set
		{
			GMAPOONEDLK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PMKOAAOAEJB
	{
		get
		{
			return KCEBGPGJLCD;
		}
		set
		{
			KCEBGPGJLCD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ANBCKPGDJAM => JFIFEFPEBFB;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public string HJIEKEMOAPE => JINKPHMFNAN;

	public uint OOOMLDFDAFD => BCLPJLOHLBP;

	public uint NKICGHKAPFF => OGGEICGJACC;

	public uint NDCKBDPDMNL => KBGGPIJJGJO;

	public uint JOBCFNKCIEJ => PMKOAAOAEJB;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JFIFEFPEBFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFIFEFPEBFB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (JINKPHMFNAN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JINKPHMFNAN);
		}
		if (BCLPJLOHLBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCLPJLOHLBP);
		}
		if (OGGEICGJACC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGGEICGJACC);
		}
		if (KBGGPIJJGJO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBGGPIJJGJO);
		}
		if (PMKOAAOAEJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKOAAOAEJB);
		}
		return num;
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
		if (JFIFEFPEBFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JFIFEFPEBFB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (JINKPHMFNAN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(JINKPHMFNAN);
		}
		if (BCLPJLOHLBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BCLPJLOHLBP);
		}
		if (OGGEICGJACC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OGGEICGJACC);
		}
		if (KBGGPIJJGJO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KBGGPIJJGJO);
		}
		if (PMKOAAOAEJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PMKOAAOAEJB);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDNCKJIPEBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JFIFEFPEBFB != 0)
			{
				JFIFEFPEBFB = FAGMGGJEEDO.JFIFEFPEBFB;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.JINKPHMFNAN.Length != 0)
			{
				JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
			}
			if (FAGMGGJEEDO.BCLPJLOHLBP != 0)
			{
				BCLPJLOHLBP = FAGMGGJEEDO.BCLPJLOHLBP;
			}
			if (FAGMGGJEEDO.OGGEICGJACC != 0)
			{
				OGGEICGJACC = FAGMGGJEEDO.OGGEICGJACC;
			}
			if (FAGMGGJEEDO.KBGGPIJJGJO != 0)
			{
				KBGGPIJJGJO = FAGMGGJEEDO.KBGGPIJJGJO;
			}
			if (FAGMGGJEEDO.PMKOAAOAEJB != 0)
			{
				PMKOAAOAEJB = FAGMGGJEEDO.PMKOAAOAEJB;
			}
		}
	}

	[DebuggerNonUserCode]
	public FDNCKJIPEBA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(FDNCKJIPEBA FAGMGGJEEDO)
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
		if (JFIFEFPEBFB != FAGMGGJEEDO.JFIFEFPEBFB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (BCLPJLOHLBP != FAGMGGJEEDO.BCLPJLOHLBP)
		{
			return false;
		}
		if (OGGEICGJACC != FAGMGGJEEDO.OGGEICGJACC)
		{
			return false;
		}
		if (KBGGPIJJGJO != FAGMGGJEEDO.KBGGPIJJGJO)
		{
			return false;
		}
		if (PMKOAAOAEJB != FAGMGGJEEDO.PMKOAAOAEJB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FDNCKJIPEBA Clone()
	{
		return new FDNCKJIPEBA(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDNCKJIPEBA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JFIFEFPEBFB != 0)
		{
			num ^= JFIFEFPEBFB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (JINKPHMFNAN.Length != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (BCLPJLOHLBP != 0)
		{
			num ^= BCLPJLOHLBP.GetHashCode();
		}
		if (OGGEICGJACC != 0)
		{
			num ^= OGGEICGJACC.GetHashCode();
		}
		if (KBGGPIJJGJO != 0)
		{
			num ^= KBGGPIJJGJO.GetHashCode();
		}
		if (PMKOAAOAEJB != 0)
		{
			num ^= PMKOAAOAEJB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public FDNCKJIPEBA(FDNCKJIPEBA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LICIPODLFKN = FAGMGGJEEDO.LICIPODLFKN;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		EAEMBLJMOIH = FAGMGGJEEDO.EAEMBLJMOIH;
		JDJDNMGBIGL = FAGMGGJEEDO.JDJDNMGBIGL;
		GMAPOONEDLK = FAGMGGJEEDO.GMAPOONEDLK;
		KCEBGPGJLCD = FAGMGGJEEDO.KCEBGPGJLCD;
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
				JFIFEFPEBFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				JINKPHMFNAN = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				BCLPJLOHLBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OGGEICGJACC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				KBGGPIJJGJO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				PMKOAAOAEJB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
