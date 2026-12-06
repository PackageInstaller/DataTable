using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PAKLJOGNIHE : FNJFJGIKAEC, IMessage<PAKLJOGNIHE>, IMessage, IEquatable<PAKLJOGNIHE>, IDeepCloneable<PAKLJOGNIHE>
{
	private static readonly MessageParser<PAKLJOGNIHE> MMNJJHHIGGP = new MessageParser<PAKLJOGNIHE>(() => new PAKLJOGNIHE());

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int FAENCLEBACN = 2;

	private static readonly FieldCodec<uint> PAGHJICHJGA = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> KPPNOAFHBOJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<PAKLJOGNIHE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2PptReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> ICELPKPKICG => KPPNOAFHBOJ;

	public uint JCBIJCJMMHJ => PFINJNBFBFG;

	public RepeatedField<uint> HNDNHBDOJHO => ICELPKPKICG;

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
			case 16u:
			case 18u:
				KPPNOAFHBOJ.AddEntriesFrom(NJLELAOLJLP, PAGHJICHJGA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		KPPNOAFHBOJ.WriteTo(PIDKCNDGKEF, PAGHJICHJGA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		return num + KPPNOAFHBOJ.CalculateSize(PAGHJICHJGA);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PAKLJOGNIHE);
	}

	[DebuggerNonUserCode]
	public bool Equals(PAKLJOGNIHE FAGMGGJEEDO)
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
		if (!KPPNOAFHBOJ.Equals(FAGMGGJEEDO.KPPNOAFHBOJ))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return PFINJNBFBFG;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PAKLJOGNIHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PFINJNBFBFG != 0)
			{
				PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
			}
			KPPNOAFHBOJ.Add(FAGMGGJEEDO.KPPNOAFHBOJ);
		}
	}

	[DebuggerNonUserCode]
	public PAKLJOGNIHE Clone()
	{
		return new PAKLJOGNIHE(this);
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
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		return num ^ KPPNOAFHBOJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public PAKLJOGNIHE()
	{
	}

	[DebuggerNonUserCode]
	public PAKLJOGNIHE(PAKLJOGNIHE FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		KPPNOAFHBOJ = FAGMGGJEEDO.KPPNOAFHBOJ.Clone();
	}
}
