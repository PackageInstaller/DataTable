using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EGOAJDKJOJL : FNJFJGIKAEC, IMessage<EGOAJDKJOJL>, IMessage, IEquatable<EGOAJDKJOJL>, IDeepCloneable<EGOAJDKJOJL>
{
	private static readonly MessageParser<EGOAJDKJOJL> MMNJJHHIGGP = new MessageParser<EGOAJDKJOJL>(() => new EGOAJDKJOJL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BMPILOHFJGJ = 2;

	private string NPOIDEPEHFJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<EGOAJDKJOJL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCutflowerReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ELKIOPNJFDP
	{
		get
		{
			return NPOIDEPEHFJ;
		}
		set
		{
			NPOIDEPEHFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string MJFBLBIJOFG => ELKIOPNJFDP;

	[DebuggerNonUserCode]
	public void MergeFrom(EGOAJDKJOJL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ELKIOPNJFDP.Length != 0)
			{
				ELKIOPNJFDP = FAGMGGJEEDO.ELKIOPNJFDP;
			}
		}
	}

	[DebuggerNonUserCode]
	public EGOAJDKJOJL(EGOAJDKJOJL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NPOIDEPEHFJ = FAGMGGJEEDO.NPOIDEPEHFJ;
	}

	[DebuggerNonUserCode]
	public EGOAJDKJOJL Clone()
	{
		return new EGOAJDKJOJL(this);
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
		if (ELKIOPNJFDP.Length != 0)
		{
			num ^= ELKIOPNJFDP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public EGOAJDKJOJL()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ELKIOPNJFDP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ELKIOPNJFDP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EGOAJDKJOJL);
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
				ELKIOPNJFDP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(EGOAJDKJOJL FAGMGGJEEDO)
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
		if (ELKIOPNJFDP != FAGMGGJEEDO.ELKIOPNJFDP)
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
		if (ELKIOPNJFDP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(ELKIOPNJFDP);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
