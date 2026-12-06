using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KDLFDPBJKBH : IMessage<KDLFDPBJKBH>, IMessage, IEquatable<KDLFDPBJKBH>, IDeepCloneable<KDLFDPBJKBH>, IBufferMessage
{
	private static readonly MessageParser<KDLFDPBJKBH> MMNJJHHIGGP = new MessageParser<KDLFDPBJKBH>(() => new KDLFDPBJKBH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int GJPLPMHFFML = 3;

	private uint DMMMMGFIHJJ;

	public const int ADGEPKCNBPB = 4;

	private int BOGJNHEILOA;

	public const int EBEFKODGDAP = 5;

	private KDCODAGAPJJ LMPOIFHAGPM;

	public const int ONPPENPKBHD = 6;

	private uint DPFKFIANCNM;

	public const int ECHJNNPIANK = 7;

	private uint DJBPMEPMGOF;

	public const int IMGGINDMNOA = 8;

	private PBHBFGFKBIA JIMHAAINPFG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KDLFDPBJKBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint ONPMINJAMNK
	{
		get
		{
			return DMMMMGFIHJJ;
		}
		set
		{
			DMMMMGFIHJJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BGHAIGMEGGN
	{
		get
		{
			return BOGJNHEILOA;
		}
		set
		{
			BOGJNHEILOA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KDLFDPBJKBH FAGMGGJEEDO)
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
		if (ONPMINJAMNK != FAGMGGJEEDO.ONPMINJAMNK)
		{
			return false;
		}
		if (BGHAIGMEGGN != FAGMGGJEEDO.BGHAIGMEGGN)
		{
			return false;
		}
		if (LNMHEHBDJLE != FAGMGGJEEDO.LNMHEHBDJLE)
		{
			return false;
		}
		if (NMNPJBJBFOC != FAGMGGJEEDO.NMNPJBJBFOC)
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
	public KDLFDPBJKBH Clone()
	{
		return new KDLFDPBJKBH(this);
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
		if (ONPMINJAMNK != 0)
		{
			num ^= ONPMINJAMNK.GetHashCode();
		}
		if (BGHAIGMEGGN != 0)
		{
			num ^= BGHAIGMEGGN.GetHashCode();
		}
		if (LNMHEHBDJLE != KDCODAGAPJJ.AssistantNormal)
		{
			num ^= LNMHEHBDJLE.GetHashCode();
		}
		if (NMNPJBJBFOC != 0)
		{
			num ^= NMNPJBJBFOC.GetHashCode();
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (ONPMINJAMNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(ONPMINJAMNK);
		}
		if (BGHAIGMEGGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(BGHAIGMEGGN);
		}
		if (LNMHEHBDJLE != KDCODAGAPJJ.AssistantNormal)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)LNMHEHBDJLE);
		}
		if (NMNPJBJBFOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(NMNPJBJBFOC);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KDLFDPBJKBH()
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
				ONPMINJAMNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BGHAIGMEGGN = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				LNMHEHBDJLE = (KDCODAGAPJJ)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				NMNPJBJBFOC = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KDLFDPBJKBH(KDLFDPBJKBH FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		DMMMMGFIHJJ = FAGMGGJEEDO.DMMMMGFIHJJ;
		BOGJNHEILOA = FAGMGGJEEDO.BOGJNHEILOA;
		LMPOIFHAGPM = FAGMGGJEEDO.LMPOIFHAGPM;
		DPFKFIANCNM = FAGMGGJEEDO.DPFKFIANCNM;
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
		if (ONPMINJAMNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ONPMINJAMNK);
		}
		if (BGHAIGMEGGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BGHAIGMEGGN);
		}
		if (LNMHEHBDJLE != KDCODAGAPJJ.AssistantNormal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LNMHEHBDJLE);
		}
		if (NMNPJBJBFOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NMNPJBJBFOC);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KDLFDPBJKBH);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KDLFDPBJKBH FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.ONPMINJAMNK != 0)
			{
				ONPMINJAMNK = FAGMGGJEEDO.ONPMINJAMNK;
			}
			if (FAGMGGJEEDO.BGHAIGMEGGN != 0)
			{
				BGHAIGMEGGN = FAGMGGJEEDO.BGHAIGMEGGN;
			}
			if (FAGMGGJEEDO.LNMHEHBDJLE != KDCODAGAPJJ.AssistantNormal)
			{
				LNMHEHBDJLE = FAGMGGJEEDO.LNMHEHBDJLE;
			}
			if (FAGMGGJEEDO.NMNPJBJBFOC != 0)
			{
				NMNPJBJBFOC = FAGMGGJEEDO.NMNPJBJBFOC;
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
}
