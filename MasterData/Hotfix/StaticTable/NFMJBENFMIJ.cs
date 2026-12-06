using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NFMJBENFMIJ : FNJFJGIKAEC, IMessage<NFMJBENFMIJ>, IMessage, IEquatable<NFMJBENFMIJ>, IDeepCloneable<NFMJBENFMIJ>
{
	private static readonly MessageParser<NFMJBENFMIJ> MMNJJHHIGGP = new MessageParser<NFMJBENFMIJ>(() => new NFMJBENFMIJ());

	public const int FCPKHBCLEBL = 1;

	private uint OGCAINKGCKJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<NFMJBENFMIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AppearanceLobbyReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MOFHFDEKMEG
	{
		get
		{
			return OGCAINKGCKJ;
		}
		set
		{
			OGCAINKGCKJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOFHFDEKMEG != 0)
		{
			num ^= MOFHFDEKMEG.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MOFHFDEKMEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOFHFDEKMEG);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFMJBENFMIJ);
	}

	[DebuggerNonUserCode]
	public NFMJBENFMIJ(NFMJBENFMIJ FAGMGGJEEDO)
		: this()
	{
		OGCAINKGCKJ = FAGMGGJEEDO.OGCAINKGCKJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public NFMJBENFMIJ()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NFMJBENFMIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOFHFDEKMEG != FAGMGGJEEDO.MOFHFDEKMEG)
		{
			return false;
		}
		if (!NAJBBPEDLOM.Equals(FAGMGGJEEDO.NAJBBPEDLOM))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return MOFHFDEKMEG;
	}

	[DebuggerNonUserCode]
	public NFMJBENFMIJ Clone()
	{
		return new NFMJBENFMIJ(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MOFHFDEKMEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MOFHFDEKMEG);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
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
				MOFHFDEKMEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NFMJBENFMIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MOFHFDEKMEG != 0)
			{
				MOFHFDEKMEG = FAGMGGJEEDO.MOFHFDEKMEG;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
