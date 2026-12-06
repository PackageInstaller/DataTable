using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OMDLMHGHICJ : FNJFJGIKAEC, IMessage<OMDLMHGHICJ>, IMessage, IEquatable<OMDLMHGHICJ>, IDeepCloneable<OMDLMHGHICJ>
{
	private static readonly MessageParser<OMDLMHGHICJ> MMNJJHHIGGP = new MessageParser<OMDLMHGHICJ>(() => new OMDLMHGHICJ());

	public const int GFFABINJJOO = 1;

	private uint PLBFDACJKHP;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<OMDLMHGHICJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Kittycafe2CustomerReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint DIEHIJGCDJD
	{
		get
		{
			return PLBFDACJKHP;
		}
		set
		{
			PLBFDACJKHP = value;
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
				DIEHIJGCDJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				NAJBBPEDLOM.AddEntriesFrom(NJLELAOLJLP, KDIKPJJACML);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OMDLMHGHICJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DIEHIJGCDJD != 0)
		{
			num ^= DIEHIJGCDJD.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (DIEHIJGCDJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DIEHIJGCDJD);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OMDLMHGHICJ(OMDLMHGHICJ FAGMGGJEEDO)
		: this()
	{
		PLBFDACJKHP = FAGMGGJEEDO.PLBFDACJKHP;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(OMDLMHGHICJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DIEHIJGCDJD != FAGMGGJEEDO.DIEHIJGCDJD)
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
	public int CalculateSize()
	{
		int num = 0;
		if (DIEHIJGCDJD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIEHIJGCDJD);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OMDLMHGHICJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DIEHIJGCDJD != 0)
			{
				DIEHIJGCDJD = FAGMGGJEEDO.DIEHIJGCDJD;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public OMDLMHGHICJ Clone()
	{
		return new OMDLMHGHICJ(this);
	}

	[DebuggerNonUserCode]
	public OMDLMHGHICJ()
	{
	}

	public override long GetID()
	{
		return DIEHIJGCDJD;
	}
}
