using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ODNFEKDPAEE : FNJFJGIKAEC, IMessage<ODNFEKDPAEE>, IMessage, IEquatable<ODNFEKDPAEE>, IDeepCloneable<ODNFEKDPAEE>
{
	private static readonly MessageParser<ODNFEKDPAEE> MMNJJHHIGGP = new MessageParser<ODNFEKDPAEE>(() => new ODNFEKDPAEE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EHNCHFHHLOA = 2;

	private JPKBLHJDOAI CNIPJGDNKCI;

	public const int LMHNLMHAHHB = 3;

	private JPKBLHJDOAI NIBOOPNKIJH;

	[DebuggerNonUserCode]
	public static MessageParser<ODNFEKDPAEE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EnemyBattleTypeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI PKODEHJJAIN
	{
		get
		{
			return CNIPJGDNKCI;
		}
		set
		{
			CNIPJGDNKCI = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ELIEFCODFFK
	{
		get
		{
			return NIBOOPNKIJH;
		}
		set
		{
			NIBOOPNKIJH = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOLMNEAPMIO => PKODEHJJAIN;

	public JPKBLHJDOAI NKDHEEHKKIH => ELIEFCODFFK;

	[DebuggerNonUserCode]
	public ODNFEKDPAEE(ODNFEKDPAEE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PKODEHJJAIN = ((FAGMGGJEEDO.CNIPJGDNKCI != null) ? FAGMGGJEEDO.PKODEHJJAIN.Clone() : null);
		ELIEFCODFFK = ((FAGMGGJEEDO.NIBOOPNKIJH != null) ? FAGMGGJEEDO.ELIEFCODFFK.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(ODNFEKDPAEE FAGMGGJEEDO)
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
		if (!object.Equals(PKODEHJJAIN, FAGMGGJEEDO.PKODEHJJAIN))
		{
			return false;
		}
		if (!object.Equals(ELIEFCODFFK, FAGMGGJEEDO.ELIEFCODFFK))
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
		if (CNIPJGDNKCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(PKODEHJJAIN);
		}
		if (NIBOOPNKIJH != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(ELIEFCODFFK);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODNFEKDPAEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CNIPJGDNKCI != null)
		{
			if (CNIPJGDNKCI == null)
			{
				CNIPJGDNKCI = new JPKBLHJDOAI();
			}
			PKODEHJJAIN.MergeFrom(FAGMGGJEEDO.PKODEHJJAIN);
		}
		if (FAGMGGJEEDO.NIBOOPNKIJH != null)
		{
			if (NIBOOPNKIJH == null)
			{
				NIBOOPNKIJH = new JPKBLHJDOAI();
			}
			ELIEFCODFFK.MergeFrom(FAGMGGJEEDO.ELIEFCODFFK);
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
		if (CNIPJGDNKCI != null)
		{
			num ^= PKODEHJJAIN.GetHashCode();
		}
		if (NIBOOPNKIJH != null)
		{
			num ^= ELIEFCODFFK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ODNFEKDPAEE()
	{
	}

	[DebuggerNonUserCode]
	public ODNFEKDPAEE Clone()
	{
		return new ODNFEKDPAEE(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (CNIPJGDNKCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKODEHJJAIN);
		}
		if (NIBOOPNKIJH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ELIEFCODFFK);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				if (CNIPJGDNKCI == null)
				{
					CNIPJGDNKCI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CNIPJGDNKCI);
				break;
			case 26u:
				if (NIBOOPNKIJH == null)
				{
					NIBOOPNKIJH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NIBOOPNKIJH);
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
		return Equals(FAGMGGJEEDO as ODNFEKDPAEE);
	}
}
