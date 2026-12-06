using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BMJELOKPNOM : FNJFJGIKAEC, IMessage<BMJELOKPNOM>, IMessage, IEquatable<BMJELOKPNOM>, IDeepCloneable<BMJELOKPNOM>
{
	private static readonly MessageParser<BMJELOKPNOM> MMNJJHHIGGP = new MessageParser<BMJELOKPNOM>(() => new BMJELOKPNOM());

	public const int OPCOIBMPIIH = 1;

	private uint FHJCBNKIKBD;

	public const int LAJALFJENKH = 2;

	private uint PIHDDFKBLJN;

	public const int PAONDJMIKEO = 3;

	private JPKBLHJDOAI PLHBPOOONPA;

	[DebuggerNonUserCode]
	public static MessageParser<BMJELOKPNOM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GoodsRecommendOrderReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NFHBIMLPHPG
	{
		get
		{
			return FHJCBNKIKBD;
		}
		set
		{
			FHJCBNKIKBD = value;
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
	public JPKBLHJDOAI OICOHMHMEMD
	{
		get
		{
			return PLHBPOOONPA;
		}
		set
		{
			PLHBPOOONPA = value;
		}
	}

	public uint DHGNJLHHIJN => NFHBIMLPHPG;

	public uint LLHOLOLDGHL => IILPPJKCLIO;

	public JPKBLHJDOAI NMNNGHDPEHB => OICOHMHMEMD;

	[DebuggerNonUserCode]
	public BMJELOKPNOM Clone()
	{
		return new BMJELOKPNOM(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFHBIMLPHPG != 0)
		{
			num ^= NFHBIMLPHPG.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (PLHBPOOONPA != null)
		{
			num ^= OICOHMHMEMD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BMJELOKPNOM);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NFHBIMLPHPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFHBIMLPHPG);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (PLHBPOOONPA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OICOHMHMEMD);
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
				NFHBIMLPHPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (PLHBPOOONPA == null)
				{
					PLHBPOOONPA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PLHBPOOONPA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BMJELOKPNOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NFHBIMLPHPG != FAGMGGJEEDO.NFHBIMLPHPG)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (!object.Equals(OICOHMHMEMD, FAGMGGJEEDO.OICOHMHMEMD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BMJELOKPNOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NFHBIMLPHPG != 0)
		{
			NFHBIMLPHPG = FAGMGGJEEDO.NFHBIMLPHPG;
		}
		if (FAGMGGJEEDO.IILPPJKCLIO != 0)
		{
			IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
		}
		if (FAGMGGJEEDO.PLHBPOOONPA != null)
		{
			if (PLHBPOOONPA == null)
			{
				PLHBPOOONPA = new JPKBLHJDOAI();
			}
			OICOHMHMEMD.MergeFrom(FAGMGGJEEDO.OICOHMHMEMD);
		}
	}

	public override long GetID()
	{
		return NFHBIMLPHPG;
	}

	[DebuggerNonUserCode]
	public BMJELOKPNOM()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NFHBIMLPHPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NFHBIMLPHPG);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (PLHBPOOONPA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(OICOHMHMEMD);
		}
	}

	[DebuggerNonUserCode]
	public BMJELOKPNOM(BMJELOKPNOM FAGMGGJEEDO)
		: this()
	{
		FHJCBNKIKBD = FAGMGGJEEDO.FHJCBNKIKBD;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		OICOHMHMEMD = ((FAGMGGJEEDO.PLHBPOOONPA != null) ? FAGMGGJEEDO.OICOHMHMEMD.Clone() : null);
	}
}
