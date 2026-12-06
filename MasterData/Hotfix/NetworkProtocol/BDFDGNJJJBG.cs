using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class BDFDGNJJJBG : IMessage<BDFDGNJJJBG>, IMessage, IEquatable<BDFDGNJJJBG>, IDeepCloneable<BDFDGNJJJBG>, IBufferMessage
{
	public enum BCPFNNJEGGE
	{
		None = 0,
		Bag = 5
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class INNKMNOCCNN
	{
		public sealed class KFECMJIAFDP : IMessage<KFECMJIAFDP>, IMessage, IEquatable<KFECMJIAFDP>, IDeepCloneable<KFECMJIAFDP>, IBufferMessage
		{
			public enum AIIIKJJLNGI
			{
				None = 0,
				Hp = 2
			}

			private static readonly MessageParser<KFECMJIAFDP> MMNJJHHIGGP = new MessageParser<KFECMJIAFDP>(() => new KFECMJIAFDP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int GDKHBOOJABM = 2;

			private object ADCPJPLDBEE;

			private AIIIKJJLNGI FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KFECMJIAFDP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => BDFDGNJJJBG.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BJHIGAPDGBP
			{
				get
				{
					return NAJBBPEDLOM;
				}
				set
				{
					NAJBBPEDLOM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FNLEFMLEHNK
			{
				get
				{
					if (FMJKOJJGBMA != AIIIKJJLNGI.Hp)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = AIIIKJJLNGI.Hp;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AIIIKJJLNGI OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KFECMJIAFDP(KFECMJIAFDP FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				AIIIKJJLNGI aIIIKJJLNGI = FAGMGGJEEDO.OCBKOKIHDOB;
				if (aIIIKJJLNGI == AIIIKJJLNGI.Hp)
				{
					FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KFECMJIAFDP()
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
			public KFECMJIAFDP Clone()
			{
				return new KFECMJIAFDP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KFECMJIAFDP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					AIIIKJJLNGI aIIIKJJLNGI = FAGMGGJEEDO.OCBKOKIHDOB;
					if (aIIIKJJLNGI == AIIIKJJLNGI.Hp)
					{
						FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KFECMJIAFDP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KFECMJIAFDP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = AIIIKJJLNGI.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (FMJKOJJGBMA == AIIIKJJLNGI.Hp)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (FMJKOJJGBMA == AIIIKJJLNGI.Hp)
				{
					num ^= FNLEFMLEHNK.GetHashCode();
				}
				num ^= (int)FMJKOJJGBMA;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (FMJKOJJGBMA == AIIIKJJLNGI.Hp)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<BDFDGNJJJBG> MMNJJHHIGGP = new MessageParser<BDFDGNJJJBG>(() => new BDFDGNJJJBG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int NCINFPFKICI = 3;

	private BNDOBNBJFBP JIOBJNKOKNA;

	public const int LHJBCCHLLHB = 4;

	private uint OABFILPBLDD;

	public const int JMCJEGIBDFJ = 5;

	public const int PMAAPNJJNGE = 6;

	private uint OBDNOOOCDFE;

	public const int PDNCFHFHLNN = 7;

	private uint KFKFPLKEGOJ;

	public const int KAPDIFDMEBG = 8;

	private bool HAHLOIDEINL;

	public const int GDKHBOOJABM = 9;

	private uint AGOIOPCCHFG;

	public const int HHJALEBADDE = 10;

	private uint BFLGANHKBFB;

	private object EJAAPEFDGPF;

	private BCPFNNJEGGE LLFLPKCBCOF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BDFDGNJJJBG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BNDOBNBJFBP BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HOPJKOJOIEB HOHEIBLEKPC
	{
		get
		{
			if (LLFLPKCBCOF != BCPFNNJEGGE.Bag)
			{
				return null;
			}
			return (HOPJKOJOIEB)EJAAPEFDGPF;
		}
		set
		{
			EJAAPEFDGPF = value;
			LLFLPKCBCOF = ((value != null) ? BCPFNNJEGGE.Bag : BCPFNNJEGGE.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JOGLHHDALBE
	{
		get
		{
			return OBDNOOOCDFE;
		}
		set
		{
			OBDNOOOCDFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEEGAOKKMNE
	{
		get
		{
			return KFKFPLKEGOJ;
		}
		set
		{
			KFKFPLKEGOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KBKONLNFHJL
	{
		get
		{
			return HAHLOIDEINL;
		}
		set
		{
			HAHLOIDEINL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FNLEFMLEHNK
	{
		get
		{
			return AGOIOPCCHFG;
		}
		set
		{
			AGOIOPCCHFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PKAELGHNPLD
	{
		get
		{
			return BFLGANHKBFB;
		}
		set
		{
			BFLGANHKBFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BCPFNNJEGGE NKPBLBNDFCH => LLFLPKCBCOF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFDGNJJJBG Clone()
	{
		return new BDFDGNJJJBG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (JIOBJNKOKNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		if (LLFLPKCBCOF == BCPFNNJEGGE.Bag)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (JOGLHHDALBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOGLHHDALBE);
		}
		if (IEEGAOKKMNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEEGAOKKMNE);
		}
		if (KBKONLNFHJL)
		{
			num += 2;
		}
		if (FNLEFMLEHNK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FNLEFMLEHNK);
		}
		if (PKAELGHNPLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PKAELGHNPLD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (JIOBJNKOKNA == null)
				{
					BMPKMJAHGJB = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
				break;
			case 32u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
			{
				HOPJKOJOIEB hOPJKOJOIEB = new HOPJKOJOIEB();
				if (LLFLPKCBCOF == BCPFNNJEGGE.Bag)
				{
					hOPJKOJOIEB.MergeFrom(HOHEIBLEKPC);
				}
				NJLELAOLJLP.ReadMessage(hOPJKOJOIEB);
				HOHEIBLEKPC = hOPJKOJOIEB;
				break;
			}
			case 48u:
				JOGLHHDALBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IEEGAOKKMNE = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				KBKONLNFHJL = NJLELAOLJLP.ReadBool();
				break;
			case 72u:
				FNLEFMLEHNK = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				PKAELGHNPLD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BDFDGNJJJBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (JOGLHHDALBE != FAGMGGJEEDO.JOGLHHDALBE)
		{
			return false;
		}
		if (IEEGAOKKMNE != FAGMGGJEEDO.IEEGAOKKMNE)
		{
			return false;
		}
		if (KBKONLNFHJL != FAGMGGJEEDO.KBKONLNFHJL)
		{
			return false;
		}
		if (FNLEFMLEHNK != FAGMGGJEEDO.FNLEFMLEHNK)
		{
			return false;
		}
		if (PKAELGHNPLD != FAGMGGJEEDO.PKAELGHNPLD)
		{
			return false;
		}
		if (NKPBLBNDFCH != FAGMGGJEEDO.NKPBLBNDFCH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void FMFCHAEMEBE()
	{
		LLFLPKCBCOF = BCPFNNJEGGE.None;
		EJAAPEFDGPF = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (JIOBJNKOKNA != null)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (LLFLPKCBCOF == BCPFNNJEGGE.Bag)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (JOGLHHDALBE != 0)
		{
			num ^= JOGLHHDALBE.GetHashCode();
		}
		if (IEEGAOKKMNE != 0)
		{
			num ^= IEEGAOKKMNE.GetHashCode();
		}
		if (KBKONLNFHJL)
		{
			num ^= KBKONLNFHJL.GetHashCode();
		}
		if (FNLEFMLEHNK != 0)
		{
			num ^= FNLEFMLEHNK.GetHashCode();
		}
		if (PKAELGHNPLD != 0)
		{
			num ^= PKAELGHNPLD.GetHashCode();
		}
		num ^= (int)LLFLPKCBCOF;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BDFDGNJJJBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.JIOBJNKOKNA != null)
		{
			if (JIOBJNKOKNA == null)
			{
				BMPKMJAHGJB = new BNDOBNBJFBP();
			}
			BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
		}
		if (FAGMGGJEEDO.BFNMHCFDELN != 0)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		if (FAGMGGJEEDO.JOGLHHDALBE != 0)
		{
			JOGLHHDALBE = FAGMGGJEEDO.JOGLHHDALBE;
		}
		if (FAGMGGJEEDO.IEEGAOKKMNE != 0)
		{
			IEEGAOKKMNE = FAGMGGJEEDO.IEEGAOKKMNE;
		}
		if (FAGMGGJEEDO.KBKONLNFHJL)
		{
			KBKONLNFHJL = FAGMGGJEEDO.KBKONLNFHJL;
		}
		if (FAGMGGJEEDO.FNLEFMLEHNK != 0)
		{
			FNLEFMLEHNK = FAGMGGJEEDO.FNLEFMLEHNK;
		}
		if (FAGMGGJEEDO.PKAELGHNPLD != 0)
		{
			PKAELGHNPLD = FAGMGGJEEDO.PKAELGHNPLD;
		}
		BCPFNNJEGGE bCPFNNJEGGE = FAGMGGJEEDO.NKPBLBNDFCH;
		if (bCPFNNJEGGE == BCPFNNJEGGE.Bag)
		{
			if (HOHEIBLEKPC == null)
			{
				HOHEIBLEKPC = new HOPJKOJOIEB();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDFDGNJJJBG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFDGNJJJBG(BDFDGNJJJBG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		OBDNOOOCDFE = FAGMGGJEEDO.OBDNOOOCDFE;
		KFKFPLKEGOJ = FAGMGGJEEDO.KFKFPLKEGOJ;
		HAHLOIDEINL = FAGMGGJEEDO.HAHLOIDEINL;
		AGOIOPCCHFG = FAGMGGJEEDO.AGOIOPCCHFG;
		BFLGANHKBFB = FAGMGGJEEDO.BFLGANHKBFB;
		BCPFNNJEGGE bCPFNNJEGGE = FAGMGGJEEDO.NKPBLBNDFCH;
		if (bCPFNNJEGGE == BCPFNNJEGGE.Bag)
		{
			HOHEIBLEKPC = FAGMGGJEEDO.HOHEIBLEKPC.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (JIOBJNKOKNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		if (LLFLPKCBCOF == BCPFNNJEGGE.Bag)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (JOGLHHDALBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(JOGLHHDALBE);
		}
		if (IEEGAOKKMNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IEEGAOKKMNE);
		}
		if (KBKONLNFHJL)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteBool(KBKONLNFHJL);
		}
		if (FNLEFMLEHNK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FNLEFMLEHNK);
		}
		if (PKAELGHNPLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PKAELGHNPLD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDFDGNJJJBG()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
