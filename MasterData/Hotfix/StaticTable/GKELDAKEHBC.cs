using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKELDAKEHBC : FNJFJGIKAEC, IMessage<GKELDAKEHBC>, IMessage, IEquatable<GKELDAKEHBC>, IDeepCloneable<GKELDAKEHBC>
{
	private static readonly MessageParser<GKELDAKEHBC> MMNJJHHIGGP = new MessageParser<GKELDAKEHBC>(() => new GKELDAKEHBC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CLIIDJJAKMP = 2;

	private uint JKFIGMDPLAC;

	public const int KDNDIOKOEIB = 3;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GKELDAKEHBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventSevendayStepReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint KMGIDJIJBOL
	{
		get
		{
			return JKFIGMDPLAC;
		}
		set
		{
			JKFIGMDPLAC = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LJNINEJPMPH => KMGIDJIJBOL;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (KMGIDJIJBOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMGIDJIJBOL);
		}
		return num + CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public bool Equals(GKELDAKEHBC FAGMGGJEEDO)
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
		if (KMGIDJIJBOL != FAGMGGJEEDO.KMGIDJIJBOL)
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
				KMGIDJIJBOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GKELDAKEHBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KMGIDJIJBOL != 0)
			{
				KMGIDJIJBOL = FAGMGGJEEDO.KMGIDJIJBOL;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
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
		if (KMGIDJIJBOL != 0)
		{
			num ^= KMGIDJIJBOL.GetHashCode();
		}
		return num ^ NLDIEBOKMDP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public GKELDAKEHBC Clone()
	{
		return new GKELDAKEHBC(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KMGIDJIJBOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KMGIDJIJBOL);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKELDAKEHBC);
	}

	[DebuggerNonUserCode]
	public GKELDAKEHBC(GKELDAKEHBC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JKFIGMDPLAC = FAGMGGJEEDO.JKFIGMDPLAC;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
	}

	[DebuggerNonUserCode]
	public GKELDAKEHBC()
	{
	}
}
