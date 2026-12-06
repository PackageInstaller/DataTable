using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PGLCMBEFDHM : FNJFJGIKAEC, IMessage<PGLCMBEFDHM>, IMessage, IEquatable<PGLCMBEFDHM>, IDeepCloneable<PGLCMBEFDHM>
{
	private static readonly MessageParser<PGLCMBEFDHM> MMNJJHHIGGP = new MessageParser<PGLCMBEFDHM>(() => new PGLCMBEFDHM());

	public const int MINENHPEAEA = 1;

	private uint CBJCEKMGAIJ;

	public const int HJGAMILCFKD = 2;

	private uint PHKICILMGIO;

	public const int MHMPOCOOHHO = 3;

	private JPKBLHJDOAI FHFPJGEILEB;

	[DebuggerNonUserCode]
	public static MessageParser<PGLCMBEFDHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivitySigninBpMainReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NGLFBDAEJCB
	{
		get
		{
			return PHKICILMGIO;
		}
		set
		{
			PHKICILMGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GCDNAFAMKIJ
	{
		get
		{
			return FHFPJGEILEB;
		}
		set
		{
			FHFPJGEILEB = value;
		}
	}

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint BBHADLCJJBB => NGLFBDAEJCB;

	public JPKBLHJDOAI NALJFNAODLF => GCDNAFAMKIJ;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (NGLFBDAEJCB != 0)
		{
			num ^= NGLFBDAEJCB.GetHashCode();
		}
		if (FHFPJGEILEB != null)
		{
			num ^= GCDNAFAMKIJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGLCMBEFDHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.NGLFBDAEJCB != 0)
		{
			NGLFBDAEJCB = FAGMGGJEEDO.NGLFBDAEJCB;
		}
		if (FAGMGGJEEDO.FHFPJGEILEB != null)
		{
			if (FHFPJGEILEB == null)
			{
				FHFPJGEILEB = new JPKBLHJDOAI();
			}
			GCDNAFAMKIJ.MergeFrom(FAGMGGJEEDO.GCDNAFAMKIJ);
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
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NGLFBDAEJCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (FHFPJGEILEB == null)
				{
					FHFPJGEILEB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FHFPJGEILEB);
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
	public PGLCMBEFDHM Clone()
	{
		return new PGLCMBEFDHM(this);
	}

	[DebuggerNonUserCode]
	public PGLCMBEFDHM(PGLCMBEFDHM FAGMGGJEEDO)
		: this()
	{
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		PHKICILMGIO = FAGMGGJEEDO.PHKICILMGIO;
		GCDNAFAMKIJ = ((FAGMGGJEEDO.FHFPJGEILEB != null) ? FAGMGGJEEDO.GCDNAFAMKIJ.Clone() : null);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGLCMBEFDHM);
	}

	public override long GetID()
	{
		return HADLJHNHFNC;
	}

	[DebuggerNonUserCode]
	public bool Equals(PGLCMBEFDHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (NGLFBDAEJCB != FAGMGGJEEDO.NGLFBDAEJCB)
		{
			return false;
		}
		if (!object.Equals(GCDNAFAMKIJ, FAGMGGJEEDO.GCDNAFAMKIJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PGLCMBEFDHM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (NGLFBDAEJCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NGLFBDAEJCB);
		}
		if (FHFPJGEILEB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GCDNAFAMKIJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (NGLFBDAEJCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NGLFBDAEJCB);
		}
		if (FHFPJGEILEB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GCDNAFAMKIJ);
		}
	}
}
