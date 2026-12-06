using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LLHDMCPOHCO : FNJFJGIKAEC, IMessage<LLHDMCPOHCO>, IMessage, IEquatable<LLHDMCPOHCO>, IDeepCloneable<LLHDMCPOHCO>
{
	private static readonly MessageParser<LLHDMCPOHCO> MMNJJHHIGGP = new MessageParser<LLHDMCPOHCO>(() => new LLHDMCPOHCO());

	public const int JPKHNJDDFIF = 1;

	private uint AKHGFEKJFDE;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LLHDMCPOHCO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CommandBgmReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EOODMNGPLBG
	{
		get
		{
			return AKHGFEKJFDE;
		}
		set
		{
			AKHGFEKJFDE = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	public override long GetID()
	{
		return EOODMNGPLBG;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLHDMCPOHCO);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LLHDMCPOHCO(LLHDMCPOHCO FAGMGGJEEDO)
		: this()
	{
		AKHGFEKJFDE = FAGMGGJEEDO.AKHGFEKJFDE;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public LLHDMCPOHCO Clone()
	{
		return new LLHDMCPOHCO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EOODMNGPLBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EOODMNGPLBG);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLHDMCPOHCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EOODMNGPLBG != 0)
			{
				EOODMNGPLBG = FAGMGGJEEDO.EOODMNGPLBG;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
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
				EOODMNGPLBG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EOODMNGPLBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EOODMNGPLBG);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LLHDMCPOHCO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LLHDMCPOHCO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EOODMNGPLBG != FAGMGGJEEDO.EOODMNGPLBG)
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
		if (EOODMNGPLBG != 0)
		{
			num ^= EOODMNGPLBG.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}
}
