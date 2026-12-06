using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MEGDEMDPCHF : FNJFJGIKAEC, IMessage<MEGDEMDPCHF>, IMessage, IEquatable<MEGDEMDPCHF>, IDeepCloneable<MEGDEMDPCHF>
{
	private static readonly MessageParser<MEGDEMDPCHF> MMNJJHHIGGP = new MessageParser<MEGDEMDPCHF>(() => new MEGDEMDPCHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GBKGALOBLAL = 2;

	private uint MJNJJIKBIGP;

	public const int JLBKHAGGKFE = 3;

	private JHCFGJPMEPJ GGDLGMLKNLB;

	[DebuggerNonUserCode]
	public static MessageParser<MEGDEMDPCHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomDispatchTotalRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ALPNFPJAMKB
	{
		get
		{
			return MJNJJIKBIGP;
		}
		set
		{
			MJNJJIKBIGP = value;
		}
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ IDNADCNJIHG
	{
		get
		{
			return GGDLGMLKNLB;
		}
		set
		{
			GGDLGMLKNLB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KHBEHFPCPBH => ALPNFPJAMKB;

	public JHCFGJPMEPJ MDMJNGBLCKM => IDNADCNJIHG;

	[DebuggerNonUserCode]
	public void MergeFrom(MEGDEMDPCHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ALPNFPJAMKB != 0)
		{
			ALPNFPJAMKB = FAGMGGJEEDO.ALPNFPJAMKB;
		}
		if (FAGMGGJEEDO.GGDLGMLKNLB != null)
		{
			if (GGDLGMLKNLB == null)
			{
				GGDLGMLKNLB = new JHCFGJPMEPJ();
			}
			IDNADCNJIHG.MergeFrom(FAGMGGJEEDO.IDNADCNJIHG);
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
		if (ALPNFPJAMKB != 0)
		{
			num ^= ALPNFPJAMKB.GetHashCode();
		}
		if (GGDLGMLKNLB != null)
		{
			num ^= IDNADCNJIHG.GetHashCode();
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
		if (ALPNFPJAMKB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ALPNFPJAMKB);
		}
		if (GGDLGMLKNLB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(IDNADCNJIHG);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(MEGDEMDPCHF FAGMGGJEEDO)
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
		if (ALPNFPJAMKB != FAGMGGJEEDO.ALPNFPJAMKB)
		{
			return false;
		}
		if (!object.Equals(IDNADCNJIHG, FAGMGGJEEDO.IDNADCNJIHG))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MEGDEMDPCHF()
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
		if (ALPNFPJAMKB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ALPNFPJAMKB);
		}
		if (GGDLGMLKNLB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IDNADCNJIHG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MEGDEMDPCHF(MEGDEMDPCHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJNJJIKBIGP = FAGMGGJEEDO.MJNJJIKBIGP;
		IDNADCNJIHG = ((FAGMGGJEEDO.GGDLGMLKNLB != null) ? FAGMGGJEEDO.IDNADCNJIHG.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MEGDEMDPCHF Clone()
	{
		return new MEGDEMDPCHF(this);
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
				ALPNFPJAMKB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (GGDLGMLKNLB == null)
				{
					GGDLGMLKNLB = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(GGDLGMLKNLB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MEGDEMDPCHF);
	}
}
