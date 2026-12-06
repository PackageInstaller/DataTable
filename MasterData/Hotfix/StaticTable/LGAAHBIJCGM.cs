using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LGAAHBIJCGM : FNJFJGIKAEC, IMessage<LGAAHBIJCGM>, IMessage, IEquatable<LGAAHBIJCGM>, IDeepCloneable<LGAAHBIJCGM>
{
	private static readonly MessageParser<LGAAHBIJCGM> MMNJJHHIGGP = new MessageParser<LGAAHBIJCGM>(() => new LGAAHBIJCGM());

	public const int MCCANMHPFKO = 1;

	private uint AIMBCENHGIM;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LGAAHBIJCGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PuzzleDialogueReflection.Descriptor.MessageTypes.get_Item(2);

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
		return Equals(FAGMGGJEEDO as LGAAHBIJCGM);
	}

	[DebuggerNonUserCode]
	public LGAAHBIJCGM Clone()
	{
		return new LGAAHBIJCGM(this);
	}

	[DebuggerNonUserCode]
	public LGAAHBIJCGM(LGAAHBIJCGM FAGMGGJEEDO)
		: this()
	{
		AIMBCENHGIM = FAGMGGJEEDO.AIMBCENHGIM;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
	public void MergeFrom(LGAAHBIJCGM FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public LGAAHBIJCGM()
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
				EINMCPJCGFG = NJLELAOLJLP.ReadUInt32();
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
		return EINMCPJCGFG;
	}

	[DebuggerNonUserCode]
	public bool Equals(LGAAHBIJCGM FAGMGGJEEDO)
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
}
