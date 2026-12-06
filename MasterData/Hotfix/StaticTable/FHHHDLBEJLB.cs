using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHHHDLBEJLB : FNJFJGIKAEC, IMessage<FHHHDLBEJLB>, IMessage, IEquatable<FHHHDLBEJLB>, IDeepCloneable<FHHHDLBEJLB>
{
	private static readonly MessageParser<FHHHDLBEJLB> MMNJJHHIGGP = new MessageParser<FHHHDLBEJLB>(() => new FHHHDLBEJLB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DPLHIGAKAIJ = 2;

	private static readonly FieldCodec<string> GNEGDJAIMEE = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> ABMKHNLCGMJ = new RepeatedField<string>();

	public const int JCIOAEIIEFD = 3;

	private static readonly FieldCodec<uint> BHMMOAICEDO = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> DNCKCCAMNGG = new RepeatedField<uint>();

	public const int NICDHGDHEMB = 4;

	private static readonly FieldCodec<uint> CLKGMENKNHH = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> DKNCILNIILM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FHHHDLBEJLB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneEnemyRandomReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<string> AOJCGGGEMHD => ABMKHNLCGMJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> MDCLOOEMMDH => DNCKCCAMNGG;

	[DebuggerNonUserCode]
	public RepeatedField<uint> IAGACIPGBOG => DKNCILNIILM;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<string> MGEDFABBEHE => AOJCGGGEMHD;

	public RepeatedField<uint> MMDFDGBPGMD => MDCLOOEMMDH;

	public RepeatedField<uint> HHMNMMHHNJI => IAGACIPGBOG;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += ABMKHNLCGMJ.CalculateSize(GNEGDJAIMEE);
		num += DNCKCCAMNGG.CalculateSize(BHMMOAICEDO);
		return num + DKNCILNIILM.CalculateSize(CLKGMENKNHH);
	}

	[DebuggerNonUserCode]
	public FHHHDLBEJLB(FHHHDLBEJLB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ABMKHNLCGMJ = FAGMGGJEEDO.ABMKHNLCGMJ.Clone();
		DNCKCCAMNGG = FAGMGGJEEDO.DNCKCCAMNGG.Clone();
		DKNCILNIILM = FAGMGGJEEDO.DKNCILNIILM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHHHDLBEJLB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			ABMKHNLCGMJ.Add(FAGMGGJEEDO.ABMKHNLCGMJ);
			DNCKCCAMNGG.Add(FAGMGGJEEDO.DNCKCCAMNGG);
			DKNCILNIILM.Add(FAGMGGJEEDO.DKNCILNIILM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHHHDLBEJLB);
	}

	[DebuggerNonUserCode]
	public FHHHDLBEJLB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		ABMKHNLCGMJ.WriteTo(PIDKCNDGKEF, GNEGDJAIMEE);
		DNCKCCAMNGG.WriteTo(PIDKCNDGKEF, BHMMOAICEDO);
		DKNCILNIILM.WriteTo(PIDKCNDGKEF, CLKGMENKNHH);
	}

	[DebuggerNonUserCode]
	public FHHHDLBEJLB Clone()
	{
		return new FHHHDLBEJLB(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(FHHHDLBEJLB FAGMGGJEEDO)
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
		if (!ABMKHNLCGMJ.Equals(FAGMGGJEEDO.ABMKHNLCGMJ))
		{
			return false;
		}
		if (!DNCKCCAMNGG.Equals(FAGMGGJEEDO.DNCKCCAMNGG))
		{
			return false;
		}
		if (!DKNCILNIILM.Equals(FAGMGGJEEDO.DKNCILNIILM))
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
			case 18u:
				ABMKHNLCGMJ.AddEntriesFrom(NJLELAOLJLP, GNEGDJAIMEE);
				break;
			case 24u:
			case 26u:
				DNCKCCAMNGG.AddEntriesFrom(NJLELAOLJLP, BHMMOAICEDO);
				break;
			case 32u:
			case 34u:
				DKNCILNIILM.AddEntriesFrom(NJLELAOLJLP, CLKGMENKNHH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= ABMKHNLCGMJ.GetHashCode();
		num ^= DNCKCCAMNGG.GetHashCode();
		return num ^ DKNCILNIILM.GetHashCode();
	}
}
