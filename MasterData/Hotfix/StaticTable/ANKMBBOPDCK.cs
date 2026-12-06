using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANKMBBOPDCK : FNJFJGIKAEC, IMessage<ANKMBBOPDCK>, IMessage, IEquatable<ANKMBBOPDCK>, IDeepCloneable<ANKMBBOPDCK>
{
	private static readonly MessageParser<ANKMBBOPDCK> MMNJJHHIGGP = new MessageParser<ANKMBBOPDCK>(() => new ANKMBBOPDCK());

	public const int NPODHDAMNOI = 1;

	private uint HMIBAMICFIK;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ANKMBBOPDCK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AiChatSelfThemeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KMOADEHGHGO
	{
		get
		{
			return HMIBAMICFIK;
		}
		set
		{
			HMIBAMICFIK = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public ANKMBBOPDCK(ANKMBBOPDCK FAGMGGJEEDO)
		: this()
	{
		HMIBAMICFIK = FAGMGGJEEDO.HMIBAMICFIK;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(ANKMBBOPDCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KMOADEHGHGO != FAGMGGJEEDO.KMOADEHGHGO)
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
	public void MergeFrom(ANKMBBOPDCK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KMOADEHGHGO != 0)
			{
				KMOADEHGHGO = FAGMGGJEEDO.KMOADEHGHGO;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return KMOADEHGHGO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KMOADEHGHGO != 0)
		{
			num ^= KMOADEHGHGO.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ANKMBBOPDCK()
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
				KMOADEHGHGO = NJLELAOLJLP.ReadUInt32();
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
		if (KMOADEHGHGO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KMOADEHGHGO);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public ANKMBBOPDCK Clone()
	{
		return new ANKMBBOPDCK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANKMBBOPDCK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KMOADEHGHGO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMOADEHGHGO);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
