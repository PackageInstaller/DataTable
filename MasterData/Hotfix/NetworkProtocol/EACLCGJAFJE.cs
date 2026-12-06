using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EACLCGJAFJE : IMessage<EACLCGJAFJE>, IMessage, IEquatable<EACLCGJAFJE>, IDeepCloneable<EACLCGJAFJE>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class BIHBFOLFKDM
	{
		public enum PEOMLFKFDKP
		{
			[OriginalName("SOURCE_SKILL")]
			SourceSkill,
			[OriginalName("SOURCE_Area")]
			SourceArea,
			[OriginalName("SOURCE_Weapon")]
			SourceWeapon
		}
	}

	private static readonly MessageParser<EACLCGJAFJE> MMNJJHHIGGP = new MessageParser<EACLCGJAFJE>(() => new EACLCGJAFJE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DJKFPGGEHGG = 1;

	private uint KPINFJPHDIM;

	public const int OAGMJJIGLHF = 2;

	private uint EMPOALIKOMG;

	public const int PIDJJBIPFMN = 3;

	private uint BCJMBGJJONN;

	public const int ADNOBFLIACN = 4;

	private uint PKEJCMOAOGB;

	public const int KOIANMPGAFN = 5;

	private int DANHNOPDHEP;

	public const int LANMEMFACCD = 6;

	private int DAHEAEFMDLJ;

	public const int PJNEOEOBMPD = 8;

	private uint KAAAOFJJHEI;

	public const int IJEDBMMCMMG = 9;

	private BIHBFOLFKDM.PEOMLFKFDKP BOCEGINFEKD;

	public const int CJKNAADOOHC = 10;

	private uint MEOKILPIJBK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EACLCGJAFJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(12);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DGLKPNPFLJJ
	{
		get
		{
			return KPINFJPHDIM;
		}
		set
		{
			KPINFJPHDIM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCECGOJNAPA
	{
		get
		{
			return EMPOALIKOMG;
		}
		set
		{
			EMPOALIKOMG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FAPPEIDIHBH
	{
		get
		{
			return BCJMBGJJONN;
		}
		set
		{
			BCJMBGJJONN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMFHNCIIDAG
	{
		get
		{
			return PKEJCMOAOGB;
		}
		set
		{
			PKEJCMOAOGB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GGNKLJDGFJI
	{
		get
		{
			return DANHNOPDHEP;
		}
		set
		{
			DANHNOPDHEP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int IDNKGDBHDHK
	{
		get
		{
			return DAHEAEFMDLJ;
		}
		set
		{
			DAHEAEFMDLJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GPBCJIBIFJI
	{
		get
		{
			return KAAAOFJJHEI;
		}
		set
		{
			KAAAOFJJHEI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIHBFOLFKDM.PEOMLFKFDKP DIFODMKJDCG
	{
		get
		{
			return BOCEGINFEKD;
		}
		set
		{
			BOCEGINFEKD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint ACIBPBNJPFD
	{
		get
		{
			return MEOKILPIJBK;
		}
		set
		{
			MEOKILPIJBK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EACLCGJAFJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DGLKPNPFLJJ != FAGMGGJEEDO.DGLKPNPFLJJ)
		{
			return false;
		}
		if (MCECGOJNAPA != FAGMGGJEEDO.MCECGOJNAPA)
		{
			return false;
		}
		if (FAPPEIDIHBH != FAGMGGJEEDO.FAPPEIDIHBH)
		{
			return false;
		}
		if (PMFHNCIIDAG != FAGMGGJEEDO.PMFHNCIIDAG)
		{
			return false;
		}
		if (GGNKLJDGFJI != FAGMGGJEEDO.GGNKLJDGFJI)
		{
			return false;
		}
		if (IDNKGDBHDHK != FAGMGGJEEDO.IDNKGDBHDHK)
		{
			return false;
		}
		if (GPBCJIBIFJI != FAGMGGJEEDO.GPBCJIBIFJI)
		{
			return false;
		}
		if (DIFODMKJDCG != FAGMGGJEEDO.DIFODMKJDCG)
		{
			return false;
		}
		if (ACIBPBNJPFD != FAGMGGJEEDO.ACIBPBNJPFD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DGLKPNPFLJJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(DGLKPNPFLJJ);
		}
		if (MCECGOJNAPA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCECGOJNAPA);
		}
		if (FAPPEIDIHBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(FAPPEIDIHBH);
		}
		if (PMFHNCIIDAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PMFHNCIIDAG);
		}
		if (GGNKLJDGFJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(GGNKLJDGFJI);
		}
		if (IDNKGDBHDHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(IDNKGDBHDHK);
		}
		if (GPBCJIBIFJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(GPBCJIBIFJI);
		}
		if (DIFODMKJDCG != BIHBFOLFKDM.PEOMLFKFDKP.SourceSkill)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteEnum((int)DIFODMKJDCG);
		}
		if (ACIBPBNJPFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(ACIBPBNJPFD);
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
		return Equals(FAGMGGJEEDO as EACLCGJAFJE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EACLCGJAFJE(EACLCGJAFJE FAGMGGJEEDO)
		: this()
	{
		KPINFJPHDIM = FAGMGGJEEDO.KPINFJPHDIM;
		EMPOALIKOMG = FAGMGGJEEDO.EMPOALIKOMG;
		BCJMBGJJONN = FAGMGGJEEDO.BCJMBGJJONN;
		PKEJCMOAOGB = FAGMGGJEEDO.PKEJCMOAOGB;
		DANHNOPDHEP = FAGMGGJEEDO.DANHNOPDHEP;
		DAHEAEFMDLJ = FAGMGGJEEDO.DAHEAEFMDLJ;
		KAAAOFJJHEI = FAGMGGJEEDO.KAAAOFJJHEI;
		BOCEGINFEKD = FAGMGGJEEDO.BOCEGINFEKD;
		MEOKILPIJBK = FAGMGGJEEDO.MEOKILPIJBK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				DGLKPNPFLJJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCECGOJNAPA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				FAPPEIDIHBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				PMFHNCIIDAG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				GGNKLJDGFJI = NJLELAOLJLP.ReadInt32();
				break;
			case 48u:
				IDNKGDBHDHK = NJLELAOLJLP.ReadInt32();
				break;
			case 64u:
				GPBCJIBIFJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				DIFODMKJDCG = (BIHBFOLFKDM.PEOMLFKFDKP)NJLELAOLJLP.ReadEnum();
				break;
			case 80u:
				ACIBPBNJPFD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (DGLKPNPFLJJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DGLKPNPFLJJ);
		}
		if (MCECGOJNAPA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCECGOJNAPA);
		}
		if (FAPPEIDIHBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FAPPEIDIHBH);
		}
		if (PMFHNCIIDAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMFHNCIIDAG);
		}
		if (GGNKLJDGFJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GGNKLJDGFJI);
		}
		if (IDNKGDBHDHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IDNKGDBHDHK);
		}
		if (GPBCJIBIFJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPBCJIBIFJI);
		}
		if (DIFODMKJDCG != BIHBFOLFKDM.PEOMLFKFDKP.SourceSkill)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DIFODMKJDCG);
		}
		if (ACIBPBNJPFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(ACIBPBNJPFD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EACLCGJAFJE()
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
	public void MergeFrom(EACLCGJAFJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DGLKPNPFLJJ != 0)
			{
				DGLKPNPFLJJ = FAGMGGJEEDO.DGLKPNPFLJJ;
			}
			if (FAGMGGJEEDO.MCECGOJNAPA != 0)
			{
				MCECGOJNAPA = FAGMGGJEEDO.MCECGOJNAPA;
			}
			if (FAGMGGJEEDO.FAPPEIDIHBH != 0)
			{
				FAPPEIDIHBH = FAGMGGJEEDO.FAPPEIDIHBH;
			}
			if (FAGMGGJEEDO.PMFHNCIIDAG != 0)
			{
				PMFHNCIIDAG = FAGMGGJEEDO.PMFHNCIIDAG;
			}
			if (FAGMGGJEEDO.GGNKLJDGFJI != 0)
			{
				GGNKLJDGFJI = FAGMGGJEEDO.GGNKLJDGFJI;
			}
			if (FAGMGGJEEDO.IDNKGDBHDHK != 0)
			{
				IDNKGDBHDHK = FAGMGGJEEDO.IDNKGDBHDHK;
			}
			if (FAGMGGJEEDO.GPBCJIBIFJI != 0)
			{
				GPBCJIBIFJI = FAGMGGJEEDO.GPBCJIBIFJI;
			}
			if (FAGMGGJEEDO.DIFODMKJDCG != BIHBFOLFKDM.PEOMLFKFDKP.SourceSkill)
			{
				DIFODMKJDCG = FAGMGGJEEDO.DIFODMKJDCG;
			}
			if (FAGMGGJEEDO.ACIBPBNJPFD != 0)
			{
				ACIBPBNJPFD = FAGMGGJEEDO.ACIBPBNJPFD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EACLCGJAFJE Clone()
	{
		return new EACLCGJAFJE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (DGLKPNPFLJJ != 0)
		{
			num ^= DGLKPNPFLJJ.GetHashCode();
		}
		if (MCECGOJNAPA != 0)
		{
			num ^= MCECGOJNAPA.GetHashCode();
		}
		if (FAPPEIDIHBH != 0)
		{
			num ^= FAPPEIDIHBH.GetHashCode();
		}
		if (PMFHNCIIDAG != 0)
		{
			num ^= PMFHNCIIDAG.GetHashCode();
		}
		if (GGNKLJDGFJI != 0)
		{
			num ^= GGNKLJDGFJI.GetHashCode();
		}
		if (IDNKGDBHDHK != 0)
		{
			num ^= IDNKGDBHDHK.GetHashCode();
		}
		if (GPBCJIBIFJI != 0)
		{
			num ^= GPBCJIBIFJI.GetHashCode();
		}
		if (DIFODMKJDCG != BIHBFOLFKDM.PEOMLFKFDKP.SourceSkill)
		{
			num ^= DIFODMKJDCG.GetHashCode();
		}
		if (ACIBPBNJPFD != 0)
		{
			num ^= ACIBPBNJPFD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
