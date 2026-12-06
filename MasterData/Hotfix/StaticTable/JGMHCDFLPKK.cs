using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JGMHCDFLPKK : FNJFJGIKAEC, IMessage<JGMHCDFLPKK>, IMessage, IEquatable<JGMHCDFLPKK>, IDeepCloneable<JGMHCDFLPKK>
{
	private static readonly MessageParser<JGMHCDFLPKK> MMNJJHHIGGP = new MessageParser<JGMHCDFLPKK>(() => new JGMHCDFLPKK());

	public const int OAMMKNCADJE = 1;

	private uint PGOGCPKLLBN;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JGMHCDFLPKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PolarityPromoteReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MMIHGADEBCP
	{
		get
		{
			return PGOGCPKLLBN;
		}
		set
		{
			PGOGCPKLLBN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public void MergeFrom(JGMHCDFLPKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MMIHGADEBCP != 0)
			{
				MMIHGADEBCP = FAGMGGJEEDO.MMIHGADEBCP;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MMIHGADEBCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMIHGADEBCP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return MMIHGADEBCP;
	}

	[DebuggerNonUserCode]
	public JGMHCDFLPKK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JGMHCDFLPKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MMIHGADEBCP != FAGMGGJEEDO.MMIHGADEBCP)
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
	public JGMHCDFLPKK(JGMHCDFLPKK FAGMGGJEEDO)
		: this()
	{
		PGOGCPKLLBN = FAGMGGJEEDO.PGOGCPKLLBN;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public JGMHCDFLPKK Clone()
	{
		return new JGMHCDFLPKK(this);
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
				MMIHGADEBCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MMIHGADEBCP != 0)
		{
			num ^= MMIHGADEBCP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGMHCDFLPKK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MMIHGADEBCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MMIHGADEBCP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
