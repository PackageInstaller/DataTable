using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CLIPCMHDIHF : IMessage<CLIPCMHDIHF>, IMessage, IEquatable<CLIPCMHDIHF>, IDeepCloneable<CLIPCMHDIHF>, IBufferMessage
{
	private static readonly MessageParser<CLIPCMHDIHF> MMNJJHHIGGP = new MessageParser<CLIPCMHDIHF>(() => new CLIPCMHDIHF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IAOMFBALPAN = 1;

	private NJMGPBBOCHA MKMCALFLDCH;

	public const int BEGBLHENJHM = 2;

	private long LOFIGDBOIND;

	public const int ALMIDEOJBFF = 3;

	private uint HNJLIBBGGIC;

	public const int FCKDCNAPKKF = 4;

	private uint ELGPPLPBOOG;

	public const int FDLGENJCKAH = 5;

	private KEGNMFOBOKH PDIILHJKJFB;

	public const int EKIDJKGOBNF = 6;

	private uint CJPGNHGNICI;

	public const int JJNNHNPLHLA = 7;

	private long ANKGGAPGFMG;

	public const int ADOMJHDJLDF = 8;

	private bool AGKDNFPOMHF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CLIPCMHDIHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(4);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJMGPBBOCHA EMELMHEJHPF
	{
		get
		{
			return MKMCALFLDCH;
		}
		set
		{
			MKMCALFLDCH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AEBGIGLHENM
	{
		get
		{
			return LOFIGDBOIND;
		}
		set
		{
			LOFIGDBOIND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CAOHJJMKKBC
	{
		get
		{
			return HNJLIBBGGIC;
		}
		set
		{
			HNJLIBBGGIC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NLALIJBJNHH
	{
		get
		{
			return ELGPPLPBOOG;
		}
		set
		{
			ELGPPLPBOOG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KEGNMFOBOKH GAIHEAMBOBP
	{
		get
		{
			return PDIILHJKJFB;
		}
		set
		{
			PDIILHJKJFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HLKLIBMCDPN
	{
		get
		{
			return CJPGNHGNICI;
		}
		set
		{
			CJPGNHGNICI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OLGAMPAGFCE
	{
		get
		{
			return ANKGGAPGFMG;
		}
		set
		{
			ANKGGAPGFMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool FKDPNFIBGHL
	{
		get
		{
			return AGKDNFPOMHF;
		}
		set
		{
			AGKDNFPOMHF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (MKMCALFLDCH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMELMHEJHPF);
		}
		if (AEBGIGLHENM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AEBGIGLHENM);
		}
		if (CAOHJJMKKBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAOHJJMKKBC);
		}
		if (NLALIJBJNHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLALIJBJNHH);
		}
		if (PDIILHJKJFB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GAIHEAMBOBP);
		}
		if (HLKLIBMCDPN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HLKLIBMCDPN);
		}
		if (OLGAMPAGFCE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLGAMPAGFCE);
		}
		if (FKDPNFIBGHL)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLIPCMHDIHF Clone()
	{
		return new CLIPCMHDIHF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MKMCALFLDCH != null)
		{
			num ^= EMELMHEJHPF.GetHashCode();
		}
		if (AEBGIGLHENM != 0L)
		{
			num ^= AEBGIGLHENM.GetHashCode();
		}
		if (CAOHJJMKKBC != 0)
		{
			num ^= CAOHJJMKKBC.GetHashCode();
		}
		if (NLALIJBJNHH != 0)
		{
			num ^= NLALIJBJNHH.GetHashCode();
		}
		if (PDIILHJKJFB != null)
		{
			num ^= GAIHEAMBOBP.GetHashCode();
		}
		if (HLKLIBMCDPN != 0)
		{
			num ^= HLKLIBMCDPN.GetHashCode();
		}
		if (OLGAMPAGFCE != 0L)
		{
			num ^= OLGAMPAGFCE.GetHashCode();
		}
		if (FKDPNFIBGHL)
		{
			num ^= FKDPNFIBGHL.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLIPCMHDIHF()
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
	public bool Equals(CLIPCMHDIHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(EMELMHEJHPF, FAGMGGJEEDO.EMELMHEJHPF))
		{
			return false;
		}
		if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
		{
			return false;
		}
		if (CAOHJJMKKBC != FAGMGGJEEDO.CAOHJJMKKBC)
		{
			return false;
		}
		if (NLALIJBJNHH != FAGMGGJEEDO.NLALIJBJNHH)
		{
			return false;
		}
		if (!object.Equals(GAIHEAMBOBP, FAGMGGJEEDO.GAIHEAMBOBP))
		{
			return false;
		}
		if (HLKLIBMCDPN != FAGMGGJEEDO.HLKLIBMCDPN)
		{
			return false;
		}
		if (OLGAMPAGFCE != FAGMGGJEEDO.OLGAMPAGFCE)
		{
			return false;
		}
		if (FKDPNFIBGHL != FAGMGGJEEDO.FKDPNFIBGHL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CLIPCMHDIHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MKMCALFLDCH != null)
		{
			if (MKMCALFLDCH == null)
			{
				EMELMHEJHPF = new NJMGPBBOCHA();
			}
			EMELMHEJHPF.MergeFrom(FAGMGGJEEDO.EMELMHEJHPF);
		}
		if (FAGMGGJEEDO.AEBGIGLHENM != 0L)
		{
			AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
		}
		if (FAGMGGJEEDO.CAOHJJMKKBC != 0)
		{
			CAOHJJMKKBC = FAGMGGJEEDO.CAOHJJMKKBC;
		}
		if (FAGMGGJEEDO.NLALIJBJNHH != 0)
		{
			NLALIJBJNHH = FAGMGGJEEDO.NLALIJBJNHH;
		}
		if (FAGMGGJEEDO.PDIILHJKJFB != null)
		{
			if (PDIILHJKJFB == null)
			{
				GAIHEAMBOBP = new KEGNMFOBOKH();
			}
			GAIHEAMBOBP.MergeFrom(FAGMGGJEEDO.GAIHEAMBOBP);
		}
		if (FAGMGGJEEDO.HLKLIBMCDPN != 0)
		{
			HLKLIBMCDPN = FAGMGGJEEDO.HLKLIBMCDPN;
		}
		if (FAGMGGJEEDO.OLGAMPAGFCE != 0L)
		{
			OLGAMPAGFCE = FAGMGGJEEDO.OLGAMPAGFCE;
		}
		if (FAGMGGJEEDO.FKDPNFIBGHL)
		{
			FKDPNFIBGHL = FAGMGGJEEDO.FKDPNFIBGHL;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 10u:
				if (MKMCALFLDCH == null)
				{
					EMELMHEJHPF = new NJMGPBBOCHA();
				}
				NJLELAOLJLP.ReadMessage(EMELMHEJHPF);
				break;
			case 16u:
				AEBGIGLHENM = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				CAOHJJMKKBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NLALIJBJNHH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (PDIILHJKJFB == null)
				{
					GAIHEAMBOBP = new KEGNMFOBOKH();
				}
				NJLELAOLJLP.ReadMessage(GAIHEAMBOBP);
				break;
			case 48u:
				HLKLIBMCDPN = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				OLGAMPAGFCE = NJLELAOLJLP.ReadInt64();
				break;
			case 64u:
				FKDPNFIBGHL = NJLELAOLJLP.ReadBool();
				break;
			}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MKMCALFLDCH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(EMELMHEJHPF);
		}
		if (AEBGIGLHENM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(AEBGIGLHENM);
		}
		if (CAOHJJMKKBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CAOHJJMKKBC);
		}
		if (NLALIJBJNHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NLALIJBJNHH);
		}
		if (PDIILHJKJFB != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(GAIHEAMBOBP);
		}
		if (HLKLIBMCDPN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HLKLIBMCDPN);
		}
		if (OLGAMPAGFCE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt64(OLGAMPAGFCE);
		}
		if (FKDPNFIBGHL)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(FKDPNFIBGHL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public CLIPCMHDIHF(CLIPCMHDIHF FAGMGGJEEDO)
		: this()
	{
		MKMCALFLDCH = ((FAGMGGJEEDO.MKMCALFLDCH != null) ? FAGMGGJEEDO.MKMCALFLDCH.Clone() : null);
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
		HNJLIBBGGIC = FAGMGGJEEDO.HNJLIBBGGIC;
		ELGPPLPBOOG = FAGMGGJEEDO.ELGPPLPBOOG;
		PDIILHJKJFB = ((FAGMGGJEEDO.PDIILHJKJFB != null) ? FAGMGGJEEDO.PDIILHJKJFB.Clone() : null);
		CJPGNHGNICI = FAGMGGJEEDO.CJPGNHGNICI;
		ANKGGAPGFMG = FAGMGGJEEDO.ANKGGAPGFMG;
		AGKDNFPOMHF = FAGMGGJEEDO.AGKDNFPOMHF;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLIPCMHDIHF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
