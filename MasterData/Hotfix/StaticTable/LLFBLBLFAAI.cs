using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LLFBLBLFAAI : FNJFJGIKAEC, IMessage<LLFBLBLFAAI>, IMessage, IEquatable<LLFBLBLFAAI>, IDeepCloneable<LLFBLBLFAAI>
{
	private static readonly MessageParser<LLFBLBLFAAI> MMNJJHHIGGP = new MessageParser<LLFBLBLFAAI>(() => new LLFBLBLFAAI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KIIGODKLNCI = 2;

	private JPKBLHJDOAI IJLOOEBPMCM;

	public const int PIFJOICAKDM = 3;

	private JPKBLHJDOAI IPLLPKDGLCE;

	[DebuggerNonUserCode]
	public static MessageParser<LLFBLBLFAAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AvgContentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI HNDLKEIBMHO
	{
		get
		{
			return IJLOOEBPMCM;
		}
		set
		{
			IJLOOEBPMCM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GHNHBKIJIMM
	{
		get
		{
			return IPLLPKDGLCE;
		}
		set
		{
			IPLLPKDGLCE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI IAOICBALKCP => HNDLKEIBMHO;

	public JPKBLHJDOAI FKMBKKPOHFE => GHNHBKIJIMM;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
		if (IJLOOEBPMCM != null)
		{
			num ^= HNDLKEIBMHO.GetHashCode();
		}
		if (IPLLPKDGLCE != null)
		{
			num ^= GHNHBKIJIMM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public LLFBLBLFAAI(LLFBLBLFAAI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HNDLKEIBMHO = ((FAGMGGJEEDO.IJLOOEBPMCM != null) ? FAGMGGJEEDO.HNDLKEIBMHO.Clone() : null);
		GHNHBKIJIMM = ((FAGMGGJEEDO.IPLLPKDGLCE != null) ? FAGMGGJEEDO.GHNHBKIJIMM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLFBLBLFAAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IJLOOEBPMCM != null)
		{
			if (IJLOOEBPMCM == null)
			{
				IJLOOEBPMCM = new JPKBLHJDOAI();
			}
			HNDLKEIBMHO.MergeFrom(FAGMGGJEEDO.HNDLKEIBMHO);
		}
		if (FAGMGGJEEDO.IPLLPKDGLCE != null)
		{
			if (IPLLPKDGLCE == null)
			{
				IPLLPKDGLCE = new JPKBLHJDOAI();
			}
			GHNHBKIJIMM.MergeFrom(FAGMGGJEEDO.GHNHBKIJIMM);
		}
	}

	[DebuggerNonUserCode]
	public LLFBLBLFAAI Clone()
	{
		return new LLFBLBLFAAI(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LLFBLBLFAAI FAGMGGJEEDO)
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
		if (!object.Equals(HNDLKEIBMHO, FAGMGGJEEDO.HNDLKEIBMHO))
		{
			return false;
		}
		if (!object.Equals(GHNHBKIJIMM, FAGMGGJEEDO.GHNHBKIJIMM))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LLFBLBLFAAI()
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (IJLOOEBPMCM == null)
				{
					IJLOOEBPMCM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IJLOOEBPMCM);
				break;
			case 26u:
				if (IPLLPKDGLCE == null)
				{
					IPLLPKDGLCE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IPLLPKDGLCE);
				break;
			}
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
		if (IJLOOEBPMCM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HNDLKEIBMHO);
		}
		if (IPLLPKDGLCE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GHNHBKIJIMM);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLFBLBLFAAI);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IJLOOEBPMCM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HNDLKEIBMHO);
		}
		if (IPLLPKDGLCE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GHNHBKIJIMM);
		}
		return num;
	}
}
