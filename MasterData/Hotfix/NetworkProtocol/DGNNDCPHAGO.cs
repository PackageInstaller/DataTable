using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DGNNDCPHAGO : IMessage<DGNNDCPHAGO>, IMessage, IEquatable<DGNNDCPHAGO>, IDeepCloneable<DGNNDCPHAGO>, IBufferMessage
{
	private static readonly MessageParser<DGNNDCPHAGO> MMNJJHHIGGP = new MessageParser<DGNNDCPHAGO>(() => new DGNNDCPHAGO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int PGDICCPJIMO = 2;

	private uint LEEGEFDPOFE;

	public const int LOAPFBHDOMJ = 3;

	private uint OBENDHOHDBJ;

	public const int LAJALFJENKH = 4;

	private uint PIHDDFKBLJN;

	public const int ANMHDHEOICH = 5;

	private uint LACDDELCCFI;

	public const int CFIKHIBCKCI = 6;

	private uint LOJNGGLGEEC;

	public const int NCCDBGHDJHO = 7;

	private uint KLAENCLEOHP;

	public const int LKBJKNEPEKJ = 8;

	private uint FAGPFKDPJNN;

	public const int KEPCCHMKGBI = 9;

	private uint DENKCINPCBE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DGNNDCPHAGO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(3);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AHLAFIEFBED
	{
		get
		{
			return OBENDHOHDBJ;
		}
		set
		{
			OBENDHOHDBJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IILPPJKCLIO
	{
		get
		{
			return PIHDDFKBLJN;
		}
		set
		{
			PIHDDFKBLJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PHFCPKNENHD
	{
		get
		{
			return LACDDELCCFI;
		}
		set
		{
			LACDDELCCFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NAEJIDJEDKH
	{
		get
		{
			return LOJNGGLGEEC;
		}
		set
		{
			LOJNGGLGEEC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DNDFOBFNFKG
	{
		get
		{
			return KLAENCLEOHP;
		}
		set
		{
			KLAENCLEOHP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JHKAPJMIBFK
	{
		get
		{
			return FAGPFKDPJNN;
		}
		set
		{
			FAGPFKDPJNN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BDCJPCCFAEL
	{
		get
		{
			return DENKCINPCBE;
		}
		set
		{
			DENKCINPCBE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DGNNDCPHAGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (AHLAFIEFBED != FAGMGGJEEDO.AHLAFIEFBED)
		{
			return false;
		}
		if (IILPPJKCLIO != FAGMGGJEEDO.IILPPJKCLIO)
		{
			return false;
		}
		if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
		{
			return false;
		}
		if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
		{
			return false;
		}
		if (DNDFOBFNFKG != FAGMGGJEEDO.DNDFOBFNFKG)
		{
			return false;
		}
		if (JHKAPJMIBFK != FAGMGGJEEDO.JHKAPJMIBFK)
		{
			return false;
		}
		if (BDCJPCCFAEL != FAGMGGJEEDO.BDCJPCCFAEL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (AHLAFIEFBED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AHLAFIEFBED);
		}
		if (IILPPJKCLIO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IILPPJKCLIO);
		}
		if (PHFCPKNENHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
		}
		if (NAEJIDJEDKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
		}
		if (DNDFOBFNFKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(DNDFOBFNFKG);
		}
		if (JHKAPJMIBFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(JHKAPJMIBFK);
		}
		if (BDCJPCCFAEL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BDCJPCCFAEL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGNNDCPHAGO()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGNNDCPHAGO Clone()
	{
		return new DGNNDCPHAGO(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGNNDCPHAGO(DGNNDCPHAGO FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		OBENDHOHDBJ = FAGMGGJEEDO.OBENDHOHDBJ;
		PIHDDFKBLJN = FAGMGGJEEDO.PIHDDFKBLJN;
		LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
		LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
		KLAENCLEOHP = FAGMGGJEEDO.KLAENCLEOHP;
		FAGPFKDPJNN = FAGMGGJEEDO.FAGPFKDPJNN;
		DENKCINPCBE = FAGMGGJEEDO.DENKCINPCBE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (AHLAFIEFBED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHLAFIEFBED);
		}
		if (IILPPJKCLIO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IILPPJKCLIO);
		}
		if (PHFCPKNENHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
		}
		if (NAEJIDJEDKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
		}
		if (DNDFOBFNFKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DNDFOBFNFKG);
		}
		if (JHKAPJMIBFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHKAPJMIBFK);
		}
		if (BDCJPCCFAEL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDCJPCCFAEL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AHLAFIEFBED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IILPPJKCLIO = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				DNDFOBFNFKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				JHKAPJMIBFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BDCJPCCFAEL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DGNNDCPHAGO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.AHLAFIEFBED != 0)
			{
				AHLAFIEFBED = FAGMGGJEEDO.AHLAFIEFBED;
			}
			if (FAGMGGJEEDO.IILPPJKCLIO != 0)
			{
				IILPPJKCLIO = FAGMGGJEEDO.IILPPJKCLIO;
			}
			if (FAGMGGJEEDO.PHFCPKNENHD != 0)
			{
				PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
			}
			if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
			{
				NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
			}
			if (FAGMGGJEEDO.DNDFOBFNFKG != 0)
			{
				DNDFOBFNFKG = FAGMGGJEEDO.DNDFOBFNFKG;
			}
			if (FAGMGGJEEDO.JHKAPJMIBFK != 0)
			{
				JHKAPJMIBFK = FAGMGGJEEDO.JHKAPJMIBFK;
			}
			if (FAGMGGJEEDO.BDCJPCCFAEL != 0)
			{
				BDCJPCCFAEL = FAGMGGJEEDO.BDCJPCCFAEL;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGNNDCPHAGO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (AHLAFIEFBED != 0)
		{
			num ^= AHLAFIEFBED.GetHashCode();
		}
		if (IILPPJKCLIO != 0)
		{
			num ^= IILPPJKCLIO.GetHashCode();
		}
		if (PHFCPKNENHD != 0)
		{
			num ^= PHFCPKNENHD.GetHashCode();
		}
		if (NAEJIDJEDKH != 0)
		{
			num ^= NAEJIDJEDKH.GetHashCode();
		}
		if (DNDFOBFNFKG != 0)
		{
			num ^= DNDFOBFNFKG.GetHashCode();
		}
		if (JHKAPJMIBFK != 0)
		{
			num ^= JHKAPJMIBFK.GetHashCode();
		}
		if (BDCJPCCFAEL != 0)
		{
			num ^= BDCJPCCFAEL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
