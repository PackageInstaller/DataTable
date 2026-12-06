using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KDJHIPKDKBJ : FNJFJGIKAEC, IMessage<KDJHIPKDKBJ>, IMessage, IEquatable<KDJHIPKDKBJ>, IDeepCloneable<KDJHIPKDKBJ>
{
	private static readonly MessageParser<KDJHIPKDKBJ> MMNJJHHIGGP = new MessageParser<KDJHIPKDKBJ>(() => new KDJHIPKDKBJ());

	public const int HCDHFIPNIAM = 1;

	private uint GDFKIPEIHNH;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KDJHIPKDKBJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerThemeReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DPLHANJFICF
	{
		get
		{
			return GDFKIPEIHNH;
		}
		set
		{
			GDFKIPEIHNH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public KDJHIPKDKBJ Clone()
	{
		return new KDJHIPKDKBJ(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KDJHIPKDKBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DPLHANJFICF != FAGMGGJEEDO.DPLHANJFICF)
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
		if (DPLHANJFICF != 0)
		{
			num ^= DPLHANJFICF.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DPLHANJFICF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DPLHANJFICF);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDJHIPKDKBJ);
	}

	public override long GetID()
	{
		return DPLHANJFICF;
	}

	[DebuggerNonUserCode]
	public KDJHIPKDKBJ()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KDJHIPKDKBJ(KDJHIPKDKBJ FAGMGGJEEDO)
		: this()
	{
		GDFKIPEIHNH = FAGMGGJEEDO.GDFKIPEIHNH;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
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
				DPLHANJFICF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KDJHIPKDKBJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DPLHANJFICF != 0)
			{
				DPLHANJFICF = FAGMGGJEEDO.DPLHANJFICF;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DPLHANJFICF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DPLHANJFICF);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}
}
