using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HLEKGEGNIKK : FNJFJGIKAEC, IMessage<HLEKGEGNIKK>, IMessage, IEquatable<HLEKGEGNIKK>, IDeepCloneable<HLEKGEGNIKK>
{
	private static readonly MessageParser<HLEKGEGNIKK> MMNJJHHIGGP = new MessageParser<HLEKGEGNIKK>(() => new HLEKGEGNIKK());

	public const int PJLMAJGEINJ = 1;

	private uint PBIALDGMPLL;

	public const int KFDMBOGKPAG = 2;

	private static readonly FieldCodec<uint> BCLEJGMBEBC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> FLBKMPHKMMK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HLEKGEGNIKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimNpcGroupReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMCOCAGDKGL
	{
		get
		{
			return PBIALDGMPLL;
		}
		set
		{
			PBIALDGMPLL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OCIDOHDCKOC => FLBKMPHKMMK;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMCOCAGDKGL != 0)
		{
			num ^= OMCOCAGDKGL.GetHashCode();
		}
		return num ^ FLBKMPHKMMK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMCOCAGDKGL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMCOCAGDKGL);
		}
		FLBKMPHKMMK.WriteTo(PIDKCNDGKEF, BCLEJGMBEBC);
	}

	[DebuggerNonUserCode]
	public HLEKGEGNIKK Clone()
	{
		return new HLEKGEGNIKK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HLEKGEGNIKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMCOCAGDKGL != FAGMGGJEEDO.OMCOCAGDKGL)
		{
			return false;
		}
		if (!FLBKMPHKMMK.Equals(FAGMGGJEEDO.FLBKMPHKMMK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HLEKGEGNIKK);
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
				OMCOCAGDKGL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				FLBKMPHKMMK.AddEntriesFrom(NJLELAOLJLP, BCLEJGMBEBC);
				break;
			}
		}
	}

	public override long GetID()
	{
		return OMCOCAGDKGL;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMCOCAGDKGL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMCOCAGDKGL);
		}
		return num + FLBKMPHKMMK.CalculateSize(BCLEJGMBEBC);
	}

	[DebuggerNonUserCode]
	public HLEKGEGNIKK()
	{
	}

	[DebuggerNonUserCode]
	public HLEKGEGNIKK(HLEKGEGNIKK FAGMGGJEEDO)
		: this()
	{
		PBIALDGMPLL = FAGMGGJEEDO.PBIALDGMPLL;
		FLBKMPHKMMK = FAGMGGJEEDO.FLBKMPHKMMK.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HLEKGEGNIKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMCOCAGDKGL != 0)
			{
				OMCOCAGDKGL = FAGMGGJEEDO.OMCOCAGDKGL;
			}
			FLBKMPHKMMK.Add(FAGMGGJEEDO.FLBKMPHKMMK);
		}
	}
}
