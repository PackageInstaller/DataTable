using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GMCDHKJAOLM : FNJFJGIKAEC, IMessage<GMCDHKJAOLM>, IMessage, IEquatable<GMCDHKJAOLM>, IDeepCloneable<GMCDHKJAOLM>
{
	private static readonly MessageParser<GMCDHKJAOLM> MMNJJHHIGGP = new MessageParser<GMCDHKJAOLM>(() => new GMCDHKJAOLM());

	public const int AMBKOCDCLHC = 1;

	private uint IHHPGDCNFIH;

	public const int JCAOFPKPBHO = 2;

	private JPKBLHJDOAI OJAFADIAJAO;

	public const int DPFDPANKCPK = 3;

	private JHCFGJPMEPJ HJBDMFEPMLA;

	[DebuggerNonUserCode]
	public static MessageParser<GMCDHKJAOLM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDurabilityEventReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BBANDAPNOLB
	{
		get
		{
			return IHHPGDCNFIH;
		}
		set
		{
			IHHPGDCNFIH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI IGFDFICLOAH
	{
		get
		{
			return OJAFADIAJAO;
		}
		set
		{
			OJAFADIAJAO = value;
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

	public uint BPNFFFEEKIF => BBANDAPNOLB;

	public JPKBLHJDOAI OPHGMMFLEIC => IGFDFICLOAH;

	public JHCFGJPMEPJ INKFIDIJJPN => IEJMHKIGCLA;

	[DebuggerNonUserCode]
	public GMCDHKJAOLM Clone()
	{
		return new GMCDHKJAOLM(this);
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
				BBANDAPNOLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (OJAFADIAJAO == null)
				{
					OJAFADIAJAO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(OJAFADIAJAO);
				break;
			case 26u:
				if (HJBDMFEPMLA == null)
				{
					HJBDMFEPMLA = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(HJBDMFEPMLA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GMCDHKJAOLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BBANDAPNOLB != FAGMGGJEEDO.BBANDAPNOLB)
		{
			return false;
		}
		if (!object.Equals(IGFDFICLOAH, FAGMGGJEEDO.IGFDFICLOAH))
		{
			return false;
		}
		if (!object.Equals(IEJMHKIGCLA, FAGMGGJEEDO.IEJMHKIGCLA))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BBANDAPNOLB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GMCDHKJAOLM);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BBANDAPNOLB != 0)
		{
			num ^= BBANDAPNOLB.GetHashCode();
		}
		if (OJAFADIAJAO != null)
		{
			num ^= IGFDFICLOAH.GetHashCode();
		}
		if (HJBDMFEPMLA != null)
		{
			num ^= IEJMHKIGCLA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BBANDAPNOLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBANDAPNOLB);
		}
		if (OJAFADIAJAO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IGFDFICLOAH);
		}
		if (HJBDMFEPMLA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IEJMHKIGCLA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GMCDHKJAOLM(GMCDHKJAOLM FAGMGGJEEDO)
		: this()
	{
		IHHPGDCNFIH = FAGMGGJEEDO.IHHPGDCNFIH;
		IGFDFICLOAH = ((FAGMGGJEEDO.OJAFADIAJAO != null) ? FAGMGGJEEDO.IGFDFICLOAH.Clone() : null);
		IEJMHKIGCLA = ((FAGMGGJEEDO.HJBDMFEPMLA != null) ? FAGMGGJEEDO.IEJMHKIGCLA.Clone() : null);
	}

	[DebuggerNonUserCode]
	public GMCDHKJAOLM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BBANDAPNOLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BBANDAPNOLB);
		}
		if (OJAFADIAJAO != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IGFDFICLOAH);
		}
		if (HJBDMFEPMLA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(IEJMHKIGCLA);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GMCDHKJAOLM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BBANDAPNOLB != 0)
		{
			BBANDAPNOLB = FAGMGGJEEDO.BBANDAPNOLB;
		}
		if (FAGMGGJEEDO.OJAFADIAJAO != null)
		{
			if (OJAFADIAJAO == null)
			{
				OJAFADIAJAO = new JPKBLHJDOAI();
			}
			IGFDFICLOAH.MergeFrom(FAGMGGJEEDO.IGFDFICLOAH);
		}
		if (FAGMGGJEEDO.HJBDMFEPMLA != null)
		{
			if (HJBDMFEPMLA == null)
			{
				HJBDMFEPMLA = new JHCFGJPMEPJ();
			}
			IEJMHKIGCLA.MergeFrom(FAGMGGJEEDO.IEJMHKIGCLA);
		}
	}
}
