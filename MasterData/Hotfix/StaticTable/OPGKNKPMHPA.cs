using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OPGKNKPMHPA : FNJFJGIKAEC, IMessage<OPGKNKPMHPA>, IMessage, IEquatable<OPGKNKPMHPA>, IDeepCloneable<OPGKNKPMHPA>
{
	private static readonly MessageParser<OPGKNKPMHPA> MMNJJHHIGGP = new MessageParser<OPGKNKPMHPA>(() => new OPGKNKPMHPA());

	public const int JBEJHFCMLMN = 1;

	private long MJCDHJFGGIO;

	public const int FBHJFMPKFJI = 2;

	private BLFLAKICJKG LECGHCBBJJC;

	public const int GBDHDCOKKAH = 3;

	private uint HCOJDKJBFPP;

	public const int NMMBMDNEJHG = 4;

	private static readonly FieldCodec<long> FBAJOIIOPBD = FieldCodec.ForInt64(34u);

	private readonly RepeatedField<long> OKABJNFPEKH = new RepeatedField<long>();

	[DebuggerNonUserCode]
	public static MessageParser<OPGKNKPMHPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SkillEventConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public long MEGFONCMLPG
	{
		get
		{
			return MJCDHJFGGIO;
		}
		set
		{
			MJCDHJFGGIO = value;
		}
	}

	[DebuggerNonUserCode]
	public BLFLAKICJKG JJEIJPAPPME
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

	[DebuggerNonUserCode]
	public RepeatedField<long> EIHGPPLDFMM => OKABJNFPEKH;

	public long EBPECFDFKJL
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid field token*/;
		}
	}

	public BLFLAKICJKG ONGNCEJOLOF => JJEIJPAPPME;

	public uint EAHLKOBOILN => EGMMPPMFOHG;

	public RepeatedField<long> GEBKCEJDFGB => EIHGPPLDFMM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MEGFONCMLPG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(MEGFONCMLPG);
		}
		if (JJEIJPAPPME != BLFLAKICJKG.None)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)JJEIJPAPPME);
		}
		if (EGMMPPMFOHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
		}
		OKABJNFPEKH.WriteTo(PIDKCNDGKEF, FBAJOIIOPBD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MEGFONCMLPG != 0L)
		{
			num ^= MEGFONCMLPG.GetHashCode();
		}
		if (JJEIJPAPPME != BLFLAKICJKG.None)
		{
			num ^= JJEIJPAPPME.GetHashCode();
		}
		if (EGMMPPMFOHG != 0)
		{
			num ^= EGMMPPMFOHG.GetHashCode();
		}
		return num ^ OKABJNFPEKH.GetHashCode();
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
				MEGFONCMLPG = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				LECGHCBBJJC = (BLFLAKICJKG)NJLELAOLJLP.ReadEnum();
				break;
			case 24u:
				EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				OKABJNFPEKH.AddEntriesFrom(NJLELAOLJLP, FBAJOIIOPBD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OPGKNKPMHPA Clone()
	{
		return new OPGKNKPMHPA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(OPGKNKPMHPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MEGFONCMLPG != FAGMGGJEEDO.MEGFONCMLPG)
		{
			return false;
		}
		if (JJEIJPAPPME != FAGMGGJEEDO.JJEIJPAPPME)
		{
			return false;
		}
		if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
		{
			return false;
		}
		if (!OKABJNFPEKH.Equals(FAGMGGJEEDO.OKABJNFPEKH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OPGKNKPMHPA);
	}

	public override long GetID()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	[DebuggerNonUserCode]
	public OPGKNKPMHPA(OPGKNKPMHPA FAGMGGJEEDO)
		: this()
	{
		MJCDHJFGGIO = FAGMGGJEEDO.MJCDHJFGGIO;
		LECGHCBBJJC = FAGMGGJEEDO.LECGHCBBJJC;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
		OKABJNFPEKH = FAGMGGJEEDO.OKABJNFPEKH.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MEGFONCMLPG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MEGFONCMLPG);
		}
		if (JJEIJPAPPME != BLFLAKICJKG.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JJEIJPAPPME);
		}
		if (EGMMPPMFOHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
		}
		return num + OKABJNFPEKH.CalculateSize(FBAJOIIOPBD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OPGKNKPMHPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MEGFONCMLPG != 0L)
			{
				MEGFONCMLPG = FAGMGGJEEDO.MEGFONCMLPG;
			}
			if (FAGMGGJEEDO.JJEIJPAPPME != BLFLAKICJKG.None)
			{
				JJEIJPAPPME = FAGMGGJEEDO.JJEIJPAPPME;
			}
			if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
			{
				EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
			}
			OKABJNFPEKH.Add(FAGMGGJEEDO.OKABJNFPEKH);
		}
	}

	[DebuggerNonUserCode]
	public OPGKNKPMHPA()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
