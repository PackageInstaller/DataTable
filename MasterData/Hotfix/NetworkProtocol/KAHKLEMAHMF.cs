using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KAHKLEMAHMF : IMessage<KAHKLEMAHMF>, IMessage, IEquatable<KAHKLEMAHMF>, IDeepCloneable<KAHKLEMAHMF>, IBufferMessage
{
	public enum BJDLEPEGNOH
	{
		None = 0,
		CustomText = 2,
		IosRating = 3,
		AndroidRating = 4,
		CloseFunctions = 5,
		PcRating = 6
	}

	private static readonly MessageParser<KAHKLEMAHMF> MMNJJHHIGGP = new MessageParser<KAHKLEMAHMF>(() => new KAHKLEMAHMF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EFBLOENOLOF = 1;

	private OLBKJHFJCKP OPGMBLHOPHL;

	public const int EOKFDCFMDPJ = 2;

	public const int IFGAOIBCBKN = 3;

	public const int PHHACMLDKLA = 4;

	public const int KEPFJOIMKKF = 5;

	public const int AHFGIIBJEND = 6;

	private object EBMFMJACMMI;

	private BJDLEPEGNOH PPGBFBIBNBO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KAHKLEMAHMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => NoticeReflection.Descriptor.MessageTypes.get_Item(7);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OLBKJHFJCKP EEIHHPDOLBF
	{
		get
		{
			return OPGMBLHOPHL;
		}
		set
		{
			OPGMBLHOPHL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PHGBKOOFNEP IFJKLPKEAHI
	{
		get
		{
			if (PPGBFBIBNBO != BJDLEPEGNOH.CustomText)
			{
				return null;
			}
			return (PHGBKOOFNEP)EBMFMJACMMI;
		}
		set
		{
			EBMFMJACMMI = value;
			PPGBFBIBNBO = ((value != null) ? BJDLEPEGNOH.CustomText : BJDLEPEGNOH.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FOIJEHKBBBK FKGGLECMLFF
	{
		get
		{
			if (PPGBFBIBNBO != BJDLEPEGNOH.IosRating)
			{
				return null;
			}
			return (FOIJEHKBBBK)EBMFMJACMMI;
		}
		set
		{
			EBMFMJACMMI = value;
			PPGBFBIBNBO = ((value != null) ? BJDLEPEGNOH.IosRating : BJDLEPEGNOH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOIJEHKBBBK EEIMEGFBJNC
	{
		get
		{
			if (PPGBFBIBNBO != BJDLEPEGNOH.AndroidRating)
			{
				return null;
			}
			return (FOIJEHKBBBK)EBMFMJACMMI;
		}
		set
		{
			EBMFMJACMMI = value;
			PPGBFBIBNBO = ((value != null) ? BJDLEPEGNOH.AndroidRating : BJDLEPEGNOH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FIKOGFHMLAM CKDEHKLDBMI
	{
		get
		{
			if (PPGBFBIBNBO != BJDLEPEGNOH.CloseFunctions)
			{
				return null;
			}
			return (FIKOGFHMLAM)EBMFMJACMMI;
		}
		set
		{
			EBMFMJACMMI = value;
			PPGBFBIBNBO = ((value != null) ? BJDLEPEGNOH.CloseFunctions : BJDLEPEGNOH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FOIJEHKBBBK NGPHNNKICEL
	{
		get
		{
			if (PPGBFBIBNBO != BJDLEPEGNOH.PcRating)
			{
				return null;
			}
			return (FOIJEHKBBBK)EBMFMJACMMI;
		}
		set
		{
			EBMFMJACMMI = value;
			PPGBFBIBNBO = ((value != null) ? BJDLEPEGNOH.PcRating : BJDLEPEGNOH.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJDLEPEGNOH KLKPLMICFEB => PPGBFBIBNBO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEIHHPDOLBF != OLBKJHFJCKP.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EEIHHPDOLBF);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.CustomText)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IFJKLPKEAHI);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.IosRating)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FKGGLECMLFF);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.AndroidRating)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEIMEGFBJNC);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.CloseFunctions)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKDEHKLDBMI);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.PcRating)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NGPHNNKICEL);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KAHKLEMAHMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEIHHPDOLBF != OLBKJHFJCKP.None)
		{
			EEIHHPDOLBF = FAGMGGJEEDO.EEIHHPDOLBF;
		}
		switch (FAGMGGJEEDO.KLKPLMICFEB)
		{
		case BJDLEPEGNOH.CustomText:
			if (IFJKLPKEAHI == null)
			{
				IFJKLPKEAHI = new PHGBKOOFNEP();
			}
			IFJKLPKEAHI.MergeFrom(FAGMGGJEEDO.IFJKLPKEAHI);
			break;
		case BJDLEPEGNOH.IosRating:
			if (FKGGLECMLFF == null)
			{
				FKGGLECMLFF = new FOIJEHKBBBK();
			}
			FKGGLECMLFF.MergeFrom(FAGMGGJEEDO.FKGGLECMLFF);
			break;
		case BJDLEPEGNOH.AndroidRating:
			if (EEIMEGFBJNC == null)
			{
				EEIMEGFBJNC = new FOIJEHKBBBK();
			}
			EEIMEGFBJNC.MergeFrom(FAGMGGJEEDO.EEIMEGFBJNC);
			break;
		case BJDLEPEGNOH.CloseFunctions:
			if (CKDEHKLDBMI == null)
			{
				CKDEHKLDBMI = new FIKOGFHMLAM();
			}
			CKDEHKLDBMI.MergeFrom(FAGMGGJEEDO.CKDEHKLDBMI);
			break;
		case BJDLEPEGNOH.PcRating:
			if (NGPHNNKICEL == null)
			{
				NGPHNNKICEL = new FOIJEHKBBBK();
			}
			NGPHNNKICEL.MergeFrom(FAGMGGJEEDO.NGPHNNKICEL);
			break;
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
			case 8u:
				EEIHHPDOLBF = (OLBKJHFJCKP)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
			{
				PHGBKOOFNEP pHGBKOOFNEP = new PHGBKOOFNEP();
				if (PPGBFBIBNBO == BJDLEPEGNOH.CustomText)
				{
					pHGBKOOFNEP.MergeFrom(IFJKLPKEAHI);
				}
				NJLELAOLJLP.ReadMessage(pHGBKOOFNEP);
				IFJKLPKEAHI = pHGBKOOFNEP;
				break;
			}
			case 26u:
			{
				FOIJEHKBBBK fOIJEHKBBBK2 = new FOIJEHKBBBK();
				if (PPGBFBIBNBO == BJDLEPEGNOH.IosRating)
				{
					fOIJEHKBBBK2.MergeFrom(FKGGLECMLFF);
				}
				NJLELAOLJLP.ReadMessage(fOIJEHKBBBK2);
				FKGGLECMLFF = fOIJEHKBBBK2;
				break;
			}
			case 34u:
			{
				FOIJEHKBBBK fOIJEHKBBBK3 = new FOIJEHKBBBK();
				if (PPGBFBIBNBO == BJDLEPEGNOH.AndroidRating)
				{
					fOIJEHKBBBK3.MergeFrom(EEIMEGFBJNC);
				}
				NJLELAOLJLP.ReadMessage(fOIJEHKBBBK3);
				EEIMEGFBJNC = fOIJEHKBBBK3;
				break;
			}
			case 42u:
			{
				FIKOGFHMLAM fIKOGFHMLAM = new FIKOGFHMLAM();
				if (PPGBFBIBNBO == BJDLEPEGNOH.CloseFunctions)
				{
					fIKOGFHMLAM.MergeFrom(CKDEHKLDBMI);
				}
				NJLELAOLJLP.ReadMessage(fIKOGFHMLAM);
				CKDEHKLDBMI = fIKOGFHMLAM;
				break;
			}
			case 50u:
			{
				FOIJEHKBBBK fOIJEHKBBBK = new FOIJEHKBBBK();
				if (PPGBFBIBNBO == BJDLEPEGNOH.PcRating)
				{
					fOIJEHKBBBK.MergeFrom(NGPHNNKICEL);
				}
				NJLELAOLJLP.ReadMessage(fOIJEHKBBBK);
				NGPHNNKICEL = fOIJEHKBBBK;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEIHHPDOLBF != OLBKJHFJCKP.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)EEIHHPDOLBF);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.CustomText)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IFJKLPKEAHI);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.IosRating)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FKGGLECMLFF);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.AndroidRating)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(EEIMEGFBJNC);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.CloseFunctions)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CKDEHKLDBMI);
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.PcRating)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(NGPHNNKICEL);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KAHKLEMAHMF(KAHKLEMAHMF FAGMGGJEEDO)
		: this()
	{
		OPGMBLHOPHL = FAGMGGJEEDO.OPGMBLHOPHL;
		switch (FAGMGGJEEDO.KLKPLMICFEB)
		{
		case BJDLEPEGNOH.CustomText:
			IFJKLPKEAHI = FAGMGGJEEDO.IFJKLPKEAHI.Clone();
			break;
		case BJDLEPEGNOH.IosRating:
			FKGGLECMLFF = FAGMGGJEEDO.FKGGLECMLFF.Clone();
			break;
		case BJDLEPEGNOH.AndroidRating:
			EEIMEGFBJNC = FAGMGGJEEDO.EEIMEGFBJNC.Clone();
			break;
		case BJDLEPEGNOH.CloseFunctions:
			CKDEHKLDBMI = FAGMGGJEEDO.CKDEHKLDBMI.Clone();
			break;
		case BJDLEPEGNOH.PcRating:
			NGPHNNKICEL = FAGMGGJEEDO.NGPHNNKICEL.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void LDIOHKGEMJK()
	{
		PPGBFBIBNBO = BJDLEPEGNOH.None;
		EBMFMJACMMI = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KAHKLEMAHMF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAHKLEMAHMF()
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
	public bool Equals(KAHKLEMAHMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEIHHPDOLBF != FAGMGGJEEDO.EEIHHPDOLBF)
		{
			return false;
		}
		if (!object.Equals(IFJKLPKEAHI, FAGMGGJEEDO.IFJKLPKEAHI))
		{
			return false;
		}
		if (!object.Equals(FKGGLECMLFF, FAGMGGJEEDO.FKGGLECMLFF))
		{
			return false;
		}
		if (!object.Equals(EEIMEGFBJNC, FAGMGGJEEDO.EEIMEGFBJNC))
		{
			return false;
		}
		if (!object.Equals(CKDEHKLDBMI, FAGMGGJEEDO.CKDEHKLDBMI))
		{
			return false;
		}
		if (!object.Equals(NGPHNNKICEL, FAGMGGJEEDO.NGPHNNKICEL))
		{
			return false;
		}
		if (KLKPLMICFEB != FAGMGGJEEDO.KLKPLMICFEB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEIHHPDOLBF != OLBKJHFJCKP.None)
		{
			num ^= EEIHHPDOLBF.GetHashCode();
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.CustomText)
		{
			num ^= IFJKLPKEAHI.GetHashCode();
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.IosRating)
		{
			num ^= FKGGLECMLFF.GetHashCode();
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.AndroidRating)
		{
			num ^= EEIMEGFBJNC.GetHashCode();
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.CloseFunctions)
		{
			num ^= CKDEHKLDBMI.GetHashCode();
		}
		if (PPGBFBIBNBO == BJDLEPEGNOH.PcRating)
		{
			num ^= NGPHNNKICEL.GetHashCode();
		}
		num ^= (int)PPGBFBIBNBO;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KAHKLEMAHMF Clone()
	{
		return new KAHKLEMAHMF(this);
	}
}
