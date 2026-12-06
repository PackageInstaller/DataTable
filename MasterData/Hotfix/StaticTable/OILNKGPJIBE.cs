using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OILNKGPJIBE : FNJFJGIKAEC, IMessage<OILNKGPJIBE>, IMessage, IEquatable<OILNKGPJIBE>, IDeepCloneable<OILNKGPJIBE>
{
	private static readonly MessageParser<OILNKGPJIBE> MMNJJHHIGGP = new MessageParser<OILNKGPJIBE>(() => new OILNKGPJIBE());

	public const int AJPADKPKPBI = 1;

	private uint DPHOLFMCKHI;

	public const int IFLAIJMBCOE = 2;

	private JPKBLHJDOAI DJNNLILANDA;

	[DebuggerNonUserCode]
	public static MessageParser<OILNKGPJIBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponStarHintReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MOMEFAKPFBL
	{
		get
		{
			return DPHOLFMCKHI;
		}
		set
		{
			DPHOLFMCKHI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ICBMOLFPHOF
	{
		get
		{
			return DJNNLILANDA;
		}
		set
		{
			DJNNLILANDA = value;
		}
	}

	public uint IPHIGCPAMGO => MOMEFAKPFBL;

	public JPKBLHJDOAI MLIFPOFBLAD => ICBMOLFPHOF;

	[DebuggerNonUserCode]
	public OILNKGPJIBE Clone()
	{
		return new OILNKGPJIBE(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OILNKGPJIBE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OILNKGPJIBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MOMEFAKPFBL != 0)
		{
			MOMEFAKPFBL = FAGMGGJEEDO.MOMEFAKPFBL;
		}
		if (FAGMGGJEEDO.DJNNLILANDA != null)
		{
			if (DJNNLILANDA == null)
			{
				DJNNLILANDA = new JPKBLHJDOAI();
			}
			ICBMOLFPHOF.MergeFrom(FAGMGGJEEDO.ICBMOLFPHOF);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MOMEFAKPFBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOMEFAKPFBL);
		}
		if (DJNNLILANDA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICBMOLFPHOF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public OILNKGPJIBE(OILNKGPJIBE FAGMGGJEEDO)
		: this()
	{
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI;
		ICBMOLFPHOF = ((FAGMGGJEEDO.DJNNLILANDA != null) ? FAGMGGJEEDO.ICBMOLFPHOF.Clone() : null);
	}

	public override long GetID()
	{
		return MOMEFAKPFBL;
	}

	[DebuggerNonUserCode]
	public bool Equals(OILNKGPJIBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOMEFAKPFBL != FAGMGGJEEDO.MOMEFAKPFBL)
		{
			return false;
		}
		if (!object.Equals(ICBMOLFPHOF, FAGMGGJEEDO.ICBMOLFPHOF))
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
	public OILNKGPJIBE()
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
				MOMEFAKPFBL = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (DJNNLILANDA == null)
				{
					DJNNLILANDA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DJNNLILANDA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOMEFAKPFBL != 0)
		{
			num ^= MOMEFAKPFBL.GetHashCode();
		}
		if (DJNNLILANDA != null)
		{
			num ^= ICBMOLFPHOF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MOMEFAKPFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MOMEFAKPFBL);
		}
		if (DJNNLILANDA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ICBMOLFPHOF);
		}
	}
}
