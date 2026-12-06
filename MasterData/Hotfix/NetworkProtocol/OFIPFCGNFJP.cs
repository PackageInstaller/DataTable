using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OFIPFCGNFJP : IMessage<OFIPFCGNFJP>, IMessage, IEquatable<OFIPFCGNFJP>, IDeepCloneable<OFIPFCGNFJP>, IBufferMessage
{
	public enum JAMPMFBCGBO
	{
		None = 0,
		HealInfo = 100,
		HurtInfo = 101,
		WillChangedInfo = 102,
		SetHPInfo = 103
	}

	private static readonly MessageParser<OFIPFCGNFJP> MMNJJHHIGGP = new MessageParser<OFIPFCGNFJP>(() => new OFIPFCGNFJP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GHOBDNJJFKP = 1;

	private long OJBCMJOEKIJ;

	public const int MBKDANLEPDK = 2;

	private int GCMIOPOCHGH;

	public const int KKFJFFJGBML = 3;

	private int FKAIFHEAPMO;

	public const int BHODCKJAOPK = 4;

	private int DMFNPBAKIGD;

	public const int JAGKICNAHBM = 5;

	private bool JOILBONIMON;

	public const int JBEFHJNMHEA = 6;

	private int KENCJFABGJG;

	public const int NPFJOFEKLIN = 7;

	private int NDLEAEOCKNF;

	public const int MMLIBHANIKF = 100;

	public const int OOLIOIINIBA = 101;

	public const int EKMGCKFGCGE = 102;

	public const int JIOJMNOBOKJ = 103;

	private object IFGEKNPHOLG;

	private JAMPMFBCGBO NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OFIPFCGNFJP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(20);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GPNEDNDNELJ
	{
		get
		{
			return OJBCMJOEKIJ;
		}
		set
		{
			OJBCMJOEKIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PNLGLJCACPE
	{
		get
		{
			return FKAIFHEAPMO;
		}
		set
		{
			FKAIFHEAPMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int JCCIOMCKNOH
	{
		get
		{
			return DMFNPBAKIGD;
		}
		set
		{
			DMFNPBAKIGD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool BKAKIAFPOCJ
	{
		get
		{
			return JOILBONIMON;
		}
		set
		{
			JOILBONIMON = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OFNKJBBOGNO
	{
		get
		{
			return KENCJFABGJG;
		}
		set
		{
			KENCJFABGJG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int OAHDPNMNEPF
	{
		get
		{
			return NDLEAEOCKNF;
		}
		set
		{
			NDLEAEOCKNF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EBONOBBBNMI FLPGJPKMLCB
	{
		get
		{
			if (NFMKFPDAPIK != JAMPMFBCGBO.HealInfo)
			{
				return null;
			}
			return (EBONOBBBNMI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? JAMPMFBCGBO.HealInfo : JAMPMFBCGBO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KJHFGPHIHIJ IHGKODKFHHO
	{
		get
		{
			if (NFMKFPDAPIK != JAMPMFBCGBO.HurtInfo)
			{
				return null;
			}
			return (KJHFGPHIHIJ)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? JAMPMFBCGBO.HurtInfo : JAMPMFBCGBO.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OHHOMLOFAOI PNBKGDBELLH
	{
		get
		{
			if (NFMKFPDAPIK != JAMPMFBCGBO.WillChangedInfo)
			{
				return null;
			}
			return (OHHOMLOFAOI)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? JAMPMFBCGBO.WillChangedInfo : JAMPMFBCGBO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POBIEDMLOCA HFLLDHPFAAH
	{
		get
		{
			if (NFMKFPDAPIK != JAMPMFBCGBO.SetHPInfo)
			{
				return null;
			}
			return (POBIEDMLOCA)IFGEKNPHOLG;
		}
		set
		{
			IFGEKNPHOLG = value;
			NFMKFPDAPIK = ((value != null) ? JAMPMFBCGBO.SetHPInfo : JAMPMFBCGBO.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JAMPMFBCGBO BMNIEEOHEIA => NFMKFPDAPIK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GPNEDNDNELJ != 0L)
		{
			num ^= GPNEDNDNELJ.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (PNLGLJCACPE != 0)
		{
			num ^= PNLGLJCACPE.GetHashCode();
		}
		if (JCCIOMCKNOH != 0)
		{
			num ^= JCCIOMCKNOH.GetHashCode();
		}
		if (BKAKIAFPOCJ)
		{
			num ^= BKAKIAFPOCJ.GetHashCode();
		}
		if (OFNKJBBOGNO != 0)
		{
			num ^= OFNKJBBOGNO.GetHashCode();
		}
		if (OAHDPNMNEPF != 0)
		{
			num ^= OAHDPNMNEPF.GetHashCode();
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.HealInfo)
		{
			num ^= FLPGJPKMLCB.GetHashCode();
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.HurtInfo)
		{
			num ^= IHGKODKFHHO.GetHashCode();
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.WillChangedInfo)
		{
			num ^= PNBKGDBELLH.GetHashCode();
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.SetHPInfo)
		{
			num ^= HFLLDHPFAAH.GetHashCode();
		}
		num ^= (int)NFMKFPDAPIK;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OFIPFCGNFJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GPNEDNDNELJ != FAGMGGJEEDO.GPNEDNDNELJ)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (PNLGLJCACPE != FAGMGGJEEDO.PNLGLJCACPE)
		{
			return false;
		}
		if (JCCIOMCKNOH != FAGMGGJEEDO.JCCIOMCKNOH)
		{
			return false;
		}
		if (BKAKIAFPOCJ != FAGMGGJEEDO.BKAKIAFPOCJ)
		{
			return false;
		}
		if (OFNKJBBOGNO != FAGMGGJEEDO.OFNKJBBOGNO)
		{
			return false;
		}
		if (OAHDPNMNEPF != FAGMGGJEEDO.OAHDPNMNEPF)
		{
			return false;
		}
		if (!object.Equals(FLPGJPKMLCB, FAGMGGJEEDO.FLPGJPKMLCB))
		{
			return false;
		}
		if (!object.Equals(IHGKODKFHHO, FAGMGGJEEDO.IHGKODKFHHO))
		{
			return false;
		}
		if (!object.Equals(PNBKGDBELLH, FAGMGGJEEDO.PNBKGDBELLH))
		{
			return false;
		}
		if (!object.Equals(HFLLDHPFAAH, FAGMGGJEEDO.HFLLDHPFAAH))
		{
			return false;
		}
		if (BMNIEEOHEIA != FAGMGGJEEDO.BMNIEEOHEIA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GPNEDNDNELJ != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GPNEDNDNELJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		if (PNLGLJCACPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PNLGLJCACPE);
		}
		if (JCCIOMCKNOH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(JCCIOMCKNOH);
		}
		if (BKAKIAFPOCJ)
		{
			num += 2;
		}
		if (OFNKJBBOGNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OFNKJBBOGNO);
		}
		if (OAHDPNMNEPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OAHDPNMNEPF);
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.HealInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FLPGJPKMLCB);
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.HurtInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(IHGKODKFHHO);
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.WillChangedInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(PNBKGDBELLH);
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.SetHPInfo)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(HFLLDHPFAAH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void DHMJIMGBMHD()
	{
		NFMKFPDAPIK = JAMPMFBCGBO.None;
		IFGEKNPHOLG = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				GPNEDNDNELJ = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
				PNLGLJCACPE = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				JCCIOMCKNOH = NJLELAOLJLP.ReadInt32();
				break;
			case 40u:
				BKAKIAFPOCJ = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				OFNKJBBOGNO = NJLELAOLJLP.ReadInt32();
				break;
			case 56u:
				OAHDPNMNEPF = NJLELAOLJLP.ReadInt32();
				break;
			case 802u:
			{
				EBONOBBBNMI eBONOBBBNMI = new EBONOBBBNMI();
				if (NFMKFPDAPIK == JAMPMFBCGBO.HealInfo)
				{
					eBONOBBBNMI.MergeFrom(FLPGJPKMLCB);
				}
				NJLELAOLJLP.ReadMessage(eBONOBBBNMI);
				FLPGJPKMLCB = eBONOBBBNMI;
				break;
			}
			case 810u:
			{
				KJHFGPHIHIJ kJHFGPHIHIJ = new KJHFGPHIHIJ();
				if (NFMKFPDAPIK == JAMPMFBCGBO.HurtInfo)
				{
					kJHFGPHIHIJ.MergeFrom(IHGKODKFHHO);
				}
				NJLELAOLJLP.ReadMessage(kJHFGPHIHIJ);
				IHGKODKFHHO = kJHFGPHIHIJ;
				break;
			}
			case 818u:
			{
				OHHOMLOFAOI oHHOMLOFAOI = new OHHOMLOFAOI();
				if (NFMKFPDAPIK == JAMPMFBCGBO.WillChangedInfo)
				{
					oHHOMLOFAOI.MergeFrom(PNBKGDBELLH);
				}
				NJLELAOLJLP.ReadMessage(oHHOMLOFAOI);
				PNBKGDBELLH = oHHOMLOFAOI;
				break;
			}
			case 826u:
			{
				POBIEDMLOCA pOBIEDMLOCA = new POBIEDMLOCA();
				if (NFMKFPDAPIK == JAMPMFBCGBO.SetHPInfo)
				{
					pOBIEDMLOCA.MergeFrom(HFLLDHPFAAH);
				}
				NJLELAOLJLP.ReadMessage(pOBIEDMLOCA);
				HFLLDHPFAAH = pOBIEDMLOCA;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFIPFCGNFJP Clone()
	{
		return new OFIPFCGNFJP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFIPFCGNFJP(OFIPFCGNFJP FAGMGGJEEDO)
		: this()
	{
		OJBCMJOEKIJ = FAGMGGJEEDO.OJBCMJOEKIJ;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		FKAIFHEAPMO = FAGMGGJEEDO.FKAIFHEAPMO;
		DMFNPBAKIGD = FAGMGGJEEDO.DMFNPBAKIGD;
		JOILBONIMON = FAGMGGJEEDO.JOILBONIMON;
		KENCJFABGJG = FAGMGGJEEDO.KENCJFABGJG;
		NDLEAEOCKNF = FAGMGGJEEDO.NDLEAEOCKNF;
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case JAMPMFBCGBO.HealInfo:
			FLPGJPKMLCB = FAGMGGJEEDO.FLPGJPKMLCB.Clone();
			break;
		case JAMPMFBCGBO.HurtInfo:
			IHGKODKFHHO = FAGMGGJEEDO.IHGKODKFHHO.Clone();
			break;
		case JAMPMFBCGBO.WillChangedInfo:
			PNBKGDBELLH = FAGMGGJEEDO.PNBKGDBELLH.Clone();
			break;
		case JAMPMFBCGBO.SetHPInfo:
			HFLLDHPFAAH = FAGMGGJEEDO.HFLLDHPFAAH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFIPFCGNFJP()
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GPNEDNDNELJ != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GPNEDNDNELJ);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		if (PNLGLJCACPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(PNLGLJCACPE);
		}
		if (JCCIOMCKNOH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt32(JCCIOMCKNOH);
		}
		if (BKAKIAFPOCJ)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(BKAKIAFPOCJ);
		}
		if (OFNKJBBOGNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(OFNKJBBOGNO);
		}
		if (OAHDPNMNEPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteInt32(OAHDPNMNEPF);
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.HealInfo)
		{
			PIDKCNDGKEF.WriteRawTag(162, 6);
			PIDKCNDGKEF.WriteMessage(FLPGJPKMLCB);
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.HurtInfo)
		{
			PIDKCNDGKEF.WriteRawTag(170, 6);
			PIDKCNDGKEF.WriteMessage(IHGKODKFHHO);
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.WillChangedInfo)
		{
			PIDKCNDGKEF.WriteRawTag(178, 6);
			PIDKCNDGKEF.WriteMessage(PNBKGDBELLH);
		}
		if (NFMKFPDAPIK == JAMPMFBCGBO.SetHPInfo)
		{
			PIDKCNDGKEF.WriteRawTag(186, 6);
			PIDKCNDGKEF.WriteMessage(HFLLDHPFAAH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OFIPFCGNFJP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GPNEDNDNELJ != 0L)
		{
			GPNEDNDNELJ = FAGMGGJEEDO.GPNEDNDNELJ;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.PNLGLJCACPE != 0)
		{
			PNLGLJCACPE = FAGMGGJEEDO.PNLGLJCACPE;
		}
		if (FAGMGGJEEDO.JCCIOMCKNOH != 0)
		{
			JCCIOMCKNOH = FAGMGGJEEDO.JCCIOMCKNOH;
		}
		if (FAGMGGJEEDO.BKAKIAFPOCJ)
		{
			BKAKIAFPOCJ = FAGMGGJEEDO.BKAKIAFPOCJ;
		}
		if (FAGMGGJEEDO.OFNKJBBOGNO != 0)
		{
			OFNKJBBOGNO = FAGMGGJEEDO.OFNKJBBOGNO;
		}
		if (FAGMGGJEEDO.OAHDPNMNEPF != 0)
		{
			OAHDPNMNEPF = FAGMGGJEEDO.OAHDPNMNEPF;
		}
		switch (FAGMGGJEEDO.BMNIEEOHEIA)
		{
		case JAMPMFBCGBO.HealInfo:
			if (FLPGJPKMLCB == null)
			{
				FLPGJPKMLCB = new EBONOBBBNMI();
			}
			FLPGJPKMLCB.MergeFrom(FAGMGGJEEDO.FLPGJPKMLCB);
			break;
		case JAMPMFBCGBO.HurtInfo:
			if (IHGKODKFHHO == null)
			{
				IHGKODKFHHO = new KJHFGPHIHIJ();
			}
			IHGKODKFHHO.MergeFrom(FAGMGGJEEDO.IHGKODKFHHO);
			break;
		case JAMPMFBCGBO.WillChangedInfo:
			if (PNBKGDBELLH == null)
			{
				PNBKGDBELLH = new OHHOMLOFAOI();
			}
			PNBKGDBELLH.MergeFrom(FAGMGGJEEDO.PNBKGDBELLH);
			break;
		case JAMPMFBCGBO.SetHPInfo:
			if (HFLLDHPFAAH == null)
			{
				HFLLDHPFAAH = new POBIEDMLOCA();
			}
			HFLLDHPFAAH.MergeFrom(FAGMGGJEEDO.HFLLDHPFAAH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFIPFCGNFJP);
	}
}
