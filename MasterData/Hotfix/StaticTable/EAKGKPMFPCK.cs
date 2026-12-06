using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EAKGKPMFPCK : FNJFJGIKAEC, IMessage<EAKGKPMFPCK>, IMessage, IEquatable<EAKGKPMFPCK>, IDeepCloneable<EAKGKPMFPCK>
{
	private static readonly MessageParser<EAKGKPMFPCK> MMNJJHHIGGP = new MessageParser<EAKGKPMFPCK>(() => new EAKGKPMFPCK());

	public const int JEKEJCIANDO = 1;

	private uint OAJNJNIDBED;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<EAKGKPMFPCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsRepairReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FAGFEHFBEBN
	{
		get
		{
			return OAJNJNIDBED;
		}
		set
		{
			OAJNJNIDBED = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public EAKGKPMFPCK(EAKGKPMFPCK FAGMGGJEEDO)
		: this()
	{
		OAJNJNIDBED = FAGMGGJEEDO.OAJNJNIDBED;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FAGFEHFBEBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAGFEHFBEBN);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public EAKGKPMFPCK()
	{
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
				FAGFEHFBEBN = NJLELAOLJLP.ReadUInt32();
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
	public EAKGKPMFPCK Clone()
	{
		return new EAKGKPMFPCK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FAGFEHFBEBN != 0)
		{
			num ^= FAGFEHFBEBN.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EAKGKPMFPCK);
	}

	[DebuggerNonUserCode]
	public bool Equals(EAKGKPMFPCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FAGFEHFBEBN != FAGMGGJEEDO.FAGFEHFBEBN)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FAGFEHFBEBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FAGFEHFBEBN);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EAKGKPMFPCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FAGFEHFBEBN != 0)
			{
				FAGFEHFBEBN = FAGMGGJEEDO.FAGFEHFBEBN;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	public override long GetID()
	{
		return FAGFEHFBEBN;
	}
}
