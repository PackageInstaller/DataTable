using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CJNBPAHOFBC : IMessage<CJNBPAHOFBC>, IMessage, IEquatable<CJNBPAHOFBC>, IDeepCloneable<CJNBPAHOFBC>, IBufferMessage
{
	private static readonly MessageParser<CJNBPAHOFBC> MMNJJHHIGGP = new MessageParser<CJNBPAHOFBC>(() => new CJNBPAHOFBC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LIIHPFKAMJH = 1;

	private NIIBNDDJHIH PBLIDFHEBFM;

	public const int FBMELGGHDHA = 2;

	private uint FLFOEKPLICD;

	public const int AOJBFHGBHOK = 3;

	private uint HIMGJDAEGKF;

	public const int HANHMELMOAB = 10;

	private uint OGOGNEBEBMP;

	public const int FKBONDIIEKJ = 11;

	private uint FPFDEFPDOFA;

	public const int DIHJKKDOLNB = 12;

	private uint LEPPCEDEGLN;

	public const int JAKFLHGKGIB = 13;

	private uint OEFLGGLKPGO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CJNBPAHOFBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(22);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NIIBNDDJHIH MJFOKKLDAHN
	{
		get
		{
			return PBLIDFHEBFM;
		}
		set
		{
			PBLIDFHEBFM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OGLPCBDGDPC
	{
		get
		{
			return HIMGJDAEGKF;
		}
		set
		{
			HIMGJDAEGKF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGEKFKPFBBB
	{
		get
		{
			return OGOGNEBEBMP;
		}
		set
		{
			OGOGNEBEBMP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MGKOFMKFHLF
	{
		get
		{
			return FPFDEFPDOFA;
		}
		set
		{
			FPFDEFPDOFA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OJECNEEPNCC
	{
		get
		{
			return LEPPCEDEGLN;
		}
		set
		{
			LEPPCEDEGLN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DCPDINFNEGD
	{
		get
		{
			return OEFLGGLKPGO;
		}
		set
		{
			OEFLGGLKPGO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJNBPAHOFBC Clone()
	{
		return new CJNBPAHOFBC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CJNBPAHOFBC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MJFOKKLDAHN != NIIBNDDJHIH.DataNone)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)MJFOKKLDAHN);
		}
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
		}
		if (OGLPCBDGDPC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(OGLPCBDGDPC);
		}
		if (FGEKFKPFBBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(FGEKFKPFBBB);
		}
		if (MGKOFMKFHLF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(MGKOFMKFHLF);
		}
		if (OJECNEEPNCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(OJECNEEPNCC);
		}
		if (DCPDINFNEGD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(DCPDINFNEGD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public CJNBPAHOFBC(CJNBPAHOFBC FAGMGGJEEDO)
		: this()
	{
		PBLIDFHEBFM = FAGMGGJEEDO.PBLIDFHEBFM;
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		HIMGJDAEGKF = FAGMGGJEEDO.HIMGJDAEGKF;
		OGOGNEBEBMP = FAGMGGJEEDO.OGOGNEBEBMP;
		FPFDEFPDOFA = FAGMGGJEEDO.FPFDEFPDOFA;
		LEPPCEDEGLN = FAGMGGJEEDO.LEPPCEDEGLN;
		OEFLGGLKPGO = FAGMGGJEEDO.OEFLGGLKPGO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MJFOKKLDAHN != NIIBNDDJHIH.DataNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MJFOKKLDAHN);
		}
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
		}
		if (OGLPCBDGDPC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OGLPCBDGDPC);
		}
		if (FGEKFKPFBBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGEKFKPFBBB);
		}
		if (MGKOFMKFHLF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGKOFMKFHLF);
		}
		if (OJECNEEPNCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJECNEEPNCC);
		}
		if (DCPDINFNEGD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPDINFNEGD);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MJFOKKLDAHN != NIIBNDDJHIH.DataNone)
		{
			num ^= MJFOKKLDAHN.GetHashCode();
		}
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		if (OGLPCBDGDPC != 0)
		{
			num ^= OGLPCBDGDPC.GetHashCode();
		}
		if (FGEKFKPFBBB != 0)
		{
			num ^= FGEKFKPFBBB.GetHashCode();
		}
		if (MGKOFMKFHLF != 0)
		{
			num ^= MGKOFMKFHLF.GetHashCode();
		}
		if (OJECNEEPNCC != 0)
		{
			num ^= OJECNEEPNCC.GetHashCode();
		}
		if (DCPDINFNEGD != 0)
		{
			num ^= DCPDINFNEGD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CJNBPAHOFBC()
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
	public void MergeFrom(CJNBPAHOFBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MJFOKKLDAHN != NIIBNDDJHIH.DataNone)
			{
				MJFOKKLDAHN = FAGMGGJEEDO.MJFOKKLDAHN;
			}
			if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
			{
				PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
			}
			if (FAGMGGJEEDO.OGLPCBDGDPC != 0)
			{
				OGLPCBDGDPC = FAGMGGJEEDO.OGLPCBDGDPC;
			}
			if (FAGMGGJEEDO.FGEKFKPFBBB != 0)
			{
				FGEKFKPFBBB = FAGMGGJEEDO.FGEKFKPFBBB;
			}
			if (FAGMGGJEEDO.MGKOFMKFHLF != 0)
			{
				MGKOFMKFHLF = FAGMGGJEEDO.MGKOFMKFHLF;
			}
			if (FAGMGGJEEDO.OJECNEEPNCC != 0)
			{
				OJECNEEPNCC = FAGMGGJEEDO.OJECNEEPNCC;
			}
			if (FAGMGGJEEDO.DCPDINFNEGD != 0)
			{
				DCPDINFNEGD = FAGMGGJEEDO.DCPDINFNEGD;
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
				MJFOKKLDAHN = (NIIBNDDJHIH)NJLELAOLJLP.ReadEnum();
				break;
			case 16u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OGLPCBDGDPC = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				FGEKFKPFBBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				MGKOFMKFHLF = NJLELAOLJLP.ReadUInt32();
				break;
			case 96u:
				OJECNEEPNCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				DCPDINFNEGD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CJNBPAHOFBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MJFOKKLDAHN != FAGMGGJEEDO.MJFOKKLDAHN)
		{
			return false;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (OGLPCBDGDPC != FAGMGGJEEDO.OGLPCBDGDPC)
		{
			return false;
		}
		if (FGEKFKPFBBB != FAGMGGJEEDO.FGEKFKPFBBB)
		{
			return false;
		}
		if (MGKOFMKFHLF != FAGMGGJEEDO.MGKOFMKFHLF)
		{
			return false;
		}
		if (OJECNEEPNCC != FAGMGGJEEDO.OJECNEEPNCC)
		{
			return false;
		}
		if (DCPDINFNEGD != FAGMGGJEEDO.DCPDINFNEGD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
