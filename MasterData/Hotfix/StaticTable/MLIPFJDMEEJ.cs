using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLIPFJDMEEJ : FNJFJGIKAEC, IMessage<MLIPFJDMEEJ>, IMessage, IEquatable<MLIPFJDMEEJ>, IDeepCloneable<MLIPFJDMEEJ>
{
	private static readonly MessageParser<MLIPFJDMEEJ> MMNJJHHIGGP = new MessageParser<MLIPFJDMEEJ>(() => new MLIPFJDMEEJ());

	public const int FCPKHBCLEBL = 1;

	private uint OGCAINKGCKJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MLIPFJDMEEJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GameplayRegularReflection.Descriptor.MessageTypes.get_Item(2);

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

	public override long GetID()
	{
		return MOFHFDEKMEG;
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
	public bool Equals(MLIPFJDMEEJ FAGMGGJEEDO)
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
	public MLIPFJDMEEJ()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLIPFJDMEEJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLIPFJDMEEJ FAGMGGJEEDO)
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
	public MLIPFJDMEEJ Clone()
	{
		return new MLIPFJDMEEJ(this);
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
	public MLIPFJDMEEJ(MLIPFJDMEEJ FAGMGGJEEDO)
		: this()
	{
		OGCAINKGCKJ = FAGMGGJEEDO.OGCAINKGCKJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}
}
