using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BKHMEGNADHA : FNJFJGIKAEC, IMessage<BKHMEGNADHA>, IMessage, IEquatable<BKHMEGNADHA>, IDeepCloneable<BKHMEGNADHA>
{
	private static readonly MessageParser<BKHMEGNADHA> MMNJJHHIGGP = new MessageParser<BKHMEGNADHA>(() => new BKHMEGNADHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BJGMBKNHGMA = 2;

	private uint DPGBOBOLFMH;

	public const int LOGPDEELFGK = 3;

	private string JOECDCOLLBG = "";

	[DebuggerNonUserCode]
	public static MessageParser<BKHMEGNADHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzRefreshDepotReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FGGEABAEABB
	{
		get
		{
			return DPGBOBOLFMH;
		}
		set
		{
			DPGBOBOLFMH = value;
		}
	}

	[DebuggerNonUserCode]
	public string DMGCECHJDOA
	{
		get
		{
			return JOECDCOLLBG;
		}
		set
		{
			JOECDCOLLBG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OPLJGDLKKGL => FGGEABAEABB;

	public string DDJAHGKJMFE => DMGCECHJDOA;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKHMEGNADHA);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BKHMEGNADHA(BKHMEGNADHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DPGBOBOLFMH = FAGMGGJEEDO.DPGBOBOLFMH;
		JOECDCOLLBG = FAGMGGJEEDO.JOECDCOLLBG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FGGEABAEABB != 0)
		{
			num ^= FGGEABAEABB.GetHashCode();
		}
		if (DMGCECHJDOA.Length != 0)
		{
			num ^= DMGCECHJDOA.GetHashCode();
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
				FGGEABAEABB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				DMGCECHJDOA = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BKHMEGNADHA FAGMGGJEEDO)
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
		if (FGGEABAEABB != FAGMGGJEEDO.FGGEABAEABB)
		{
			return false;
		}
		if (DMGCECHJDOA != FAGMGGJEEDO.DMGCECHJDOA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BKHMEGNADHA Clone()
	{
		return new BKHMEGNADHA(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (FGGEABAEABB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGGEABAEABB);
		}
		if (DMGCECHJDOA.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DMGCECHJDOA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BKHMEGNADHA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BKHMEGNADHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FGGEABAEABB != 0)
			{
				FGGEABAEABB = FAGMGGJEEDO.FGGEABAEABB;
			}
			if (FAGMGGJEEDO.DMGCECHJDOA.Length != 0)
			{
				DMGCECHJDOA = FAGMGGJEEDO.DMGCECHJDOA;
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
		if (FGGEABAEABB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FGGEABAEABB);
		}
		if (DMGCECHJDOA.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DMGCECHJDOA);
		}
	}
}
