using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DCPHHIKGJKC : FNJFJGIKAEC, IMessage<DCPHHIKGJKC>, IMessage, IEquatable<DCPHHIKGJKC>, IDeepCloneable<DCPHHIKGJKC>
{
	private static readonly MessageParser<DCPHHIKGJKC> MMNJJHHIGGP = new MessageParser<DCPHHIKGJKC>(() => new DCPHHIKGJKC());

	public const int EECGOGCNEPA = 1;

	private uint IKDCDIHLAOG;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DCPHHIKGJKC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeOpeningSelectionpoolReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GDBJJMKBCGH
	{
		get
		{
			return IKDCDIHLAOG;
		}
		set
		{
			IKDCDIHLAOG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public DCPHHIKGJKC()
	{
	}

	public override long GetID()
	{
		return GDBJJMKBCGH;
	}

	[DebuggerNonUserCode]
	public bool Equals(DCPHHIKGJKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GDBJJMKBCGH != FAGMGGJEEDO.GDBJJMKBCGH)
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
				GDBJJMKBCGH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GDBJJMKBCGH != 0)
		{
			num ^= GDBJJMKBCGH.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DCPHHIKGJKC(DCPHHIKGJKC FAGMGGJEEDO)
		: this()
	{
		IKDCDIHLAOG = FAGMGGJEEDO.IKDCDIHLAOG;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GDBJJMKBCGH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GDBJJMKBCGH);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCPHHIKGJKC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GDBJJMKBCGH != 0)
			{
				GDBJJMKBCGH = FAGMGGJEEDO.GDBJJMKBCGH;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public DCPHHIKGJKC Clone()
	{
		return new DCPHHIKGJKC(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GDBJJMKBCGH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDBJJMKBCGH);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCPHHIKGJKC);
	}
}
