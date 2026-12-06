using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class CIMLEMMOIHL : FNJFJGIKAEC, IMessage<CIMLEMMOIHL>, IMessage, IEquatable<CIMLEMMOIHL>, IDeepCloneable<CIMLEMMOIHL>, OCKHJIPBLAO
{
	[Flags]
	public enum FLEIBCHDPKI
	{
		[Description("全局施法者")]
		GlobalCaster = 1,
		[Description("队友")]
		Ally = 2,
		[Description("召唤物队友")]
		SummonAlly = 4,
		[Description("敌人")]
		Enemy = 8,
		[Description("召唤物敌人")]
		SummonEnemy = 0x10,
		[Description("关卡队友")]
		StageAlly = 0x20
	}

	public enum IOJEOGLGFBB
	{
		Unknown,
		[Description("获得能量达到能量条件，有只")]
		EnergyReached,
		[Description("大回合开始")]
		MajorRoundStart,
		[Description("大回合结束")]
		MajorRoundEnd,
		[Description("所在阵营回合开始")]
		FactionRoundStart,
		[Description("所在阵营回合结束")]
		FactionRoundEnd,
		[Description("达到能量条件后,中间跳过的也要触发")]
		ThroughPass
	}

	public enum LNCJDKIIIAL
	{
		[Description("先扣")]
		First,
		[Description("后扣")]
		Last
	}

	public class CBIAPEKFEME
	{
		public int KKGEHCPMFDC;

		public int[] FACHJEKJKJB;

		public void LPGHBBNLIFA(string FCMKJABEDAA)
		{
			string[] array = FCMKJABEDAA.DJBJBDBOEHC(FOLNGIKNDAM.BBGAPLBKDPF);
			if (array.Length > 1)
			{
				KKGEHCPMFDC = OGMHDLJIGCH.PDLDPGJKMDJ.MEKONCAOKFG(array[0].BBIDCLOJABF());
				FACHJEKJKJB = array[1].MNPKAMFPDKC(FOLNGIKNDAM.DLOCGCPIOLD);
			}
		}
	}

	public class KNKIAOMBOFC
	{
		public int GILDJGNCGDG;

		public int APDEAGJFCDI;

		public int KKGEHCPMFDC;

		public int DKHBOGAMFFE;

		public List<int> MNLOBDNHMLN = new List<int>();

		public int JINKPHMFNAN;

		public int JGJLNHNDGPO;
	}

	private static readonly MessageParser<CIMLEMMOIHL> MMNJJHHIGGP = new MessageParser<CIMLEMMOIHL>(() => new CIMLEMMOIHL());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJOMIBPKOFL = 2;

	private int JOAJBBGPOIA;

	public const int NHHODFNMDPI = 3;

	private string MOGOBOFNLAN = "";

	public const int CLJFGLOCKFE = 4;

	private string JKKPHAEMIDL = "";

	public const int GCDPNIAGFDI = 5;

	private string OFPHJABODPE = "";

	public const int OEJAONHBMAH = 6;

	private string BNKGIGMJMBH = "";

	public const int NKLECOHPCJK = 7;

	private string CADFMGNOMOG = "";

	public const int ONICCPHIKDB = 8;

	private string DIEGJPHFEHA = "";

	public const int JGDBPEDNCKJ = 9;

	private string OKIJAGAGMHF = "";

	public const int EMMLKCHMCCO = 10;

	private string FJOGJGODAFJ = "";

	public const int BODGNEFGALE = 11;

	private string DEBHCAPEHGH = "";

	public const int EFJHGLFBMMH = 12;

	private string DGKIMKOAJIE = "";

	public const int GAAKFJPKCBJ = 13;

	private string PHPDNFBOMLN = "";

	public const int AOKBLKPAHIA = 14;

	private string EPMCCBKAHEJ = "";

	public const int PEFBPIMLBPK = 15;

	private string DHOKHPDNOGA = "";

	[CompilerGenerated]
	private int[] GGNJKMMLEKI__BackingField;

	[CompilerGenerated]
	private CBIAPEKFEME[] MKAGDMNJNLE__BackingField;

	[CompilerGenerated]
	private KNKIAOMBOFC[] NBABJIGOHHO__BackingField;

	[DebuggerNonUserCode]
	public static MessageParser<CIMLEMMOIHL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleEnergyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NDGHAMHLKON
	{
		get
		{
			return JOAJBBGPOIA;
		}
		set
		{
			JOAJBBGPOIA = value;
		}
	}

	[DebuggerNonUserCode]
	public string KNNLEEGHJAI
	{
		get
		{
			return MOGOBOFNLAN;
		}
		set
		{
			MOGOBOFNLAN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ILBBMHBECGI
	{
		get
		{
			return JKKPHAEMIDL;
		}
		set
		{
			JKKPHAEMIDL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BCOCAKLHABK
	{
		get
		{
			return OFPHJABODPE;
		}
		set
		{
			OFPHJABODPE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MAOOAHIPNAK
	{
		get
		{
			return BNKGIGMJMBH;
		}
		set
		{
			BNKGIGMJMBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CGAJHDMPFAB
	{
		get
		{
			return CADFMGNOMOG;
		}
		set
		{
			CADFMGNOMOG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LNIMLFHLPMN
	{
		get
		{
			return DIEGJPHFEHA;
		}
		set
		{
			DIEGJPHFEHA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string CJBILABEILB
	{
		get
		{
			return OKIJAGAGMHF;
		}
		set
		{
			OKIJAGAGMHF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string LILPAONBNFH
	{
		get
		{
			return FJOGJGODAFJ;
		}
		set
		{
			FJOGJGODAFJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string IPJGEMPJICC
	{
		get
		{
			return DEBHCAPEHGH;
		}
		set
		{
			DEBHCAPEHGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string HLFLMNDIIFD
	{
		get
		{
			return DGKIMKOAJIE;
		}
		set
		{
			DGKIMKOAJIE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NJLNFDGJGOJ
	{
		get
		{
			return PHPDNFBOMLN;
		}
		set
		{
			PHPDNFBOMLN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GJBOGCHCBFE
	{
		get
		{
			return EPMCCBKAHEJ;
		}
		set
		{
			EPMCCBKAHEJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GDNBILFMMNF
	{
		get
		{
			return DHOKHPDNOGA;
		}
		set
		{
			DHOKHPDNOGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int HGHJBNKIHBD => NDGHAMHLKON;

	public string AKPDMDMOEBL => KNNLEEGHJAI;

	public string KCKIAJDCBPA => ILBBMHBECGI;

	public string DHFDLIIJLKP => BCOCAKLHABK;

	public string KIJAHEMHLMK => MAOOAHIPNAK;

	public string CNIHOGFHDON => CGAJHDMPFAB;

	public string PCNGLCPKIPI => LNIMLFHLPMN;

	public string FBHBDOBFKJD => CJBILABEILB;

	public string AAJKFPIHOLH => LILPAONBNFH;

	public string JMDKKAMADDJ => IPJGEMPJICC;

	public string NLLJJFDDAAH => HLFLMNDIIFD;

	public string LJCKGCJMCOD => NJLNFDGJGOJ;

	public string NGECABJHALA => GJBOGCHCBFE;

	public string JGLDFNJGGBL => GDNBILFMMNF;

	public int[] KPOLEAOAAAA
	{
		[CompilerGenerated]
		get
		{
			return GGNJKMMLEKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGNJKMMLEKI__BackingField = value;
		}
	}

	public CBIAPEKFEME[] EMALMDIOCAB
	{
		[CompilerGenerated]
		get
		{
			return MKAGDMNJNLE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKAGDMNJNLE__BackingField = value;
		}
	}

	public KNKIAOMBOFC[] GFHOKPCEKOC
	{
		[CompilerGenerated]
		get
		{
			return NBABJIGOHHO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NBABJIGOHHO__BackingField = value;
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
		if (NDGHAMHLKON != 0)
		{
			num ^= NDGHAMHLKON.GetHashCode();
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			num ^= KNNLEEGHJAI.GetHashCode();
		}
		if (ILBBMHBECGI.Length != 0)
		{
			num ^= ILBBMHBECGI.GetHashCode();
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num ^= BCOCAKLHABK.GetHashCode();
		}
		if (MAOOAHIPNAK.Length != 0)
		{
			num ^= MAOOAHIPNAK.GetHashCode();
		}
		if (CGAJHDMPFAB.Length != 0)
		{
			num ^= CGAJHDMPFAB.GetHashCode();
		}
		if (LNIMLFHLPMN.Length != 0)
		{
			num ^= LNIMLFHLPMN.GetHashCode();
		}
		if (CJBILABEILB.Length != 0)
		{
			num ^= CJBILABEILB.GetHashCode();
		}
		if (LILPAONBNFH.Length != 0)
		{
			num ^= LILPAONBNFH.GetHashCode();
		}
		if (IPJGEMPJICC.Length != 0)
		{
			num ^= IPJGEMPJICC.GetHashCode();
		}
		if (HLFLMNDIIFD.Length != 0)
		{
			num ^= HLFLMNDIIFD.GetHashCode();
		}
		if (NJLNFDGJGOJ.Length != 0)
		{
			num ^= NJLNFDGJGOJ.GetHashCode();
		}
		if (GJBOGCHCBFE.Length != 0)
		{
			num ^= GJBOGCHCBFE.GetHashCode();
		}
		if (GDNBILFMMNF.Length != 0)
		{
			num ^= GDNBILFMMNF.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIMLEMMOIHL);
	}

	[DebuggerNonUserCode]
	public CIMLEMMOIHL(CIMLEMMOIHL FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JOAJBBGPOIA = FAGMGGJEEDO.JOAJBBGPOIA;
		MOGOBOFNLAN = FAGMGGJEEDO.MOGOBOFNLAN;
		JKKPHAEMIDL = FAGMGGJEEDO.JKKPHAEMIDL;
		OFPHJABODPE = FAGMGGJEEDO.OFPHJABODPE;
		BNKGIGMJMBH = FAGMGGJEEDO.BNKGIGMJMBH;
		CADFMGNOMOG = FAGMGGJEEDO.CADFMGNOMOG;
		DIEGJPHFEHA = FAGMGGJEEDO.DIEGJPHFEHA;
		OKIJAGAGMHF = FAGMGGJEEDO.OKIJAGAGMHF;
		FJOGJGODAFJ = FAGMGGJEEDO.FJOGJGODAFJ;
		DEBHCAPEHGH = FAGMGGJEEDO.DEBHCAPEHGH;
		DGKIMKOAJIE = FAGMGGJEEDO.DGKIMKOAJIE;
		PHPDNFBOMLN = FAGMGGJEEDO.PHPDNFBOMLN;
		EPMCCBKAHEJ = FAGMGGJEEDO.EPMCCBKAHEJ;
		DHOKHPDNOGA = FAGMGGJEEDO.DHOKHPDNOGA;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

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
				NDGHAMHLKON = NJLELAOLJLP.ReadInt32();
				break;
			case 26u:
				KNNLEEGHJAI = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				ILBBMHBECGI = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				BCOCAKLHABK = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				MAOOAHIPNAK = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				CGAJHDMPFAB = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				LNIMLFHLPMN = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				CJBILABEILB = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				LILPAONBNFH = NJLELAOLJLP.ReadString();
				break;
			case 90u:
				IPJGEMPJICC = NJLELAOLJLP.ReadString();
				break;
			case 98u:
				HLFLMNDIIFD = NJLELAOLJLP.ReadString();
				break;
			case 106u:
				NJLNFDGJGOJ = NJLELAOLJLP.ReadString();
				break;
			case 114u:
				GJBOGCHCBFE = NJLELAOLJLP.ReadString();
				break;
			case 122u:
				GDNBILFMMNF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NDGHAMHLKON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NDGHAMHLKON);
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KNNLEEGHJAI);
		}
		if (ILBBMHBECGI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(ILBBMHBECGI);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BCOCAKLHABK);
		}
		if (MAOOAHIPNAK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MAOOAHIPNAK);
		}
		if (CGAJHDMPFAB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(CGAJHDMPFAB);
		}
		if (LNIMLFHLPMN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(LNIMLFHLPMN);
		}
		if (CJBILABEILB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(CJBILABEILB);
		}
		if (LILPAONBNFH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteString(LILPAONBNFH);
		}
		if (IPJGEMPJICC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteString(IPJGEMPJICC);
		}
		if (HLFLMNDIIFD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteString(HLFLMNDIIFD);
		}
		if (NJLNFDGJGOJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(NJLNFDGJGOJ);
		}
		if (GJBOGCHCBFE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteString(GJBOGCHCBFE);
		}
		if (GDNBILFMMNF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(122);
			PIDKCNDGKEF.WriteString(GDNBILFMMNF);
		}
	}

	private void DIGBHCBAFKE()
	{
		KPOLEAOAAAA = KNNLEEGHJAI.MNPKAMFPDKC(FOLNGIKNDAM.BMJKGGMKMKC);
		string[] array = ILBBMHBECGI.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
		EMALMDIOCAB = new CBIAPEKFEME[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			EMALMDIOCAB[i] = new CBIAPEKFEME();
			EMALMDIOCAB[i].LPGHBBNLIFA(array[i]);
		}
	}

	[DebuggerNonUserCode]
	public CIMLEMMOIHL Clone()
	{
		return new CIMLEMMOIHL(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CIMLEMMOIHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NDGHAMHLKON != 0)
			{
				NDGHAMHLKON = FAGMGGJEEDO.NDGHAMHLKON;
			}
			if (FAGMGGJEEDO.KNNLEEGHJAI.Length != 0)
			{
				KNNLEEGHJAI = FAGMGGJEEDO.KNNLEEGHJAI;
			}
			if (FAGMGGJEEDO.ILBBMHBECGI.Length != 0)
			{
				ILBBMHBECGI = FAGMGGJEEDO.ILBBMHBECGI;
			}
			if (FAGMGGJEEDO.BCOCAKLHABK.Length != 0)
			{
				BCOCAKLHABK = FAGMGGJEEDO.BCOCAKLHABK;
			}
			if (FAGMGGJEEDO.MAOOAHIPNAK.Length != 0)
			{
				MAOOAHIPNAK = FAGMGGJEEDO.MAOOAHIPNAK;
			}
			if (FAGMGGJEEDO.CGAJHDMPFAB.Length != 0)
			{
				CGAJHDMPFAB = FAGMGGJEEDO.CGAJHDMPFAB;
			}
			if (FAGMGGJEEDO.LNIMLFHLPMN.Length != 0)
			{
				LNIMLFHLPMN = FAGMGGJEEDO.LNIMLFHLPMN;
			}
			if (FAGMGGJEEDO.CJBILABEILB.Length != 0)
			{
				CJBILABEILB = FAGMGGJEEDO.CJBILABEILB;
			}
			if (FAGMGGJEEDO.LILPAONBNFH.Length != 0)
			{
				LILPAONBNFH = FAGMGGJEEDO.LILPAONBNFH;
			}
			if (FAGMGGJEEDO.IPJGEMPJICC.Length != 0)
			{
				IPJGEMPJICC = FAGMGGJEEDO.IPJGEMPJICC;
			}
			if (FAGMGGJEEDO.HLFLMNDIIFD.Length != 0)
			{
				HLFLMNDIIFD = FAGMGGJEEDO.HLFLMNDIIFD;
			}
			if (FAGMGGJEEDO.NJLNFDGJGOJ.Length != 0)
			{
				NJLNFDGJGOJ = FAGMGGJEEDO.NJLNFDGJGOJ;
			}
			if (FAGMGGJEEDO.GJBOGCHCBFE.Length != 0)
			{
				GJBOGCHCBFE = FAGMGGJEEDO.GJBOGCHCBFE;
			}
			if (FAGMGGJEEDO.GDNBILFMMNF.Length != 0)
			{
				GDNBILFMMNF = FAGMGGJEEDO.GDNBILFMMNF;
			}
		}
	}

	public void Init()
	{
		if (!string.IsNullOrEmpty(KNNLEEGHJAI) && !string.IsNullOrEmpty(CGAJHDMPFAB))
		{
			throw new Exception($"表格配置：BattleEnergyData id = {IHCHOJFOAAJ} 中 Layers 和 TriggerInterval 字段不应同时有值。请检查配置。");
		}
		if (!string.IsNullOrEmpty(KNNLEEGHJAI))
		{
			DIGBHCBAFKE();
		}
		if (!string.IsNullOrEmpty(CGAJHDMPFAB))
		{
			MMBPLOAOGBB();
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(CIMLEMMOIHL FAGMGGJEEDO)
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
		if (NDGHAMHLKON != FAGMGGJEEDO.NDGHAMHLKON)
		{
			return false;
		}
		if (KNNLEEGHJAI != FAGMGGJEEDO.KNNLEEGHJAI)
		{
			return false;
		}
		if (ILBBMHBECGI != FAGMGGJEEDO.ILBBMHBECGI)
		{
			return false;
		}
		if (BCOCAKLHABK != FAGMGGJEEDO.BCOCAKLHABK)
		{
			return false;
		}
		if (MAOOAHIPNAK != FAGMGGJEEDO.MAOOAHIPNAK)
		{
			return false;
		}
		if (CGAJHDMPFAB != FAGMGGJEEDO.CGAJHDMPFAB)
		{
			return false;
		}
		if (LNIMLFHLPMN != FAGMGGJEEDO.LNIMLFHLPMN)
		{
			return false;
		}
		if (CJBILABEILB != FAGMGGJEEDO.CJBILABEILB)
		{
			return false;
		}
		if (LILPAONBNFH != FAGMGGJEEDO.LILPAONBNFH)
		{
			return false;
		}
		if (IPJGEMPJICC != FAGMGGJEEDO.IPJGEMPJICC)
		{
			return false;
		}
		if (HLFLMNDIIFD != FAGMGGJEEDO.HLFLMNDIIFD)
		{
			return false;
		}
		if (NJLNFDGJGOJ != FAGMGGJEEDO.NJLNFDGJGOJ)
		{
			return false;
		}
		if (GJBOGCHCBFE != FAGMGGJEEDO.GJBOGCHCBFE)
		{
			return false;
		}
		if (GDNBILFMMNF != FAGMGGJEEDO.GDNBILFMMNF)
		{
			return false;
		}
		return true;
	}

	private void MMBPLOAOGBB()
	{
		int[] array = CGAJHDMPFAB.MNPKAMFPDKC(FOLNGIKNDAM.BMJKGGMKMKC);
		int num = array.Length;
		int[] array2 = LNIMLFHLPMN.MNPKAMFPDKC(FOLNGIKNDAM.BMJKGGMKMKC);
		int[] array3 = CJBILABEILB.MNPKAMFPDKC(FOLNGIKNDAM.BMJKGGMKMKC);
		int[] array4 = LILPAONBNFH.MNPKAMFPDKC(FOLNGIKNDAM.BMJKGGMKMKC);
		string[] array5 = IPJGEMPJICC.DJBJBDBOEHC(FOLNGIKNDAM.BMJKGGMKMKC);
		int[] array6 = HLFLMNDIIFD.MNPKAMFPDKC(FOLNGIKNDAM.BMJKGGMKMKC);
		int[] array7 = NJLNFDGJGOJ.MNPKAMFPDKC(FOLNGIKNDAM.BMJKGGMKMKC);
		if (num != array2.Length || num != array3.Length || num != array4.Length || num != array5.Length || num != array6.Length || num != array7.Length)
		{
			throw new Exception($"表格配置：BattleEnergyData id = {IHCHOJFOAAJ} 中 TriggerInterval、TriggerOpportunity、TriggerTarget、TriggerSkill、TriggerBuff、TriggerCost 和 TriggerCostPriority 字段长度不一致。请检查配置。");
		}
		GFHOKPCEKOC = new KNKIAOMBOFC[num];
		for (int i = 0; i < num; i++)
		{
			GFHOKPCEKOC[i] = new KNKIAOMBOFC
			{
				GILDJGNCGDG = array[i],
				APDEAGJFCDI = array2[i],
				KKGEHCPMFDC = array3[i],
				DKHBOGAMFFE = array4[i],
				JINKPHMFNAN = array6[i],
				JGJLNHNDGPO = array7[i]
			};
			GFHOKPCEKOC[i].MNLOBDNHMLN.AddRange(array5[i].MNPKAMFPDKC(FOLNGIKNDAM.GLJPJKMCGDD));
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
		if (NDGHAMHLKON != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NDGHAMHLKON);
		}
		if (KNNLEEGHJAI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KNNLEEGHJAI);
		}
		if (ILBBMHBECGI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ILBBMHBECGI);
		}
		if (BCOCAKLHABK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BCOCAKLHABK);
		}
		if (MAOOAHIPNAK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MAOOAHIPNAK);
		}
		if (CGAJHDMPFAB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGAJHDMPFAB);
		}
		if (LNIMLFHLPMN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LNIMLFHLPMN);
		}
		if (CJBILABEILB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CJBILABEILB);
		}
		if (LILPAONBNFH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LILPAONBNFH);
		}
		if (IPJGEMPJICC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IPJGEMPJICC);
		}
		if (HLFLMNDIIFD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HLFLMNDIIFD);
		}
		if (NJLNFDGJGOJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NJLNFDGJGOJ);
		}
		if (GJBOGCHCBFE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GJBOGCHCBFE);
		}
		if (GDNBILFMMNF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GDNBILFMMNF);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public CIMLEMMOIHL()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
