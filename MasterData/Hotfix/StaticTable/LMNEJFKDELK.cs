using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LMNEJFKDELK : FNJFJGIKAEC, IMessage<LMNEJFKDELK>, IMessage, IEquatable<LMNEJFKDELK>, IDeepCloneable<LMNEJFKDELK>
{
	private static readonly MessageParser<LMNEJFKDELK> MMNJJHHIGGP = new MessageParser<LMNEJFKDELK>(() => new LMNEJFKDELK());

	public const int MCCANMHPFKO = 1;

	private uint AIMBCENHGIM;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LMNEJFKDELK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleQuestionReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EINMCPJCGFG
	{
		get
		{
			return AIMBCENHGIM;
		}
		set
		{
			AIMBCENHGIM = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	public override long GetID()
	{
		return EINMCPJCGFG;
	}

	[DebuggerNonUserCode]
	public LMNEJFKDELK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EINMCPJCGFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EINMCPJCGFG);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LMNEJFKDELK(LMNEJFKDELK FAGMGGJEEDO)
		: this()
	{
		AIMBCENHGIM = FAGMGGJEEDO.AIMBCENHGIM;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				EINMCPJCGFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(LMNEJFKDELK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EINMCPJCGFG != FAGMGGJEEDO.EINMCPJCGFG)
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
	public override int GetHashCode()
	{
		int num = 1;
		if (EINMCPJCGFG != 0)
		{
			num ^= EINMCPJCGFG.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LMNEJFKDELK Clone()
	{
		return new LMNEJFKDELK(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EINMCPJCGFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EINMCPJCGFG);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LMNEJFKDELK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LMNEJFKDELK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EINMCPJCGFG != 0)
			{
				EINMCPJCGFG = FAGMGGJEEDO.EINMCPJCGFG;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
