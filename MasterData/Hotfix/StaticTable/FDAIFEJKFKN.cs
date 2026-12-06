using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FDAIFEJKFKN : FNJFJGIKAEC, IMessage<FDAIFEJKFKN>, IMessage, IEquatable<FDAIFEJKFKN>, IDeepCloneable<FDAIFEJKFKN>
{
	private static readonly MessageParser<FDAIFEJKFKN> MMNJJHHIGGP = new MessageParser<FDAIFEJKFKN>(() => new FDAIFEJKFKN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LKMFBFFEDAK = 2;

	private uint JIBLHLBHOCC;

	public const int EHNAKONEFOC = 3;

	private uint OKPBJOFNPLG;

	public const int KDNDIOKOEIB = 4;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FDAIFEJKFKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsExplorationRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OMLLHNECHED
	{
		get
		{
			return OKPBJOFNPLG;
		}
		set
		{
			OKPBJOFNPLG = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKLDKDNDKIP => GICFPAGICGE;

	public uint IFBNBJDBGCH => OMLLHNECHED;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		return num + CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		return num ^ NLDIEBOKMDP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDAIFEJKFKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.OMLLHNECHED != 0)
			{
				OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		}
	}

	[DebuggerNonUserCode]
	public FDAIFEJKFKN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FDAIFEJKFKN Clone()
	{
		return new FDAIFEJKFKN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FDAIFEJKFKN FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDAIFEJKFKN);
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FDAIFEJKFKN(FDAIFEJKFKN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
	}
}
