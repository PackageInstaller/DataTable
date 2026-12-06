using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CJIFMFPGDAO : FNJFJGIKAEC, IMessage<CJIFMFPGDAO>, IMessage, IEquatable<CJIFMFPGDAO>, IDeepCloneable<CJIFMFPGDAO>
{
	private static readonly MessageParser<CJIFMFPGDAO> MMNJJHHIGGP = new MessageParser<CJIFMFPGDAO>(() => new CJIFMFPGDAO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CIPMIFDHBIO = 2;

	private static readonly FieldCodec<uint> KJELMKNDKMM = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> LKCIJJBKPOI = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<CJIFMFPGDAO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DromInteractReflection.Descriptor.MessageTypes.get_Item(2);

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
	public RepeatedField<uint> CIGCKFPGGLN => LKCIJJBKPOI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		LKCIJJBKPOI.WriteTo(PIDKCNDGKEF, KJELMKNDKMM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public CJIFMFPGDAO Clone()
	{
		return new CJIFMFPGDAO(this);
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
			case 16u:
			case 18u:
				LKCIJJBKPOI.AddEntriesFrom(NJLELAOLJLP, KJELMKNDKMM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CJIFMFPGDAO FAGMGGJEEDO)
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
		if (!LKCIJJBKPOI.Equals(FAGMGGJEEDO.LKCIJJBKPOI))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CJIFMFPGDAO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			LKCIJJBKPOI.Add(FAGMGGJEEDO.LKCIJJBKPOI);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ LKCIJJBKPOI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public CJIFMFPGDAO()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + LKCIJJBKPOI.CalculateSize(KJELMKNDKMM);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJIFMFPGDAO);
	}

	[DebuggerNonUserCode]
	public CJIFMFPGDAO(CJIFMFPGDAO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		LKCIJJBKPOI = FAGMGGJEEDO.LKCIJJBKPOI.Clone();
	}
}
