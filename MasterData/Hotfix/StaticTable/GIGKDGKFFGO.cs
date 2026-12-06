using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GIGKDGKFFGO : FNJFJGIKAEC, IMessage<GIGKDGKFFGO>, IMessage, IEquatable<GIGKDGKFFGO>, IDeepCloneable<GIGKDGKFFGO>
{
	private static readonly MessageParser<GIGKDGKFFGO> MMNJJHHIGGP = new MessageParser<GIGKDGKFFGO>(() => new GIGKDGKFFGO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OAPBCIPHIOI = 2;

	private static readonly FieldCodec<uint> GOMGJJBCMHC = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OMOAAOHLAAB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GIGKDGKFFGO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BuffListReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> CABFCDOCABJ => OMOAAOHLAAB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> HHKEJPOJIOE => CABFCDOCABJ;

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
				OMOAAOHLAAB.AddEntriesFrom(NJLELAOLJLP, GOMGJJBCMHC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public GIGKDGKFFGO(GIGKDGKFFGO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OMOAAOHLAAB = FAGMGGJEEDO.OMOAAOHLAAB.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GIGKDGKFFGO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		return num + OMOAAOHLAAB.CalculateSize(GOMGJJBCMHC);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public GIGKDGKFFGO Clone()
	{
		return new GIGKDGKFFGO(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GIGKDGKFFGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			OMOAAOHLAAB.Add(FAGMGGJEEDO.OMOAAOHLAAB);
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
		return num ^ OMOAAOHLAAB.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(GIGKDGKFFGO FAGMGGJEEDO)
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
		if (!OMOAAOHLAAB.Equals(FAGMGGJEEDO.OMOAAOHLAAB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GIGKDGKFFGO()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		OMOAAOHLAAB.WriteTo(PIDKCNDGKEF, GOMGJJBCMHC);
	}
}
