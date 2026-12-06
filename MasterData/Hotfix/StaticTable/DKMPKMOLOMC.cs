using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DKMPKMOLOMC : FNJFJGIKAEC, IMessage<DKMPKMOLOMC>, IMessage, IEquatable<DKMPKMOLOMC>, IDeepCloneable<DKMPKMOLOMC>
{
	private static readonly MessageParser<DKMPKMOLOMC> MMNJJHHIGGP = new MessageParser<DKMPKMOLOMC>(() => new DKMPKMOLOMC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GMIGGNHABNL = 2;

	private JPKBLHJDOAI INNBAPKFEKP;

	public const int KPNJFDKHMCP = 3;

	private static readonly FieldCodec<uint> NGELJCEIBJA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> PMCJALLLINC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DKMPKMOLOMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentRankReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ABNDEFIIAIK
	{
		get
		{
			return INNBAPKFEKP;
		}
		set
		{
			INNBAPKFEKP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> CBNAOOBEJIA => PMCJALLLINC;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI AOHANCMDPHK => ABNDEFIIAIK;

	public RepeatedField<uint> KOLJLNPNGCI => CBNAOOBEJIA;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(DKMPKMOLOMC FAGMGGJEEDO)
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
		if (!object.Equals(ABNDEFIIAIK, FAGMGGJEEDO.ABNDEFIIAIK))
		{
			return false;
		}
		if (!PMCJALLLINC.Equals(FAGMGGJEEDO.PMCJALLLINC))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (INNBAPKFEKP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ABNDEFIIAIK);
		}
		PMCJALLLINC.WriteTo(PIDKCNDGKEF, NGELJCEIBJA);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (INNBAPKFEKP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABNDEFIIAIK);
		}
		return num + PMCJALLLINC.CalculateSize(NGELJCEIBJA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (INNBAPKFEKP != null)
		{
			num ^= ABNDEFIIAIK.GetHashCode();
		}
		return num ^ PMCJALLLINC.GetHashCode();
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
			case 18u:
				if (INNBAPKFEKP == null)
				{
					INNBAPKFEKP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(INNBAPKFEKP);
				break;
			case 24u:
			case 26u:
				PMCJALLLINC.AddEntriesFrom(NJLELAOLJLP, NGELJCEIBJA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public DKMPKMOLOMC Clone()
	{
		return new DKMPKMOLOMC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DKMPKMOLOMC);
	}

	[DebuggerNonUserCode]
	public DKMPKMOLOMC(DKMPKMOLOMC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ABNDEFIIAIK = ((FAGMGGJEEDO.INNBAPKFEKP != null) ? FAGMGGJEEDO.ABNDEFIIAIK.Clone() : null);
		PMCJALLLINC = FAGMGGJEEDO.PMCJALLLINC.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DKMPKMOLOMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.INNBAPKFEKP != null)
		{
			if (INNBAPKFEKP == null)
			{
				INNBAPKFEKP = new JPKBLHJDOAI();
			}
			ABNDEFIIAIK.MergeFrom(FAGMGGJEEDO.ABNDEFIIAIK);
		}
		PMCJALLLINC.Add(FAGMGGJEEDO.PMCJALLLINC);
	}

	[DebuggerNonUserCode]
	public DKMPKMOLOMC()
	{
	}
}
