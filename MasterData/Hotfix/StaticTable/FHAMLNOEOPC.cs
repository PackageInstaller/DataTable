using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FHAMLNOEOPC : FNJFJGIKAEC, IMessage<FHAMLNOEOPC>, IMessage, IEquatable<FHAMLNOEOPC>, IDeepCloneable<FHAMLNOEOPC>
{
	private static readonly MessageParser<FHAMLNOEOPC> MMNJJHHIGGP = new MessageParser<FHAMLNOEOPC>(() => new FHAMLNOEOPC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EPDEGJOCCFN = 2;

	private static readonly MapField<uint, uint>.Codec OKHNJHKDKKC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 18u);

	private readonly MapField<uint, uint> GFGPEEFDIJH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FHAMLNOEOPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentEffectResetReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> IPGBGCFGJIP => GFGPEEFDIJH;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public MapField<uint, uint> MGACFIJDOBL => IPGBGCFGJIP;

	[DebuggerNonUserCode]
	public bool Equals(FHAMLNOEOPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!IPGBGCFGJIP.Equals(FAGMGGJEEDO.IPGBGCFGJIP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHAMLNOEOPC);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FHAMLNOEOPC Clone()
	{
		return new FHAMLNOEOPC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FHAMLNOEOPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			GFGPEEFDIJH.Add(FAGMGGJEEDO.GFGPEEFDIJH);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		GFGPEEFDIJH.WriteTo(PIDKCNDGKEF, OKHNJHKDKKC);
	}

	[DebuggerNonUserCode]
	public FHAMLNOEOPC()
	{
	}

	[DebuggerNonUserCode]
	public FHAMLNOEOPC(FHAMLNOEOPC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GFGPEEFDIJH = FAGMGGJEEDO.GFGPEEFDIJH.Clone();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				GFGPEEFDIJH.AddEntriesFrom(NJLELAOLJLP, OKHNJHKDKKC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + GFGPEEFDIJH.CalculateSize(OKHNJHKDKKC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ IPGBGCFGJIP.GetHashCode();
	}
}
