using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BLMKKJIPPGI : FNJFJGIKAEC, IMessage<BLMKKJIPPGI>, IMessage, IEquatable<BLMKKJIPPGI>, IDeepCloneable<BLMKKJIPPGI>
{
	private static readonly MessageParser<BLMKKJIPPGI> MMNJJHHIGGP = new MessageParser<BLMKKJIPPGI>(() => new BLMKKJIPPGI());

	public const int IODOHNLLMJJ = 1;

	private uint CKDLMJBJKHC;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BLMKKJIPPGI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivityNavigationReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GAGKJCMBJHJ
	{
		get
		{
			return CKDLMJBJKHC;
		}
		set
		{
			CKDLMJBJKHC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	public override long GetID()
	{
		return GAGKJCMBJHJ;
	}

	[DebuggerNonUserCode]
	public bool Equals(BLMKKJIPPGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GAGKJCMBJHJ != FAGMGGJEEDO.GAGKJCMBJHJ)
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
	public BLMKKJIPPGI Clone()
	{
		return new BLMKKJIPPGI(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLMKKJIPPGI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GAGKJCMBJHJ != 0)
			{
				GAGKJCMBJHJ = FAGMGGJEEDO.GAGKJCMBJHJ;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GAGKJCMBJHJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GAGKJCMBJHJ);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				GAGKJCMBJHJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BLMKKJIPPGI(BLMKKJIPPGI FAGMGGJEEDO)
		: this()
	{
		CKDLMJBJKHC = FAGMGGJEEDO.CKDLMJBJKHC;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public BLMKKJIPPGI()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GAGKJCMBJHJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAGKJCMBJHJ);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GAGKJCMBJHJ != 0)
		{
			num ^= GAGKJCMBJHJ.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLMKKJIPPGI);
	}
}
