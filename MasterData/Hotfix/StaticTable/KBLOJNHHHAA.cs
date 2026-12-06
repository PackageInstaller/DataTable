using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KBLOJNHHHAA : FNJFJGIKAEC, IMessage<KBLOJNHHHAA>, IMessage, IEquatable<KBLOJNHHHAA>, IDeepCloneable<KBLOJNHHHAA>
{
	private static readonly MessageParser<KBLOJNHHHAA> MMNJJHHIGGP = new MessageParser<KBLOJNHHHAA>(() => new KBLOJNHHHAA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PFKOAJOBEFA = 2;

	private uint CLBLCAINLEE;

	public const int DJIDGFGNACF = 3;

	private static readonly FieldCodec<uint> HIFEDCFOIJN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HCPPILBGDDJ = new RepeatedField<uint>();

	public const int JCPFIHABGJF = 4;

	private uint EBCFFIJJPBG;

	[DebuggerNonUserCode]
	public static MessageParser<KBLOJNHHHAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityPointPlanReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint ONFNMGJKICG
	{
		get
		{
			return CLBLCAINLEE;
		}
		set
		{
			CLBLCAINLEE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> ELNIOHOHMIF => HCPPILBGDDJ;

	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JFDKJNOIIAE => ONFNMGJKICG;

	public RepeatedField<uint> OMMPJDBOIBF => ELNIOHOHMIF;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ONFNMGJKICG != 0)
		{
			num ^= ONFNMGJKICG.GetHashCode();
		}
		num ^= HCPPILBGDDJ.GetHashCode();
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ONFNMGJKICG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONFNMGJKICG);
		}
		num += HCPPILBGDDJ.CalculateSize(HIFEDCFOIJN);
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KBLOJNHHHAA FAGMGGJEEDO)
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
		if (ONFNMGJKICG != FAGMGGJEEDO.ONFNMGJKICG)
		{
			return false;
		}
		if (!HCPPILBGDDJ.Equals(FAGMGGJEEDO.HCPPILBGDDJ))
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KBLOJNHHHAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ONFNMGJKICG != 0)
			{
				ONFNMGJKICG = FAGMGGJEEDO.ONFNMGJKICG;
			}
			HCPPILBGDDJ.Add(FAGMGGJEEDO.HCPPILBGDDJ);
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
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
		if (ONFNMGJKICG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ONFNMGJKICG);
		}
		HCPPILBGDDJ.WriteTo(PIDKCNDGKEF, HIFEDCFOIJN);
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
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
				ONFNMGJKICG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				HCPPILBGDDJ.AddEntriesFrom(NJLELAOLJLP, HIFEDCFOIJN);
				break;
			case 32u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KBLOJNHHHAA Clone()
	{
		return new KBLOJNHHHAA(this);
	}

	[DebuggerNonUserCode]
	public KBLOJNHHHAA()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBLOJNHHHAA);
	}

	[DebuggerNonUserCode]
	public KBLOJNHHHAA(KBLOJNHHHAA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CLBLCAINLEE = FAGMGGJEEDO.CLBLCAINLEE;
		HCPPILBGDDJ = FAGMGGJEEDO.HCPPILBGDDJ.Clone();
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
	}
}
