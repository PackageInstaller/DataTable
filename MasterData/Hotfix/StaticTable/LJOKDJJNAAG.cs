using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LJOKDJJNAAG : FNJFJGIKAEC, IMessage<LJOKDJJNAAG>, IMessage, IEquatable<LJOKDJJNAAG>, IDeepCloneable<LJOKDJJNAAG>
{
	private static readonly MessageParser<LJOKDJJNAAG> MMNJJHHIGGP = new MessageParser<LJOKDJJNAAG>(() => new LJOKDJJNAAG());

	public const int AMFFFDKGHLG = 1;

	private uint DMDBDDIJLAC;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<LJOKDJJNAAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsGoodsReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint ENLDMDHAMFI
	{
		get
		{
			return DMDBDDIJLAC;
		}
		set
		{
			DMDBDDIJLAC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				ENLDMDHAMFI = NJLELAOLJLP.ReadUInt32();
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
		return ENLDMDHAMFI;
	}

	[DebuggerNonUserCode]
	public LJOKDJJNAAG()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (ENLDMDHAMFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(ENLDMDHAMFI);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public LJOKDJJNAAG Clone()
	{
		return new LJOKDJJNAAG(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ENLDMDHAMFI != 0)
		{
			num ^= ENLDMDHAMFI.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LJOKDJJNAAG);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LJOKDJJNAAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.ENLDMDHAMFI != 0)
			{
				ENLDMDHAMFI = FAGMGGJEEDO.ENLDMDHAMFI;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public LJOKDJJNAAG(LJOKDJJNAAG FAGMGGJEEDO)
		: this()
	{
		DMDBDDIJLAC = FAGMGGJEEDO.DMDBDDIJLAC;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ENLDMDHAMFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ENLDMDHAMFI);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(LJOKDJJNAAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ENLDMDHAMFI != FAGMGGJEEDO.ENLDMDHAMFI)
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
