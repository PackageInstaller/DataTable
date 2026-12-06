using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IFOBKCOJPLP : IMessage<IFOBKCOJPLP>, IMessage, IEquatable<IFOBKCOJPLP>, IDeepCloneable<IFOBKCOJPLP>, IBufferMessage
{
	private static readonly MessageParser<IFOBKCOJPLP> MMNJJHHIGGP = new MessageParser<IFOBKCOJPLP>(() => new IFOBKCOJPLP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int OHDLDDKACKN = 2;

	private uint OHEKKFEFIIN;

	public const int EECMJLJNNHG = 3;

	private uint JMCLNKNPHOA;

	public const int EHOEOJLIBBL = 4;

	private uint EBFDDFBFAMH;

	public const int LLHLCJMPCBM = 5;

	private uint CLJDPNPMJCL;

	public const int ICBHAOLOMGP = 6;

	private uint DAMCDGDIAGM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IFOBKCOJPLP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(171);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KMJFHKHIHJC
	{
		get
		{
			return OHEKKFEFIIN;
		}
		set
		{
			OHEKKFEFIIN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NEAPBHLELED
	{
		get
		{
			return JMCLNKNPHOA;
		}
		set
		{
			JMCLNKNPHOA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IAJFDEKJFFJ
	{
		get
		{
			return EBFDDFBFAMH;
		}
		set
		{
			EBFDDFBFAMH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKMODNMFLOG
	{
		get
		{
			return CLJDPNPMJCL;
		}
		set
		{
			CLJDPNPMJCL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IGAJNAHLMAB
	{
		get
		{
			return DAMCDGDIAGM;
		}
		set
		{
			DAMCDGDIAGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (NEAPBHLELED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NEAPBHLELED);
		}
		if (IAJFDEKJFFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IAJFDEKJFFJ);
		}
		if (GKMODNMFLOG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(GKMODNMFLOG);
		}
		if (IGAJNAHLMAB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IGAJNAHLMAB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IFOBKCOJPLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (NEAPBHLELED != FAGMGGJEEDO.NEAPBHLELED)
		{
			return false;
		}
		if (IAJFDEKJFFJ != FAGMGGJEEDO.IAJFDEKJFFJ)
		{
			return false;
		}
		if (GKMODNMFLOG != FAGMGGJEEDO.GKMODNMFLOG)
		{
			return false;
		}
		if (IGAJNAHLMAB != FAGMGGJEEDO.IGAJNAHLMAB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (NEAPBHLELED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEAPBHLELED);
		}
		if (IAJFDEKJFFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IAJFDEKJFFJ);
		}
		if (GKMODNMFLOG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKMODNMFLOG);
		}
		if (IGAJNAHLMAB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGAJNAHLMAB);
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
		return Equals(FAGMGGJEEDO as IFOBKCOJPLP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (NEAPBHLELED != 0)
		{
			num ^= NEAPBHLELED.GetHashCode();
		}
		if (IAJFDEKJFFJ != 0)
		{
			num ^= IAJFDEKJFFJ.GetHashCode();
		}
		if (GKMODNMFLOG != 0)
		{
			num ^= GKMODNMFLOG.GetHashCode();
		}
		if (IGAJNAHLMAB != 0)
		{
			num ^= IGAJNAHLMAB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IFOBKCOJPLP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.NEAPBHLELED != 0)
			{
				NEAPBHLELED = FAGMGGJEEDO.NEAPBHLELED;
			}
			if (FAGMGGJEEDO.IAJFDEKJFFJ != 0)
			{
				IAJFDEKJFFJ = FAGMGGJEEDO.IAJFDEKJFFJ;
			}
			if (FAGMGGJEEDO.GKMODNMFLOG != 0)
			{
				GKMODNMFLOG = FAGMGGJEEDO.GKMODNMFLOG;
			}
			if (FAGMGGJEEDO.IGAJNAHLMAB != 0)
			{
				IGAJNAHLMAB = FAGMGGJEEDO.IGAJNAHLMAB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFOBKCOJPLP(IFOBKCOJPLP FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		JMCLNKNPHOA = FAGMGGJEEDO.JMCLNKNPHOA;
		EBFDDFBFAMH = FAGMGGJEEDO.EBFDDFBFAMH;
		CLJDPNPMJCL = FAGMGGJEEDO.CLJDPNPMJCL;
		DAMCDGDIAGM = FAGMGGJEEDO.DAMCDGDIAGM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NEAPBHLELED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				IAJFDEKJFFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GKMODNMFLOG = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				IGAJNAHLMAB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IFOBKCOJPLP Clone()
	{
		return new IFOBKCOJPLP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IFOBKCOJPLP()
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
