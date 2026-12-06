using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DKJDDJAKLLF : FNJFJGIKAEC, IMessage<DKJDDJAKLLF>, IMessage, IEquatable<DKJDDJAKLLF>, IDeepCloneable<DKJDDJAKLLF>
{
	private static readonly MessageParser<DKJDDJAKLLF> MMNJJHHIGGP = new MessageParser<DKJDDJAKLLF>(() => new DKJDDJAKLLF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HNPGJLBJCIO = 2;

	private JHCFGJPMEPJ FDFLNENFINM;

	[DebuggerNonUserCode]
	public static MessageParser<DKJDDJAKLLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerNumPriceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JHCFGJPMEPJ FDGIKCFGPLB
	{
		get
		{
			return FDFLNENFINM;
		}
		set
		{
			FDFLNENFINM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JHCFGJPMEPJ LJIKGLFJAPD => FDGIKCFGPLB;

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
			case 18u:
				if (FDFLNENFINM == null)
				{
					FDFLNENFINM = new JHCFGJPMEPJ();
				}
				NJLELAOLJLP.ReadMessage(FDFLNENFINM);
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
		if (FDFLNENFINM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FDGIKCFGPLB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DKJDDJAKLLF FAGMGGJEEDO)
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
		if (!object.Equals(FDGIKCFGPLB, FAGMGGJEEDO.FDGIKCFGPLB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DKJDDJAKLLF(DKJDDJAKLLF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FDGIKCFGPLB = ((FAGMGGJEEDO.FDFLNENFINM != null) ? FAGMGGJEEDO.FDGIKCFGPLB.Clone() : null);
	}

	[DebuggerNonUserCode]
	public DKJDDJAKLLF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FDFLNENFINM != null)
		{
			num ^= FDGIKCFGPLB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DKJDDJAKLLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.FDFLNENFINM != null)
		{
			if (FDFLNENFINM == null)
			{
				FDFLNENFINM = new JHCFGJPMEPJ();
			}
			FDGIKCFGPLB.MergeFrom(FAGMGGJEEDO.FDGIKCFGPLB);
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
		if (FDFLNENFINM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FDGIKCFGPLB);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DKJDDJAKLLF Clone()
	{
		return new DKJDDJAKLLF(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKJDDJAKLLF);
	}
}
