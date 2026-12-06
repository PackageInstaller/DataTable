using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MGIJNOJKAHI : FNJFJGIKAEC, IMessage<MGIJNOJKAHI>, IMessage, IEquatable<MGIJNOJKAHI>, IDeepCloneable<MGIJNOJKAHI>
{
	private static readonly MessageParser<MGIJNOJKAHI> MMNJJHHIGGP = new MessageParser<MGIJNOJKAHI>(() => new MGIJNOJKAHI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GKIBABKABOH = 3;

	private JPKBLHJDOAI NBKCFFHFGEN;

	public const int EBJCAFHGCLL = 4;

	private uint NAFHEEAFDAA;

	public const int EIPGGCODFGE = 5;

	private uint KONEMGMDFBB;

	[DebuggerNonUserCode]
	public static MessageParser<MGIJNOJKAHI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LotteryV2PhaseReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI IMHEODEKBNO
	{
		get
		{
			return NBKCFFHFGEN;
		}
		set
		{
			NBKCFFHFGEN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DEFICFCALEP
	{
		get
		{
			return NAFHEEAFDAA;
		}
		set
		{
			NAFHEEAFDAA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DNDKEOHFOGL
	{
		get
		{
			return KONEMGMDFBB;
		}
		set
		{
			KONEMGMDFBB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI FGJDDMCFHPA => IMHEODEKBNO;

	public uint CJLDGMOBGAM => DEFICFCALEP;

	public uint EIHBLNKMIKN => DNDKEOHFOGL;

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
		if (NBKCFFHFGEN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(IMHEODEKBNO);
		}
		if (DEFICFCALEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DEFICFCALEP);
		}
		if (DNDKEOHFOGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DNDKEOHFOGL);
		}
	}

	[DebuggerNonUserCode]
	public MGIJNOJKAHI()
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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NBKCFFHFGEN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IMHEODEKBNO);
		}
		if (DEFICFCALEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DEFICFCALEP);
		}
		if (DNDKEOHFOGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNDKEOHFOGL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MGIJNOJKAHI(MGIJNOJKAHI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		IMHEODEKBNO = ((FAGMGGJEEDO.NBKCFFHFGEN != null) ? FAGMGGJEEDO.IMHEODEKBNO.Clone() : null);
		NAFHEEAFDAA = FAGMGGJEEDO.NAFHEEAFDAA;
		KONEMGMDFBB = FAGMGGJEEDO.KONEMGMDFBB;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MGIJNOJKAHI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.NBKCFFHFGEN != null)
		{
			if (NBKCFFHFGEN == null)
			{
				NBKCFFHFGEN = new JPKBLHJDOAI();
			}
			IMHEODEKBNO.MergeFrom(FAGMGGJEEDO.IMHEODEKBNO);
		}
		if (FAGMGGJEEDO.DEFICFCALEP != 0)
		{
			DEFICFCALEP = FAGMGGJEEDO.DEFICFCALEP;
		}
		if (FAGMGGJEEDO.DNDKEOHFOGL != 0)
		{
			DNDKEOHFOGL = FAGMGGJEEDO.DNDKEOHFOGL;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MGIJNOJKAHI);
	}

	[DebuggerNonUserCode]
	public MGIJNOJKAHI Clone()
	{
		return new MGIJNOJKAHI(this);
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
		if (NBKCFFHFGEN != null)
		{
			num ^= IMHEODEKBNO.GetHashCode();
		}
		if (DEFICFCALEP != 0)
		{
			num ^= DEFICFCALEP.GetHashCode();
		}
		if (DNDKEOHFOGL != 0)
		{
			num ^= DNDKEOHFOGL.GetHashCode();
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (NBKCFFHFGEN == null)
				{
					NBKCFFHFGEN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NBKCFFHFGEN);
				break;
			case 32u:
				DEFICFCALEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DNDKEOHFOGL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MGIJNOJKAHI FAGMGGJEEDO)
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
		if (!object.Equals(IMHEODEKBNO, FAGMGGJEEDO.IMHEODEKBNO))
		{
			return false;
		}
		if (DEFICFCALEP != FAGMGGJEEDO.DEFICFCALEP)
		{
			return false;
		}
		if (DNDKEOHFOGL != FAGMGGJEEDO.DNDKEOHFOGL)
		{
			return false;
		}
		return true;
	}
}
