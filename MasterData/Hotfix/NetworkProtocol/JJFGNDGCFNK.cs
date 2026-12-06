using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JJFGNDGCFNK : IMessage<JJFGNDGCFNK>, IMessage, IEquatable<JJFGNDGCFNK>, IDeepCloneable<JJFGNDGCFNK>, IBufferMessage
{
	private static readonly MessageParser<JJFGNDGCFNK> MMNJJHHIGGP = new MessageParser<JJFGNDGCFNK>(() => new JJFGNDGCFNK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKMFBFFEDAK = 1;

	private uint JIBLHLBHOCC;

	public const int OHDLDDKACKN = 2;

	private uint OHEKKFEFIIN;

	public const int JHNFLJGMLJN = 3;

	private long OCCELBOOKHD;

	public const int AKMJIGFLBBB = 4;

	private bool BBHFBIOLMGE;

	public const int HEHLAIOFNPC = 5;

	private bool JJFGKKCIPAJ;

	public const int HDLBHMEPBHM = 6;

	private bool OILNJINLNCH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JJFGNDGCFNK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(78);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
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
	public long FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool HHLPLOHEDFC
	{
		get
		{
			return BBHFBIOLMGE;
		}
		set
		{
			BBHFBIOLMGE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool CEIMHKGLEAI
	{
		get
		{
			return JJFGKKCIPAJ;
		}
		set
		{
			JJFGKKCIPAJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LNJFNONJOMG
	{
		get
		{
			return OILNJINLNCH;
		}
		set
		{
			OILNJINLNCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JJFGNDGCFNK Clone()
	{
		return new JJFGNDGCFNK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JJFGNDGCFNK(JJFGNDGCFNK FAGMGGJEEDO)
		: this()
	{
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		BBHFBIOLMGE = FAGMGGJEEDO.BBHFBIOLMGE;
		JJFGKKCIPAJ = FAGMGGJEEDO.JJFGKKCIPAJ;
		OILNJINLNCH = FAGMGGJEEDO.OILNJINLNCH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JJFGNDGCFNK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (KMJFHKHIHJC != 0)
		{
			num ^= KMJFHKHIHJC.GetHashCode();
		}
		if (FHGFCABIMMN != 0L)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (HHLPLOHEDFC)
		{
			num ^= HHLPLOHEDFC.GetHashCode();
		}
		if (CEIMHKGLEAI)
		{
			num ^= CEIMHKGLEAI.GetHashCode();
		}
		if (LNJFNONJOMG)
		{
			num ^= LNJFNONJOMG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JJFGNDGCFNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GICFPAGICGE != 0)
			{
				GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
			}
			if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
			{
				KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0L)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.HHLPLOHEDFC)
			{
				HHLPLOHEDFC = FAGMGGJEEDO.HHLPLOHEDFC;
			}
			if (FAGMGGJEEDO.CEIMHKGLEAI)
			{
				CEIMHKGLEAI = FAGMGGJEEDO.CEIMHKGLEAI;
			}
			if (FAGMGGJEEDO.LNJFNONJOMG)
			{
				LNJFNONJOMG = FAGMGGJEEDO.LNJFNONJOMG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JJFGNDGCFNK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (HHLPLOHEDFC != FAGMGGJEEDO.HHLPLOHEDFC)
		{
			return false;
		}
		if (CEIMHKGLEAI != FAGMGGJEEDO.CEIMHKGLEAI)
		{
			return false;
		}
		if (LNJFNONJOMG != FAGMGGJEEDO.LNJFNONJOMG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (KMJFHKHIHJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(FHGFCABIMMN);
		}
		if (HHLPLOHEDFC)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(HHLPLOHEDFC);
		}
		if (CEIMHKGLEAI)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(CEIMHKGLEAI);
		}
		if (LNJFNONJOMG)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(LNJFNONJOMG);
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
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (KMJFHKHIHJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
		}
		if (FHGFCABIMMN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FHGFCABIMMN);
		}
		if (HHLPLOHEDFC)
		{
			num += 2;
		}
		if (CEIMHKGLEAI)
		{
			num += 2;
		}
		if (LNJFNONJOMG)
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
	public JJFGNDGCFNK()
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
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FHGFCABIMMN = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				HHLPLOHEDFC = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				CEIMHKGLEAI = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				LNJFNONJOMG = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
