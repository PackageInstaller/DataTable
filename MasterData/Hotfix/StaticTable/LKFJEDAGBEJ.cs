using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LKFJEDAGBEJ : FNJFJGIKAEC, IMessage<LKFJEDAGBEJ>, IMessage, IEquatable<LKFJEDAGBEJ>, IDeepCloneable<LKFJEDAGBEJ>
{
	private static readonly MessageParser<LKFJEDAGBEJ> MMNJJHHIGGP = new MessageParser<LKFJEDAGBEJ>(() => new LKFJEDAGBEJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int LGFBHHHBLFN = 4;

	private uint PDAEBMAEOHP;

	public const int ACJOIOJCNFI = 5;

	private string OHHNPFCDMGA = "";

	public const int BEOJHGDMPCL = 6;

	private string AIMENPKGMKI = "";

	[DebuggerNonUserCode]
	public static MessageParser<LKFJEDAGBEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EntryPropertLevelReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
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
	public uint EIGBAEMEKHK
	{
		get
		{
			return PDAEBMAEOHP;
		}
		set
		{
			PDAEBMAEOHP = value;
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
	public string CMGDJMLHHFM
	{
		get
		{
			return AIMENPKGMKI;
		}
		set
		{
			AIMENPKGMKI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint CBLMJNHICKE => EIGBAEMEKHK;

	public string HJIEKEMOAPE => JINKPHMFNAN;

	public string KDCGHOIKIOE => CMGDJMLHHFM;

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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EIGBAEMEKHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				JINKPHMFNAN = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				CMGDJMLHHFM = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (EIGBAEMEKHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EIGBAEMEKHK);
		}
		if (JINKPHMFNAN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JINKPHMFNAN);
		}
		if (CMGDJMLHHFM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CMGDJMLHHFM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LKFJEDAGBEJ(LKFJEDAGBEJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		PDAEBMAEOHP = FAGMGGJEEDO.PDAEBMAEOHP;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA;
		AIMENPKGMKI = FAGMGGJEEDO.AIMENPKGMKI;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LKFJEDAGBEJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			if (FAGMGGJEEDO.EIGBAEMEKHK != 0)
			{
				EIGBAEMEKHK = FAGMGGJEEDO.EIGBAEMEKHK;
			}
			if (FAGMGGJEEDO.JINKPHMFNAN.Length != 0)
			{
				JINKPHMFNAN = FAGMGGJEEDO.JINKPHMFNAN;
			}
			if (FAGMGGJEEDO.CMGDJMLHHFM.Length != 0)
			{
				CMGDJMLHHFM = FAGMGGJEEDO.CMGDJMLHHFM;
			}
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (EIGBAEMEKHK != 0)
		{
			num ^= EIGBAEMEKHK.GetHashCode();
		}
		if (JINKPHMFNAN.Length != 0)
		{
			num ^= JINKPHMFNAN.GetHashCode();
		}
		if (CMGDJMLHHFM.Length != 0)
		{
			num ^= CMGDJMLHHFM.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LKFJEDAGBEJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LKFJEDAGBEJ FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (EIGBAEMEKHK != FAGMGGJEEDO.EIGBAEMEKHK)
		{
			return false;
		}
		if (JINKPHMFNAN != FAGMGGJEEDO.JINKPHMFNAN)
		{
			return false;
		}
		if (CMGDJMLHHFM != FAGMGGJEEDO.CMGDJMLHHFM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LKFJEDAGBEJ);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (EIGBAEMEKHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EIGBAEMEKHK);
		}
		if (JINKPHMFNAN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(JINKPHMFNAN);
		}
		if (CMGDJMLHHFM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(CMGDJMLHHFM);
		}
	}

	[DebuggerNonUserCode]
	public LKFJEDAGBEJ Clone()
	{
		return new LKFJEDAGBEJ(this);
	}
}
