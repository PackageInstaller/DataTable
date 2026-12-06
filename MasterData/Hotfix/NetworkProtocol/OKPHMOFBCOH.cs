using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OKPHMOFBCOH : IMessage<OKPHMOFBCOH>, IMessage, IEquatable<OKPHMOFBCOH>, IDeepCloneable<OKPHMOFBCOH>, IBufferMessage
{
	private static readonly MessageParser<OKPHMOFBCOH> MMNJJHHIGGP = new MessageParser<OKPHMOFBCOH>(() => new OKPHMOFBCOH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BPJBGBMFOAE = 1;

	private uint OLEEOHPDLGJ;

	public const int KJLAPDGIKDO = 2;

	private uint NDOCNHPCEHG;

	public const int DOGAOKEKDAE = 3;

	private uint JJGAEHBPBGB;

	public const int MAKJJGDPHFK = 4;

	private uint PKCAFJPJOIM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OKPHMOFBCOH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(140);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PEDNGHOJJDF
	{
		get
		{
			return OLEEOHPDLGJ;
		}
		set
		{
			OLEEOHPDLGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ACFMBAFAOAD
	{
		get
		{
			return NDOCNHPCEHG;
		}
		set
		{
			NDOCNHPCEHG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GHKCIOEDPBA
	{
		get
		{
			return JJGAEHBPBGB;
		}
		set
		{
			JJGAEHBPBGB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EPKEIMIIKMN
	{
		get
		{
			return PKCAFJPJOIM;
		}
		set
		{
			PKCAFJPJOIM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PEDNGHOJJDF != 0)
		{
			num ^= PEDNGHOJJDF.GetHashCode();
		}
		if (ACFMBAFAOAD != 0)
		{
			num ^= ACFMBAFAOAD.GetHashCode();
		}
		if (GHKCIOEDPBA != 0)
		{
			num ^= GHKCIOEDPBA.GetHashCode();
		}
		if (EPKEIMIIKMN != 0)
		{
			num ^= EPKEIMIIKMN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				PEDNGHOJJDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ACFMBAFAOAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GHKCIOEDPBA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EPKEIMIIKMN = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OKPHMOFBCOH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OKPHMOFBCOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PEDNGHOJJDF != 0)
			{
				PEDNGHOJJDF = FAGMGGJEEDO.PEDNGHOJJDF;
			}
			if (FAGMGGJEEDO.ACFMBAFAOAD != 0)
			{
				ACFMBAFAOAD = FAGMGGJEEDO.ACFMBAFAOAD;
			}
			if (FAGMGGJEEDO.GHKCIOEDPBA != 0)
			{
				GHKCIOEDPBA = FAGMGGJEEDO.GHKCIOEDPBA;
			}
			if (FAGMGGJEEDO.EPKEIMIIKMN != 0)
			{
				EPKEIMIIKMN = FAGMGGJEEDO.EPKEIMIIKMN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OKPHMOFBCOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PEDNGHOJJDF != FAGMGGJEEDO.PEDNGHOJJDF)
		{
			return false;
		}
		if (ACFMBAFAOAD != FAGMGGJEEDO.ACFMBAFAOAD)
		{
			return false;
		}
		if (GHKCIOEDPBA != FAGMGGJEEDO.GHKCIOEDPBA)
		{
			return false;
		}
		if (EPKEIMIIKMN != FAGMGGJEEDO.EPKEIMIIKMN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OKPHMOFBCOH Clone()
	{
		return new OKPHMOFBCOH(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PEDNGHOJJDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PEDNGHOJJDF);
		}
		if (ACFMBAFAOAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(ACFMBAFAOAD);
		}
		if (GHKCIOEDPBA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GHKCIOEDPBA);
		}
		if (EPKEIMIIKMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EPKEIMIIKMN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (PEDNGHOJJDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEDNGHOJJDF);
		}
		if (ACFMBAFAOAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACFMBAFAOAD);
		}
		if (GHKCIOEDPBA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GHKCIOEDPBA);
		}
		if (EPKEIMIIKMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EPKEIMIIKMN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKPHMOFBCOH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OKPHMOFBCOH(OKPHMOFBCOH FAGMGGJEEDO)
		: this()
	{
		OLEEOHPDLGJ = FAGMGGJEEDO.OLEEOHPDLGJ;
		NDOCNHPCEHG = FAGMGGJEEDO.NDOCNHPCEHG;
		JJGAEHBPBGB = FAGMGGJEEDO.JJGAEHBPBGB;
		PKCAFJPJOIM = FAGMGGJEEDO.PKCAFJPJOIM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
