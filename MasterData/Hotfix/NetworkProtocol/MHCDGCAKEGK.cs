using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MHCDGCAKEGK : IMessage<MHCDGCAKEGK>, IMessage, IEquatable<MHCDGCAKEGK>, IDeepCloneable<MHCDGCAKEGK>, IBufferMessage
{
	private static readonly MessageParser<MHCDGCAKEGK> MMNJJHHIGGP = new MessageParser<MHCDGCAKEGK>(() => new MHCDGCAKEGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int MMJIGHEBBJM = 2;

	private uint GHLPFFMGECG;

	public const int CILIMEJFIJD = 3;

	private uint GLIELKLMPMO;

	public const int LDEDPMCNDGJ = 4;

	private uint CKOGDKBLCGM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MHCDGCAKEGK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => HighPvpReflection.Descriptor.MessageTypes.get_Item(1);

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
	public uint LMDNLBCMGBO
	{
		get
		{
			return GHLPFFMGECG;
		}
		set
		{
			GHLPFFMGECG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BEGGJMADLDC
	{
		get
		{
			return CKOGDKBLCGM;
		}
		set
		{
			CKOGDKBLCGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
		if (LMDNLBCMGBO != 0)
		{
			num ^= LMDNLBCMGBO.GetHashCode();
		}
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		if (BEGGJMADLDC != 0)
		{
			num ^= BEGGJMADLDC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BEGGJMADLDC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHCDGCAKEGK(MHCDGCAKEGK FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		CKOGDKBLCGM = FAGMGGJEEDO.CKOGDKBLCGM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MHCDGCAKEGK FAGMGGJEEDO)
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
		if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
		{
			return false;
		}
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		if (BEGGJMADLDC != FAGMGGJEEDO.BEGGJMADLDC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MHCDGCAKEGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
			{
				LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
			}
			if (FAGMGGJEEDO.EJINJNLEOFD != 0)
			{
				EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
			}
			if (FAGMGGJEEDO.BEGGJMADLDC != 0)
			{
				BEGGJMADLDC = FAGMGGJEEDO.BEGGJMADLDC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHCDGCAKEGK Clone()
	{
		return new MHCDGCAKEGK(this);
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
		return Equals(FAGMGGJEEDO as MHCDGCAKEGK);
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
		if (LMDNLBCMGBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
		}
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
		}
		if (BEGGJMADLDC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BEGGJMADLDC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MHCDGCAKEGK()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		if (LMDNLBCMGBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
		}
		if (BEGGJMADLDC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BEGGJMADLDC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
