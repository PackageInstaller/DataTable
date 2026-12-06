using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JOANEOHKIJK : FNJFJGIKAEC, IMessage<JOANEOHKIJK>, IMessage, IEquatable<JOANEOHKIJK>, IDeepCloneable<JOANEOHKIJK>
{
	private static readonly MessageParser<JOANEOHKIJK> MMNJJHHIGGP = new MessageParser<JOANEOHKIJK>(() => new JOANEOHKIJK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KCLKLCIGNEM = 2;

	private uint CJDMNHDHKLE;

	[DebuggerNonUserCode]
	public static MessageParser<JOANEOHKIJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AchievementChallengeOrderReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PHFLBOFBCPL
	{
		get
		{
			return CJDMNHDHKLE;
		}
		set
		{
			CJDMNHDHKLE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint GDNKIFLCOPK => PHFLBOFBCPL;

	[DebuggerNonUserCode]
	public void MergeFrom(JOANEOHKIJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PHFLBOFBCPL != 0)
			{
				PHFLBOFBCPL = FAGMGGJEEDO.PHFLBOFBCPL;
			}
		}
	}

	[DebuggerNonUserCode]
	public JOANEOHKIJK(JOANEOHKIJK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		CJDMNHDHKLE = FAGMGGJEEDO.CJDMNHDHKLE;
	}

	[DebuggerNonUserCode]
	public bool Equals(JOANEOHKIJK FAGMGGJEEDO)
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
		if (PHFLBOFBCPL != FAGMGGJEEDO.PHFLBOFBCPL)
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
		if (PHFLBOFBCPL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFLBOFBCPL);
		}
		return num;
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
				PHFLBOFBCPL = NJLELAOLJLP.ReadUInt32();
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
		return Equals(FAGMGGJEEDO as JOANEOHKIJK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PHFLBOFBCPL != 0)
		{
			num ^= PHFLBOFBCPL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JOANEOHKIJK Clone()
	{
		return new JOANEOHKIJK(this);
	}

	[DebuggerNonUserCode]
	public JOANEOHKIJK()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PHFLBOFBCPL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PHFLBOFBCPL);
		}
	}
}
