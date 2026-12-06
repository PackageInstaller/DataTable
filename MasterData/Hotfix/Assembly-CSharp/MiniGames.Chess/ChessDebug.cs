using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;

namespace MiniGames.Chess;

public class ChessDebug : MonoBehaviour
{
	public uint chapterId = 101111u;

	public uint stageId = 101001u;

	public static ChessDebug ins;

	public double knockUpV0;

	public double knockUpT;

	public int knockBackDist;

	public float knockBackTime;

	public int knockBackEnemyIndex;

	public uint charaMoveToTileKey;

	public int DashEnemyIndex;

	[Range(1f, 2f)]
	public uint SkillType;

	[Range(0f, 5f)]
	public uint Func1Level;

	[Range(0f, 5f)]
	public uint Func2Level;

	[Range(0f, 1f)]
	public uint ExclusiveLevel;

	[Range(0f, 5f)]
	public uint AttributeLevel;

	public List<uint> DebugFunctionIds = new List<uint>();

	public List<uint> DebugAliveIds = new List<uint>();

	public List<string> AddonCardList = new List<string>();

	public uint InitGunId1;

	public uint InitGunId2;

	public uint InitGunId3;

	public uint CoinAddon;

	public static bool DBGPrintAttr;

	public static bool DBGPrintBuff;

	public static bool DBGPrintResult;

	public static bool DBGPrintBullet;

	public static bool DBGPrintCalculate;

	public bool OHALDBJOACA
	{
		get
		{
			return Singleton<CCIBFPNNJGO>.Instance.OHALDBJOACA;
		}
		set
		{
			Singleton<CCIBFPNNJGO>.Instance.OHALDBJOACA = value;
		}
	}

	public bool BJKAKCCOLCG
	{
		get
		{
			return Singleton<CCIBFPNNJGO>.Instance.BJKAKCCOLCG;
		}
		set
		{
			Singleton<CCIBFPNNJGO>.Instance.BJKAKCCOLCG = value;
		}
	}

	public int BOEJKPDMCBH
	{
		get
		{
			return Singleton<CCIBFPNNJGO>.Instance.BONBECKBIDB;
		}
		set
		{
			Singleton<CCIBFPNNJGO>.Instance.BONBECKBIDB = value;
		}
	}

	public int BDDJADCLDLH
	{
		get
		{
			return Singleton<CCIBFPNNJGO>.Instance.DDPLLNAMPOL;
		}
		set
		{
			Singleton<CCIBFPNNJGO>.Instance.DDPLLNAMPOL = value;
		}
	}

	private bool LDAPPHDFBCP
	{
		get
		{
			return DBGPrintAttr;
		}
		set
		{
			DBGPrintAttr = value;
		}
	}

	private bool OOCJFFGJCAH
	{
		get
		{
			return DBGPrintBuff;
		}
		set
		{
			DBGPrintBuff = value;
		}
	}

	private bool KBIEBKOJDPN
	{
		get
		{
			return DBGPrintResult;
		}
		set
		{
			DBGPrintResult = value;
		}
	}

	private bool GPBFNNKHIBC
	{
		get
		{
			return DBGPrintBullet;
		}
		set
		{
			DBGPrintBullet = value;
		}
	}

	private bool DGCFDFMKIAO
	{
		get
		{
			return DBGPrintCalculate;
		}
		set
		{
			DBGPrintCalculate = value;
		}
	}

	public void HIPFMPNDFPJ()
	{
	}

	public void NHLLGNICDAD()
	{
		Singleton<IKLGPGLPCHM>.Instance.EEJKACFGJNK(Singleton<IKLGPGLPCHM>.Instance.CPNDFIDKOMJ + CoinAddon);
		string text = $"Add Coin by {CoinAddon}, currently: {Singleton<IKLGPGLPCHM>.Instance.CPNDFIDKOMJ}";
		PDOCNHDPILG.DBMKKEFBMDF(text);
		LoggerHelper.Info("[ChessGM] " + text);
	}

	public void PMOAECCJACI()
	{
		Singleton<FBMILMFLJFI>.Instance.JMKPLJPJOLJ(chapterId, CDCIGEKOOIN: true);
	}

