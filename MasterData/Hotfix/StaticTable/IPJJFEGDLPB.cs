using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IPJJFEGDLPB : FNJFJGIKAEC, IMessage<IPJJFEGDLPB>, IMessage, IEquatable<IPJJFEGDLPB>, IDeepCloneable<IPJJFEGDLPB>
{
	private static readonly MessageParser<IPJJFEGDLPB> MMNJJHHIGGP = new MessageParser<IPJJFEGDLPB>(() => new IPJJFEGDLPB());

	public const int ONJGMMEEGML = 1;

	private uint AGBNJAKBEIP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<IPJJFEGDLPB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimSynthesisOrderReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MKBNKOMKGBK
	{
		get
		{
			return AGBNJAKBEIP;
		}
		set
		{
			AGBNJAKBEIP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IPJJFEGDLPB(IPJJFEGDLPB FAGMGGJEEDO)
		: this()
	{
		AGBNJAKBEIP = FAGMGGJEEDO.AGBNJAKBEIP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IPJJFEGDLPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MKBNKOMKGBK != 0)
			{
				MKBNKOMKGBK = FAGMGGJEEDO.MKBNKOMKGBK;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPJJFEGDLPB);
	}

	[DebuggerNonUserCode]
	public IPJJFEGDLPB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MKBNKOMKGBK != 0)
		{
			num ^= MKBNKOMKGBK.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MKBNKOMKGBK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKBNKOMKGBK);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public IPJJFEGDLPB Clone()
	{
		return new IPJJFEGDLPB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IPJJFEGDLPB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MKBNKOMKGBK != FAGMGGJEEDO.MKBNKOMKGBK)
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
				MKBNKOMKGBK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	public override long GetID()
	{
		return MKBNKOMKGBK;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MKBNKOMKGBK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MKBNKOMKGBK);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}
