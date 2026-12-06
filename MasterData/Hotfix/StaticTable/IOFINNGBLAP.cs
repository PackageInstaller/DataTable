using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IOFINNGBLAP : FNJFJGIKAEC, IMessage<IOFINNGBLAP>, IMessage, IEquatable<IOFINNGBLAP>, IDeepCloneable<IOFINNGBLAP>
{
	private static readonly MessageParser<IOFINNGBLAP> MMNJJHHIGGP = new MessageParser<IOFINNGBLAP>(() => new IOFINNGBLAP());

	public const int GPPAGIMFGCF = 1;

	private uint HIOLBIDDNIN;

	public const int BBIOIJMJBCP = 2;

	private uint NNEIDHKDIMD;

	public const int NFBHPDONBAM = 3;

	private uint FFLDBEDAGMJ;

	public const int MBKDANLEPDK = 4;

	private uint GCMIOPOCHGH;

	public const int BMAMHMJOHBL = 5;

	private uint KEDGLHMJMIG;

	public const int CJMJBLCABEB = 6;

	private JPKBLHJDOAI BAIJCGPCJJC;

	public const int NBBGAFAJBKH = 7;

	private JPKBLHJDOAI IOMIFDLEFPJ;

	public const int MMFHJKPFMMM = 8;

	private string AHGOHOGNBCD = "";

	[DebuggerNonUserCode]
	public static MessageParser<IOFINNGBLAP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LAFAKKGLMGN
	{
		get
		{
			return HIOLBIDDNIN;
		}
		set
		{
			HIOLBIDDNIN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGPLJJNDINO
	{
		get
		{
			return NNEIDHKDIMD;
		}
		set
		{
			NNEIDHKDIMD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GCMHBFDIFJP
	{
		get
		{
			return FFLDBEDAGMJ;
		}
		set
		{
			FFLDBEDAGMJ = value;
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
	public uint GKKGIDAEMFK
	{
		get
		{
			return KEDGLHMJMIG;
		}
		set
		{
			KEDGLHMJMIG = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FKDOGBNBAPM
	{
		get
		{
			return BAIJCGPCJJC;
		}
		set
		{
			BAIJCGPCJJC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LEHCALFJDDD
	{
		get
		{
			return IOMIFDLEFPJ;
		}
		set
		{
			IOMIFDLEFPJ = value;
		}
	}

	[DebuggerNonUserCode]
	public string DLCFPCGIAJA
	{
		get
		{
			return AHGOHOGNBCD;
		}
		set
		{
			AHGOHOGNBCD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint LEJCBAAFINL => LAFAKKGLMGN;

	public uint LDIKDAKCOIA => PGPLJJNDINO;

	public uint CJNMMFEDMHE => GCMHBFDIFJP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public uint MOCPBJJIDNB => GKKGIDAEMFK;

	public JPKBLHJDOAI LOOMCJMOLNI => FKDOGBNBAPM;

	public JPKBLHJDOAI LMDHNAECLDI => LEHCALFJDDD;

	public string AAMKNJJABGE => DLCFPCGIAJA;

	[DebuggerNonUserCode]
	public IOFINNGBLAP Clone()
	{
		return new IOFINNGBLAP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IOFINNGBLAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LAFAKKGLMGN != 0)
		{
			LAFAKKGLMGN = FAGMGGJEEDO.LAFAKKGLMGN;
		}
		if (FAGMGGJEEDO.PGPLJJNDINO != 0)
		{
			PGPLJJNDINO = FAGMGGJEEDO.PGPLJJNDINO;
		}
		if (FAGMGGJEEDO.GCMHBFDIFJP != 0)
		{
			GCMHBFDIFJP = FAGMGGJEEDO.GCMHBFDIFJP;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.GKKGIDAEMFK != 0)
		{
			GKKGIDAEMFK = FAGMGGJEEDO.GKKGIDAEMFK;
		}
		if (FAGMGGJEEDO.BAIJCGPCJJC != null)
		{
			if (BAIJCGPCJJC == null)
			{
				BAIJCGPCJJC = new JPKBLHJDOAI();
			}
			FKDOGBNBAPM.MergeFrom(FAGMGGJEEDO.FKDOGBNBAPM);
		}
		if (FAGMGGJEEDO.IOMIFDLEFPJ != null)
		{
			if (IOMIFDLEFPJ == null)
			{
				IOMIFDLEFPJ = new JPKBLHJDOAI();
			}
			LEHCALFJDDD.MergeFrom(FAGMGGJEEDO.LEHCALFJDDD);
		}
		if (FAGMGGJEEDO.DLCFPCGIAJA.Length != 0)
		{
			DLCFPCGIAJA = FAGMGGJEEDO.DLCFPCGIAJA;
		}
	}

	[DebuggerNonUserCode]
	public IOFINNGBLAP(IOFINNGBLAP FAGMGGJEEDO)
		: this()
	{
		HIOLBIDDNIN = FAGMGGJEEDO.HIOLBIDDNIN;
		NNEIDHKDIMD = FAGMGGJEEDO.NNEIDHKDIMD;
		FFLDBEDAGMJ = FAGMGGJEEDO.FFLDBEDAGMJ;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		KEDGLHMJMIG = FAGMGGJEEDO.KEDGLHMJMIG;
		FKDOGBNBAPM = ((FAGMGGJEEDO.BAIJCGPCJJC != null) ? FAGMGGJEEDO.FKDOGBNBAPM.Clone() : null);
		LEHCALFJDDD = ((FAGMGGJEEDO.IOMIFDLEFPJ != null) ? FAGMGGJEEDO.LEHCALFJDDD.Clone() : null);
		AHGOHOGNBCD = FAGMGGJEEDO.AHGOHOGNBCD;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LAFAKKGLMGN != 0)
		{
			num ^= LAFAKKGLMGN.GetHashCode();
		}
		if (PGPLJJNDINO != 0)
		{
			num ^= PGPLJJNDINO.GetHashCode();
		}
		if (GCMHBFDIFJP != 0)
		{
			num ^= GCMHBFDIFJP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (GKKGIDAEMFK != 0)
		{
			num ^= GKKGIDAEMFK.GetHashCode();
		}
		if (BAIJCGPCJJC != null)
		{
			num ^= FKDOGBNBAPM.GetHashCode();
		}
		if (IOMIFDLEFPJ != null)
		{
			num ^= LEHCALFJDDD.GetHashCode();
		}
		if (DLCFPCGIAJA.Length != 0)
		{
			num ^= DLCFPCGIAJA.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return LAFAKKGLMGN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LAFAKKGLMGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LAFAKKGLMGN);
		}
		if (PGPLJJNDINO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PGPLJJNDINO);
		}
		if (GCMHBFDIFJP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GCMHBFDIFJP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (GKKGIDAEMFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GKKGIDAEMFK);
		}
		if (BAIJCGPCJJC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FKDOGBNBAPM);
		}
		if (IOMIFDLEFPJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LEHCALFJDDD);
		}
		if (DLCFPCGIAJA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DLCFPCGIAJA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(IOFINNGBLAP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LAFAKKGLMGN != FAGMGGJEEDO.LAFAKKGLMGN)
		{
			return false;
		}
		if (PGPLJJNDINO != FAGMGGJEEDO.PGPLJJNDINO)
		{
			return false;
		}
		if (GCMHBFDIFJP != FAGMGGJEEDO.GCMHBFDIFJP)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (GKKGIDAEMFK != FAGMGGJEEDO.GKKGIDAEMFK)
		{
			return false;
		}
		if (!object.Equals(FKDOGBNBAPM, FAGMGGJEEDO.FKDOGBNBAPM))
		{
			return false;
		}
		if (!object.Equals(LEHCALFJDDD, FAGMGGJEEDO.LEHCALFJDDD))
		{
			return false;
		}
		if (DLCFPCGIAJA != FAGMGGJEEDO.DLCFPCGIAJA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LAFAKKGLMGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LAFAKKGLMGN);
		}
		if (PGPLJJNDINO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGPLJJNDINO);
		}
		if (GCMHBFDIFJP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GCMHBFDIFJP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (GKKGIDAEMFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKKGIDAEMFK);
		}
		if (BAIJCGPCJJC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FKDOGBNBAPM);
		}
		if (IOMIFDLEFPJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LEHCALFJDDD);
		}
		if (DLCFPCGIAJA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DLCFPCGIAJA);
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
				LAFAKKGLMGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PGPLJJNDINO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GCMHBFDIFJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GKKGIDAEMFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (BAIJCGPCJJC == null)
				{
					BAIJCGPCJJC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BAIJCGPCJJC);
				break;
			case 58u:
				if (IOMIFDLEFPJ == null)
				{
					IOMIFDLEFPJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IOMIFDLEFPJ);
				break;
			case 66u:
				DLCFPCGIAJA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IOFINNGBLAP);
	}

	[DebuggerNonUserCode]
	public IOFINNGBLAP()
	{
	}
}
