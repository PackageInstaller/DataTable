using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IBHIMAKAALD : FNJFJGIKAEC, IMessage<IBHIMAKAALD>, IMessage, IEquatable<IBHIMAKAALD>, IDeepCloneable<IBHIMAKAALD>
{
	private static readonly MessageParser<IBHIMAKAALD> MMNJJHHIGGP = new MessageParser<IBHIMAKAALD>(() => new IBHIMAKAALD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OHANCGINIIJ = 2;

	private uint ECEDMPNIKGA;

	public const int LMMADALGFJH = 3;

	private uint GGFGEOFDLJP;

	public const int GLJIJKMNFKI = 4;

	private uint AGCPMFINHPB;

	public const int DPFDPANKCPK = 5;

	private JHCFGJPMEPJ HJBDMFEPMLA;

	public const int POGKEHPIBPA = 6;

	private JPKBLHJDOAI KPKKFEKFHMO;

	[DebuggerNonUserCode]
	public static MessageParser<IBHIMAKAALD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FavorLvReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint HMMNLNCAAOB
	{
		get
		{
			return ECEDMPNIKGA;
		}
		set
		{
			ECEDMPNIKGA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BHCDDPHECBE
	{
		get
		{
			return GGFGEOFDLJP;
		}
		set
		{
			GGFGEOFDLJP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NNNKHEPCNNJ
	{
		get
		{
			return AGCPMFINHPB;
		}
		set
		{
			AGCPMFINHPB = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ IEJMHKIGCLA
	{
		get
		{
			return HJBDMFEPMLA;
		}
		set
		{
			HJBDMFEPMLA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI AKGAJHPNPJG
	{
		get
		{
			return KPKKFEKFHMO;
		}
		set
		{
			KPKKFEKFHMO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint IOCFGHHEOEM => HMMNLNCAAOB;

	public uint PGEGCPLKGHO => BHCDDPHECBE;

	public uint NLFHIJDBILE => NNNKHEPCNNJ;

	public JHCFGJPMEPJ INKFIDIJJPN => IEJMHKIGCLA;

	public JPKBLHJDOAI KGDDIJLMNPB => AKGAJHPNPJG;

	[DebuggerNonUserCode]
	public IBHIMAKAALD(IBHIMAKAALD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECEDMPNIKGA = FAGMGGJEEDO.ECEDMPNIKGA;
		GGFGEOFDLJP = FAGMGGJEEDO.GGFGEOFDLJP;
		AGCPMFINHPB = FAGMGGJEEDO.AGCPMFINHPB;
		IEJMHKIGCLA = ((FAGMGGJEEDO.HJBDMFEPMLA != null) ? FAGMGGJEEDO.IEJMHKIGCLA.Clone() : null);
		AKGAJHPNPJG = ((FAGMGGJEEDO.KPKKFEKFHMO != null) ? FAGMGGJEEDO.AKGAJHPNPJG.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IBHIMAKAALD);
	}

	[DebuggerNonUserCode]
	public bool Equals(IBHIMAKAALD FAGMGGJEEDO)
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
		if (HMMNLNCAAOB != FAGMGGJEEDO.HMMNLNCAAOB)
		{
			return false;
		}
		if (BHCDDPHECBE != FAGMGGJEEDO.BHCDDPHECBE)
		{
			return false;
		}
		if (NNNKHEPCNNJ != FAGMGGJEEDO.NNNKHEPCNNJ)
		{
			return false;
		}
		if (!object.Equals(IEJMHKIGCLA, FAGMGGJEEDO.IEJMHKIGCLA))
		{
			return false;
		}
		if (!object.Equals(AKGAJHPNPJG, FAGMGGJEEDO.AKGAJHPNPJG))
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
		if (HMMNLNCAAOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMMNLNCAAOB);
		}
		if (BHCDDPHECBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHCDDPHECBE);
		}
		if (NNNKHEPCNNJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NNNKHEPCNNJ);
		}
		if (HJBDMFEPMLA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEJMHKIGCLA);
		}
		if (KPKKFEKFHMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AKGAJHPNPJG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IBHIMAKAALD Clone()
	{
		return new IBHIMAKAALD(this);
	}

	[DebuggerNonUserCode]
	public IBHIMAKAALD()
	{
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
				HMMNLNCAAOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BHCDDPHECBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NNNKHEPCNNJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (HJBDMFEPMLA == null)
				{
					HJBDMFEPMLA = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(HJBDMFEPMLA);
				break;
			case 50u:
				if (KPKKFEKFHMO == null)
				{
					KPKKFEKFHMO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KPKKFEKFHMO);
				break;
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
		if (HMMNLNCAAOB != 0)
		{
			num ^= HMMNLNCAAOB.GetHashCode();
		}
		if (BHCDDPHECBE != 0)
		{
			num ^= BHCDDPHECBE.GetHashCode();
		}
		if (NNNKHEPCNNJ != 0)
		{
			num ^= NNNKHEPCNNJ.GetHashCode();
		}
		if (HJBDMFEPMLA != null)
		{
			num ^= IEJMHKIGCLA.GetHashCode();
		}
		if (KPKKFEKFHMO != null)
		{
			num ^= AKGAJHPNPJG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (HMMNLNCAAOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HMMNLNCAAOB);
		}
		if (BHCDDPHECBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BHCDDPHECBE);
		}
		if (NNNKHEPCNNJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NNNKHEPCNNJ);
		}
		if (HJBDMFEPMLA != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(IEJMHKIGCLA);
		}
		if (KPKKFEKFHMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(AKGAJHPNPJG);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IBHIMAKAALD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.HMMNLNCAAOB != 0)
		{
			HMMNLNCAAOB = FAGMGGJEEDO.HMMNLNCAAOB;
		}
		if (FAGMGGJEEDO.BHCDDPHECBE != 0)
		{
			BHCDDPHECBE = FAGMGGJEEDO.BHCDDPHECBE;
		}
		if (FAGMGGJEEDO.NNNKHEPCNNJ != 0)
		{
			NNNKHEPCNNJ = FAGMGGJEEDO.NNNKHEPCNNJ;
		}
		if (FAGMGGJEEDO.HJBDMFEPMLA != null)
		{
			if (HJBDMFEPMLA == null)
			{
				HJBDMFEPMLA = new JHCFGJPMEPJ();
			}
			IEJMHKIGCLA.MergeFrom(FAGMGGJEEDO.IEJMHKIGCLA);
		}
		if (FAGMGGJEEDO.KPKKFEKFHMO != null)
		{
			if (KPKKFEKFHMO == null)
			{
				KPKKFEKFHMO = new JPKBLHJDOAI();
			}
			AKGAJHPNPJG.MergeFrom(FAGMGGJEEDO.AKGAJHPNPJG);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
