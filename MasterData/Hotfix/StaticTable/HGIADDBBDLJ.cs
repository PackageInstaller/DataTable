using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HGIADDBBDLJ : FNJFJGIKAEC, IMessage<HGIADDBBDLJ>, IMessage, IEquatable<HGIADDBBDLJ>, IDeepCloneable<HGIADDBBDLJ>
{
	private static readonly MessageParser<HGIADDBBDLJ> MMNJJHHIGGP = new MessageParser<HGIADDBBDLJ>(() => new HGIADDBBDLJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GPGNBJAHPNC = 2;

	private string HLDKDKBMCKP = "";

	[DebuggerNonUserCode]
	public static MessageParser<HGIADDBBDLJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildFlagMarkReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string BJDKMKPAKCL
	{
		get
		{
			return HLDKDKBMCKP;
		}
		set
		{
			HLDKDKBMCKP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string AECBKAOPHBA => BJDKMKPAKCL;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HGIADDBBDLJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(HGIADDBBDLJ FAGMGGJEEDO)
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
		if (BJDKMKPAKCL != FAGMGGJEEDO.BJDKMKPAKCL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HGIADDBBDLJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJDKMKPAKCL.Length != 0)
			{
				BJDKMKPAKCL = FAGMGGJEEDO.BJDKMKPAKCL;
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
		if (BJDKMKPAKCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(BJDKMKPAKCL);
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
		if (BJDKMKPAKCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJDKMKPAKCL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HGIADDBBDLJ()
	{
	}

	[DebuggerNonUserCode]
	public HGIADDBBDLJ(HGIADDBBDLJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HLDKDKBMCKP = FAGMGGJEEDO.HLDKDKBMCKP;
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
		if (BJDKMKPAKCL.Length != 0)
		{
			num ^= BJDKMKPAKCL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HGIADDBBDLJ Clone()
	{
		return new HGIADDBBDLJ(this);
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
				BJDKMKPAKCL = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
