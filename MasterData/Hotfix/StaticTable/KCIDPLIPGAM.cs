using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KCIDPLIPGAM : FNJFJGIKAEC, IMessage<KCIDPLIPGAM>, IMessage, IEquatable<KCIDPLIPGAM>, IDeepCloneable<KCIDPLIPGAM>
{
	private static readonly MessageParser<KCIDPLIPGAM> MMNJJHHIGGP = new MessageParser<KCIDPLIPGAM>(() => new KCIDPLIPGAM());

	public const int LLHCMCJBDAI = 1;

	private uint MBPBDKIDDMM;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KCIDPLIPGAM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsAttributeUnitTypeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint PBEHCJPOHJD
	{
		get
		{
			return MBPBDKIDDMM;
		}
		set
		{
			MBPBDKIDDMM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PBEHCJPOHJD != 0)
		{
			num ^= PBEHCJPOHJD.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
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
				PBEHCJPOHJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (PBEHCJPOHJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PBEHCJPOHJD);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public KCIDPLIPGAM(KCIDPLIPGAM FAGMGGJEEDO)
		: this()
	{
		MBPBDKIDDMM = FAGMGGJEEDO.MBPBDKIDDMM;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	public override long GetID()
	{
		return PBEHCJPOHJD;
	}

	[DebuggerNonUserCode]
	public bool Equals(KCIDPLIPGAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PBEHCJPOHJD != FAGMGGJEEDO.PBEHCJPOHJD)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KCIDPLIPGAM Clone()
	{
		return new KCIDPLIPGAM(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PBEHCJPOHJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PBEHCJPOHJD);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCIDPLIPGAM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCIDPLIPGAM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PBEHCJPOHJD != 0)
			{
				PBEHCJPOHJD = FAGMGGJEEDO.PBEHCJPOHJD;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public KCIDPLIPGAM()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
