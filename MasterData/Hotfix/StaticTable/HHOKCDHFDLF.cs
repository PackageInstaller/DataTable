using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HHOKCDHFDLF : FNJFJGIKAEC, IMessage<HHOKCDHFDLF>, IMessage, IEquatable<HHOKCDHFDLF>, IDeepCloneable<HHOKCDHFDLF>
{
	private static readonly MessageParser<HHOKCDHFDLF> MMNJJHHIGGP = new MessageParser<HHOKCDHFDLF>(() => new HHOKCDHFDLF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DLIDOPPJGDH = 2;

	private static readonly MapField<uint, uint>.Codec IMOGJPHFCAP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> HCBJODBMHIK = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HHOKCDHFDLF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsDropPlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public MapField<uint, uint> DDFILLABJKL => HCBJODBMHIK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> BLBAOLKJKLI => DDFILLABJKL;

	[DebuggerNonUserCode]
	public HHOKCDHFDLF Clone()
	{
		return new HHOKCDHFDLF(this);
	}

	[DebuggerNonUserCode]
	public HHOKCDHFDLF()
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
		return num + HCBJODBMHIK.CalculateSize(IMOGJPHFCAP);
	}

	[DebuggerNonUserCode]
	public HHOKCDHFDLF(HHOKCDHFDLF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHOKCDHFDLF);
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
				HCBJODBMHIK.AddEntriesFrom(NJLELAOLJLP, IMOGJPHFCAP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HHOKCDHFDLF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			HCBJODBMHIK.Add(FAGMGGJEEDO.HCBJODBMHIK);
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
		HCBJODBMHIK.WriteTo(PIDKCNDGKEF, IMOGJPHFCAP);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ DDFILLABJKL.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(HHOKCDHFDLF FAGMGGJEEDO)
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
		if (!DDFILLABJKL.Equals(FAGMGGJEEDO.DDFILLABJKL))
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
}
