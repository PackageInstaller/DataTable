using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JAICMKELOJG : FNJFJGIKAEC, IMessage<JAICMKELOJG>, IMessage, IEquatable<JAICMKELOJG>, IDeepCloneable<JAICMKELOJG>
{
	private static readonly MessageParser<JAICMKELOJG> MMNJJHHIGGP = new MessageParser<JAICMKELOJG>(() => new JAICMKELOJG());

	public const int JEKHOIJPCPI = 1;

	private uint PJHMMDAFNKL;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JAICMKELOJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionLevelReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GEMNABNBKMI
	{
		get
		{
			return PJHMMDAFNKL;
		}
		set
		{
			PJHMMDAFNKL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public JAICMKELOJG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(JAICMKELOJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GEMNABNBKMI != FAGMGGJEEDO.GEMNABNBKMI)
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
		if (GEMNABNBKMI != 0)
		{
			num ^= GEMNABNBKMI.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAICMKELOJG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GEMNABNBKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GEMNABNBKMI);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GEMNABNBKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEMNABNBKMI);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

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
				GEMNABNBKMI = NJLELAOLJLP.ReadUInt32();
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
		return GEMNABNBKMI;
	}

	[DebuggerNonUserCode]
	public JAICMKELOJG(JAICMKELOJG FAGMGGJEEDO)
		: this()
	{
		PJHMMDAFNKL = FAGMGGJEEDO.PJHMMDAFNKL;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public JAICMKELOJG Clone()
	{
		return new JAICMKELOJG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JAICMKELOJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GEMNABNBKMI != 0)
			{
				GEMNABNBKMI = FAGMGGJEEDO.GEMNABNBKMI;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}
}
