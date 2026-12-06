using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FFHENHFDOKM : FNJFJGIKAEC, IMessage<FFHENHFDOKM>, IMessage, IEquatable<FFHENHFDOKM>, IDeepCloneable<FFHENHFDOKM>
{
	private static readonly MessageParser<FFHENHFDOKM> MMNJJHHIGGP = new MessageParser<FFHENHFDOKM>(() => new FFHENHFDOKM());

	public const int BOMFOAOFEKE = 1;

	private uint HGMGEHALFLH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<FFHENHFDOKM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => JigsawPicReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NLAPGALGOAM
	{
		get
		{
			return HGMGEHALFLH;
		}
		set
		{
			HGMGEHALFLH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NLAPGALGOAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLAPGALGOAM);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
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
				NLAPGALGOAM = NJLELAOLJLP.ReadUInt32();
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
		if (NLAPGALGOAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NLAPGALGOAM);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FFHENHFDOKM);
	}

	public override long GetID()
	{
		return NLAPGALGOAM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FFHENHFDOKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NLAPGALGOAM != 0)
			{
				NLAPGALGOAM = FAGMGGJEEDO.NLAPGALGOAM;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public FFHENHFDOKM Clone()
	{
		return new FFHENHFDOKM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(FFHENHFDOKM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLAPGALGOAM != FAGMGGJEEDO.NLAPGALGOAM)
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public FFHENHFDOKM(FFHENHFDOKM FAGMGGJEEDO)
		: this()
	{
		HGMGEHALFLH = FAGMGGJEEDO.HGMGEHALFLH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLAPGALGOAM != 0)
		{
			num ^= NLAPGALGOAM.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public FFHENHFDOKM()
	{
	}
}
