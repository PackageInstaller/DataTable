using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NECJOELNKIJ : FNJFJGIKAEC, IMessage<NECJOELNKIJ>, IMessage, IEquatable<NECJOELNKIJ>, IDeepCloneable<NECJOELNKIJ>
{
	private static readonly MessageParser<NECJOELNKIJ> MMNJJHHIGGP = new MessageParser<NECJOELNKIJ>(() => new NECJOELNKIJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int GGOECJMOCLC = 3;

	private string BIEBIKNGKIC = "";

	public const int GCDPNIAGFDI = 4;

	private string OFPHJABODPE = "";

	[DebuggerNonUserCode]
	public static MessageParser<NECJOELNKIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MotorcycleResourceReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	[DebuggerNonUserCode]
	public bool Equals(NECJOELNKIJ FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		return true;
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public NECJOELNKIJ(NECJOELNKIJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NECJOELNKIJ);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NECJOELNKIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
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
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public NECJOELNKIJ()
	{
	}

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
	public NECJOELNKIJ Clone()
	{
		return new NECJOELNKIJ(this);
	}
}
