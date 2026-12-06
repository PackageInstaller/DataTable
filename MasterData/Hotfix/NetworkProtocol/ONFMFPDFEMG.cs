using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class ONFMFPDFEMG : IMessage<ONFMFPDFEMG>, IMessage, IEquatable<ONFMFPDFEMG>, IDeepCloneable<ONFMFPDFEMG>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ONFMFPDFEMG> MMNJJHHIGGP = new MessageParser<ONFMFPDFEMG>(() => new ONFMFPDFEMG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LFGGBIEJOAN = 1;

	private uint FLDJGMHIJOI;

	public const int EJOKPOGLHOE = 2;

	private long AKEIIHNAOKB;

	public const int HKAAMAAMPGM = 3;

	private uint OKAFJHFIDGC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ONFMFPDFEMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(72);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IKNMBIBJHJA
	{
		get
		{
			return FLDJGMHIJOI;
		}
		set
		{
			FLDJGMHIJOI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CINGKCFMPDI
	{
		get
		{
			return AKEIIHNAOKB;
		}
		set
		{
			AKEIIHNAOKB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GOFELJIOFLI
	{
		get
		{
			return OKAFJHFIDGC;
		}
		set
		{
			OKAFJHFIDGC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ONFMFPDFEMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IKNMBIBJHJA != FAGMGGJEEDO.IKNMBIBJHJA)
		{
			return false;
		}
		if (CINGKCFMPDI != FAGMGGJEEDO.CINGKCFMPDI)
		{
			return false;
		}
		if (GOFELJIOFLI != FAGMGGJEEDO.GOFELJIOFLI)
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				IKNMBIBJHJA = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CINGKCFMPDI = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				GOFELJIOFLI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IKNMBIBJHJA != 0)
		{
			num ^= IKNMBIBJHJA.GetHashCode();
		}
		if (CINGKCFMPDI != 0L)
		{
			num ^= CINGKCFMPDI.GetHashCode();
		}
		if (GOFELJIOFLI != 0)
		{
			num ^= GOFELJIOFLI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ONFMFPDFEMG()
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
	public void MergeFrom(ONFMFPDFEMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IKNMBIBJHJA != 0)
			{
				IKNMBIBJHJA = FAGMGGJEEDO.IKNMBIBJHJA;
			}
			if (FAGMGGJEEDO.CINGKCFMPDI != 0L)
			{
				CINGKCFMPDI = FAGMGGJEEDO.CINGKCFMPDI;
			}
			if (FAGMGGJEEDO.GOFELJIOFLI != 0)
			{
				GOFELJIOFLI = FAGMGGJEEDO.GOFELJIOFLI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IKNMBIBJHJA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IKNMBIBJHJA);
		}
		if (CINGKCFMPDI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(CINGKCFMPDI);
		}
		if (GOFELJIOFLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GOFELJIOFLI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ONFMFPDFEMG);
	}

	public uint KGGCAEPMFHB()
	{
		return 12497u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ONFMFPDFEMG(ONFMFPDFEMG FAGMGGJEEDO)
		: this()
	{
		FLDJGMHIJOI = FAGMGGJEEDO.FLDJGMHIJOI;
		AKEIIHNAOKB = FAGMGGJEEDO.AKEIIHNAOKB;
		OKAFJHFIDGC = FAGMGGJEEDO.OKAFJHFIDGC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ONFMFPDFEMG Clone()
	{
		return new ONFMFPDFEMG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (IKNMBIBJHJA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IKNMBIBJHJA);
		}
		if (CINGKCFMPDI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CINGKCFMPDI);
		}
		if (GOFELJIOFLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOFELJIOFLI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
