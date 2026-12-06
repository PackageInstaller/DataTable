using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BLMBMGBIOLL : FNJFJGIKAEC, IMessage<BLMBMGBIOLL>, IMessage, IEquatable<BLMBMGBIOLL>, IDeepCloneable<BLMBMGBIOLL>
{
	private static readonly MessageParser<BLMBMGBIOLL> MMNJJHHIGGP = new MessageParser<BLMBMGBIOLL>(() => new BLMBMGBIOLL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MHHAHGCCAHN = 2;

	private uint ICJMPNGNKBK;

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int PDANFGIKABL = 4;

	private string HLMDLMBIKKD = "";

	[DebuggerNonUserCode]
	public static MessageParser<BLMBMGBIOLL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ElementAgainstReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint CEDODEMBPGD
	{
		get
		{
			return ICJMPNGNKBK;
		}
		set
		{
			ICJMPNGNKBK = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string DCALAMLOLIN
	{
		get
		{
			return HLMDLMBIKKD;
		}
		set
		{
			HLMDLMBIKKD = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PLAEKNDLCPB => CEDODEMBPGD;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string APPBFAJGPNE => DCALAMLOLIN;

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
				CEDODEMBPGD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 34u:
				DCALAMLOLIN = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLMBMGBIOLL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CEDODEMBPGD != 0)
		{
			CEDODEMBPGD = FAGMGGJEEDO.CEDODEMBPGD;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.DCALAMLOLIN.Length != 0)
		{
			DCALAMLOLIN = FAGMGGJEEDO.DCALAMLOLIN;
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
		if (CEDODEMBPGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEDODEMBPGD);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (DCALAMLOLIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DCALAMLOLIN);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CEDODEMBPGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CEDODEMBPGD);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (DCALAMLOLIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DCALAMLOLIN);
		}
	}

	[DebuggerNonUserCode]
	public BLMBMGBIOLL Clone()
	{
		return new BLMBMGBIOLL(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BLMBMGBIOLL FAGMGGJEEDO)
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
		if (CEDODEMBPGD != FAGMGGJEEDO.CEDODEMBPGD)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (DCALAMLOLIN != FAGMGGJEEDO.DCALAMLOLIN)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLMBMGBIOLL);
	}

	[DebuggerNonUserCode]
	public BLMBMGBIOLL(BLMBMGBIOLL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICJMPNGNKBK = FAGMGGJEEDO.ICJMPNGNKBK;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		HLMDLMBIKKD = FAGMGGJEEDO.HLMDLMBIKKD;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (CEDODEMBPGD != 0)
		{
			num ^= CEDODEMBPGD.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (DCALAMLOLIN.Length != 0)
		{
			num ^= DCALAMLOLIN.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BLMBMGBIOLL()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
