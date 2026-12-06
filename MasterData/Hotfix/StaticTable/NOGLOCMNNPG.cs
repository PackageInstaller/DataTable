using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class NOGLOCMNNPG : FNJFJGIKAEC, IMessage<NOGLOCMNNPG>, IMessage, IEquatable<NOGLOCMNNPG>, IDeepCloneable<NOGLOCMNNPG>
{
	private static readonly MessageParser<NOGLOCMNNPG> MMNJJHHIGGP = new MessageParser<NOGLOCMNNPG>(() => new NOGLOCMNNPG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IIKELDLOOFM = 2;

	private uint IHHBEMMENOH;

	public const int GANPMOMLJCF = 3;

	private uint DDOJIBHOGID;

	public const int GGOECJMOCLC = 4;

	private JPKBLHJDOAI BIEBIKNGKIC;

	[DebuggerNonUserCode]
	public static MessageParser<NOGLOCMNNPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityDarkzoneReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IDHNKHMOEHN
	{
		get
		{
			return IHHBEMMENOH;
		}
		set
		{
			IHHBEMMENOH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NBEHGAGCKEG
	{
		get
		{
			return DDOJIBHOGID;
		}
		set
		{
			DDOJIBHOGID = value;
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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint AKJFLNJEBCF => IDHNKHMOEHN;

	public uint MNBFCJFELOK => NBEHGAGCKEG;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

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
				IDHNKHMOEHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NBEHGAGCKEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			}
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
		if (IDHNKHMOEHN != 0)
		{
			num ^= IDHNKHMOEHN.GetHashCode();
		}
		if (NBEHGAGCKEG != 0)
		{
			num ^= NBEHGAGCKEG.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NOGLOCMNNPG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IDHNKHMOEHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDHNKHMOEHN);
		}
		if (NBEHGAGCKEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NBEHGAGCKEG);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IDHNKHMOEHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IDHNKHMOEHN);
		}
		if (NBEHGAGCKEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NBEHGAGCKEG);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public NOGLOCMNNPG Clone()
	{
		return new NOGLOCMNNPG(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(NOGLOCMNNPG FAGMGGJEEDO)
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
		if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
		{
			return false;
		}
		if (NBEHGAGCKEG != FAGMGGJEEDO.NBEHGAGCKEG)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NOGLOCMNNPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IDHNKHMOEHN != 0)
		{
			IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
		}
		if (FAGMGGJEEDO.NBEHGAGCKEG != 0)
		{
			NBEHGAGCKEG = FAGMGGJEEDO.NBEHGAGCKEG;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
	}

	[DebuggerNonUserCode]
	public NOGLOCMNNPG()
	{
	}

	[DebuggerNonUserCode]
	public NOGLOCMNNPG(NOGLOCMNNPG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
		DDOJIBHOGID = FAGMGGJEEDO.DDOJIBHOGID;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
	}
}
