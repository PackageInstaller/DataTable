using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JLEAKFGOHNP : IMessage<JLEAKFGOHNP>, IMessage, IEquatable<JLEAKFGOHNP>, IDeepCloneable<JLEAKFGOHNP>, IBufferMessage, DJNHOCIIBMF
{
	public enum FKPHOGFHGLI
	{
		None = 0,
		Preview = 3,
		Open = 4,
		Shop = 5,
		Event = 6,
		Finish = 7,
		BattleSkip = 8,
		GunUpgrade = 9,
		Gun = 10,
		BattleOpen = 12
	}

	private static readonly MessageParser<JLEAKFGOHNP> MMNJJHHIGGP = new MessageParser<JLEAKFGOHNP>(() => new JLEAKFGOHNP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EBPKCGOHPKD = 1;

	private uint ADIGBNCLOPB;

	public const int EHNAKONEFOC = 2;

	private uint OKPBJOFNPLG;

	public const int FJBNKAOHKNA = 3;

	public const int ANCKBDDLBAH = 4;

	public const int FKEALLLPKMK = 5;

	public const int GBMPNJEKFEA = 6;

	public const int HCCAMJDCMPI = 7;

	public const int KMHHBHDDAGE = 8;

	public const int GDONJELHAMG = 9;

	public const int IJCMNFHNIKP = 10;

	public const int GINKAJMJGMK = 12;

	private object CMBECOEIGEJ;

	private FKPHOGFHGLI ICMKDJHKAKP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JLEAKFGOHNP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(42);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PFINJNBFBFG
	{
		get
		{
			return ADIGBNCLOPB;
		}
		set
		{
			ADIGBNCLOPB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMLLHNECHED
	{
		get
		{
			return OKPBJOFNPLG;
		}
		set
		{
			OKPBJOFNPLG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.OFAPGLJEEBL PKNKELPGNKM
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.Preview)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.OFAPGLJEEBL)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.Preview : FKPHOGFHGLI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.KLKMOMNKCIM PGGIPMNNIKI
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.Open)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.KLKMOMNKCIM)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.Open : FKPHOGFHGLI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.KPCKAABENFM FLJMCLFIJNB
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.Shop)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.KPCKAABENFM)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.Shop : FKPHOGFHGLI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG CGIENHDBKFE
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.Event)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.Event : FKPHOGFHGLI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.MLHDMMOHGBO HJHNNCMCBGH
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.Finish)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.MLHDMMOHGBO)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.Finish : FKPHOGFHGLI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.EPLOCGIAFHG ICNOJCOFBJL
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.BattleSkip)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.EPLOCGIAFHG)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.BattleSkip : FKPHOGFHGLI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL FGDCPBFFMDC
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.GunUpgrade)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.GunUpgrade : FKPHOGFHGLI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI AFALBEJNOGK
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.Gun)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.Gun : FKPHOGFHGLI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI GCEJDINPGHH
	{
		get
		{
			if (ICMKDJHKAKP != FKPHOGFHGLI.BattleOpen)
			{
				return null;
			}
			return (AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI)CMBECOEIGEJ;
		}
		set
		{
			CMBECOEIGEJ = value;
			ICMKDJHKAKP = ((value != null) ? FKPHOGFHGLI.BattleOpen : FKPHOGFHGLI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FKPHOGFHGLI IJKLDCKPNEF => ICMKDJHKAKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (PFINJNBFBFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PFINJNBFBFG);
		}
		if (OMLLHNECHED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Preview)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKNKELPGNKM);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Open)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PGGIPMNNIKI);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Shop)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FLJMCLFIJNB);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Event)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CGIENHDBKFE);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Finish)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJHNNCMCBGH);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.BattleSkip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICNOJCOFBJL);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.GunUpgrade)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FGDCPBFFMDC);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Gun)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AFALBEJNOGK);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.BattleOpen)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GCEJDINPGHH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JLEAKFGOHNP Clone()
	{
		return new JLEAKFGOHNP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void NPPJHPNIDPM()
	{
		ICMKDJHKAKP = FKPHOGFHGLI.None;
		CMBECOEIGEJ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLEAKFGOHNP(JLEAKFGOHNP FAGMGGJEEDO)
		: this()
	{
		ADIGBNCLOPB = FAGMGGJEEDO.ADIGBNCLOPB;
		OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
		switch (FAGMGGJEEDO.IJKLDCKPNEF)
		{
		case FKPHOGFHGLI.Preview:
			PKNKELPGNKM = FAGMGGJEEDO.PKNKELPGNKM.Clone();
			break;
		case FKPHOGFHGLI.Open:
			PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI.Clone();
			break;
		case FKPHOGFHGLI.Shop:
			FLJMCLFIJNB = FAGMGGJEEDO.FLJMCLFIJNB.Clone();
			break;
		case FKPHOGFHGLI.Event:
			CGIENHDBKFE = FAGMGGJEEDO.CGIENHDBKFE.Clone();
			break;
		case FKPHOGFHGLI.Finish:
			HJHNNCMCBGH = FAGMGGJEEDO.HJHNNCMCBGH.Clone();
			break;
		case FKPHOGFHGLI.BattleSkip:
			ICNOJCOFBJL = FAGMGGJEEDO.ICNOJCOFBJL.Clone();
			break;
		case FKPHOGFHGLI.GunUpgrade:
			FGDCPBFFMDC = FAGMGGJEEDO.FGDCPBFFMDC.Clone();
			break;
		case FKPHOGFHGLI.Gun:
			AFALBEJNOGK = FAGMGGJEEDO.AFALBEJNOGK.Clone();
			break;
		case FKPHOGFHGLI.BattleOpen:
			GCEJDINPGHH = FAGMGGJEEDO.GCEJDINPGHH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JLEAKFGOHNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (PFINJNBFBFG != FAGMGGJEEDO.PFINJNBFBFG)
		{
			return false;
		}
		if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
		{
			return false;
		}
		if (!object.Equals(PKNKELPGNKM, FAGMGGJEEDO.PKNKELPGNKM))
		{
			return false;
		}
		if (!object.Equals(PGGIPMNNIKI, FAGMGGJEEDO.PGGIPMNNIKI))
		{
			return false;
		}
		if (!object.Equals(FLJMCLFIJNB, FAGMGGJEEDO.FLJMCLFIJNB))
		{
			return false;
		}
		if (!object.Equals(CGIENHDBKFE, FAGMGGJEEDO.CGIENHDBKFE))
		{
			return false;
		}
		if (!object.Equals(HJHNNCMCBGH, FAGMGGJEEDO.HJHNNCMCBGH))
		{
			return false;
		}
		if (!object.Equals(ICNOJCOFBJL, FAGMGGJEEDO.ICNOJCOFBJL))
		{
			return false;
		}
		if (!object.Equals(FGDCPBFFMDC, FAGMGGJEEDO.FGDCPBFFMDC))
		{
			return false;
		}
		if (!object.Equals(AFALBEJNOGK, FAGMGGJEEDO.AFALBEJNOGK))
		{
			return false;
		}
		if (!object.Equals(GCEJDINPGHH, FAGMGGJEEDO.GCEJDINPGHH))
		{
			return false;
		}
		if (IJKLDCKPNEF != FAGMGGJEEDO.IJKLDCKPNEF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JLEAKFGOHNP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.PFINJNBFBFG != 0)
		{
			PFINJNBFBFG = FAGMGGJEEDO.PFINJNBFBFG;
		}
		if (FAGMGGJEEDO.OMLLHNECHED != 0)
		{
			OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
		}
		switch (FAGMGGJEEDO.IJKLDCKPNEF)
		{
		case FKPHOGFHGLI.Preview:
			if (PKNKELPGNKM == null)
			{
				PKNKELPGNKM = new AOBKBGLJFOB.GAGJJIHPMCP.OFAPGLJEEBL();
			}
			PKNKELPGNKM.MergeFrom(FAGMGGJEEDO.PKNKELPGNKM);
			break;
		case FKPHOGFHGLI.Open:
			if (PGGIPMNNIKI == null)
			{
				PGGIPMNNIKI = new AOBKBGLJFOB.GAGJJIHPMCP.KLKMOMNKCIM();
			}
			PGGIPMNNIKI.MergeFrom(FAGMGGJEEDO.PGGIPMNNIKI);
			break;
		case FKPHOGFHGLI.Shop:
			if (FLJMCLFIJNB == null)
			{
				FLJMCLFIJNB = new AOBKBGLJFOB.GAGJJIHPMCP.KPCKAABENFM();
			}
			FLJMCLFIJNB.MergeFrom(FAGMGGJEEDO.FLJMCLFIJNB);
			break;
		case FKPHOGFHGLI.Event:
			if (CGIENHDBKFE == null)
			{
				CGIENHDBKFE = new AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG();
			}
			CGIENHDBKFE.MergeFrom(FAGMGGJEEDO.CGIENHDBKFE);
			break;
		case FKPHOGFHGLI.Finish:
			if (HJHNNCMCBGH == null)
			{
				HJHNNCMCBGH = new AOBKBGLJFOB.GAGJJIHPMCP.MLHDMMOHGBO();
			}
			HJHNNCMCBGH.MergeFrom(FAGMGGJEEDO.HJHNNCMCBGH);
			break;
		case FKPHOGFHGLI.BattleSkip:
			if (ICNOJCOFBJL == null)
			{
				ICNOJCOFBJL = new AOBKBGLJFOB.GAGJJIHPMCP.EPLOCGIAFHG();
			}
			ICNOJCOFBJL.MergeFrom(FAGMGGJEEDO.ICNOJCOFBJL);
			break;
		case FKPHOGFHGLI.GunUpgrade:
			if (FGDCPBFFMDC == null)
			{
				FGDCPBFFMDC = new AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL();
			}
			FGDCPBFFMDC.MergeFrom(FAGMGGJEEDO.FGDCPBFFMDC);
			break;
		case FKPHOGFHGLI.Gun:
			if (AFALBEJNOGK == null)
			{
				AFALBEJNOGK = new AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI();
			}
			AFALBEJNOGK.MergeFrom(FAGMGGJEEDO.AFALBEJNOGK);
			break;
		case FKPHOGFHGLI.BattleOpen:
			if (GCEJDINPGHH == null)
			{
				GCEJDINPGHH = new AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI();
			}
			GCEJDINPGHH.MergeFrom(FAGMGGJEEDO.GCEJDINPGHH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFINJNBFBFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PFINJNBFBFG);
		}
		if (OMLLHNECHED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Preview)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PKNKELPGNKM);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Open)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(PGGIPMNNIKI);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Shop)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(FLJMCLFIJNB);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Event)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(CGIENHDBKFE);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Finish)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(HJHNNCMCBGH);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.BattleSkip)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(ICNOJCOFBJL);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.GunUpgrade)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(FGDCPBFFMDC);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Gun)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(AFALBEJNOGK);
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.BattleOpen)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(GCEJDINPGHH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLEAKFGOHNP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 24110u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JLEAKFGOHNP()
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
			case 8u:
				PFINJNBFBFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.OFAPGLJEEBL oFAPGLJEEBL = new AOBKBGLJFOB.GAGJJIHPMCP.OFAPGLJEEBL();
				if (ICMKDJHKAKP == FKPHOGFHGLI.Preview)
				{
					oFAPGLJEEBL.MergeFrom(PKNKELPGNKM);
				}
				NJLELAOLJLP.ReadMessage(oFAPGLJEEBL);
				PKNKELPGNKM = oFAPGLJEEBL;
				break;
			}
			case 34u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.KLKMOMNKCIM kLKMOMNKCIM = new AOBKBGLJFOB.GAGJJIHPMCP.KLKMOMNKCIM();
				if (ICMKDJHKAKP == FKPHOGFHGLI.Open)
				{
					kLKMOMNKCIM.MergeFrom(PGGIPMNNIKI);
				}
				NJLELAOLJLP.ReadMessage(kLKMOMNKCIM);
				PGGIPMNNIKI = kLKMOMNKCIM;
				break;
			}
			case 42u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.KPCKAABENFM kPCKAABENFM = new AOBKBGLJFOB.GAGJJIHPMCP.KPCKAABENFM();
				if (ICMKDJHKAKP == FKPHOGFHGLI.Shop)
				{
					kPCKAABENFM.MergeFrom(FLJMCLFIJNB);
				}
				NJLELAOLJLP.ReadMessage(kPCKAABENFM);
				FLJMCLFIJNB = kPCKAABENFM;
				break;
			}
			case 50u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG dIIFEELDHCG = new AOBKBGLJFOB.GAGJJIHPMCP.DIIFEELDHCG();
				if (ICMKDJHKAKP == FKPHOGFHGLI.Event)
				{
					dIIFEELDHCG.MergeFrom(CGIENHDBKFE);
				}
				NJLELAOLJLP.ReadMessage(dIIFEELDHCG);
				CGIENHDBKFE = dIIFEELDHCG;
				break;
			}
			case 58u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.MLHDMMOHGBO mLHDMMOHGBO = new AOBKBGLJFOB.GAGJJIHPMCP.MLHDMMOHGBO();
				if (ICMKDJHKAKP == FKPHOGFHGLI.Finish)
				{
					mLHDMMOHGBO.MergeFrom(HJHNNCMCBGH);
				}
				NJLELAOLJLP.ReadMessage(mLHDMMOHGBO);
				HJHNNCMCBGH = mLHDMMOHGBO;
				break;
			}
			case 66u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.EPLOCGIAFHG ePLOCGIAFHG = new AOBKBGLJFOB.GAGJJIHPMCP.EPLOCGIAFHG();
				if (ICMKDJHKAKP == FKPHOGFHGLI.BattleSkip)
				{
					ePLOCGIAFHG.MergeFrom(ICNOJCOFBJL);
				}
				NJLELAOLJLP.ReadMessage(ePLOCGIAFHG);
				ICNOJCOFBJL = ePLOCGIAFHG;
				break;
			}
			case 74u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL cOFIIEGBFFL = new AOBKBGLJFOB.GAGJJIHPMCP.COFIIEGBFFL();
				if (ICMKDJHKAKP == FKPHOGFHGLI.GunUpgrade)
				{
					cOFIIEGBFFL.MergeFrom(FGDCPBFFMDC);
				}
				NJLELAOLJLP.ReadMessage(cOFIIEGBFFL);
				FGDCPBFFMDC = cOFIIEGBFFL;
				break;
			}
			case 82u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI hMFFGAECPOI = new AOBKBGLJFOB.GAGJJIHPMCP.HMFFGAECPOI();
				if (ICMKDJHKAKP == FKPHOGFHGLI.Gun)
				{
					hMFFGAECPOI.MergeFrom(AFALBEJNOGK);
				}
				NJLELAOLJLP.ReadMessage(hMFFGAECPOI);
				AFALBEJNOGK = hMFFGAECPOI;
				break;
			}
			case 98u:
			{
				AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI mMEPBGPCEBI = new AOBKBGLJFOB.GAGJJIHPMCP.MMEPBGPCEBI();
				if (ICMKDJHKAKP == FKPHOGFHGLI.BattleOpen)
				{
					mMEPBGPCEBI.MergeFrom(GCEJDINPGHH);
				}
				NJLELAOLJLP.ReadMessage(mMEPBGPCEBI);
				GCEJDINPGHH = mMEPBGPCEBI;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (PFINJNBFBFG != 0)
		{
			num ^= PFINJNBFBFG.GetHashCode();
		}
		if (OMLLHNECHED != 0)
		{
			num ^= OMLLHNECHED.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Preview)
		{
			num ^= PKNKELPGNKM.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Open)
		{
			num ^= PGGIPMNNIKI.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Shop)
		{
			num ^= FLJMCLFIJNB.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Event)
		{
			num ^= CGIENHDBKFE.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Finish)
		{
			num ^= HJHNNCMCBGH.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.BattleSkip)
		{
			num ^= ICNOJCOFBJL.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.GunUpgrade)
		{
			num ^= FGDCPBFFMDC.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.Gun)
		{
			num ^= AFALBEJNOGK.GetHashCode();
		}
		if (ICMKDJHKAKP == FKPHOGFHGLI.BattleOpen)
		{
			num ^= GCEJDINPGHH.GetHashCode();
		}
		num ^= (int)ICMKDJHKAKP;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
