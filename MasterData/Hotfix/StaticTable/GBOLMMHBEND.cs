using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GBOLMMHBEND : FNJFJGIKAEC, IMessage<GBOLMMHBEND>, IMessage, IEquatable<GBOLMMHBEND>, IDeepCloneable<GBOLMMHBEND>
{
	private static readonly MessageParser<GBOLMMHBEND> MMNJJHHIGGP = new MessageParser<GBOLMMHBEND>(() => new GBOLMMHBEND());

	public const int EGFHMMNBCEJ = 1;

	private uint JFAPKGALADB;

	public const int CIFEJALKINM = 2;

	private uint OACHPMBAIKP;

	public const int LOLFEPKPEDB = 3;

	private JPKBLHJDOAI GLCEIMKNADM;

	[DebuggerNonUserCode]
	public static MessageParser<GBOLMMHBEND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemFastOpenGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GMAFGKMNBOI
	{
		get
		{
			return JFAPKGALADB;
		}
		set
		{
			JFAPKGALADB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BFFGLDLOHOI
	{
		get
		{
			return OACHPMBAIKP;
		}
		set
		{
			OACHPMBAIKP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LPBBIMAGGLJ
	{
		get
		{
			return GLCEIMKNADM;
		}
		set
		{
			GLCEIMKNADM = value;
		}
	}

	public uint CIBEBLIKFNH => GMAFGKMNBOI;

	public uint GGHLJDGKJOH => BFFGLDLOHOI;

	public JPKBLHJDOAI AGFPABHGEIL => LPBBIMAGGLJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GMAFGKMNBOI != 0)
		{
			num ^= GMAFGKMNBOI.GetHashCode();
		}
		if (BFFGLDLOHOI != 0)
		{
			num ^= BFFGLDLOHOI.GetHashCode();
		}
		if (GLCEIMKNADM != null)
		{
			num ^= LPBBIMAGGLJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GMAFGKMNBOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMAFGKMNBOI);
		}
		if (BFFGLDLOHOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFFGLDLOHOI);
		}
		if (GLCEIMKNADM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LPBBIMAGGLJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBOLMMHBEND);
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
				GMAFGKMNBOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BFFGLDLOHOI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (GLCEIMKNADM == null)
				{
					GLCEIMKNADM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GLCEIMKNADM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GBOLMMHBEND(GBOLMMHBEND FAGMGGJEEDO)
		: this()
	{
		JFAPKGALADB = FAGMGGJEEDO.JFAPKGALADB;
		OACHPMBAIKP = FAGMGGJEEDO.OACHPMBAIKP;
		LPBBIMAGGLJ = ((FAGMGGJEEDO.GLCEIMKNADM != null) ? FAGMGGJEEDO.LPBBIMAGGLJ.Clone() : null);
	}

	public override long GetID()
	{
		return GMAFGKMNBOI;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GMAFGKMNBOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GMAFGKMNBOI);
		}
		if (BFFGLDLOHOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BFFGLDLOHOI);
		}
		if (GLCEIMKNADM != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LPBBIMAGGLJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GBOLMMHBEND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GMAFGKMNBOI != FAGMGGJEEDO.GMAFGKMNBOI)
		{
			return false;
		}
		if (BFFGLDLOHOI != FAGMGGJEEDO.BFFGLDLOHOI)
		{
			return false;
		}
		if (!object.Equals(LPBBIMAGGLJ, FAGMGGJEEDO.LPBBIMAGGLJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBOLMMHBEND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GMAFGKMNBOI != 0)
		{
			GMAFGKMNBOI = FAGMGGJEEDO.GMAFGKMNBOI;
		}
		if (FAGMGGJEEDO.BFFGLDLOHOI != 0)
		{
			BFFGLDLOHOI = FAGMGGJEEDO.BFFGLDLOHOI;
		}
		if (FAGMGGJEEDO.GLCEIMKNADM != null)
		{
			if (GLCEIMKNADM == null)
			{
				GLCEIMKNADM = new JPKBLHJDOAI();
			}
			LPBBIMAGGLJ.MergeFrom(FAGMGGJEEDO.LPBBIMAGGLJ);
		}
	}

	[DebuggerNonUserCode]
	public GBOLMMHBEND()
	{
	}

	[DebuggerNonUserCode]
	public GBOLMMHBEND Clone()
	{
		return new GBOLMMHBEND(this);
	}
}
