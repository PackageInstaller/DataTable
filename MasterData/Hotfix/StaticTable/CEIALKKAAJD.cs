using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CEIALKKAAJD : FNJFJGIKAEC, IMessage<CEIALKKAAJD>, IMessage, IEquatable<CEIALKKAAJD>, IDeepCloneable<CEIALKKAAJD>
{
	private static readonly MessageParser<CEIALKKAAJD> MMNJJHHIGGP = new MessageParser<CEIALKKAAJD>(() => new CEIALKKAAJD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CAPHNECNMFL = 2;

	private uint NALAPEHBBNJ;

	public const int EADOPNCFJII = 3;

	private uint FCOCOIPANMA;

	public const int DOBONPOHPKE = 4;

	private long OLGEKMIJDJJ;

	[DebuggerNonUserCode]
	public static MessageParser<CEIALKKAAJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlanFunctionsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJFDOJOFELG
	{
		get
		{
			return NALAPEHBBNJ;
		}
		set
		{
			NALAPEHBBNJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LNJFNFJHPJH
	{
		get
		{
			return FCOCOIPANMA;
		}
		set
		{
			FCOCOIPANMA = value;
		}
	}

	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HLIPHBIPNJE => BJFDOJOFELG;

	public uint BIOFALBEGEH => LNJFNFJHPJH;

	public long ACFFDNHHDGH => OLFFCCHBKAN;

	[DebuggerNonUserCode]
	public void MergeFrom(CEIALKKAAJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJFDOJOFELG != 0)
			{
				BJFDOJOFELG = FAGMGGJEEDO.BJFDOJOFELG;
			}
			if (FAGMGGJEEDO.LNJFNFJHPJH != 0)
			{
				LNJFNFJHPJH = FAGMGGJEEDO.LNJFNFJHPJH;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CEIALKKAAJD FAGMGGJEEDO)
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
		if (BJFDOJOFELG != FAGMGGJEEDO.BJFDOJOFELG)
		{
			return false;
		}
		if (LNJFNFJHPJH != FAGMGGJEEDO.LNJFNFJHPJH)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJFDOJOFELG != 0)
		{
			num ^= BJFDOJOFELG.GetHashCode();
		}
		if (LNJFNFJHPJH != 0)
		{
			num ^= LNJFNFJHPJH.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CEIALKKAAJD Clone()
	{
		return new CEIALKKAAJD(this);
	}

	[DebuggerNonUserCode]
	public CEIALKKAAJD()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEIALKKAAJD);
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
				BJFDOJOFELG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LNJFNFJHPJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			}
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
		if (BJFDOJOFELG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJFDOJOFELG);
		}
		if (LNJFNFJHPJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LNJFNFJHPJH);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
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
		if (BJFDOJOFELG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJFDOJOFELG);
		}
		if (LNJFNFJHPJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LNJFNFJHPJH);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CEIALKKAAJD(CEIALKKAAJD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NALAPEHBBNJ = FAGMGGJEEDO.NALAPEHBBNJ;
		FCOCOIPANMA = FAGMGGJEEDO.FCOCOIPANMA;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
