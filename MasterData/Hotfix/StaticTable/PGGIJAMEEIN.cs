using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PGGIJAMEEIN : FNJFJGIKAEC, IMessage<PGGIJAMEEIN>, IMessage, IEquatable<PGGIJAMEEIN>, IDeepCloneable<PGGIJAMEEIN>
{
	private static readonly MessageParser<PGGIJAMEEIN> MMNJJHHIGGP = new MessageParser<PGGIJAMEEIN>(() => new PGGIJAMEEIN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int PBDDNKDEDIA = 2;

	private JPKBLHJDOAI IDBIFKNBBNP;

	[DebuggerNonUserCode]
	public static MessageParser<PGGIJAMEEIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => VideoSubtitleReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI NFHOMDFBILM
	{
		get
		{
			return IDBIFKNBBNP;
		}
		set
		{
			IDBIFKNBBNP = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI OBKKFCNGMGP => NFHOMDFBILM;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IDBIFKNBBNP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NFHOMDFBILM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PGGIJAMEEIN()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGGIJAMEEIN);
	}

	[DebuggerNonUserCode]
	public PGGIJAMEEIN Clone()
	{
		return new PGGIJAMEEIN(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGGIJAMEEIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IDBIFKNBBNP != null)
		{
			if (IDBIFKNBBNP == null)
			{
				IDBIFKNBBNP = new JPKBLHJDOAI();
			}
			NFHOMDFBILM.MergeFrom(FAGMGGJEEDO.NFHOMDFBILM);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IDBIFKNBBNP != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(NFHOMDFBILM);
		}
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
				if (IDBIFKNBBNP == null)
				{
					IDBIFKNBBNP = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IDBIFKNBBNP);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IDBIFKNBBNP != null)
		{
			num ^= NFHOMDFBILM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PGGIJAMEEIN FAGMGGJEEDO)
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
		if (!object.Equals(NFHOMDFBILM, FAGMGGJEEDO.NFHOMDFBILM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PGGIJAMEEIN(PGGIJAMEEIN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NFHOMDFBILM = ((FAGMGGJEEDO.IDBIFKNBBNP != null) ? FAGMGGJEEDO.NFHOMDFBILM.Clone() : null);
	}
}
