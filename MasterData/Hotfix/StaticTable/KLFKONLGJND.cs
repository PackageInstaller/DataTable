using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KLFKONLGJND : FNJFJGIKAEC, IMessage<KLFKONLGJND>, IMessage, IEquatable<KLFKONLGJND>, IDeepCloneable<KLFKONLGJND>
{
	private static readonly MessageParser<KLFKONLGJND> MMNJJHHIGGP = new MessageParser<KLFKONLGJND>(() => new KLFKONLGJND());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GBPGGAIBCDN = 3;

	private uint IGMFIIONEAF;

	public const int IOJFIOJLIEE = 4;

	private int BHPDBKKMIMD;

	public const int DENCCMHCAJJ = 5;

	private int KPIEIGECMEG;

	public const int NIICGFPDNLH = 6;

	private uint DEHFIINGCEG;

	[DebuggerNonUserCode]
	public static MessageParser<KLFKONLGJND> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => NPCstatementReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IOKPHJNFIFJ
	{
		get
		{
			return IGMFIIONEAF;
		}
		set
		{
			IGMFIIONEAF = value;
		}
	}

	[DebuggerNonUserCode]
	public int PEPFPGLBBPK
	{
		get
		{
			return BHPDBKKMIMD;
		}
		set
		{
			BHPDBKKMIMD = value;
		}
	}

	[DebuggerNonUserCode]
	public int AHJGKAKOBFK
	{
		get
		{
			return KPIEIGECMEG;
		}
		set
		{
			KPIEIGECMEG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GEBLNEFJAEG
	{
		get
		{
			return DEHFIINGCEG;
		}
		set
		{
			DEHFIINGCEG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string LOFOELMBDBM => MOLMKCBPIAH;

	public uint PHPMAJMKPOP => IOKPHJNFIFJ;

	public int NKIPNFCONHE => PEPFPGLBBPK;

	public int PHKFGPNICMB => AHJGKAKOBFK;

	public uint BPNJPAKJIBL => GEBLNEFJAEG;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KLFKONLGJND(KLFKONLGJND FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		IGMFIIONEAF = FAGMGGJEEDO.IGMFIIONEAF;
		BHPDBKKMIMD = FAGMGGJEEDO.BHPDBKKMIMD;
		KPIEIGECMEG = FAGMGGJEEDO.KPIEIGECMEG;
		DEHFIINGCEG = FAGMGGJEEDO.DEHFIINGCEG;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLFKONLGJND);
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
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				IOKPHJNFIFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PEPFPGLBBPK = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				AHJGKAKOBFK = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				GEBLNEFJAEG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KLFKONLGJND FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
			{
				MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
			}
			if (FAGMGGJEEDO.IOKPHJNFIFJ != 0)
			{
				IOKPHJNFIFJ = FAGMGGJEEDO.IOKPHJNFIFJ;
			}
			if (FAGMGGJEEDO.PEPFPGLBBPK != 0)
			{
				PEPFPGLBBPK = FAGMGGJEEDO.PEPFPGLBBPK;
			}
			if (FAGMGGJEEDO.AHJGKAKOBFK != 0)
			{
				AHJGKAKOBFK = FAGMGGJEEDO.AHJGKAKOBFK;
			}
			if (FAGMGGJEEDO.GEBLNEFJAEG != 0)
			{
				GEBLNEFJAEG = FAGMGGJEEDO.GEBLNEFJAEG;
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
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (IOKPHJNFIFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IOKPHJNFIFJ);
		}
		if (PEPFPGLBBPK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(PEPFPGLBBPK);
		}
		if (AHJGKAKOBFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(AHJGKAKOBFK);
		}
		if (GEBLNEFJAEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GEBLNEFJAEG);
		}
	}

	[DebuggerNonUserCode]
	public KLFKONLGJND Clone()
	{
		return new KLFKONLGJND(this);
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
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (IOKPHJNFIFJ != 0)
		{
			num ^= IOKPHJNFIFJ.GetHashCode();
		}
		if (PEPFPGLBBPK != 0)
		{
			num ^= PEPFPGLBBPK.GetHashCode();
		}
		if (AHJGKAKOBFK != 0)
		{
			num ^= AHJGKAKOBFK.GetHashCode();
		}
		if (GEBLNEFJAEG != 0)
		{
			num ^= GEBLNEFJAEG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(KLFKONLGJND FAGMGGJEEDO)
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
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (IOKPHJNFIFJ != FAGMGGJEEDO.IOKPHJNFIFJ)
		{
			return false;
		}
		if (PEPFPGLBBPK != FAGMGGJEEDO.PEPFPGLBBPK)
		{
			return false;
		}
		if (AHJGKAKOBFK != FAGMGGJEEDO.AHJGKAKOBFK)
		{
			return false;
		}
		if (GEBLNEFJAEG != FAGMGGJEEDO.GEBLNEFJAEG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (IOKPHJNFIFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOKPHJNFIFJ);
		}
		if (PEPFPGLBBPK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PEPFPGLBBPK);
		}
		if (AHJGKAKOBFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AHJGKAKOBFK);
		}
		if (GEBLNEFJAEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEBLNEFJAEG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KLFKONLGJND()
	{
	}
}
