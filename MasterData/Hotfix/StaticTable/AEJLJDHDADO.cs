using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AEJLJDHDADO : FNJFJGIKAEC, IMessage<AEJLJDHDADO>, IMessage, IEquatable<AEJLJDHDADO>, IDeepCloneable<AEJLJDHDADO>
{
	private static readonly MessageParser<AEJLJDHDADO> MMNJJHHIGGP = new MessageParser<AEJLJDHDADO>(() => new AEJLJDHDADO());

	public const int ONDBDMNBJLM = 1;

	private uint KJNLHPJOIAL;

	public const int BIMHMMKKKCK = 2;

	private uint CJHNGMECLOM;

	public const int COOCALLNAJN = 3;

	private JPKBLHJDOAI DBNEBOAKDFD;

	public const int DPLJNNLDFPE = 4;

	private uint MHHCIDFNKEA;

	[DebuggerNonUserCode]
	public static MessageParser<AEJLJDHDADO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsEndgameProtocolEffectReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GIJACPNFDLI
	{
		get
		{
			return KJNLHPJOIAL;
		}
		set
		{
			KJNLHPJOIAL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IMEGLDFKOOA
	{
		get
		{
			return CJHNGMECLOM;
		}
		set
		{
			CJHNGMECLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI DLOMCPNPKPL
	{
		get
		{
			return DBNEBOAKDFD;
		}
		set
		{
			DBNEBOAKDFD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OAHPPJHDPHK
	{
		get
		{
			return MHHCIDFNKEA;
		}
		set
		{
			MHHCIDFNKEA = value;
		}
	}

	public uint AOILIMPLLND => GIJACPNFDLI;

	public uint BNFMHENLBAC => IMEGLDFKOOA;

	public JPKBLHJDOAI GHBEIHIBKEA => DLOMCPNPKPL;

	public uint MDNEEDICPKH => OAHPPJHDPHK;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GIJACPNFDLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIJACPNFDLI);
		}
		if (IMEGLDFKOOA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IMEGLDFKOOA);
		}
		if (DBNEBOAKDFD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DLOMCPNPKPL);
		}
		if (OAHPPJHDPHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAHPPJHDPHK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AEJLJDHDADO);
	}

	public override long GetID()
	{
		return GIJACPNFDLI;
	}

	[DebuggerNonUserCode]
	public bool Equals(AEJLJDHDADO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GIJACPNFDLI != FAGMGGJEEDO.GIJACPNFDLI)
		{
			return false;
		}
		if (IMEGLDFKOOA != FAGMGGJEEDO.IMEGLDFKOOA)
		{
			return false;
		}
		if (!object.Equals(DLOMCPNPKPL, FAGMGGJEEDO.DLOMCPNPKPL))
		{
			return false;
		}
		if (OAHPPJHDPHK != FAGMGGJEEDO.OAHPPJHDPHK)
		{
			return false;
		}
		return true;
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
				GIJACPNFDLI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IMEGLDFKOOA = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (DBNEBOAKDFD == null)
				{
					DBNEBOAKDFD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DBNEBOAKDFD);
				break;
			case 32u:
				OAHPPJHDPHK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AEJLJDHDADO Clone()
	{
		return new AEJLJDHDADO(this);
	}

	[DebuggerNonUserCode]
	public AEJLJDHDADO(AEJLJDHDADO FAGMGGJEEDO)
		: this()
	{
		KJNLHPJOIAL = FAGMGGJEEDO.KJNLHPJOIAL;
		CJHNGMECLOM = FAGMGGJEEDO.CJHNGMECLOM;
		DLOMCPNPKPL = ((FAGMGGJEEDO.DBNEBOAKDFD != null) ? FAGMGGJEEDO.DLOMCPNPKPL.Clone() : null);
		MHHCIDFNKEA = FAGMGGJEEDO.MHHCIDFNKEA;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GIJACPNFDLI != 0)
		{
			num ^= GIJACPNFDLI.GetHashCode();
		}
		if (IMEGLDFKOOA != 0)
		{
			num ^= IMEGLDFKOOA.GetHashCode();
		}
		if (DBNEBOAKDFD != null)
		{
			num ^= DLOMCPNPKPL.GetHashCode();
		}
		if (OAHPPJHDPHK != 0)
		{
			num ^= OAHPPJHDPHK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GIJACPNFDLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GIJACPNFDLI);
		}
		if (IMEGLDFKOOA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IMEGLDFKOOA);
		}
		if (DBNEBOAKDFD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DLOMCPNPKPL);
		}
		if (OAHPPJHDPHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OAHPPJHDPHK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AEJLJDHDADO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GIJACPNFDLI != 0)
		{
			GIJACPNFDLI = FAGMGGJEEDO.GIJACPNFDLI;
		}
		if (FAGMGGJEEDO.IMEGLDFKOOA != 0)
		{
			IMEGLDFKOOA = FAGMGGJEEDO.IMEGLDFKOOA;
		}
		if (FAGMGGJEEDO.DBNEBOAKDFD != null)
		{
			if (DBNEBOAKDFD == null)
			{
				DBNEBOAKDFD = new JPKBLHJDOAI();
			}
			DLOMCPNPKPL.MergeFrom(FAGMGGJEEDO.DLOMCPNPKPL);
		}
		if (FAGMGGJEEDO.OAHPPJHDPHK != 0)
		{
			OAHPPJHDPHK = FAGMGGJEEDO.OAHPPJHDPHK;
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AEJLJDHDADO()
	{
	}
}
