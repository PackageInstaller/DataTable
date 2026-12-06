using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FJEPCMPIFJH : FNJFJGIKAEC, IMessage<FJEPCMPIFJH>, IMessage, IEquatable<FJEPCMPIFJH>, IDeepCloneable<FJEPCMPIFJH>
{
	private static readonly MessageParser<FJEPCMPIFJH> MMNJJHHIGGP = new MessageParser<FJEPCMPIFJH>(() => new FJEPCMPIFJH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HGLAGKLLMPH = 2;

	private uint IGAFCKJHAPN;

	public const int DDCMPBCLCPO = 3;

	private uint DKLBCIIDCLL;

	public const int GGKFBHKANLA = 4;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 5;

	private uint ECDFHGINCPC;

	public const int IBBIHMDJMON = 6;

	private uint PCFPMIJGFPO;

	public const int ENKEAJJFBOI = 7;

	private JPKBLHJDOAI LMEHGECIPPP;

	[DebuggerNonUserCode]
	public static MessageParser<FJEPCMPIFJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookPropertyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OJFHDCIPLDE
	{
		get
		{
			return IGAFCKJHAPN;
		}
		set
		{
			IGAFCKJHAPN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHGKAMBEHEH
	{
		get
		{
			return DKLBCIIDCLL;
		}
		set
		{
			DKLBCIIDCLL = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PCHAGOEKBJC => OJFHDCIPLDE;

	public uint ECNNNCPGHBK => BHGKAMBEHEH;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	public uint GOLBJICPKEE => LDGIGHCJCIM;

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public JPKBLHJDOAI BFMLOLHOLPC => LFGKLDPELDJ;

	[DebuggerNonUserCode]
	public FJEPCMPIFJH(FJEPCMPIFJH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IGAFCKJHAPN = FAGMGGJEEDO.IGAFCKJHAPN;
		DKLBCIIDCLL = FAGMGGJEEDO.DKLBCIIDCLL;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		LFGKLDPELDJ = ((FAGMGGJEEDO.LMEHGECIPPP != null) ? FAGMGGJEEDO.LFGKLDPELDJ.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(FJEPCMPIFJH FAGMGGJEEDO)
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
		if (OJFHDCIPLDE != FAGMGGJEEDO.OJFHDCIPLDE)
		{
			return false;
		}
		if (BHGKAMBEHEH != FAGMGGJEEDO.BHGKAMBEHEH)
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
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (!object.Equals(LFGKLDPELDJ, FAGMGGJEEDO.LFGKLDPELDJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FJEPCMPIFJH()
	{
	}

	[DebuggerNonUserCode]
	public FJEPCMPIFJH Clone()
	{
		return new FJEPCMPIFJH(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJEPCMPIFJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OJFHDCIPLDE != 0)
		{
			OJFHDCIPLDE = FAGMGGJEEDO.OJFHDCIPLDE;
		}
		if (FAGMGGJEEDO.BHGKAMBEHEH != 0)
		{
			BHGKAMBEHEH = FAGMGGJEEDO.BHGKAMBEHEH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
		{
			NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
		}
		if (FAGMGGJEEDO.LMEHGECIPPP != null)
		{
			if (LMEHGECIPPP == null)
			{
				LMEHGECIPPP = new JPKBLHJDOAI();
			}
			LFGKLDPELDJ.MergeFrom(FAGMGGJEEDO.LFGKLDPELDJ);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OJFHDCIPLDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OJFHDCIPLDE);
		}
		if (BHGKAMBEHEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BHGKAMBEHEH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		if (LMEHGECIPPP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LFGKLDPELDJ);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJEPCMPIFJH);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OJFHDCIPLDE != 0)
		{
			num ^= OJFHDCIPLDE.GetHashCode();
		}
		if (BHGKAMBEHEH != 0)
		{
			num ^= BHGKAMBEHEH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		if (LMEHGECIPPP != null)
		{
			num ^= LFGKLDPELDJ.GetHashCode();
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
				OJFHDCIPLDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BHGKAMBEHEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (LMEHGECIPPP == null)
				{
					LMEHGECIPPP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LMEHGECIPPP);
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
		if (OJFHDCIPLDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJFHDCIPLDE);
		}
		if (BHGKAMBEHEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHGKAMBEHEH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		if (LMEHGECIPPP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFGKLDPELDJ);
		}
		return num;
	}
}
