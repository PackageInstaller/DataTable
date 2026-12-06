using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DDCMGCAKIFD : IMessage<DDCMGCAKIFD>, IMessage, IEquatable<DDCMGCAKIFD>, IDeepCloneable<DDCMGCAKIFD>, IBufferMessage
{
	private static readonly MessageParser<DDCMGCAKIFD> MMNJJHHIGGP = new MessageParser<DDCMGCAKIFD>(() => new DDCMGCAKIFD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EOEDNLPKEPN = 1;

	private uint GDIMJDDPNKK;

	public const int PDPHDBKHGOL = 2;

	private uint GCANLDGGKJN;

	public const int IPKIDIKABNI = 3;

	private ulong MMCKDOPMGAL;

	public const int NHEGDCPACPG = 4;

	private uint PGFIHIFFDFN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DDCMGCAKIFD> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(29);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OBCNKHDDCMM
	{
		get
		{
			return GDIMJDDPNKK;
		}
		set
		{
			GDIMJDDPNKK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NMCGDGIFCMA
	{
		get
		{
			return GCANLDGGKJN;
		}
		set
		{
			GCANLDGGKJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EOCLLJOADCG
	{
		get
		{
			return MMCKDOPMGAL;
		}
		set
		{
			MMCKDOPMGAL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PNNHILLLLCK
	{
		get
		{
			return PGFIHIFFDFN;
		}
		set
		{
			PGFIHIFFDFN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DDCMGCAKIFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBCNKHDDCMM != FAGMGGJEEDO.OBCNKHDDCMM)
		{
			return false;
		}
		if (NMCGDGIFCMA != FAGMGGJEEDO.NMCGDGIFCMA)
		{
			return false;
		}
		if (EOCLLJOADCG != FAGMGGJEEDO.EOCLLJOADCG)
		{
			return false;
		}
		if (PNNHILLLLCK != FAGMGGJEEDO.PNNHILLLLCK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DDCMGCAKIFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OBCNKHDDCMM != 0)
			{
				OBCNKHDDCMM = FAGMGGJEEDO.OBCNKHDDCMM;
			}
			if (FAGMGGJEEDO.NMCGDGIFCMA != 0)
			{
				NMCGDGIFCMA = FAGMGGJEEDO.NMCGDGIFCMA;
			}
			if (FAGMGGJEEDO.EOCLLJOADCG != 0L)
			{
				EOCLLJOADCG = FAGMGGJEEDO.EOCLLJOADCG;
			}
			if (FAGMGGJEEDO.PNNHILLLLCK != 0)
			{
				PNNHILLLLCK = FAGMGGJEEDO.PNNHILLLLCK;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDCMGCAKIFD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDCMGCAKIFD()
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
	public int CalculateSize()
	{
		int num = 0;
		if (OBCNKHDDCMM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBCNKHDDCMM);
		}
		if (NMCGDGIFCMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMCGDGIFCMA);
		}
		if (EOCLLJOADCG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EOCLLJOADCG);
		}
		if (PNNHILLLLCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PNNHILLLLCK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				OBCNKHDDCMM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NMCGDGIFCMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EOCLLJOADCG = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				PNNHILLLLCK = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDCMGCAKIFD(DDCMGCAKIFD FAGMGGJEEDO)
		: this()
	{
		GDIMJDDPNKK = FAGMGGJEEDO.GDIMJDDPNKK;
		GCANLDGGKJN = FAGMGGJEEDO.GCANLDGGKJN;
		MMCKDOPMGAL = FAGMGGJEEDO.MMCKDOPMGAL;
		PGFIHIFFDFN = FAGMGGJEEDO.PGFIHIFFDFN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBCNKHDDCMM != 0)
		{
			num ^= OBCNKHDDCMM.GetHashCode();
		}
		if (NMCGDGIFCMA != 0)
		{
			num ^= NMCGDGIFCMA.GetHashCode();
		}
		if (EOCLLJOADCG != 0L)
		{
			num ^= EOCLLJOADCG.GetHashCode();
		}
		if (PNNHILLLLCK != 0)
		{
			num ^= PNNHILLLLCK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBCNKHDDCMM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBCNKHDDCMM);
		}
		if (NMCGDGIFCMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NMCGDGIFCMA);
		}
		if (EOCLLJOADCG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(EOCLLJOADCG);
		}
		if (PNNHILLLLCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PNNHILLLLCK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDCMGCAKIFD Clone()
	{
		return new DDCMGCAKIFD(this);
	}
}
