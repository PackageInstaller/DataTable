using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLLGMJDADKN : FNJFJGIKAEC, IMessage<MLLGMJDADKN>, IMessage, IEquatable<MLLGMJDADKN>, IDeepCloneable<MLLGMJDADKN>
{
	private static readonly MessageParser<MLLGMJDADKN> MMNJJHHIGGP = new MessageParser<MLLGMJDADKN>(() => new MLLGMJDADKN());

	public const int FDELAJOIECE = 1;

	private uint BFPNPOCNICF;

	public const int MIEOHHEGMIH = 2;

	private static readonly FieldCodec<uint> KDIKPJJACML = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NAJBBPEDLOM = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MLLGMJDADKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsCatalogueSubReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> BJHIGAPDGBP => NAJBBPEDLOM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FFAHJOPCPBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFAHJOPCPBL);
		}
		return num + NAJBBPEDLOM.CalculateSize(KDIKPJJACML);
	}

	[DebuggerNonUserCode]
	public bool Equals(MLLGMJDADKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FFAHJOPCPBL != FAGMGGJEEDO.FFAHJOPCPBL)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLLGMJDADKN);
	}

	public override long GetID()
	{
		return FFAHJOPCPBL;
	}

	[DebuggerNonUserCode]
	public MLLGMJDADKN Clone()
	{
		return new MLLGMJDADKN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FFAHJOPCPBL != 0)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		return num ^ NAJBBPEDLOM.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLLGMJDADKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FFAHJOPCPBL != 0)
			{
				FFAHJOPCPBL = FAGMGGJEEDO.FFAHJOPCPBL;
			}
			NAJBBPEDLOM.Add(FAGMGGJEEDO.NAJBBPEDLOM);
		}
	}

	[DebuggerNonUserCode]
	public MLLGMJDADKN(MLLGMJDADKN FAGMGGJEEDO)
		: this()
	{
		BFPNPOCNICF = FAGMGGJEEDO.BFPNPOCNICF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM.Clone();
	}

	[DebuggerNonUserCode]
	public MLLGMJDADKN()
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
				FFAHJOPCPBL = NJLELAOLJLP.ReadUInt32();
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
		if (FFAHJOPCPBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FFAHJOPCPBL);
		}
		NAJBBPEDLOM.WriteTo(PIDKCNDGKEF, KDIKPJJACML);
	}
}
