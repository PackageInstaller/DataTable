using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EPABIIHHFGF : IMessage<EPABIIHHFGF>, IMessage, IEquatable<EPABIIHHFGF>, IDeepCloneable<EPABIIHHFGF>, IBufferMessage
{
	public enum CPBPICPNGOA
	{
		None,
		RandPick,
		UpgradeEvent,
		BattleEvent,
		EventEvent
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class KJADICDGPDA
	{
		public sealed class LPCFJBADJFG : IMessage<LPCFJBADJFG>, IMessage, IEquatable<LPCFJBADJFG>, IDeepCloneable<LPCFJBADJFG>, IBufferMessage
		{
			private static readonly MessageParser<LPCFJBADJFG> MMNJJHHIGGP = new MessageParser<LPCFJBADJFG>(() => new LPCFJBADJFG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HCLGJPJCMBE = 1;

			private uint GCAEJBDLKCB;

			public const int HOHNPMEEPCI = 2;

			private uint LLHICHBEACF;

			public const int FJHOBCBJFDM = 3;

			private uint KPPALACPNME;

			public const int BJGMBKNHGMA = 4;

			private uint DPGBOBOLFMH;

			public const int DOMMDMCHAJF = 5;

			private bool KGHJCPCHFIB;

			public const int AMDJDNMCBDJ = 6;

			private uint PMBCIJGCFAH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LPCFJBADJFG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EPABIIHHFGF.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint GMMGCJNJEAI
			{
				get
				{
					return GCAEJBDLKCB;
				}
				set
				{
					GCAEJBDLKCB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PAFCOOAMNJC
			{
				get
				{
					return LLHICHBEACF;
				}
				set
				{
					LLHICHBEACF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KFICCLLADJH
			{
				get
				{
					return KPPALACPNME;
				}
				set
				{
					KPPALACPNME = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FGGEABAEABB
			{
				get
				{
					return DPGBOBOLFMH;
				}
				set
				{
					DPGBOBOLFMH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool FANJKNIMFGI
			{
				get
				{
					return KGHJCPCHFIB;
				}
				set
				{
					KGHJCPCHFIB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GFNLJFPHGHP
			{
				get
				{
					return PMBCIJGCFAH;
				}
				set
				{
					PMBCIJGCFAH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (GMMGCJNJEAI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(GMMGCJNJEAI);
				}
				if (PAFCOOAMNJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
				}
				if (KFICCLLADJH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(KFICCLLADJH);
				}
				if (FGGEABAEABB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(FGGEABAEABB);
				}
				if (FANJKNIMFGI)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteBool(FANJKNIMFGI);
				}
				if (GFNLJFPHGHP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(GFNLJFPHGHP);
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
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (GMMGCJNJEAI != 0)
				{
					num ^= GMMGCJNJEAI.GetHashCode();
				}
				if (PAFCOOAMNJC != 0)
				{
					num ^= PAFCOOAMNJC.GetHashCode();
				}
				if (KFICCLLADJH != 0)
				{
					num ^= KFICCLLADJH.GetHashCode();
				}
				if (FGGEABAEABB != 0)
				{
					num ^= FGGEABAEABB.GetHashCode();
				}
				if (FANJKNIMFGI)
				{
					num ^= FANJKNIMFGI.GetHashCode();
				}
				if (GFNLJFPHGHP != 0)
				{
					num ^= GFNLJFPHGHP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LPCFJBADJFG()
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
			public bool Equals(LPCFJBADJFG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (GMMGCJNJEAI != FAGMGGJEEDO.GMMGCJNJEAI)
				{
					return false;
				}
				if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
				{
					return false;
				}
				if (KFICCLLADJH != FAGMGGJEEDO.KFICCLLADJH)
				{
					return false;
				}
				if (FGGEABAEABB != FAGMGGJEEDO.FGGEABAEABB)
				{
					return false;
				}
				if (FANJKNIMFGI != FAGMGGJEEDO.FANJKNIMFGI)
				{
					return false;
				}
				if (GFNLJFPHGHP != FAGMGGJEEDO.GFNLJFPHGHP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LPCFJBADJFG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.GMMGCJNJEAI != 0)
					{
						GMMGCJNJEAI = FAGMGGJEEDO.GMMGCJNJEAI;
					}
					if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
					{
						PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
					}
					if (FAGMGGJEEDO.KFICCLLADJH != 0)
					{
						KFICCLLADJH = FAGMGGJEEDO.KFICCLLADJH;
					}
					if (FAGMGGJEEDO.FGGEABAEABB != 0)
					{
						FGGEABAEABB = FAGMGGJEEDO.FGGEABAEABB;
					}
					if (FAGMGGJEEDO.FANJKNIMFGI)
					{
						FANJKNIMFGI = FAGMGGJEEDO.FANJKNIMFGI;
					}
					if (FAGMGGJEEDO.GFNLJFPHGHP != 0)
					{
						GFNLJFPHGHP = FAGMGGJEEDO.GFNLJFPHGHP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (GMMGCJNJEAI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GMMGCJNJEAI);
				}
				if (PAFCOOAMNJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
				}
				if (KFICCLLADJH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KFICCLLADJH);
				}
				if (FGGEABAEABB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FGGEABAEABB);
				}
				if (FANJKNIMFGI)
				{
					num += 2;
				}
				if (GFNLJFPHGHP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GFNLJFPHGHP);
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
				return Equals(FAGMGGJEEDO as LPCFJBADJFG);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LPCFJBADJFG(LPCFJBADJFG FAGMGGJEEDO)
				: this()
			{
				GCAEJBDLKCB = FAGMGGJEEDO.GCAEJBDLKCB;
				LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
				KPPALACPNME = FAGMGGJEEDO.KPPALACPNME;
				DPGBOBOLFMH = FAGMGGJEEDO.DPGBOBOLFMH;
				KGHJCPCHFIB = FAGMGGJEEDO.KGHJCPCHFIB;
				PMBCIJGCFAH = FAGMGGJEEDO.PMBCIJGCFAH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LPCFJBADJFG Clone()
			{
				return new LPCFJBADJFG(this);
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
						GMMGCJNJEAI = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						KFICCLLADJH = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						FGGEABAEABB = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						FANJKNIMFGI = NJLELAOLJLP.ReadBool();
						break;
					case 48u:
						GFNLJFPHGHP = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<EPABIIHHFGF> MMNJJHHIGGP = new MessageParser<EPABIIHHFGF>(() => new EPABIIHHFGF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MCBLMLECOOJ = 1;

	public const int HFBOCPNEFII = 2;

	public const int AMHLMBOPHEG = 3;

	public const int GHHHKCAMAIB = 4;

	private object BPBFDECJNGD;

	private CPBPICPNGOA FMOBMMGKNCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EPABIIHHFGF> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJADICDGPDA.LPCFJBADJFG DFAKBPPFKPB
	{
		get
		{
			if (FMOBMMGKNCF != CPBPICPNGOA.RandPick)
			{
				return null;
			}
			return (KJADICDGPDA.LPCFJBADJFG)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? CPBPICPNGOA.RandPick : CPBPICPNGOA.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN MCBCGDFBNJO
	{
		get
		{
			if (FMOBMMGKNCF != CPBPICPNGOA.UpgradeEvent)
			{
				return null;
			}
			return (JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? CPBPICPNGOA.UpgradeEvent : CPBPICPNGOA.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG HDNAAHLIHHN
	{
		get
		{
			if (FMOBMMGKNCF != CPBPICPNGOA.BattleEvent)
			{
				return null;
			}
			return (JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? CPBPICPNGOA.BattleEvent : CPBPICPNGOA.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH NOOKIMEPCPL
	{
		get
		{
			if (FMOBMMGKNCF != CPBPICPNGOA.EventEvent)
			{
				return null;
			}
			return (JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? CPBPICPNGOA.EventEvent : CPBPICPNGOA.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CPBPICPNGOA HDPCLHELLKA => FMOBMMGKNCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPABIIHHFGF()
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
			{
				KJADICDGPDA.LPCFJBADJFG lPCFJBADJFG = new KJADICDGPDA.LPCFJBADJFG();
				if (FMOBMMGKNCF == CPBPICPNGOA.RandPick)
				{
					lPCFJBADJFG.MergeFrom(DFAKBPPFKPB);
				}
				NJLELAOLJLP.ReadMessage(lPCFJBADJFG);
				DFAKBPPFKPB = lPCFJBADJFG;
				break;
			}
			case 18u:
			{
				JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN dGGHMPGCPKN = new JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN();
				if (FMOBMMGKNCF == CPBPICPNGOA.UpgradeEvent)
				{
					dGGHMPGCPKN.MergeFrom(MCBCGDFBNJO);
				}
				NJLELAOLJLP.ReadMessage(dGGHMPGCPKN);
				MCBCGDFBNJO = dGGHMPGCPKN;
				break;
			}
			case 26u:
			{
				JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG eCLPPLPPJOG = new JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG();
				if (FMOBMMGKNCF == CPBPICPNGOA.BattleEvent)
				{
					eCLPPLPPJOG.MergeFrom(HDNAAHLIHHN);
				}
				NJLELAOLJLP.ReadMessage(eCLPPLPPJOG);
				HDNAAHLIHHN = eCLPPLPPJOG;
				break;
			}
			case 34u:
			{
				JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH dEIAMEIKGLH = new JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH();
				if (FMOBMMGKNCF == CPBPICPNGOA.EventEvent)
				{
					dEIAMEIKGLH.MergeFrom(NOOKIMEPCPL);
				}
				NJLELAOLJLP.ReadMessage(dEIAMEIKGLH);
				NOOKIMEPCPL = dEIAMEIKGLH;
				break;
			}
			}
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
	public bool Equals(EPABIIHHFGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(DFAKBPPFKPB, FAGMGGJEEDO.DFAKBPPFKPB))
		{
			return false;
		}
		if (!object.Equals(MCBCGDFBNJO, FAGMGGJEEDO.MCBCGDFBNJO))
		{
			return false;
		}
		if (!object.Equals(HDNAAHLIHHN, FAGMGGJEEDO.HDNAAHLIHHN))
		{
			return false;
		}
		if (!object.Equals(NOOKIMEPCPL, FAGMGGJEEDO.NOOKIMEPCPL))
		{
			return false;
		}
		if (HDPCLHELLKA != FAGMGGJEEDO.HDPCLHELLKA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMOBMMGKNCF == CPBPICPNGOA.RandPick)
		{
			num ^= DFAKBPPFKPB.GetHashCode();
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.UpgradeEvent)
		{
			num ^= MCBCGDFBNJO.GetHashCode();
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.BattleEvent)
		{
			num ^= HDNAAHLIHHN.GetHashCode();
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.EventEvent)
		{
			num ^= NOOKIMEPCPL.GetHashCode();
		}
		num ^= (int)FMOBMMGKNCF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPABIIHHFGF);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPABIIHHFGF(EPABIIHHFGF FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.HDPCLHELLKA)
		{
		case CPBPICPNGOA.RandPick:
			DFAKBPPFKPB = FAGMGGJEEDO.DFAKBPPFKPB.Clone();
			break;
		case CPBPICPNGOA.UpgradeEvent:
			MCBCGDFBNJO = FAGMGGJEEDO.MCBCGDFBNJO.Clone();
			break;
		case CPBPICPNGOA.BattleEvent:
			HDNAAHLIHHN = FAGMGGJEEDO.HDNAAHLIHHN.Clone();
			break;
		case CPBPICPNGOA.EventEvent:
			NOOKIMEPCPL = FAGMGGJEEDO.NOOKIMEPCPL.Clone();
			break;
		}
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMOBMMGKNCF == CPBPICPNGOA.RandPick)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DFAKBPPFKPB);
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.UpgradeEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MCBCGDFBNJO);
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.BattleEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HDNAAHLIHHN);
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.EventEvent)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NOOKIMEPCPL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EPABIIHHFGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.HDPCLHELLKA)
		{
		case CPBPICPNGOA.RandPick:
			if (DFAKBPPFKPB == null)
			{
				DFAKBPPFKPB = new KJADICDGPDA.LPCFJBADJFG();
			}
			DFAKBPPFKPB.MergeFrom(FAGMGGJEEDO.DFAKBPPFKPB);
			break;
		case CPBPICPNGOA.UpgradeEvent:
			if (MCBCGDFBNJO == null)
			{
				MCBCGDFBNJO = new JOINEEFKECC.OIAGIPBPLIG.DGGHMPGCPKN();
			}
			MCBCGDFBNJO.MergeFrom(FAGMGGJEEDO.MCBCGDFBNJO);
			break;
		case CPBPICPNGOA.BattleEvent:
			if (HDNAAHLIHHN == null)
			{
				HDNAAHLIHHN = new JOINEEFKECC.OIAGIPBPLIG.ECLPPLPPJOG();
			}
			HDNAAHLIHHN.MergeFrom(FAGMGGJEEDO.HDNAAHLIHHN);
			break;
		case CPBPICPNGOA.EventEvent:
			if (NOOKIMEPCPL == null)
			{
				NOOKIMEPCPL = new JOINEEFKECC.OIAGIPBPLIG.DEIAMEIKGLH();
			}
			NOOKIMEPCPL.MergeFrom(FAGMGGJEEDO.NOOKIMEPCPL);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MOBFPBGCLOJ()
	{
		FMOBMMGKNCF = CPBPICPNGOA.None;
		BPBFDECJNGD = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EPABIIHHFGF Clone()
	{
		return new EPABIIHHFGF(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMOBMMGKNCF == CPBPICPNGOA.RandPick)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(DFAKBPPFKPB);
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.UpgradeEvent)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MCBCGDFBNJO);
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.BattleEvent)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HDNAAHLIHHN);
		}
		if (FMOBMMGKNCF == CPBPICPNGOA.EventEvent)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NOOKIMEPCPL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
