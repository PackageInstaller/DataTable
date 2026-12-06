using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MPKPKDMMHHB : IMessage<MPKPKDMMHHB>, IMessage, IEquatable<MPKPKDMMHHB>, IDeepCloneable<MPKPKDMMHHB>, IBufferMessage
{
	private static readonly MessageParser<MPKPKDMMHHB> MMNJJHHIGGP = new MessageParser<MPKPKDMMHHB>(() => new MPKPKDMMHHB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PKHNKMAAHEC = 1;

	private uint IAJOBOLPFGO;

	public const int HLNKCENFGOH = 2;

	private uint MAINNAKLCJL;

	public const int KNPLGCJIAMO = 3;

	private ulong FNBDIEJNGMI;

	public const int JOBODJOAEJP = 4;

	private uint PFPBCOIHEPC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MPKPKDMMHHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(81);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NFCPDJDMDMH
	{
		get
		{
			return IAJOBOLPFGO;
		}
		set
		{
			IAJOBOLPFGO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GEIPBDIBPPH
	{
		get
		{
			return MAINNAKLCJL;
		}
		set
		{
			MAINNAKLCJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OHDDPAMPMGJ
	{
		get
		{
			return PFPBCOIHEPC;
		}
		set
		{
			PFPBCOIHEPC = value;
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
	public int CalculateSize()
	{
		int num = 0;
		if (NFCPDJDMDMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFCPDJDMDMH);
		}
		if (GEIPBDIBPPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEIPBDIBPPH);
		}
		if (IDCDOBMGOKG != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(IDCDOBMGOKG);
		}
		if (OHDDPAMPMGJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHDDPAMPMGJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MPKPKDMMHHB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NFCPDJDMDMH != 0)
		{
			num ^= NFCPDJDMDMH.GetHashCode();
		}
		if (GEIPBDIBPPH != 0)
		{
			num ^= GEIPBDIBPPH.GetHashCode();
		}
		if (IDCDOBMGOKG != 0L)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (OHDDPAMPMGJ != 0)
		{
			num ^= OHDDPAMPMGJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPKPKDMMHHB()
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
	public bool Equals(MPKPKDMMHHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NFCPDJDMDMH != FAGMGGJEEDO.NFCPDJDMDMH)
		{
			return false;
		}
		if (GEIPBDIBPPH != FAGMGGJEEDO.GEIPBDIBPPH)
		{
			return false;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (OHDDPAMPMGJ != FAGMGGJEEDO.OHDDPAMPMGJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MPKPKDMMHHB Clone()
	{
		return new MPKPKDMMHHB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MPKPKDMMHHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NFCPDJDMDMH != 0)
			{
				NFCPDJDMDMH = FAGMGGJEEDO.NFCPDJDMDMH;
			}
			if (FAGMGGJEEDO.GEIPBDIBPPH != 0)
			{
				GEIPBDIBPPH = FAGMGGJEEDO.GEIPBDIBPPH;
			}
			if (FAGMGGJEEDO.IDCDOBMGOKG != 0L)
			{
				IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
			}
			if (FAGMGGJEEDO.OHDDPAMPMGJ != 0)
			{
				OHDDPAMPMGJ = FAGMGGJEEDO.OHDDPAMPMGJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MPKPKDMMHHB(MPKPKDMMHHB FAGMGGJEEDO)
		: this()
	{
		IAJOBOLPFGO = FAGMGGJEEDO.IAJOBOLPFGO;
		MAINNAKLCJL = FAGMGGJEEDO.MAINNAKLCJL;
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		PFPBCOIHEPC = FAGMGGJEEDO.PFPBCOIHEPC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				NFCPDJDMDMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GEIPBDIBPPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt64();
				break;
			case 32u:
				OHDDPAMPMGJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NFCPDJDMDMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NFCPDJDMDMH);
		}
		if (GEIPBDIBPPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GEIPBDIBPPH);
		}
		if (IDCDOBMGOKG != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(IDCDOBMGOKG);
		}
		if (OHDDPAMPMGJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(OHDDPAMPMGJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
