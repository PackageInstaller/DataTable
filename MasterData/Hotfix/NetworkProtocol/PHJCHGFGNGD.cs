using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PHJCHGFGNGD : IMessage<PHJCHGFGNGD>, IMessage, IEquatable<PHJCHGFGNGD>, IDeepCloneable<PHJCHGFGNGD>, IBufferMessage
{
	private static readonly MessageParser<PHJCHGFGNGD> MMNJJHHIGGP = new MessageParser<PHJCHGFGNGD>(() => new PHJCHGFGNGD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KCLKLCIGNEM = 1;

	private ulong CJDMNHDHKLE;

	public const int AEEMEKJFIPM = 2;

	private uint EOBCHMBLIDO;

	public const int JGGMOAFFKBM = 3;

	private uint IJOFJGDOHHE;

	public const int PNOFBLHLOIM = 4;

	private CJMBPDOPBAO ENGLNJNNAOJ;

	public const int PDABBFOEJLN = 5;

	private ulong LBHMBDPJKPA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PHJCHGFGNGD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(69);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong PHFLBOFBCPL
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PGGKGHKMINL
	{
		get
		{
			return EOBCHMBLIDO;
		}
		set
		{
			EOBCHMBLIDO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IOJOEGGJEGE
	{
		get
		{
			return IJOFJGDOHHE;
		}
		set
		{
			IJOFJGDOHHE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJMBPDOPBAO OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong ODCPODCPKJO
	{
		get
		{
			return LBHMBDPJKPA;
		}
		set
		{
			LBHMBDPJKPA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (PHFLBOFBCPL != 0L)
		{
			num ^= PHFLBOFBCPL.GetHashCode();
		}
		if (PGGKGHKMINL != 0)
		{
			num ^= PGGKGHKMINL.GetHashCode();
		}
		if (IOJOEGGJEGE != 0)
		{
			num ^= IOJOEGGJEGE.GetHashCode();
		}
		if (OFCHBADIANN != CJMBPDOPBAO.InspirationExchangeLogNone)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (ODCPODCPKJO != 0L)
		{
			num ^= ODCPODCPKJO.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PHFLBOFBCPL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(PHFLBOFBCPL);
		}
		if (PGGKGHKMINL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PGGKGHKMINL);
		}
		if (IOJOEGGJEGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IOJOEGGJEGE);
		}
		if (OFCHBADIANN != CJMBPDOPBAO.InspirationExchangeLogNone)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)OFCHBADIANN);
		}
		if (ODCPODCPKJO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(ODCPODCPKJO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PHJCHGFGNGD);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PHJCHGFGNGD()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PHJCHGFGNGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.PHFLBOFBCPL != 0L)
			{
				PHFLBOFBCPL = FAGMGGJEEDO.PHFLBOFBCPL;
			}
			if (FAGMGGJEEDO.PGGKGHKMINL != 0)
			{
				PGGKGHKMINL = FAGMGGJEEDO.PGGKGHKMINL;
			}
			if (FAGMGGJEEDO.IOJOEGGJEGE != 0)
			{
				IOJOEGGJEGE = FAGMGGJEEDO.IOJOEGGJEGE;
			}
			if (FAGMGGJEEDO.OFCHBADIANN != CJMBPDOPBAO.InspirationExchangeLogNone)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.ODCPODCPKJO != 0L)
			{
				ODCPODCPKJO = FAGMGGJEEDO.ODCPODCPKJO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				PHFLBOFBCPL = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				PGGKGHKMINL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IOJOEGGJEGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				OFCHBADIANN = (CJMBPDOPBAO)NJLELAOLJLP.ReadEnum();
				break;
			case 40u:
				ODCPODCPKJO = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHJCHGFGNGD Clone()
	{
		return new PHJCHGFGNGD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PHJCHGFGNGD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PHFLBOFBCPL != FAGMGGJEEDO.PHFLBOFBCPL)
		{
			return false;
		}
		if (PGGKGHKMINL != FAGMGGJEEDO.PGGKGHKMINL)
		{
			return false;
		}
		if (IOJOEGGJEGE != FAGMGGJEEDO.IOJOEGGJEGE)
		{
			return false;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (ODCPODCPKJO != FAGMGGJEEDO.ODCPODCPKJO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PHFLBOFBCPL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(PHFLBOFBCPL);
		}
		if (PGGKGHKMINL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGGKGHKMINL);
		}
		if (IOJOEGGJEGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOJOEGGJEGE);
		}
		if (OFCHBADIANN != CJMBPDOPBAO.InspirationExchangeLogNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)OFCHBADIANN);
		}
		if (ODCPODCPKJO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ODCPODCPKJO);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHJCHGFGNGD(PHJCHGFGNGD FAGMGGJEEDO)
		: this()
	{
		CJDMNHDHKLE = FAGMGGJEEDO.CJDMNHDHKLE;
		EOBCHMBLIDO = FAGMGGJEEDO.EOBCHMBLIDO;
		IJOFJGDOHHE = FAGMGGJEEDO.IJOFJGDOHHE;
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		LBHMBDPJKPA = FAGMGGJEEDO.LBHMBDPJKPA;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
