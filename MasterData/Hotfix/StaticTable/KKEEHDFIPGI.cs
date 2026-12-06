using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KKEEHDFIPGI : FNJFJGIKAEC, IMessage<KKEEHDFIPGI>, IMessage, IEquatable<KKEEHDFIPGI>, IDeepCloneable<KKEEHDFIPGI>
{
	private static readonly MessageParser<KKEEHDFIPGI> MMNJJHHIGGP = new MessageParser<KKEEHDFIPGI>(() => new KKEEHDFIPGI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGKFBHKANLA = 2;

	private uint ANIGEPFCIAD;

	public const int LAJALFJENKH = 3;

	private uint PIHDDFKBLJN;

	public const int OOEKMPHKCKI = 4;

	private uint DDHBJACEJGI;

	public const int LIPDPPIJFFG = 5;

	private uint HHAIOLMKAEI;

	public const int OJFMIPLALDF = 6;

	private uint GDKDKBNLFAM;

	public const int NMCKJKOLDBH = 7;

	private uint CGFAJAIIMNI;

	public const int OEGBLHPIELI = 8;

	private uint DPOEEIJGNML;

	public const int IBBIHMDJMON = 9;

	private uint PCFPMIJGFPO;

	public const int OGMOJNNENIC = 10;

	private uint FFBJOPNKOIH;

	public const int IECOBLLPBKN = 11;

	private uint JNHJFGKLBEL;

	[DebuggerNonUserCode]
	public static MessageParser<KKEEHDFIPGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunWeaponExpReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LHPNCBBHFGL
	{
		get
		{
			return DDHBJACEJGI;
		}
		set
		{
			DDHBJACEJGI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FFLEPPPIBHJ
	{
		get
		{
			return HHAIOLMKAEI;
		}
		set
		{
			HHAIOLMKAEI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JAJNHGBIBLA
	{
		get
		{
			return GDKDKBNLFAM;
		}
		set
		{
			GDKDKBNLFAM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JDBNGKBAKIO
	{
		get
		{
			return CGFAJAIIMNI;
		}
		set
		{
			CGFAJAIIMNI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OEBFDBGDNHC
	{
		get
		{
			return DPOEEIJGNML;
		}
		set
		{
			DPOEEIJGNML = value;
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
	public uint MFLGAMGFFAL
	{
		get
		{
			return FFBJOPNKOIH;
		}
		set
		{
			FFBJOPNKOIH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BLAFKKOIBNC
	{
		get
		{
			return JNHJFGKLBEL;
		}
		set
		{
			JNHJFGKLBEL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public uint HOMLMGFBEIC => LHPNCBBHFGL;

	public uint NEBFFEHLCFC => FFLEPPPIBHJ;

	public uint OPEBBCENLLO => JAJNHGBIBLA;

	public uint JOPFHAHHHKB => JDBNGKBAKIO;

	public uint JBEOPKMEDAH => OEBFDBGDNHC;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public uint IMEAODHGMCO => MFLGAMGFFAL;

	public uint NENKLAMCKIE => BLAFKKOIBNC;

	[DebuggerNonUserCode]
	public KKEEHDFIPGI Clone()
	{
		return new KKEEHDFIPGI(this);
	}

	[DebuggerNonUserCode]
	public KKEEHDFIPGI(KKEEHDFIPGI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		DDHBJACEJGI = FAGMGGJEEDO.DDHBJACEJGI;
		HHAIOLMKAEI = FAGMGGJEEDO.HHAIOLMKAEI;
		GDKDKBNLFAM = FAGMGGJEEDO.GDKDKBNLFAM;
		CGFAJAIIMNI = FAGMGGJEEDO.CGFAJAIIMNI;
		DPOEEIJGNML = FAGMGGJEEDO.DPOEEIJGNML;
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		FFBJOPNKOIH = FAGMGGJEEDO.FFBJOPNKOIH;
		JNHJFGKLBEL = FAGMGGJEEDO.JNHJFGKLBEL;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKEEHDFIPGI);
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
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (LHPNCBBHFGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LHPNCBBHFGL);
		}
		if (FFLEPPPIBHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FFLEPPPIBHJ);
		}
		if (JAJNHGBIBLA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JAJNHGBIBLA);
		}
		if (JDBNGKBAKIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JDBNGKBAKIO);
		}
		if (OEBFDBGDNHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OEBFDBGDNHC);
		}
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		if (MFLGAMGFFAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(MFLGAMGFFAL);
		}
		if (BLAFKKOIBNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(BLAFKKOIBNC);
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
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (LHPNCBBHFGL != 0)
		{
			num ^= LHPNCBBHFGL.GetHashCode();
		}
		if (FFLEPPPIBHJ != 0)
		{
			num ^= FFLEPPPIBHJ.GetHashCode();
		}
		if (JAJNHGBIBLA != 0)
		{
			num ^= JAJNHGBIBLA.GetHashCode();
		}
		if (JDBNGKBAKIO != 0)
		{
			num ^= JDBNGKBAKIO.GetHashCode();
		}
		if (OEBFDBGDNHC != 0)
		{
			num ^= OEBFDBGDNHC.GetHashCode();
		}
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		if (MFLGAMGFFAL != 0)
		{
			num ^= MFLGAMGFFAL.GetHashCode();
		}
		if (BLAFKKOIBNC != 0)
		{
			num ^= BLAFKKOIBNC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KKEEHDFIPGI FAGMGGJEEDO)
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
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (LHPNCBBHFGL != FAGMGGJEEDO.LHPNCBBHFGL)
		{
			return false;
		}
		if (FFLEPPPIBHJ != FAGMGGJEEDO.FFLEPPPIBHJ)
		{
			return false;
		}
		if (JAJNHGBIBLA != FAGMGGJEEDO.JAJNHGBIBLA)
		{
			return false;
		}
		if (JDBNGKBAKIO != FAGMGGJEEDO.JDBNGKBAKIO)
		{
			return false;
		}
		if (OEBFDBGDNHC != FAGMGGJEEDO.OEBFDBGDNHC)
		{
			return false;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (MFLGAMGFFAL != FAGMGGJEEDO.MFLGAMGFFAL)
		{
			return false;
		}
		if (BLAFKKOIBNC != FAGMGGJEEDO.BLAFKKOIBNC)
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
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (LHPNCBBHFGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHPNCBBHFGL);
		}
		if (FFLEPPPIBHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFLEPPPIBHJ);
		}
		if (JAJNHGBIBLA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAJNHGBIBLA);
		}
		if (JDBNGKBAKIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JDBNGKBAKIO);
		}
		if (OEBFDBGDNHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OEBFDBGDNHC);
		}
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		if (MFLGAMGFFAL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFLGAMGFFAL);
		}
		if (BLAFKKOIBNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLAFKKOIBNC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KKEEHDFIPGI()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KKEEHDFIPGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.LHPNCBBHFGL != 0)
			{
				LHPNCBBHFGL = FAGMGGJEEDO.LHPNCBBHFGL;
			}
			if (FAGMGGJEEDO.FFLEPPPIBHJ != 0)
			{
				FFLEPPPIBHJ = FAGMGGJEEDO.FFLEPPPIBHJ;
			}
			if (FAGMGGJEEDO.JAJNHGBIBLA != 0)
			{
				JAJNHGBIBLA = FAGMGGJEEDO.JAJNHGBIBLA;
			}
			if (FAGMGGJEEDO.JDBNGKBAKIO != 0)
			{
				JDBNGKBAKIO = FAGMGGJEEDO.JDBNGKBAKIO;
			}
			if (FAGMGGJEEDO.OEBFDBGDNHC != 0)
			{
				OEBFDBGDNHC = FAGMGGJEEDO.OEBFDBGDNHC;
			}
			if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
			{
				NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
			}
			if (FAGMGGJEEDO.MFLGAMGFFAL != 0)
			{
				MFLGAMGFFAL = FAGMGGJEEDO.MFLGAMGFFAL;
			}
			if (FAGMGGJEEDO.BLAFKKOIBNC != 0)
			{
				BLAFKKOIBNC = FAGMGGJEEDO.BLAFKKOIBNC;
			}
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LHPNCBBHFGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FFLEPPPIBHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				JAJNHGBIBLA = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				JDBNGKBAKIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OEBFDBGDNHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				MFLGAMGFFAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				BLAFKKOIBNC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
