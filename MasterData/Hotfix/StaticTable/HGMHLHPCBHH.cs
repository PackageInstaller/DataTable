using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HGMHLHPCBHH : FNJFJGIKAEC, IMessage<HGMHLHPCBHH>, IMessage, IEquatable<HGMHLHPCBHH>, IDeepCloneable<HGMHLHPCBHH>
{
	private static readonly MessageParser<HGMHLHPCBHH> MMNJJHHIGGP = new MessageParser<HGMHLHPCBHH>(() => new HGMHLHPCBHH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DLIDOPPJGDH = 2;

	private static readonly FieldCodec<uint> OLDJNFCDIOE = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HCBJODBMHIK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<HGMHLHPCBHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsDropGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> DDFILLABJKL => HCBJODBMHIK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> BLBAOLKJKLI => DDFILLABJKL;

	[DebuggerNonUserCode]
	public HGMHLHPCBHH(HGMHLHPCBHH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		HCBJODBMHIK.WriteTo(PIDKCNDGKEF, OLDJNFCDIOE);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + HCBJODBMHIK.CalculateSize(OLDJNFCDIOE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGMHLHPCBHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			HCBJODBMHIK.Add(FAGMGGJEEDO.HCBJODBMHIK);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HGMHLHPCBHH FAGMGGJEEDO)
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
		if (!HCBJODBMHIK.Equals(FAGMGGJEEDO.HCBJODBMHIK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HGMHLHPCBHH Clone()
	{
		return new HGMHLHPCBHH(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public HGMHLHPCBHH()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		return num ^ HCBJODBMHIK.GetHashCode();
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
				HCBJODBMHIK.AddEntriesFrom(NJLELAOLJLP, OLDJNFCDIOE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGMHLHPCBHH);
	}
}
