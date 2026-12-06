using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NFLOIINEBLO : IMessage<NFLOIINEBLO>, IMessage, IEquatable<NFLOIINEBLO>, IDeepCloneable<NFLOIINEBLO>, IBufferMessage
{
	private static readonly MessageParser<NFLOIINEBLO> MMNJJHHIGGP = new MessageParser<NFLOIINEBLO>(() => new NFLOIINEBLO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PNOFBLHLOIM = 1;

	private int ENGLNJNNAOJ;

	public const int GHLPGLMLKEG = 3;

	private uint AFIEKLAFENK;

	public const int IJFHMAPOOEH = 4;

	private uint KMHCLLAPHFM;

	public const int IOHGBIPMEKE = 5;

	private uint ADGEOJFGIIE;

	public const int FDFKBHBOOIE = 6;

	private int AHHNGKPIILF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NFLOIINEBLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(18);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OFCHBADIANN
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint APCHGALNNDA
	{
		get
		{
			return AFIEKLAFENK;
		}
		set
		{
			AFIEKLAFENK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KNNLILLLHAJ
	{
		get
		{
			return KMHCLLAPHFM;
		}
		set
		{
			KMHCLLAPHFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NLDMDBNOAMN
	{
		get
		{
			return ADGEOJFGIIE;
		}
		set
		{
			ADGEOJFGIIE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MNLPMGLNLEE
	{
		get
		{
			return AHHNGKPIILF;
		}
		set
		{
			AHHNGKPIILF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OFCHBADIANN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OFCHBADIANN);
		}
		if (APCHGALNNDA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APCHGALNNDA);
		}
		if (KNNLILLLHAJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KNNLILLLHAJ);
		}
		if (NLDMDBNOAMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLDMDBNOAMN);
		}
		if (MNLPMGLNLEE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MNLPMGLNLEE);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFLOIINEBLO()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OFCHBADIANN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(OFCHBADIANN);
		}
		if (APCHGALNNDA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(APCHGALNNDA);
		}
		if (KNNLILLLHAJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KNNLILLLHAJ);
		}
		if (NLDMDBNOAMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLDMDBNOAMN);
		}
		if (MNLPMGLNLEE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(MNLPMGLNLEE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NFLOIINEBLO(NFLOIINEBLO FAGMGGJEEDO)
		: this()
	{
		ENGLNJNNAOJ = FAGMGGJEEDO.ENGLNJNNAOJ;
		AFIEKLAFENK = FAGMGGJEEDO.AFIEKLAFENK;
		KMHCLLAPHFM = FAGMGGJEEDO.KMHCLLAPHFM;
		ADGEOJFGIIE = FAGMGGJEEDO.ADGEOJFGIIE;
		AHHNGKPIILF = FAGMGGJEEDO.AHHNGKPIILF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				OFCHBADIANN = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				APCHGALNNDA = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KNNLILLLHAJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NLDMDBNOAMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MNLPMGLNLEE = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NFLOIINEBLO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NFLOIINEBLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OFCHBADIANN != 0)
			{
				OFCHBADIANN = FAGMGGJEEDO.OFCHBADIANN;
			}
			if (FAGMGGJEEDO.APCHGALNNDA != 0)
			{
				APCHGALNNDA = FAGMGGJEEDO.APCHGALNNDA;
			}
			if (FAGMGGJEEDO.KNNLILLLHAJ != 0)
			{
				KNNLILLLHAJ = FAGMGGJEEDO.KNNLILLLHAJ;
			}
			if (FAGMGGJEEDO.NLDMDBNOAMN != 0)
			{
				NLDMDBNOAMN = FAGMGGJEEDO.NLDMDBNOAMN;
			}
			if (FAGMGGJEEDO.MNLPMGLNLEE != 0)
			{
				MNLPMGLNLEE = FAGMGGJEEDO.MNLPMGLNLEE;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NFLOIINEBLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OFCHBADIANN != FAGMGGJEEDO.OFCHBADIANN)
		{
			return false;
		}
		if (APCHGALNNDA != FAGMGGJEEDO.APCHGALNNDA)
		{
			return false;
		}
		if (KNNLILLLHAJ != FAGMGGJEEDO.KNNLILLLHAJ)
		{
			return false;
		}
		if (NLDMDBNOAMN != FAGMGGJEEDO.NLDMDBNOAMN)
		{
			return false;
		}
		if (MNLPMGLNLEE != FAGMGGJEEDO.MNLPMGLNLEE)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFLOIINEBLO Clone()
	{
		return new NFLOIINEBLO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OFCHBADIANN != 0)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (APCHGALNNDA != 0)
		{
			num ^= APCHGALNNDA.GetHashCode();
		}
		if (KNNLILLLHAJ != 0)
		{
			num ^= KNNLILLLHAJ.GetHashCode();
		}
		if (NLDMDBNOAMN != 0)
		{
			num ^= NLDMDBNOAMN.GetHashCode();
		}
		if (MNLPMGLNLEE != 0)
		{
			num ^= MNLPMGLNLEE.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
