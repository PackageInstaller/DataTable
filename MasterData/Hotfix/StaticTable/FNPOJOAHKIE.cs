using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FNPOJOAHKIE : FNJFJGIKAEC, IMessage<FNPOJOAHKIE>, IMessage, IEquatable<FNPOJOAHKIE>, IDeepCloneable<FNPOJOAHKIE>
{
	private static readonly MessageParser<FNPOJOAHKIE> MMNJJHHIGGP = new MessageParser<FNPOJOAHKIE>(() => new FNPOJOAHKIE());

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int HGDPAEDOMCG = 2;

	private static readonly MapField<uint, int>.Codec GCENLMMAANC = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 18u);

	private readonly MapField<uint, int> NPLJLMHKGDE = new MapField<uint, int>();

	[DebuggerNonUserCode]
	public static MessageParser<FNPOJOAHKIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRewardPlanReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> OIHOGHDOJED => NPLJLMHKGDE;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public MapField<uint, int> HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		return num ^ OIHOGHDOJED.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return PFINJNBFBFG;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		NPLJLMHKGDE.WriteTo(PIDKCNDGKEF, GCENLMMAANC);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FNPOJOAHKIE);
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
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NPLJLMHKGDE.AddEntriesFrom(NJLELAOLJLP, GCENLMMAANC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FNPOJOAHKIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (!OIHOGHDOJED.Equals(FAGMGGJEEDO.OIHOGHDOJED))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FNPOJOAHKIE(FNPOJOAHKIE FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE.Clone();
	}

	[DebuggerNonUserCode]
	public FNPOJOAHKIE Clone()
	{
		return new FNPOJOAHKIE(this);
	}

	[DebuggerNonUserCode]
	public FNPOJOAHKIE()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		return num + NPLJLMHKGDE.CalculateSize(GCENLMMAANC);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FNPOJOAHKIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			NPLJLMHKGDE.Add(FAGMGGJEEDO.NPLJLMHKGDE);
		}
	}
}
