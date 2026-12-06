using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NIEEKLHGOHN : IMessage<NIEEKLHGOHN>, IMessage, IEquatable<NIEEKLHGOHN>, IDeepCloneable<NIEEKLHGOHN>, IBufferMessage
{
	private static readonly MessageParser<NIEEKLHGOHN> MMNJJHHIGGP = new MessageParser<NIEEKLHGOHN>(() => new NIEEKLHGOHN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int PMAAPNJJNGE = 3;

	private long OBDNOOOCDFE;

	public const int KMINCPKKCCD = 4;

	private bool JLMCIMBHFIL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NIEEKLHGOHN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(13);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BJHIGAPDGBP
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
	[GeneratedCode("protoc", null)]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long JOGLHHDALBE
	{
		get
		{
			return OBDNOOOCDFE;
		}
		set
		{
			OBDNOOOCDFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FOLJDDNEINN
	{
		get
		{
			return JLMCIMBHFIL;
		}
		set
		{
			JLMCIMBHFIL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (JOGLHHDALBE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(JOGLHHDALBE);
		}
		if (FOLJDDNEINN)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NIEEKLHGOHN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
			{
				MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
			}
			if (FAGMGGJEEDO.JOGLHHDALBE != 0L)
			{
				JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
			}
			if (FAGMGGJEEDO.FOLJDDNEINN)
			{
				FOLJDDNEINN = FAGMGGJEEDO.FOLJDDNEINN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (JOGLHHDALBE != 0L)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (FOLJDDNEINN)
		{
			num ^= FOLJDDNEINN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NIEEKLHGOHN FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		if (FOLJDDNEINN != FAGMGGJEEDO.FOLJDDNEINN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				JOGLHHDALBE = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				FOLJDDNEINN = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (JOGLHHDALBE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(JOGLHHDALBE);
		}
		if (FOLJDDNEINN)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(FOLJDDNEINN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIEEKLHGOHN Clone()
	{
		return new NIEEKLHGOHN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIEEKLHGOHN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIEEKLHGOHN(NIEEKLHGOHN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		JLMCIMBHFIL = FAGMGGJEEDO.JLMCIMBHFIL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIEEKLHGOHN()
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
}
