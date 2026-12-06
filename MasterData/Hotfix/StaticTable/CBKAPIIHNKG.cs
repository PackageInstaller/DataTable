using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CBKAPIIHNKG : FNJFJGIKAEC, IMessage<CBKAPIIHNKG>, IMessage, IEquatable<CBKAPIIHNKG>, IDeepCloneable<CBKAPIIHNKG>
{
	private static readonly MessageParser<CBKAPIIHNKG> MMNJJHHIGGP = new MessageParser<CBKAPIIHNKG>(() => new CBKAPIIHNKG());

	public const int NGHDIKCFPBL = 1;

	private uint GEHMFOFHNEJ;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CBKAPIIHNKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarPhaseReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BLFOMAOJMAP
	{
		get
		{
			return GEHMFOFHNEJ;
		}
		set
		{
			GEHMFOFHNEJ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public CBKAPIIHNKG Clone()
	{
		return new CBKAPIIHNKG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CBKAPIIHNKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BLFOMAOJMAP != 0)
			{
				BLFOMAOJMAP = FAGMGGJEEDO.BLFOMAOJMAP;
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
				BLFOMAOJMAP = NJLELAOLJLP.ReadUInt32();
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
	public CBKAPIIHNKG(CBKAPIIHNKG FAGMGGJEEDO)
		: this()
	{
		GEHMFOFHNEJ = FAGMGGJEEDO.GEHMFOFHNEJ;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(CBKAPIIHNKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BLFOMAOJMAP != FAGMGGJEEDO.BLFOMAOJMAP)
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
		if (BLFOMAOJMAP != 0)
		{
			num ^= BLFOMAOJMAP.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BLFOMAOJMAP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLFOMAOJMAP);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CBKAPIIHNKG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BLFOMAOJMAP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BLFOMAOJMAP);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public CBKAPIIHNKG()
	{
	}

	public override long GetID()
	{
		return BLFOMAOJMAP;
	}
}
