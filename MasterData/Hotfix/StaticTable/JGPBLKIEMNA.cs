using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JGPBLKIEMNA : FNJFJGIKAEC, IMessage<JGPBLKIEMNA>, IMessage, IEquatable<JGPBLKIEMNA>, IDeepCloneable<JGPBLKIEMNA>
{
	private static readonly MessageParser<JGPBLKIEMNA> MMNJJHHIGGP = new MessageParser<JGPBLKIEMNA>(() => new JGPBLKIEMNA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int CKBADOABJIL = 3;

	private JPKBLHJDOAI KNHPGAKDLDB;

	[DebuggerNonUserCode]
	public static MessageParser<JGPBLKIEMNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CakeBlessReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EOLEGOCMLOJ
	{
		get
		{
			return KNHPGAKDLDB;
		}
		set
		{
			KNHPGAKDLDB = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI NEBJKHLAPOI => EOLEGOCMLOJ;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JGPBLKIEMNA Clone()
	{
		return new JGPBLKIEMNA(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JGPBLKIEMNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.KNHPGAKDLDB != null)
		{
			if (KNHPGAKDLDB == null)
			{
				KNHPGAKDLDB = new JPKBLHJDOAI();
			}
			EOLEGOCMLOJ.MergeFrom(FAGMGGJEEDO.EOLEGOCMLOJ);
		}
	}

	[DebuggerNonUserCode]
	public JGPBLKIEMNA(JGPBLKIEMNA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		EOLEGOCMLOJ = ((FAGMGGJEEDO.KNHPGAKDLDB != null) ? FAGMGGJEEDO.EOLEGOCMLOJ.Clone() : null);
	}

	[DebuggerNonUserCode]
	public JGPBLKIEMNA()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGPBLKIEMNA);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (KNHPGAKDLDB == null)
				{
					KNHPGAKDLDB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KNHPGAKDLDB);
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
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (KNHPGAKDLDB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(EOLEGOCMLOJ);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (KNHPGAKDLDB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EOLEGOCMLOJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (KNHPGAKDLDB != null)
		{
			num ^= EOLEGOCMLOJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(JGPBLKIEMNA FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (!object.Equals(EOLEGOCMLOJ, FAGMGGJEEDO.EOLEGOCMLOJ))
		{
			return false;
		}
		return true;
	}
}
