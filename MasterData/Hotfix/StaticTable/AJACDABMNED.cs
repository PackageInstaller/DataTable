using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AJACDABMNED : FNJFJGIKAEC, IMessage<AJACDABMNED>, IMessage, IEquatable<AJACDABMNED>, IDeepCloneable<AJACDABMNED>
{
	private static readonly MessageParser<AJACDABMNED> MMNJJHHIGGP = new MessageParser<AJACDABMNED>(() => new AJACDABMNED());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int FBHJFMPKFJI = 2;

	private uint LECGHCBBJJC;

	public const int KNPLGCJIAMO = 3;

	private uint FNBDIEJNGMI;

	public const int GBDHDCOKKAH = 4;

	private uint HCOJDKJBFPP;

	[DebuggerNonUserCode]
	public static MessageParser<AJACDABMNED> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyEventIllustratedbookReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint JJEIJPAPPME
	{
		get
		{
			return LECGHCBBJJC;
		}
		set
		{
			LECGHCBBJJC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EGMMPPMFOHG
	{
		get
		{
			return HCOJDKJBFPP;
		}
		set
		{
			HCOJDKJBFPP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint ONGNCEJOLOF => JJEIJPAPPME;

	public uint DFIEAENAOEP => IDCDOBMGOKG;

	public uint EAHLKOBOILN => EGMMPPMFOHG;

	[DebuggerNonUserCode]
	public AJACDABMNED Clone()
	{
		return new AJACDABMNED(this);
	}

	[DebuggerNonUserCode]
	public AJACDABMNED(AJACDABMNED FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AJACDABMNED FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JJEIJPAPPME != 0)
			{
				JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
		}
	}

	[DebuggerNonUserCode]
	public AJACDABMNED()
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
		if (JJEIJPAPPME != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJEIJPAPPME);
		}
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJACDABMNED);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JJEIJPAPPME != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JJEIJPAPPME);
		}
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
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
				JJEIJPAPPME = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JJEIJPAPPME != 0)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(AJACDABMNED FAGMGGJEEDO)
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
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		return true;
	}
}
