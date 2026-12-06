using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KODKOLEOMML : FNJFJGIKAEC, IMessage<KODKOLEOMML>, IMessage, IEquatable<KODKOLEOMML>, IDeepCloneable<KODKOLEOMML>
{
	private static readonly MessageParser<KODKOLEOMML> MMNJJHHIGGP = new MessageParser<KODKOLEOMML>(() => new KODKOLEOMML());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GBDHDCOKKAH = 2;

	private static readonly FieldCodec<uint> CMMLOBIHGJI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HCOJDKJBFPP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KODKOLEOMML> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzEventGroupsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> EGMMPPMFOHG => HCOJDKJBFPP;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> EAHLKOBOILN => EGMMPPMFOHG;

	[DebuggerNonUserCode]
	public bool Equals(KODKOLEOMML FAGMGGJEEDO)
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
		if (!HCOJDKJBFPP.Equals(FAGMGGJEEDO.HCOJDKJBFPP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KODKOLEOMML Clone()
	{
		return new KODKOLEOMML(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KODKOLEOMML);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		HCOJDKJBFPP.WriteTo(PIDKCNDGKEF, CMMLOBIHGJI);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 18u:
				HCOJDKJBFPP.AddEntriesFrom(NJLELAOLJLP, CMMLOBIHGJI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KODKOLEOMML(KODKOLEOMML FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ HCOJDKJBFPP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + HCOJDKJBFPP.CalculateSize(CMMLOBIHGJI);
	}

	[DebuggerNonUserCode]
	public KODKOLEOMML()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KODKOLEOMML FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			HCOJDKJBFPP.Add(FAGMGGJEEDO.HCOJDKJBFPP);
		}
	}
}