	public void DGNHGCCOJID()
	{
		foreach (PMOKMIMLEBF item in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			float num = item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.LockHp) ?? 0f;
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.LockHp, 1f - num);
		}
	}

	public void LIHDNGCFBFK()
	{
		int cMIJCFHPPEM = BOEJKPDMCBH;
		uint num = KGFOOPAKKGL(BOEJKPDMCBH);
		List<uint> list = new List<uint> { 2997u, 2998u, 2999u };
		LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num, ignoreEmpty: true);
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			if (item.IMMJDDPMPDO == num || list.Contains(item.IMMJDDPMPDO))
			{
				item.HOJOIHKJBIN(cMIJCFHPPEM);
				break;
			}
		}
		int num2 = BDDJADCLDLH;
		uint num3 = KGFOOPAKKGL(BDDJADCLDLH);
		LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num2, ignoreEmpty: true);
		foreach (PMOKMIMLEBF item2 in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			if (item2.IMMJDDPMPDO == num3 || list.Contains(item2.IMMJDDPMPDO))
			{
				item2.HOJOIHKJBIN(num2);
			}
		}
	}

	public void BDEGHNCNHCC(uint IODEHIBODGP, bool HAGLNLAFGNA)
	{
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			if (item.IMMJDDPMPDO == IODEHIBODGP)
			{
				item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Prohibit_Attack, HAGLNLAFGNA ? 1 : 0);
				item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Move_forbid, HAGLNLAFGNA ? 1 : 0);
				item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Skill_forbid, HAGLNLAFGNA ? 1 : 0);
				break;
			}
		}
	}

	public void JPHLHNPBPHG()
	{
		DLPLGNHPJKE.HJKBGIBHMPG();
	}

	public void JOBPECKHDLK()
	{
		_ = BOEJKPDMCBH;
		uint num = KGFOOPAKKGL(BOEJKPDMCBH);
		if (LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num, ignoreEmpty: true) == null)
		{
			return;
		}
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			if (item.IMMJDDPMPDO != num)
			{
				continue;
			}
			foreach (KeyValuePair<uint, uint> item2 in item.HFDJAMHIMAA<JJNADPDEHLG>().ABMEKHAHFNO)
			{
				uint key = item2.Key;
				uint value = item2.Value;
				switch (key % 10)
				{
				case 1u:
					Func1Level = value;
					break;
				case 2u:
					Func2Level = value;
					break;
				case 3u:
					ExclusiveLevel = value;
					break;
				case 4u:
					AttributeLevel = value;
					break;
				}
			}
		}
	}

	public void GGFBEFLNAJF()
	{
		EGAEFMHBKFJ iMJEPJKHLDA = null;
		using (List<EGAEFMHBKFJ>.Enumerator enumerator = Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				iMJEPJKHLDA = enumerator.Current;
			}
		}
		PMOKMIMLEBF iEELGIJIDAL = null;
		int num = 0;
		knockBackEnemyIndex = (knockBackEnemyIndex + 1) % Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH().Count;
		foreach (PMOKMIMLEBF item in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			if (num++ >= knockBackEnemyIndex)
			{
				iEELGIJIDAL = item;
				break;
			}
		}
		Singleton<CCIBFPNNJGO>.Instance.ABFHKOIBPPA(iMJEPJKHLDA, iEELGIJIDAL, knockBackDist, knockBackTime);
	}

	public void GKOHACLENFE()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public void GMCLLBHDDGA()
	{
		Singleton<CCIBFPNNJGO>.Instance.GGMJLNAIFOE = PCEKHDLEJFP.Finish;
		Singleton<CCIBFPNNJGO>.Instance.DNOIKBMDEFH(FBHGKEFNKJO.OnPauseGame, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnStageFinished, null, GEHGNHLMKCG.Success);
	}

	public void KOGABKCCEHK()
	{
		Singleton<IKLGPGLPCHM>.Instance.BPEEPLEKJII();
		foreach (string addonCard in AddonCardList)
		{
			string[] array = addonCard.Split('|');
			if (array.Length != 0)
			{
				uint mCIINMAPGGK = uint.Parse(array[0]);
				ulong result = 0uL;
				if (array.Length > 1)
				{
					ulong.TryParse(array[1], out result);
				}
				Singleton<IKLGPGLPCHM>.Instance.COAPBGAOLCL(mCIINMAPGGK, result);
			}
		}
	}

	public void CKEOGDNKFJJ()
	{
		EGAEFMHBKFJ iMJEPJKHLDA = null;
		using (List<EGAEFMHBKFJ>.Enumerator enumerator = Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				iMJEPJKHLDA = enumerator.Current;
			}
		}
		PMOKMIMLEBF iEELGIJIDAL = null;
		int num = 0;
		DashEnemyIndex = (DashEnemyIndex + 1) % Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH().Count;
		foreach (PMOKMIMLEBF item in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			if (num++ >= DashEnemyIndex)
			{
				iEELGIJIDAL = item;
				break;
			}
		}
		Singleton<CCIBFPNNJGO>.Instance.AGBGPMPPPHH(iMJEPJKHLDA, iEELGIJIDAL, new GPNBDNAILNP
		{
			HIEIONGJBHK = 2f,
			JCIJBMOJOCI = 0u,
			NAOJHDDFNNL = 0,
			LPIPABBGODL = 0u,
			EPNOHDDPCCO = 0
		});
	}

	public void MIMMGIGMBHC()
	{
		_ = BOEJKPDMCBH;
		uint num = KGFOOPAKKGL(BOEJKPDMCBH);
		PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		Singleton<IKLGPGLPCHM>.Instance.BFGKEJIHOAG();
		Singleton<IKLGPGLPCHM>.Instance.DAHCOEKPIMK();
		Singleton<IKLGPGLPCHM>.Instance.CIPNFIHOFFE.TryGetValue(num, out var value);
		value = new AOLFEMLJIDE();
		value.GJJKJBNCPDK = dataById.IHCHOJFOAAJ;
		value.OBPANELPFPI = ((SkillType == 1) ? dataById.JBEBPCALEDD : dataById.GAINDJMAPCO);
		JACLJJCBFKK item = new JACLJJCBFKK(dataById.EABIIIPHOIB, 1u, AENJCKGJCKF.SkillAttack, NHJFIJAMMCJ: true);
		value.EIFBEBIFELO.Add(item);
		JACLJJCBFKK item2 = new JACLJJCBFKK(dataById.JBEBPCALEDD, 1u, AENJCKGJCKF.SkillA, NHJFIJAMMCJ: true);
		value.EIFBEBIFELO.Add(item2);
		JACLJJCBFKK item3 = new JACLJJCBFKK(dataById.GAINDJMAPCO, 1u, AENJCKGJCKF.SkillB, NHJFIJAMMCJ: true);
		value.EIFBEBIFELO.Add(item3);
		foreach (uint item6 in dataById.KNBHFLHNPHF)
		{
			JACLJJCBFKK item4 = new JACLJJCBFKK(item6, 1u, AENJCKGJCKF.PassiveSkill, NHJFIJAMMCJ: true);
			value.EIFBEBIFELO.Add(item4);
		}
		LJBNAAILHEL dataById2 = LKPKEOCIFAI.ABOGJJCGCHP.GetDataById(value.OBPANELPFPI);
		for (int i = 0; i < dataById2.DHCGOHLGEHM.Length; i++)
		{
			NBGFAFICHPM item5 = new NBGFAFICHPM(dataById2.DHCGOHLGEHM[i], 0u, (PBLLDDPJBOL)i);
			value.NPADOJPIPLM.Add(item5);
		}
		Singleton<IKLGPGLPCHM>.Instance.FFGDANFFDON.set_Item(value.GJJKJBNCPDK, value);
		Singleton<IKLGPGLPCHM>.Instance.CIPNFIHOFFE.set_Item(value.GJJKJBNCPDK, value);
		foreach (NBGFAFICHPM item7 in value.NPADOJPIPLM)
		{
			switch (item7.GLPNFCLJLKI)
			{
			case PBLLDDPJBOL.FunctionA:
				item7.CLAODKOENFB = Func1Level;
				break;
			case PBLLDDPJBOL.FunctionB:
				item7.CLAODKOENFB = Func2Level;
				break;
			case PBLLDDPJBOL.ExclusiveFunction:
				item7.CLAODKOENFB = ExclusiveLevel;
				break;
			case PBLLDDPJBOL.AttributeFunction:
				item7.CLAODKOENFB = AttributeLevel;
				break;
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnFunctionLevelUp, null, null);
	}

	public void AKLBOCFHLEL()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("***开始打印 卡牌伤害技能系数加成***");
		foreach (KeyValuePair<uint, Dictionary<uint, double>> item in Singleton<IKLGPGLPCHM>.Instance.GOABJFLLEIC)
		{
			uint key = item.Key;
			Dictionary<uint, double> value = item.Value;
			PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(key);
			double num = 1.0;
			stringBuilder.AppendLine($"|--[{dataById.LOFOELMBDBM.EFBNCCHMFCE} ({key})]");
			foreach (KeyValuePair<uint, double> item2 in value)
			{
				uint key2 = item2.Key;
				double value2 = item2.Value;
				MMHMPMJMHHN dataById2 = LKPKEOCIFAI.PBKIOJKNIAI.GetDataById(key2);
				num += value2 / 1000.0;
				stringBuilder.AppendLine($"|--|--card[{dataById2.LOFOELMBDBM.EFBNCCHMFCE} ({key2})] 提供了 {value2 / 1000.0} 的额外加成 => curr tot extra: {num - 1.0}");
			}
		}
		stringBuilder.AppendLine("***END 卡牌伤害技能系数加成 END***");
		LoggerHelper.Info($"{stringBuilder}");
	}

	public void HKGDBICPBEH()
	{
		foreach (KeyValuePair<uint, Dictionary<IDAHHPMGNIM, float>> item in Singleton<CCIBFPNNJGO>.Instance.EGGNKFOJFPF)
		{
			foreach (KeyValuePair<IDAHHPMGNIM, float> item2 in item.Value)
			{
				_ = item2;
			}
		}
	}

	public void FACEKGCKGEN()
	{
		Singleton<CCIBFPNNJGO>.Instance.NIJEMJABPOO();
		Singleton<IKLGPGLPCHM>.Instance.EBGPLBDNNAI(IKLGPGLPCHM.ENBJFPILGOD.OnEnterBattle);
	}

	public void KLDOIOHCLFL()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (MIDCHPOCOAJ item in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
		{
			if (!(item is EGAEFMHBKFJ eGAEFMHBKFJ))
			{
				continue;
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("人形 [" + eGAEFMHBKFJ.IIHMKDNGOAA.name + "] 属性 ===>");
			CEPLGABIMLC cEPLGABIMLC = eGAEFMHBKFJ.HFDJAMHIMAA<CEPLGABIMLC>();
			for (OAHBCEPFCAL oAHBCEPFCAL = OAHBCEPFCAL.Hp; oAHBCEPFCAL < OAHBCEPFCAL.Max; oAHBCEPFCAL++)
			{
				stringBuilder.AppendLine($"|--[{oAHBCEPFCAL}] = [{cEPLGABIMLC.JOKJKBCBJAG(oAHBCEPFCAL)}]");
			}
			stringBuilder.AppendLine("|--[BUFF-List] >>>");
			KOLKCGIIHIP kOLKCGIIHIP = eGAEFMHBKFJ.HFDJAMHIMAA<KOLKCGIIHIP>();
			if (kOLKCGIIHIP != null)
			{
				stringBuilder.AppendLine($"|--|--[BUFF-Count]: {kOLKCGIIHIP.OPNLDJDHLHI}");
				foreach (KeyValuePair<int, NDFEELKFOCD> item2 in kOLKCGIIHIP.ILMNDEBNCNG)
				{
					int key = item2.Key;
					stringBuilder.AppendLine($"|--|--[BUFF-Id]: {key} layer[{kOLKCGIIHIP.JLDFADONOKJ(key)?.MPGDGALNHOB ?? 0}]");
				}
			}
			stringBuilder.AppendLine("|--[BUFF-List] <<<");
		}
	}

	public void GHHCCHEABCA()
	{
		_ = BOEJKPDMCBH;
		uint num = KGFOOPAKKGL(BOEJKPDMCBH);
		if (LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(num, ignoreEmpty: true) == null)
		{
			return;
		}
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			if (SkillType != 1 && SkillType != 2)
			{
				break;
			}
			if (item.IMMJDDPMPDO == num)
			{
				item.HFDJAMHIMAA<KOHBNEOHIPJ>().EFBMDPLJHIO((SkillType == 1) ? EEDMAIKFGPE.Skill_1 : EEDMAIKFGPE.Skill_2);
				break;
			}
		}
	}

	private uint KGFOOPAKKGL(int CMIJCFHPPEM)
	{
		List<uint> list = new List<uint>();
		foreach (MIDCHPOCOAJ item in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
		{
			list.Add(item.IMMJDDPMPDO);
		}
		LKPKEOCIFAI.JCFHAKKHNKL.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.JCFHAKKHNKL.Count; i++)
		{
			PICCAADLCED dataByIndex = LKPKEOCIFAI.JCFHAKKHNKL.GetDataByIndex(i);
			if (list.Contains(dataByIndex.IHCHOJFOAAJ) && (dataByIndex.EABIIIPHOIB == CMIJCFHPPEM || dataByIndex.EDOPELMMMDO == CMIJCFHPPEM || dataByIndex.NLEDEMNNOGJ == CMIJCFHPPEM))
			{
				return dataByIndex.IHCHOJFOAAJ;
			}
		}
		return 0u;
	}

	public void ODPLKNDAJHF()
	{
		using List<EGAEFMHBKFJ>.Enumerator enumerator = Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA().GetEnumerator();
		if (enumerator.MoveNext())
		{
			enumerator.Current.HFDJAMHIMAA<HNGKMMECGEF>().MIMACGKMFLF(charaMoveToTileKey);
		}
	}

	public void BABLCKMCOAK(uint IODEHIBODGP, int BNGMCPJOAFE, float LMPKNNDBFFF)
	{
		List<PMOKMIMLEBF> list = Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH();
		if (list.Count <= 0)
		{
			LoggerHelper.Error("[Chess] 没有找到作为释放来源的敌方单位");
			return;
		}
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			if (item.IMMJDDPMPDO == IODEHIBODGP)
			{
				Singleton<CCIBFPNNJGO>.Instance.ABFHKOIBPPA(list.get_Item(0), item, BNGMCPJOAFE, LMPKNNDBFFF);
				LoggerHelper.Info("[Chess] 被击退咯~");
				break;
			}
		}
	}

	public void MBPFMFLGHON()
	{
		string text = $"当前仓库上限: {Singleton<IKLGPGLPCHM>.Instance.HEHLNDFKNCN}";
		PDOCNHDPILG.DBMKKEFBMDF(text);
		LoggerHelper.Info("[ChessGM] " + text);
	}

	public void LIKGPBPHAHE()
	{
		DLPLGNHPJKE.BLLBNFNCDLH();
	}

	public void PCNLJJKNJBO()
	{
		Singleton<IKLGPGLPCHM>.Instance.AENOJAACKOK();
		FFFJHKONOLG(InitGunId1);
		FFFJHKONOLG(InitGunId2);
		FFFJHKONOLG(InitGunId3);
		JGDBCDIEMNI();
		Singleton<IKLGPGLPCHM>.Instance.CCIMOOBDLHH();
		Singleton<IKLGPGLPCHM>.Instance.CLHLHEJGPFJ();
	}

	public void GDHMAOJKBJI()
	{
		foreach (MIDCHPOCOAJ item in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
		{
			if (item is PMOKMIMLEBF pMOKMIMLEBF)
			{
				pMOKMIMLEBF.HFDJAMHIMAA<CEPLGABIMLC>().IEPOHNAOPPK(-9999999f, out var _, out var _);
			}
		}
	}

	public void FFBCGIFDEAE()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (MIDCHPOCOAJ item in Singleton<LPPNLNMMMBN>.Instance.JJLKFNOKFDD)
		{
			if (!(item is PMOKMIMLEBF pMOKMIMLEBF))
			{
				continue;
			}
			stringBuilder.Clear();
			stringBuilder.AppendLine("敌方 [" + pMOKMIMLEBF.IIHMKDNGOAA.name + "] 属性 ===>");
			CEPLGABIMLC cEPLGABIMLC = pMOKMIMLEBF.HFDJAMHIMAA<CEPLGABIMLC>();
			for (OAHBCEPFCAL oAHBCEPFCAL = OAHBCEPFCAL.Hp; oAHBCEPFCAL < OAHBCEPFCAL.Max; oAHBCEPFCAL++)
			{
				stringBuilder.AppendLine($"|--[{oAHBCEPFCAL}] = [{cEPLGABIMLC.JOKJKBCBJAG(oAHBCEPFCAL)}]");
			}
			stringBuilder.AppendLine("|--[BUFF-List] >>>");
			KOLKCGIIHIP kOLKCGIIHIP = pMOKMIMLEBF.HFDJAMHIMAA<KOLKCGIIHIP>();
			if (kOLKCGIIHIP != null)
			{
				stringBuilder.AppendLine($"|--|--[BUFF-Count]: {kOLKCGIIHIP.OPNLDJDHLHI}");
				foreach (KeyValuePair<int, NDFEELKFOCD> item2 in kOLKCGIIHIP.ILMNDEBNCNG)
				{
					int key = item2.Key;
					stringBuilder.AppendLine($"|--|--[BUFF-Id]: {key} layer[{kOLKCGIIHIP.JLDFADONOKJ(key)?.MPGDGALNHOB ?? 0}]");
				}
			}
			stringBuilder.AppendLine("|--[BUFF-List] <<<");
		}
	}

	public void Awake()
	{
		ins = this;
	}

	private void FFFJHKONOLG(uint GLMHFKJLMDP)
	{
		if (GLMHFKJLMDP != 0)
		{
			PICCAADLCED dataById = LKPKEOCIFAI.JCFHAKKHNKL.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
			if (dataById == null)
			{
				LoggerHelper.Error($"没有在 Chess_Player 找到 id=[{GLMHFKJLMDP}] 的人形");
			}
			else
			{
				Singleton<IKLGPGLPCHM>.Instance.EKNCMNOAHPE(dataById);
			}
		}
	}

	public void JIKMEFDPAFM(uint IODEHIBODGP, double JNNEDGLPOEF, double MKLGCENPBKL)
	{
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			if (item.IMMJDDPMPDO == IODEHIBODGP)
			{
				item.HFDJAMHIMAA<GFHPAIOHGLI>()?.IOFKJGHJKFE(JNNEDGLPOEF, MKLGCENPBKL);
				LoggerHelper.Info("[Chess] 被击飞咯~");
				break;
			}
		}
	}

	public void OONPCHLPBOJ()
	{
		foreach (PMOKMIMLEBF item in Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH())
		{
			float num = item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.Immune) ?? 0f;
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Immune, 1f - num);
		}
	}

	public void NDFAOGBFMLE()
	{
		DLPLGNHPJKE.DGCOGCFCDML();
	}

	public void MHJLOCBFJMG()
	{
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			float num = item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.Immune) ?? 0f;
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Immune, 1f - num);
		}
	}

	public void OPJNCKNCCDL()
	{
		PMOKMIMLEBF pMOKMIMLEBF = null;
		using (List<PMOKMIMLEBF>.Enumerator enumerator = Singleton<CCIBFPNNJGO>.Instance.NNMAFAKBGFH().GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				pMOKMIMLEBF = enumerator.Current;
			}
		}
		pMOKMIMLEBF?.HFDJAMHIMAA<GFHPAIOHGLI>()?.IOFKJGHJKFE(knockUpV0, knockUpT);
	}

	public void AKGMBDALLFF()
	{
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.Attack, 9999f);
		}
	}

	public void MMIGCPEKLAP()
	{
		foreach (EGAEFMHBKFJ item in Singleton<CCIBFPNNJGO>.Instance.EGDAMKAAOEA())
		{
			float num = item.HFDJAMHIMAA<CEPLGABIMLC>()?.MGHIHCGBACM(OAHBCEPFCAL.LockHp) ?? 0f;
			item.HFDJAMHIMAA<CEPLGABIMLC>()?.CDDLIHCIFCE(OAHBCEPFCAL.LockHp, 1f - num);
		}
	}

	public void IBALFFEBNBA()
	{
		string text = $"当前金币: {Singleton<IKLGPGLPCHM>.Instance.CPNDFIDKOMJ}";
		PDOCNHDPILG.DBMKKEFBMDF(text);
		LoggerHelper.Info("[ChessGM] " + text);
	}

	public void BAGEGAKDIKC()
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<FPBCEDOHOLD> list = Singleton<IKLGPGLPCHM>.Instance.CMCALDLFGIF(LCBLEONIMMM.Skill);
		stringBuilder.AppendLine("[*-技能卡-*]");
		foreach (FPBCEDOHOLD item in list)
		{
			stringBuilder.AppendLine($"{item.BJHIGAPDGBP}-{item.IICDABKOBMN}");
		}
		List<FPBCEDOHOLD> list2 = Singleton<IKLGPGLPCHM>.Instance.CMCALDLFGIF(LCBLEONIMMM.Item);
		stringBuilder.AppendLine("[*-道具卡-*]");
		foreach (FPBCEDOHOLD item2 in list2)
		{
			stringBuilder.AppendLine($"{item2.BJHIGAPDGBP}-{item2.IICDABKOBMN}");
		}
		LoggerHelper.Info($"{stringBuilder}");
	}

	public void MOMOLGIBKEB()
	{
		ins = this;
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnFunctionLevelUp, null, null);
	}

	public void JGDBCDIEMNI()
	{
		Singleton<CCIBFPNNJGO>.Instance.LNIKIOFCIKN(stageId);
		Singleton<CCIBFPNNJGO>.Instance.HKDNOKPPHLM();
		Singleton<IKLGPGLPCHM>.Instance.GFDDJPMDHOO(new MapField<uint, uint>());
		Singleton<IKLGPGLPCHM>.Instance.EHKNCDMGAFB();
		Singleton<IKLGPGLPCHM>.Instance.PCIMIMHMMBC();
	}
}
