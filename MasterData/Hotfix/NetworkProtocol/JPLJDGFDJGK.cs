using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JPLJDGFDJGK : IMessage<JPLJDGFDJGK>, IMessage, IEquatable<JPLJDGFDJGK>, IDeepCloneable<JPLJDGFDJGK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JPLJDGFDJGK> MMNJJHHIGGP = new MessageParser<JPLJDGFDJGK>(() => new JPLJDGFDJGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int HGLAGKLLMPH = 2;

	private uint IGAFCKJHAPN;

	public const int DDCMPBCLCPO = 3;

	private uint DKLBCIIDCLL;

	public const int JDJDCLPMCBA = 4;

	private uint NNHEHOBILHI;

	public const int PLCJNKIOEKF = 5;

	private uint JJDKLCKMLEL;

	public const int LAKIJIGEAPK = 6;

	private ulong DLJDELLMELD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JPLJDGFDJGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyDishReflection.Descriptor.MessageTypes.get_Item(16);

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
	public uint OJFHDCIPLDE
	{
		get
		{
			return IGAFCKJHAPN;
		}
		set
		{
			IGAFCKJHAPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BHGKAMBEHEH
	{
		get
		{
			return DKLBCIIDCLL;
		}
		set
		{
			DKLBCIIDCLL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HHBDKMMJLOC
	{
		get
		{
			return NNHEHOBILHI;
		}
		set
		{
			NNHEHOBILHI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MIJAPCNLCFN
	{
		get
		{
			return JJDKLCKMLEL;
		}
		set
		{
			JJDKLCKMLEL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong MDEGIAKACKN
	{
		get
		{
			return DLJDELLMELD;
		}
		set
		{
			DLJDELLMELD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JPLJDGFDJGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.OJFHDCIPLDE != 0)
			{
				OJFHDCIPLDE = FAGMGGJEEDO.OJFHDCIPLDE;
			}
			if (FAGMGGJEEDO.BHGKAMBEHEH != 0)
			{
				BHGKAMBEHEH = FAGMGGJEEDO.BHGKAMBEHEH;
			}
			if (FAGMGGJEEDO.HHBDKMMJLOC != 0)
			{
				HHBDKMMJLOC = FAGMGGJEEDO.HHBDKMMJLOC;
			}
			if (FAGMGGJEEDO.MIJAPCNLCFN != 0)
			{
				MIJAPCNLCFN = FAGMGGJEEDO.MIJAPCNLCFN;
			}
			if (FAGMGGJEEDO.MDEGIAKACKN != 0L)
			{
				MDEGIAKACKN = FAGMGGJEEDO.MDEGIAKACKN;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
		if (OJFHDCIPLDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OJFHDCIPLDE);
		}
		if (BHGKAMBEHEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHGKAMBEHEH);
		}
		if (HHBDKMMJLOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHBDKMMJLOC);
		}
		if (MIJAPCNLCFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIJAPCNLCFN);
		}
		if (MDEGIAKACKN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(MDEGIAKACKN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPLJDGFDJGK Clone()
	{
		return new JPLJDGFDJGK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPLJDGFDJGK()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPLJDGFDJGK(JPLJDGFDJGK FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		IGAFCKJHAPN = FAGMGGJEEDO.IGAFCKJHAPN;
		DKLBCIIDCLL = FAGMGGJEEDO.DKLBCIIDCLL;
		NNHEHOBILHI = FAGMGGJEEDO.NNHEHOBILHI;
		JJDKLCKMLEL = FAGMGGJEEDO.JJDKLCKMLEL;
		DLJDELLMELD = FAGMGGJEEDO.DLJDELLMELD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (OJFHDCIPLDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OJFHDCIPLDE);
		}
		if (BHGKAMBEHEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BHGKAMBEHEH);
		}
		if (HHBDKMMJLOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HHBDKMMJLOC);
		}
		if (MIJAPCNLCFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MIJAPCNLCFN);
		}
		if (MDEGIAKACKN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt64(MDEGIAKACKN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				OJFHDCIPLDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BHGKAMBEHEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HHBDKMMJLOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				MIJAPCNLCFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MDEGIAKACKN = NJLELAOLJLP.ReadUInt64();
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 29515u;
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
		if (OJFHDCIPLDE != 0)
		{
			num ^= OJFHDCIPLDE.GetHashCode();
		}
		if (BHGKAMBEHEH != 0)
		{
			num ^= BHGKAMBEHEH.GetHashCode();
		}
		if (HHBDKMMJLOC != 0)
		{
			num ^= HHBDKMMJLOC.GetHashCode();
		}
		if (MIJAPCNLCFN != 0)
		{
			num ^= MIJAPCNLCFN.GetHashCode();
		}
		if (MDEGIAKACKN != 0L)
		{
			num ^= MDEGIAKACKN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JPLJDGFDJGK FAGMGGJEEDO)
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
		if (OJFHDCIPLDE != FAGMGGJEEDO.OJFHDCIPLDE)
		{
			return false;
		}
		if (BHGKAMBEHEH != FAGMGGJEEDO.BHGKAMBEHEH)
		{
			return false;
		}
		if (HHBDKMMJLOC != FAGMGGJEEDO.HHBDKMMJLOC)
		{
			return false;
		}
		if (MIJAPCNLCFN != FAGMGGJEEDO.MIJAPCNLCFN)
		{
			return false;
		}
		if (MDEGIAKACKN != FAGMGGJEEDO.MDEGIAKACKN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPLJDGFDJGK);
	}
}
