using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BKDKHKOMCJC : IMessage<BKDKHKOMCJC>, IMessage, IEquatable<BKDKHKOMCJC>, IDeepCloneable<BKDKHKOMCJC>, IBufferMessage
{
	private static readonly MessageParser<BKDKHKOMCJC> MMNJJHHIGGP = new MessageParser<BKDKHKOMCJC>(() => new BKDKHKOMCJC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int JCPFIHABGJF = 3;

	private uint EBCFFIJJPBG;

	public const int AGKACFFOMEG = 4;

	private uint INNCKILGHPN;

	public const int ONPPENPKBHD = 5;

	private uint DPFKFIANCNM;

	public const int EBEFKODGDAP = 6;

	private KDCODAGAPJJ LMPOIFHAGPM;

	public const int ECHJNNPIANK = 7;

	private uint DJBPMEPMGOF;

	public const int IMGGINDMNOA = 8;

	private PBHBFGFKBIA JIMHAAINPFG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BKDKHKOMCJC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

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
	public uint BOFNDDFNGMD
	{
		get
		{
			return INNCKILGHPN;
		}
		set
		{
			INNCKILGHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NMNPJBJBFOC
	{
		get
		{
			return DPFKFIANCNM;
		}
		set
		{
			DPFKFIANCNM = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDCODAGAPJJ LNMHEHBDJLE
	{
		get
		{
			return LMPOIFHAGPM;
		}
		set
		{
			LMPOIFHAGPM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NAKBNMOIBMH
	{
		get
		{
			return DJBPMEPMGOF;
		}
		set
		{
			DJBPMEPMGOF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PBHBFGFKBIA MKGNBELDDIP
	{
		get
		{
			return JIMHAAINPFG;
		}
		set
		{
			JIMHAAINPFG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BKDKHKOMCJC Clone()
	{
		return new BKDKHKOMCJC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		if (BOFNDDFNGMD != 0)
		{
			num ^= BOFNDDFNGMD.GetHashCode();
		}
		if (NMNPJBJBFOC != 0)
		{
			num ^= NMNPJBJBFOC.GetHashCode();
		}
		if (LNMHEHBDJLE != KDCODAGAPJJ.AssistantNormal)
		{
			num ^= LNMHEHBDJLE.GetHashCode();
		}
		if (NAKBNMOIBMH != 0)
		{
			num ^= NAKBNMOIBMH.GetHashCode();
		}
		if (MKGNBELDDIP != PBHBFGFKBIA.Friend)
		{
			num ^= MKGNBELDDIP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKDKHKOMCJC(BKDKHKOMCJC FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
		INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
		DPFKFIANCNM = FAGMGGJEEDO.DPFKFIANCNM;
		LMPOIFHAGPM = FAGMGGJEEDO.LMPOIFHAGPM;
		DJBPMEPMGOF = FAGMGGJEEDO.DJBPMEPMGOF;
		JIMHAAINPFG = FAGMGGJEEDO.JIMHAAINPFG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		if (BOFNDDFNGMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
		}
		if (NMNPJBJBFOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNPJBJBFOC);
		}
		if (LNMHEHBDJLE != KDCODAGAPJJ.AssistantNormal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LNMHEHBDJLE);
		}
		if (NAKBNMOIBMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAKBNMOIBMH);
		}
		if (MKGNBELDDIP != PBHBFGFKBIA.Friend)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MKGNBELDDIP);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NMNPJBJBFOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LNMHEHBDJLE = (KDCODAGAPJJ)NJLELAOLJLP.ReadEnum();
				break;
			case 56u:
				NAKBNMOIBMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MKGNBELDDIP = (PBHBFGFKBIA)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BKDKHKOMCJC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BKDKHKOMCJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
		{
			return false;
		}
		if (NMNPJBJBFOC != FAGMGGJEEDO.NMNPJBJBFOC)
		{
			return false;
		}
		if (LNMHEHBDJLE != FAGMGGJEEDO.LNMHEHBDJLE)
		{
			return false;
		}
		if (NAKBNMOIBMH != FAGMGGJEEDO.NAKBNMOIBMH)
		{
			return false;
		}
		if (MKGNBELDDIP != FAGMGGJEEDO.MKGNBELDDIP)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BKDKHKOMCJC()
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
	public void MergeFrom(BKDKHKOMCJC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
			if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
			{
				BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
			}
			if (FAGMGGJEEDO.NMNPJBJBFOC != 0)
			{
				NMNPJBJBFOC = FAGMGGJEEDO.NMNPJBJBFOC;
			}
			if (FAGMGGJEEDO.LNMHEHBDJLE != KDCODAGAPJJ.AssistantNormal)
			{
				LNMHEHBDJLE = FAGMGGJEEDO.LNMHEHBDJLE;
			}
			if (FAGMGGJEEDO.NAKBNMOIBMH != 0)
			{
				NAKBNMOIBMH = FAGMGGJEEDO.NAKBNMOIBMH;
			}
			if (FAGMGGJEEDO.MKGNBELDDIP != PBHBFGFKBIA.Friend)
			{
				MKGNBELDDIP = FAGMGGJEEDO.MKGNBELDDIP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
		if (BOFNDDFNGMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
		}
		if (NMNPJBJBFOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NMNPJBJBFOC);
		}
		if (LNMHEHBDJLE != KDCODAGAPJJ.AssistantNormal)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteEnum((int)LNMHEHBDJLE);
		}
		if (NAKBNMOIBMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NAKBNMOIBMH);
		}
		if (MKGNBELDDIP != PBHBFGFKBIA.Friend)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)MKGNBELDDIP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
