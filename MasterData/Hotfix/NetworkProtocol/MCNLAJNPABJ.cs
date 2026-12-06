using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MCNLAJNPABJ : IMessage<MCNLAJNPABJ>, IMessage, IEquatable<MCNLAJNPABJ>, IDeepCloneable<MCNLAJNPABJ>, IBufferMessage
{
	private static readonly MessageParser<MCNLAJNPABJ> MMNJJHHIGGP = new MessageParser<MCNLAJNPABJ>(() => new MCNLAJNPABJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFFMBDJNKKP = 1;

	private uint EACCAJKCJAG;

	public const int BFMIPOMKCLA = 2;

	private uint IHFMBNPIHDE;

	public const int ECLKOGFOPII = 3;

	private uint HFKKKJOOMBP;

	public const int NPLDAGIPMHO = 4;

	private ulong LOGJHFKHMBL;

	public const int AENAOEKANON = 5;

	private uint DJKLPLJCNAN;

	public const int JCPFIHABGJF = 6;

	private uint EBCFFIJJPBG;

	public const int HOACFIIJANL = 7;

	private LMEONEDDIPD IFDIDKAAOJG;

	public const int BMDLKJMCBBP = 8;

	private uint ENDAHCENIBB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MCNLAJNPABJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OssReflection.Descriptor.MessageTypes.get_Item(169);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NEHAAJCANMG
	{
		get
		{
			return EACCAJKCJAG;
		}
		set
		{
			EACCAJKCJAG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AICJDAFFBNB
	{
		get
		{
			return IHFMBNPIHDE;
		}
		set
		{
			IHFMBNPIHDE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BAOEPAKCDLP
	{
		get
		{
			return HFKKKJOOMBP;
		}
		set
		{
			HFKKKJOOMBP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JKGLMHDDPKA
	{
		get
		{
			return LOGJHFKHMBL;
		}
		set
		{
			LOGJHFKHMBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DHBPGBGMBFN
	{
		get
		{
			return DJKLPLJCNAN;
		}
		set
		{
			DJKLPLJCNAN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LMEONEDDIPD MAAHNFPPCKM
	{
		get
		{
			return IFDIDKAAOJG;
		}
		set
		{
			IFDIDKAAOJG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NOHGJOLBDLP
	{
		get
		{
			return ENDAHCENIBB;
		}
		set
		{
			ENDAHCENIBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MCNLAJNPABJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NEHAAJCANMG != 0)
			{
				NEHAAJCANMG = FAGMGGJEEDO.NEHAAJCANMG;
			}
			if (FAGMGGJEEDO.AICJDAFFBNB != 0)
			{
				AICJDAFFBNB = FAGMGGJEEDO.AICJDAFFBNB;
			}
			if (FAGMGGJEEDO.BAOEPAKCDLP != 0)
			{
				BAOEPAKCDLP = FAGMGGJEEDO.BAOEPAKCDLP;
			}
			if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
			{
				JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
			}
			if (FAGMGGJEEDO.DHBPGBGMBFN != 0)
			{
				DHBPGBGMBFN = FAGMGGJEEDO.DHBPGBGMBFN;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.MAAHNFPPCKM != LMEONEDDIPD.GuildwarPointNone)
			{
				MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
			}
			if (FAGMGGJEEDO.NOHGJOLBDLP != 0)
			{
				NOHGJOLBDLP = FAGMGGJEEDO.NOHGJOLBDLP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MCNLAJNPABJ);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NEHAAJCANMG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NEHAAJCANMG);
		}
		if (AICJDAFFBNB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICJDAFFBNB);
		}
		if (BAOEPAKCDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BAOEPAKCDLP);
		}
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (DHBPGBGMBFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHBPGBGMBFN);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (MAAHNFPPCKM != LMEONEDDIPD.GuildwarPointNone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOHGJOLBDLP);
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
				NEHAAJCANMG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				AICJDAFFBNB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BAOEPAKCDLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 40u:
				DHBPGBGMBFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				MAAHNFPPCKM = (LMEONEDDIPD)NJLELAOLJLP.ReadEnum();
				break;
			case 64u:
				NOHGJOLBDLP = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCNLAJNPABJ Clone()
	{
		return new MCNLAJNPABJ(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCNLAJNPABJ(MCNLAJNPABJ FAGMGGJEEDO)
		: this()
	{
		EACCAJKCJAG = FAGMGGJEEDO.EACCAJKCJAG;
		IHFMBNPIHDE = FAGMGGJEEDO.IHFMBNPIHDE;
		HFKKKJOOMBP = FAGMGGJEEDO.HFKKKJOOMBP;
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		DJKLPLJCNAN = FAGMGGJEEDO.DJKLPLJCNAN;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		ENDAHCENIBB = FAGMGGJEEDO.ENDAHCENIBB;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NEHAAJCANMG != 0)
		{
			num ^= NEHAAJCANMG.GetHashCode();
		}
		if (AICJDAFFBNB != 0)
		{
			num ^= AICJDAFFBNB.GetHashCode();
		}
		if (BAOEPAKCDLP != 0)
		{
			num ^= BAOEPAKCDLP.GetHashCode();
		}
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (DHBPGBGMBFN != 0)
		{
			num ^= DHBPGBGMBFN.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (MAAHNFPPCKM != LMEONEDDIPD.GuildwarPointNone)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		if (NOHGJOLBDLP != 0)
		{
			num ^= NOHGJOLBDLP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MCNLAJNPABJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NEHAAJCANMG != FAGMGGJEEDO.NEHAAJCANMG)
		{
			return false;
		}
		if (AICJDAFFBNB != FAGMGGJEEDO.AICJDAFFBNB)
		{
			return false;
		}
		if (BAOEPAKCDLP != FAGMGGJEEDO.BAOEPAKCDLP)
		{
			return false;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (DHBPGBGMBFN != FAGMGGJEEDO.DHBPGBGMBFN)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (NOHGJOLBDLP != FAGMGGJEEDO.NOHGJOLBDLP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEHAAJCANMG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NEHAAJCANMG);
		}
		if (AICJDAFFBNB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(AICJDAFFBNB);
		}
		if (BAOEPAKCDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BAOEPAKCDLP);
		}
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (DHBPGBGMBFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DHBPGBGMBFN);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (MAAHNFPPCKM != LMEONEDDIPD.GuildwarPointNone)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		if (NOHGJOLBDLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(NOHGJOLBDLP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MCNLAJNPABJ()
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
