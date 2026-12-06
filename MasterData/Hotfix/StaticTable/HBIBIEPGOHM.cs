using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HBIBIEPGOHM : FNJFJGIKAEC, IMessage<HBIBIEPGOHM>, IMessage, IEquatable<HBIBIEPGOHM>, IDeepCloneable<HBIBIEPGOHM>
{
	private static readonly MessageParser<HBIBIEPGOHM> MMNJJHHIGGP = new MessageParser<HBIBIEPGOHM>(() => new HBIBIEPGOHM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int EOODLDEPLMK = 2;

	private string ABCKLMOEEPL = "";

	[DebuggerNonUserCode]
	public static MessageParser<HBIBIEPGOHM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyMNgameDoodlejumpEnvironmentReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string KMDKGMHFBNP
	{
		get
		{
			return ABCKLMOEEPL;
		}
		set
		{
			ABCKLMOEEPL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string OBKNFFKCEMF => KMDKGMHFBNP;

	[DebuggerNonUserCode]
	public void MergeFrom(HBIBIEPGOHM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.KMDKGMHFBNP.Length != 0)
			{
				KMDKGMHFBNP = FAGMGGJEEDO.KMDKGMHFBNP;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HBIBIEPGOHM(HBIBIEPGOHM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ABCKLMOEEPL = FAGMGGJEEDO.ABCKLMOEEPL;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (KMDKGMHFBNP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KMDKGMHFBNP);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HBIBIEPGOHM FAGMGGJEEDO)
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
		if (KMDKGMHFBNP != FAGMGGJEEDO.KMDKGMHFBNP)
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
		if (KMDKGMHFBNP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KMDKGMHFBNP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HBIBIEPGOHM()
	{
	}

	[DebuggerNonUserCode]
	public HBIBIEPGOHM Clone()
	{
		return new HBIBIEPGOHM(this);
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
				KMDKGMHFBNP = NJLELAOLJLP.ReadString();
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
		if (KMDKGMHFBNP.Length != 0)
		{
			num ^= KMDKGMHFBNP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBIBIEPGOHM);
	}
}
