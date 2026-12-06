using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DHNPOBCKALI : FNJFJGIKAEC, IMessage<DHNPOBCKALI>, IMessage, IEquatable<DHNPOBCKALI>, IDeepCloneable<DHNPOBCKALI>, OCKHJIPBLAO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct LHGDOCDGFCG
	{
		public int idx;

		public string[] arguments;
	}

	private static readonly MessageParser<DHNPOBCKALI> MMNJJHHIGGP = new MessageParser<DHNPOBCKALI>(() => new DHNPOBCKALI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KOECJIJAEKJ = 2;

	private uint NJGADIGOLMM;

	public const int IJEHFAPIEEH = 3;

	private uint HMNDLHLPPGA;

	public const int EMIANBEBKPB = 4;

	private JPKBLHJDOAI KJGBIJGMFLB;

	public const int NELPLCOMLPK = 5;

	private uint JLAGGBOEGFF;

	public const int KPKNHBOFNKJ = 6;

	private string ICBMAKDANBF = "";

	public const int IPBLOIHKCME = 7;

	private uint OJGIDGHFHHA;

	[CompilerGenerated]
	private int JEBOLGKONBE__BackingField;

	[CompilerGenerated]
	private bool HDBELGMAGGM__BackingField;

	public LLOGLBJIMOA HBGAEJJJOLO;

	[DebuggerNonUserCode]
	public static MessageParser<DHNPOBCKALI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleSkillAiReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

	[DebuggerNonUserCode]
	public uint OHPDLAHCJOC
	{
		get
		{
			return NJGADIGOLMM;
		}
		set
		{
			NJGADIGOLMM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EDMLKLAIHBN
	{
		get
		{
			return HMNDLHLPPGA;
		}
		set
		{
			HMNDLHLPPGA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HKEDGKKJJJN
	{
		get
		{
			return KJGBIJGMFLB;
		}
		set
		{
			KJGBIJGMFLB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JHNAHPDKAGK
	{
		get
		{
			return JLAGGBOEGFF;
		}
		set
		{
			JLAGGBOEGFF = value;
		}
	}

	[DebuggerNonUserCode]
	public string JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint NFDMCGOJDOE
	{
		get
		{
			return OJGIDGHFHHA;
		}
		set
		{
			OJGIDGHFHHA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint HHGHHPFJCGJ => OHPDLAHCJOC;

	public uint EPMDHMPOLAN => EDMLKLAIHBN;

	public JPKBLHJDOAI MBCAPBIBGGG => HKEDGKKJJJN;

	public uint JIJNMMNECHP => JHNAHPDKAGK;

	public string FJOHFBDLKDH => JJJJFNFNCAI;

	public uint AJPHGLNLHEO => NFDMCGOJDOE;

	public int IHAAMANEKNM
	{
		[CompilerGenerated]
		get
		{
			return JEBOLGKONBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JEBOLGKONBE__BackingField = value;
		}
	}

	public bool MOKPONPGBCE
	{
		[CompilerGenerated]
		get
		{
			return HDBELGMAGGM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDBELGMAGGM__BackingField = value;
		}
	}

	public static string GGJEMGOCFIM => "[Battle_Skill_Ai.xlsx  sheet:skill_ai]";

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OHPDLAHCJOC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EDMLKLAIHBN = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (KJGBIJGMFLB == null)
				{
					KJGBIJGMFLB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(KJGBIJGMFLB);
				break;
			case 40u:
				JHNAHPDKAGK = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadString();
				break;
			case 56u:
				NFDMCGOJDOE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[CompilerGenerated]
	internal static string IJOMHDJDMOC(ref LHGDOCDGFCG P_0)
	{
		if (P_0.idx < P_0.arguments.Length)
		{
			return P_0.arguments[P_0.idx++];
		}
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DHNPOBCKALI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DHNPOBCKALI);
	}

	public void Init()
	{
		if (string.IsNullOrEmpty(JJJJFNFNCAI))
		{
			return;
		}
		string[] array = JJJJFNFNCAI.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		if (array.Length < 2)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"{GGJEMGOCFIM} id:{BJHIGAPDGBP} Arg配置错误,参数小于2个");
			return;
		}
		if (int.TryParse(array[0], out var result))
		{
			IHAAMANEKNM = result;
		}
		if (!string.IsNullOrEmpty(array[1]))
		{
			DKBNKODDEBK(array[1].Split(FOLNGIKNDAM.DLOCGCPIOLD));
		}
		if (array.Length > 2 && int.TryParse(array[2], out var result2))
		{
			MOKPONPGBCE = result2 != 0;
		}
	}

	[DebuggerNonUserCode]
	public DHNPOBCKALI Clone()
	{
		return new DHNPOBCKALI(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OHPDLAHCJOC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OHPDLAHCJOC);
		}
		if (EDMLKLAIHBN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EDMLKLAIHBN);
		}
		if (KJGBIJGMFLB != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(HKEDGKKJJJN);
		}
		if (JHNAHPDKAGK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JHNAHPDKAGK);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(JJJJFNFNCAI);
		}
		if (NFDMCGOJDOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(NFDMCGOJDOE);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OHPDLAHCJOC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHPDLAHCJOC);
		}
		if (EDMLKLAIHBN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EDMLKLAIHBN);
		}
		if (KJGBIJGMFLB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HKEDGKKJJJN);
		}
		if (JHNAHPDKAGK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHNAHPDKAGK);
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JJJJFNFNCAI);
		}
		if (NFDMCGOJDOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NFDMCGOJDOE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DHNPOBCKALI FAGMGGJEEDO)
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
		if (OHPDLAHCJOC != FAGMGGJEEDO.OHPDLAHCJOC)
		{
			return false;
		}
		if (EDMLKLAIHBN != FAGMGGJEEDO.EDMLKLAIHBN)
		{
			return false;
		}
		if (!object.Equals(HKEDGKKJJJN, FAGMGGJEEDO.HKEDGKKJJJN))
		{
			return false;
		}
		if (JHNAHPDKAGK != FAGMGGJEEDO.JHNAHPDKAGK)
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
		{
			return false;
		}
		if (NFDMCGOJDOE != FAGMGGJEEDO.NFDMCGOJDOE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public DHNPOBCKALI(DHNPOBCKALI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NJGADIGOLMM = FAGMGGJEEDO.NJGADIGOLMM;
		HMNDLHLPPGA = FAGMGGJEEDO.HMNDLHLPPGA;
		HKEDGKKJJJN = ((FAGMGGJEEDO.KJGBIJGMFLB != null) ? FAGMGGJEEDO.HKEDGKKJJJN.Clone() : null);
		JLAGGBOEGFF = FAGMGGJEEDO.JLAGGBOEGFF;
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
		OJGIDGHFHHA = FAGMGGJEEDO.OJGIDGHFHHA;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DHNPOBCKALI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.OHPDLAHCJOC != 0)
		{
			OHPDLAHCJOC = FAGMGGJEEDO.OHPDLAHCJOC;
		}
		if (FAGMGGJEEDO.EDMLKLAIHBN != 0)
		{
			EDMLKLAIHBN = FAGMGGJEEDO.EDMLKLAIHBN;
		}
		if (FAGMGGJEEDO.KJGBIJGMFLB != null)
		{
			if (KJGBIJGMFLB == null)
			{
				KJGBIJGMFLB = new JPKBLHJDOAI();
			}
			HKEDGKKJJJN.MergeFrom(FAGMGGJEEDO.HKEDGKKJJJN);
		}
		if (FAGMGGJEEDO.JHNAHPDKAGK != 0)
		{
			JHNAHPDKAGK = FAGMGGJEEDO.JHNAHPDKAGK;
		}
		if (FAGMGGJEEDO.JJJJFNFNCAI.Length != 0)
		{
			JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
		}
		if (FAGMGGJEEDO.NFDMCGOJDOE != 0)
		{
			NFDMCGOJDOE = FAGMGGJEEDO.NFDMCGOJDOE;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OHPDLAHCJOC != 0)
		{
			num ^= OHPDLAHCJOC.GetHashCode();
		}
		if (EDMLKLAIHBN != 0)
		{
			num ^= EDMLKLAIHBN.GetHashCode();
		}
		if (KJGBIJGMFLB != null)
		{
			num ^= HKEDGKKJJJN.GetHashCode();
		}
		if (JHNAHPDKAGK != 0)
		{
			num ^= JHNAHPDKAGK.GetHashCode();
		}
		if (JJJJFNFNCAI.Length != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		if (NFDMCGOJDOE != 0)
		{
			num ^= NFDMCGOJDOE.GetHashCode();
		}
		return num;
	}

	private void DKBNKODDEBK(string[] BAGHMHCNPFB)
	{
		LHGDOCDGFCG lHGDOCDGFCG = default;
		lHGDOCDGFCG.arguments = BAGHMHCNPFB;
		lHGDOCDGFCG.idx = 0;
		switch (IHAAMANEKNM)
		{
		case 1:
		{
			EPINLINLKAB ePINLINLKAB = default;
			string text = IJOMHDJDMOC(ref lHGDOCDGFCG).Trim();
			if (Enum.TryParse<DevelopProperty>(text, ignoreCase: true, out var result2))
			{
				ePINLINLKAB.BGKPJEDGPHK = (int)result2;
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC($"{GGJEMGOCFIM} id:{GetID()} 参数解析失败: {text} 无法解析为 属性名, 请检查拼写");
			}
			string text2 = IJOMHDJDMOC(ref lHGDOCDGFCG).Trim();
			if (Enum.TryParse<DevelopProperty>(text2, ignoreCase: true, out var result3))
			{
				ePINLINLKAB.KKMKFNEFHPK = (int)result3;
			}
			else
			{
				NKPCJIMOOLG.HCACLDKOOCC($"{GGJEMGOCFIM} id:{GetID()} 参数解析失败: {text2} 无法解析为 属性名, 请检查拼写");
			}
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result4))
			{
				ePINLINLKAB.GANGKMBMCBA = result4 != 0;
			}
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result5))
			{
				ePINLINLKAB.MHLMAMDLDGO = result5 != 0;
			}
			HBGAEJJJOLO = ePINLINLKAB;
			break;
		}
		case 2:
		{
			PJDMDIGELBP pJDMDIGELBP = default;
			ulong.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out pJDMDIGELBP.NFFKJPBFJEF);
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result6))
			{
				pJDMDIGELBP.AOPLGLFGGIA = result6 != 0;
			}
			int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out pJDMDIGELBP.NOCFCDPFKMN);
			int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out pJDMDIGELBP.AOILAFNNPMO);
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result7))
			{
				pJDMDIGELBP.GANGKMBMCBA = result7 != 0;
			}
			HBGAEJJJOLO = pJDMDIGELBP;
			break;
		}
		case 3:
		{
			KOEOHDEJKKK kOEOHDEJKKK = default;
			uint.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out kOEOHDEJKKK.EFGPFIDHMIO);
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result10))
			{
				kOEOHDEJKKK.ICCKPNKGKMJ = result10 != 0;
			}
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result11))
			{
				kOEOHDEJKKK.GANGKMBMCBA = result11 != 0;
			}
			HBGAEJJJOLO = kOEOHDEJKKK;
			break;
		}
		case 4:
		{
			IGCNLBGLDKE iGCNLBGLDKE = default;
			int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out iGCNLBGLDKE.ECFMGKKFGDM);
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result8))
			{
				iGCNLBGLDKE.GANGKMBMCBA = result8 != 0;
			}
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result9))
			{
				iGCNLBGLDKE.PLBOMGLCENC = result9 != 0;
			}
			HBGAEJJJOLO = iGCNLBGLDKE;
			break;
		}
		case 5:
		{
			FJHKKIKDGPC fJHKKIKDGPC = default;
			int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out fJHKKIKDGPC.BGNGHDPGLFL);
			if (int.TryParse(IJOMHDJDMOC(ref lHGDOCDGFCG), out var result))
			{
				fJHKKIKDGPC.GANGKMBMCBA = result != 0;
			}
			HBGAEJJJOLO = fJHKKIKDGPC;
			break;
		}
		default:
			NKPCJIMOOLG.HCACLDKOOCC($"{GGJEMGOCFIM} 未知的类型, id:{GetID()} 请查看字段args:{JJJJFNFNCAI}");
			break;
		}
	}
}
