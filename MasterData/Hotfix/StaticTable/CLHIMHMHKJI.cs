using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CLHIMHMHKJI : FNJFJGIKAEC, IMessage<CLHIMHMHKJI>, IMessage, IEquatable<CLHIMHMHKJI>, IDeepCloneable<CLHIMHMHKJI>
{
	private static readonly MessageParser<CLHIMHMHKJI> MMNJJHHIGGP = new MessageParser<CLHIMHMHKJI>(() => new CLHIMHMHKJI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KHLLKGABKOE = 2;

	private uint DCAHDIFBIOI;

	public const int HCLGJPJCMBE = 3;

	private uint GCAEJBDLKCB;

	public const int HOHNPMEEPCI = 4;

	private uint LLHICHBEACF;

	public const int HNPGJLBJCIO = 5;

	private uint FDFLNENFINM;

	[DebuggerNonUserCode]
	public static MessageParser<CLHIMHMHKJI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2ShopReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLFJFHKMJDB
	{
		get
		{
			return DCAHDIFBIOI;
		}
		set
		{
			DCAHDIFBIOI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GMMGCJNJEAI
	{
		get
		{
			return GCAEJBDLKCB;
		}
		set
		{
			GCAEJBDLKCB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PAFCOOAMNJC
	{
		get
		{
			return LLHICHBEACF;
		}
		set
		{
			LLHICHBEACF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FDGIKCFGPLB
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

	public uint HEBFFNLBPHH => NLFJFHKMJDB;

	public uint JNJCFCEBIPA => GMMGCJNJEAI;

	public uint KFCIDDNGOFM => PAFCOOAMNJC;

	public uint LJIKGLFJAPD => FDGIKCFGPLB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLFJFHKMJDB != 0)
		{
			num ^= NLFJFHKMJDB.GetHashCode();
		}
		if (GMMGCJNJEAI != 0)
		{
			num ^= GMMGCJNJEAI.GetHashCode();
		}
		if (PAFCOOAMNJC != 0)
		{
			num ^= PAFCOOAMNJC.GetHashCode();
		}
		if (FDGIKCFGPLB != 0)
		{
			num ^= FDGIKCFGPLB.GetHashCode();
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
		if (NLFJFHKMJDB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLFJFHKMJDB);
		}
		if (GMMGCJNJEAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GMMGCJNJEAI);
		}
		if (PAFCOOAMNJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
		}
		if (FDGIKCFGPLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FDGIKCFGPLB);
		}
	}

	[DebuggerNonUserCode]
	public CLHIMHMHKJI()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CLHIMHMHKJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLFJFHKMJDB != 0)
			{
				NLFJFHKMJDB = FAGMGGJEEDO.NLFJFHKMJDB;
			}
			if (FAGMGGJEEDO.GMMGCJNJEAI != 0)
			{
				GMMGCJNJEAI = FAGMGGJEEDO.GMMGCJNJEAI;
			}
			if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
			{
				PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
			}
			if (FAGMGGJEEDO.FDGIKCFGPLB != 0)
			{
				FDGIKCFGPLB = FAGMGGJEEDO.FDGIKCFGPLB;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CLHIMHMHKJI Clone()
	{
		return new CLHIMHMHKJI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLFJFHKMJDB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLFJFHKMJDB);
		}
		if (GMMGCJNJEAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GMMGCJNJEAI);
		}
		if (PAFCOOAMNJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
		}
		if (FDGIKCFGPLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FDGIKCFGPLB);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CLHIMHMHKJI(CLHIMHMHKJI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DCAHDIFBIOI = FAGMGGJEEDO.DCAHDIFBIOI;
		GCAEJBDLKCB = FAGMGGJEEDO.GCAEJBDLKCB;
		LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
		FDFLNENFINM = FAGMGGJEEDO.FDFLNENFINM;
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
				NLFJFHKMJDB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GMMGCJNJEAI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FDGIKCFGPLB = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
		return Equals(FAGMGGJEEDO as CLHIMHMHKJI);
	}

	[DebuggerNonUserCode]
	public bool Equals(CLHIMHMHKJI FAGMGGJEEDO)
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
		if (NLFJFHKMJDB != FAGMGGJEEDO.NLFJFHKMJDB)
		{
			return false;
		}
		if (GMMGCJNJEAI != FAGMGGJEEDO.GMMGCJNJEAI)
		{
			return false;
		}
		if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
		{
			return false;
		}
		if (FDGIKCFGPLB != FAGMGGJEEDO.FDGIKCFGPLB)
		{
			return false;
		}
		return true;
	}
}
