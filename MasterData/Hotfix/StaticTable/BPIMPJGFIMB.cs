using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPIMPJGFIMB : FNJFJGIKAEC, IMessage<BPIMPJGFIMB>, IMessage, IEquatable<BPIMPJGFIMB>, IDeepCloneable<BPIMPJGFIMB>
{
	private static readonly MessageParser<BPIMPJGFIMB> MMNJJHHIGGP = new MessageParser<BPIMPJGFIMB>(() => new BPIMPJGFIMB());

	public const int IMDEMNLKPLB = 1;

	private uint NIFPOOFDKHP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BPIMPJGFIMB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMinimapIconReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EPIIAECLCGJ
	{
		get
		{
			return NIFPOOFDKHP;
		}
		set
		{
			NIFPOOFDKHP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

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
				EPIIAECLCGJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BPIMPJGFIMB(BPIMPJGFIMB FAGMGGJEEDO)
		: this()
	{
		NIFPOOFDKHP = FAGMGGJEEDO.NIFPOOFDKHP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public BPIMPJGFIMB()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPIMPJGFIMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EPIIAECLCGJ != 0)
			{
				EPIIAECLCGJ = FAGMGGJEEDO.EPIIAECLCGJ;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public BPIMPJGFIMB Clone()
	{
		return new BPIMPJGFIMB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPIMPJGFIMB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EPIIAECLCGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPIIAECLCGJ);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	public override long GetID()
	{
		return EPIIAECLCGJ;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EPIIAECLCGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EPIIAECLCGJ);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(BPIMPJGFIMB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EPIIAECLCGJ != FAGMGGJEEDO.EPIIAECLCGJ)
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
		if (EPIIAECLCGJ != 0)
		{
			num ^= EPIIAECLCGJ.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}
}
