using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NMHBECAIFPC : IMessage<NMHBECAIFPC>, IMessage, IEquatable<NMHBECAIFPC>, IDeepCloneable<NMHBECAIFPC>, IBufferMessage
{
	private static readonly MessageParser<NMHBECAIFPC> MMNJJHHIGGP = new MessageParser<NMHBECAIFPC>(() => new NMHBECAIFPC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int CJCMJKIFPBC = 2;

	private uint JCKIHCKHNBJ;

	public const int NLINANPNEAI = 3;

	private uint GKEICDLNKEO;

	public const int ADOLDLOFHIH = 4;

	private long LBLMOCIJHIP;

	public const int BAPJJPEPAJP = 5;

	private ulong GDGENEEIDFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NMHBECAIFPC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ThemeReflection.Descriptor.MessageTypes.get_Item(15);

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
	public uint IOLEHGJGDBO
	{
		get
		{
			return JCKIHCKHNBJ;
		}
		set
		{
			JCKIHCKHNBJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BPGPOJBAKOJ
	{
		get
		{
			return GKEICDLNKEO;
		}
		set
		{
			GKEICDLNKEO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GFFJNBAPCPI
	{
		get
		{
			return LBLMOCIJHIP;
		}
		set
		{
			LBLMOCIJHIP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong KLEEAFEGJKD
	{
		get
		{
			return GDGENEEIDFD;
		}
		set
		{
			GDGENEEIDFD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NMHBECAIFPC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.IOLEHGJGDBO != 0)
			{
				IOLEHGJGDBO = FAGMGGJEEDO.IOLEHGJGDBO;
			}
			if (FAGMGGJEEDO.BPGPOJBAKOJ != 0)
			{
				BPGPOJBAKOJ = FAGMGGJEEDO.BPGPOJBAKOJ;
			}
			if (FAGMGGJEEDO.GFFJNBAPCPI != 0L)
			{
				GFFJNBAPCPI = FAGMGGJEEDO.GFFJNBAPCPI;
			}
			if (FAGMGGJEEDO.KLEEAFEGJKD != 0L)
			{
				KLEEAFEGJKD = FAGMGGJEEDO.KLEEAFEGJKD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NMHBECAIFPC FAGMGGJEEDO)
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
		if (IOLEHGJGDBO != FAGMGGJEEDO.IOLEHGJGDBO)
		{
			return false;
		}
		if (BPGPOJBAKOJ != FAGMGGJEEDO.BPGPOJBAKOJ)
		{
			return false;
		}
		if (GFFJNBAPCPI != FAGMGGJEEDO.GFFJNBAPCPI)
		{
			return false;
		}
		if (KLEEAFEGJKD != FAGMGGJEEDO.KLEEAFEGJKD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMHBECAIFPC(NMHBECAIFPC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCKIHCKHNBJ = FAGMGGJEEDO.JCKIHCKHNBJ;
		GKEICDLNKEO = FAGMGGJEEDO.GKEICDLNKEO;
		LBLMOCIJHIP = FAGMGGJEEDO.LBLMOCIJHIP;
		GDGENEEIDFD = FAGMGGJEEDO.GDGENEEIDFD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (IOLEHGJGDBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IOLEHGJGDBO);
		}
		if (BPGPOJBAKOJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BPGPOJBAKOJ);
		}
		if (GFFJNBAPCPI != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(GFFJNBAPCPI);
		}
		if (KLEEAFEGJKD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt64(KLEEAFEGJKD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
		if (IOLEHGJGDBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IOLEHGJGDBO);
		}
		if (BPGPOJBAKOJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPGPOJBAKOJ);
		}
		if (GFFJNBAPCPI != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GFFJNBAPCPI);
		}
		if (KLEEAFEGJKD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(KLEEAFEGJKD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
		if (IOLEHGJGDBO != 0)
		{
			num ^= IOLEHGJGDBO.GetHashCode();
		}
		if (BPGPOJBAKOJ != 0)
		{
			num ^= BPGPOJBAKOJ.GetHashCode();
		}
		if (GFFJNBAPCPI != 0L)
		{
			num ^= GFFJNBAPCPI.GetHashCode();
		}
		if (KLEEAFEGJKD != 0L)
		{
			num ^= KLEEAFEGJKD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NMHBECAIFPC()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMHBECAIFPC);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				IOLEHGJGDBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BPGPOJBAKOJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GFFJNBAPCPI = NJLELAOLJLP.ReadInt64();
				break;
			case 40u:
				KLEEAFEGJKD = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NMHBECAIFPC Clone()
	{
		return new NMHBECAIFPC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
