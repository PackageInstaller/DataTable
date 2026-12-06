using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Sirenix.OdinInspector;
using UnityEngine;

namespace GF.DarKov;

[DisallowMultipleComponent]
public sealed class DarKovAttributeGM : DarKovMonoDebugBase<DarKovAttributeGM>
{
	[Serializable]
	private sealed class AttributeViewFilterItem
	{
		public bool Enabled;

		private int _id;

		private string _name;

		public int Id => _id;

		public string Name => _name;

		public AttributeViewFilterItem(int IHCHOJFOAAJ, string LOFOELMBDBM)
		{
			_id = IHCHOJFOAAJ;
			_name = LOFOELMBDBM;
		}
	}

	[Serializable]
	private sealed class AttributeView
	{
		public int Id;

		public string Name;

		public int Value;

		public AttributeView()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private const string HBLDEENPIOP = "目标选择";

	private const string FAPJHMNLGLN = "属性探针";

	private const string DMCBFKDELIK = "属性查看";

	private const string HDHCINCFOIK = "属性写入";

	private const string FGMMDMKPBJL = "自然恢复";

	private const string EKMBBDLGLAA = "伤害冒烟";

	private const string FLNMOEJHCOP = "自动测试";

	private string BBBONDOBOLI = "未初始化";

	private float JKHLNDLJLIJ;

	public uint TargetInstanceId;

	public bool AutoRefreshAttributeView = true;

	public float AttributeViewRefreshInterval = 0.05f;

	private List<AttributeViewFilterItem> BKMMKJJNMEA = new List<AttributeViewFilterItem>();

	public KPNIDJECOML AttributeType = KPNIDJECOML.Hp;

	public GBCCFMNBJAG Source;

	public int WriteValue = 100;

	public KPNIDJECOML RecoverType = KPNIDJECOML.Hp;

	public int DamageAmount = 50;

	public uint DamageResultConfigId;

	public bool DamageIsCrit;

	public bool DamageIsPenetrate;

	[CompilerGenerated]
	private string OHMGGBMCCEI__BackingField = "未运行";

	private List<AttributeView> KPFDKCLOPPD
	{
		get
		{
			GMBKPNMPKBK();
			if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out var DKCCIKDMMLJ))
			{
				return new List<AttributeView>();
			}
			List<AttributeView> list = new List<AttributeView>();
			foreach (AttributeViewFilterItem item in BKMMKJJNMEA)
			{
				if (item.Enabled)
				{
					int id = item.Id;
					int value = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(id);
					list.Add(new AttributeView
					{
						Id = item.Id,
						Name = item.Name,
						Value = value
					});
				}
			}
			return list;
		}
	}

	public string FGIFELGHOGC => LKIDCIEAGDH();

	public string BPEKNCBBEBG => KOHEIINAAKH();

	public string GLFOAEJIAKJ => JEPJPNIDMFO();

	public string MBEIJIEKCIL => INMGGONLCCH(GBCCFMNBJAG.Self);

	public string ANMLLCAKBEF => INMGGONLCCH(GBCCFMNBJAG.Team);

	public string HELEPIKDBCF => INMGGONLCCH(GBCCFMNBJAG.Equip);

	public string ODOMJNOBFFA => HEKIPBJPDMJ();

	public string GHGLIPBDMNA
	{
		[CompilerGenerated]
		get
		{
			return OHMGGBMCCEI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OHMGGBMCCEI__BackingField = value;
		}
	}

	public void JHJIEBAMOMC()
	{
		if (HEDABCODELP(out var JOAGHNNAEOK))
		{
			JOAGHNNAEOK.JAIJAOGNCNJ(AttributeType, 0, Source);
			for (int i = 0; i < 3; i++)
			{
				JOAGHNNAEOK.ACEHJKHILNN((GBCCFMNBJAG)i);
			}
			CEPGCIGABDM("ClearAllBase");
		}
	}

	public void AJLLGFHBPDH()
	{
		if (!HEDABCODELP(out var JOAGHNNAEOK))
		{
			return;
		}
		if (TargetInstanceId == PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.DECAHODEMEC)
		{
			uint num = NBIGHOPNEMG.HJDOGMMOIGF.NJPHIOHJBJJ;
			if (FLMECONOJPA.GPHMCLEADKB(AttributeType))
			{
				num = 0u;
			}
			LMPEDABGEMK.EFGJEDPMABF($"1#GMSetAttribute@{num}@[{(int)AttributeType}]@[{WriteValue}]");
		}
		JOAGHNNAEOK.JAIJAOGNCNJ(AttributeType, WriteValue, Source);
		CEPGCIGABDM("SetBase");
	}

	public void PMBAOLEPCBH()
	{
		if (HEDABCODELP(out var JOAGHNNAEOK))
		{
			JOAGHNNAEOK.JIJDNKIDGBO(KPNIDJECOML.Hp, KPNIDJECOML.MaxHp);
			Debug.Log($"[AttrGM] HealFull → Hp={JOAGHNNAEOK.NKPOOLKLAHH(KPNIDJECOML.Hp)}");
		}
	}

	public override string NFOHNMBCPAM()
	{
		return "属性框架测试";
	}

	private bool HOAOCHJOAKC(out NOIBENINIII DKCCIKDMMLJ)
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out DKCCIKDMMLJ, out var PGJKIKKCAPJ))
		{
			Debug.LogWarning("[AttrGM] " + PGJKIKKCAPJ);
			return false;
		}
		return true;
	}

	private string INMGGONLCCH(GBCCFMNBJAG IMJEPJKHLDA)
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out var DKCCIKDMMLJ))
		{
			return "—";
		}
		return DKCCIKDMMLJ.MFIOGNJJLCB.PHAGACODGNH((int)AttributeType, IMJEPJKHLDA).ToString();
	}

	private string CEJCGEGLMNL()
	{
		GMBKPNMPKBK();
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out var DKCCIKDMMLJ))
		{
			return "未选中有效实体";
		}
		StringBuilder stringBuilder = new StringBuilder(2048);
		stringBuilder.AppendLine($"Inst={DKCCIKDMMLJ.DECAHODEMEC}");
		stringBuilder.AppendLine("  ID  Name                             Value");
		bool flag = false;
		foreach (AttributeViewFilterItem item in BKMMKJJNMEA)
		{
			if (item.Enabled)
			{
				flag = true;
				KPNIDJECOML id = (KPNIDJECOML)item.Id;
				int id2 = item.Id;
				int num = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(id2);
				stringBuilder.AppendLine($"{id2,5} {id,-32} = {num}");
			}
		}
		if (!flag)
		{
			stringBuilder.AppendLine("(未勾选任何属性)");
		}
		return stringBuilder.ToString();
	}

	public void EOBJKDLKGGP()
	{
		if (HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			GKHHCDKDIPB cCGEDCMGLCK = DKCCIKDMMLJ.CCGEDCMGLCK;
			DMKADGNKAHF mFIOGNJJLCB = DKCCIKDMMLJ.MFIOGNJJLCB;
			int num = mFIOGNJJLCB.JOKJKBCBJAG(3001);
			int num2 = mFIOGNJJLCB.JOKJKBCBJAG(1001);
			Debug.Log($"[AttrGM][LazyClamp] before MaxHp={num} Hp={num2}");
			cCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.Hp, KPNIDJECOML.MaxHp);
			int num3 = mFIOGNJJLCB.JOKJKBCBJAG(1001);
			int num4 = Mathf.Max(1, num / 2);
			cCGEDCMGLCK.JAIJAOGNCNJ(KPNIDJECOML.MaxHp, num4, GBCCFMNBJAG.Self);
			int num5 = mFIOGNJJLCB.JOKJKBCBJAG(1001);
			bool flag = num5 <= num4;
			Debug.Log($"[AttrGM][LazyClamp] hpAtMax={num3} → MaxHp set to {num4} → Hp={num5} clamp_ok={flag}");
			cCGEDCMGLCK.JAIJAOGNCNJ(KPNIDJECOML.MaxHp, num, GBCCFMNBJAG.Self);
			cCGEDCMGLCK.JIJDNKIDGBO(KPNIDJECOML.Hp, num2);
		}
	}

	private string LKIDCIEAGDH()
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out var DKCCIKDMMLJ))
		{
			return "—";
		}
		return DKCCIKDMMLJ.MFIOGNJJLCB.BHCCFLBADFF((int)AttributeType).ToString();
	}

	private void OnEnable()
	{
		GMBKPNMPKBK();
		OAPCJJLAALF();
	}

	public void HAGENCJNHNF()
	{
		if (!HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			return;
		}
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			Debug.LogWarning("[AttrGM] MasterControl 不存在，无法作为伤害源");
			return;
		}
		if (DamageResultConfigId == 0)
		{
			Debug.LogWarning("[AttrGM] DamageResultConfigId=0，请填入有效的 DarkovResultConfig.id 来走 DamageElement 路径，或使用上方\"直接\"按钮。");
			return;
		}
		MLDPBOHJMLB mLDPBOHJMLB = CCHFMCOLAPB.CPHAJOBJLKL<MLDPBOHJMLB>(DamageResultConfigId, nOIBENINIII, nOIBENINIII);
		if (mLDPBOHJMLB == null)
		{
			Debug.LogWarning($"[AttrGM] Create<DamageElement>({DamageResultConfigId}) 失败");
			return;
		}
		mLDPBOHJMLB.APOCOPNJILB(FNAHDLGOLEJ.Gun);
		mLDPBOHJMLB.ODAMGPMCGJD(FLKLDBNECAC.Crit, DamageIsCrit ? 1 : 0);
		mLDPBOHJMLB.ODAMGPMCGJD(FLKLDBNECAC.Penetrated, DamageIsPenetrate ? 1 : 0);
		int num = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(1001);
		int num2 = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(1017);
		int num3 = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(1016);
		mLDPBOHJMLB.EFOFNHDAKPN(DKCCIKDMMLJ);
		mLDPBOHJMLB.DGFCIHCNDKP(DKCCIKDMMLJ);
		int num4 = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(1001);
		int num5 = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(1017);
		int num6 = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(1016);
		Debug.Log($"[AttrGM] DamageElement Inst={DKCCIKDMMLJ.DECAHODEMEC}\n" + $"  Hp           {num} → {num4} (Δ={num4 - num})\n" + $"  HeadArmor    {num2} → {num5}\n" + $"  BodyArmor    {num3} → {num6}\n" + $"  Value={mLDPBOHJMLB.NBDLGELMEMF} IsCrit={mLDPBOHJMLB.FBNGPDLOGJI} IsPenetrate={mLDPBOHJMLB.KLJLNAIAMID}");
	}

	private bool HEDABCODELP(out GKHHCDKDIPB JOAGHNNAEOK)
	{
		JOAGHNNAEOK = null;
		if (!HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			return false;
		}
		JOAGHNNAEOK = DKCCIKDMMLJ.CCGEDCMGLCK;
		if (JOAGHNNAEOK == null)
		{
			Debug.LogWarning($"[AttrGM] Inst={DKCCIKDMMLJ.DECAHODEMEC} 缺少 AttributeComp");
			return false;
		}
		return true;
	}

	private string JEPJPNIDMFO()
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out var DKCCIKDMMLJ))
		{
			return "—";
		}
		return DKCCIKDMMLJ.MFIOGNJJLCB.IFONAAIEKIN((int)AttributeType).ToString();
	}

	private void GMBKPNMPKBK()
	{
		if (TargetInstanceId == 0 || BKMMKJJNMEA.Count > 0)
		{
			return;
		}
		foreach (KPNIDJECOML item in from v in Enum.GetValues(typeof(KPNIDJECOML)).Cast<KPNIDJECOML>().Distinct()
			orderby (int)v
			select v)
		{
			if (item != KPNIDJECOML.None)
			{
				HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById((long)item);
				if (dataById != null)
				{
					BKMMKJJNMEA.Add(new AttributeViewFilterItem((int)item, dataById.NALBOGJHKLA.EFBNCCHMFCE));
				}
			}
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void ENNNBBHHKMA()
	{
		if (HEDABCODELP(out var JOAGHNNAEOK))
		{
			JOAGHNNAEOK.ACEHJKHILNN(Source);
			CEPGCIGABDM("ClearBase");
		}
	}

	private ValueDropdownList<uint> HJMNDGKHAIC()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void EHECPHJDINC()
	{
		if (!HEDABCODELP(out var JOAGHNNAEOK))
		{
			return;
		}
		JOAGHNNAEOK.GMPELDMCFJO(AttributeType, WriteValue);
		if (TargetInstanceId == PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.DECAHODEMEC)
		{
			int num = WriteValue;
			if (HOAOCHJOAKC(out var DKCCIKDMMLJ))
			{
				num = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG((int)AttributeType);
			}
			uint num2 = NBIGHOPNEMG.HJDOGMMOIGF.NJPHIOHJBJJ;
			if (FLMECONOJPA.GPHMCLEADKB(AttributeType))
			{
				num2 = 0u;
			}
			LMPEDABGEMK.EFGJEDPMABF($"1#GMSetAttribute@{num2}@[{(int)AttributeType}]@[{num}]");
		}
		CEPGCIGABDM("AddDynamic");
	}

	public void CBEFMHAOGKL()
	{
		if (HEDABCODELP(out var JOAGHNNAEOK))
		{
			JOAGHNNAEOK.COANBNHCDIK(RecoverType, NMBFAHLNFFF: false);
			Debug.Log($"[AttrGM] DisableRecover({RecoverType}) on Inst={TargetInstanceId}");
		}
	}

	public void OFOIAIFGNEK()
	{
		if (HEDABCODELP(out var JOAGHNNAEOK))
		{
			JOAGHNNAEOK.GOOCEJGEMHE(AttributeType, WriteValue, Source);
			CEPGCIGABDM("AddBase");
		}
	}

	private string HEKIPBJPDMJ()
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out var DKCCIKDMMLJ))
		{
			return "—";
		}
		int num = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG((int)AttributeType);
		int num2 = 0;
		for (int i = 0; i < 3; i++)
		{
			num2 += DKCCIKDMMLJ.MFIOGNJJLCB.PHAGACODGNH((int)AttributeType, (GBCCFMNBJAG)i);
		}
		if (num != num2)
		{
			return $"Dynamic({num}) ≠ ΣBase({num2}) ※ 存在本地 Dynamic 累计";
		}
		return $"Dynamic({num}) == ΣBase({num2}) ✓";
	}

	private ValueDropdownList<KPNIDJECOML> NEJNPHGLDHD()
	{
		ValueDropdownList<KPNIDJECOML> valueDropdownList = new ValueDropdownList<KPNIDJECOML>();
		foreach (KPNIDJECOML item in from v in Enum.GetValues(typeof(KPNIDJECOML)).Cast<KPNIDJECOML>().Distinct()
			orderby (int)v
			select v)
		{
			int num = (int)item;
			if (num != 0)
			{
				HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(num);
				if (dataById != null)
				{
					valueDropdownList.Add($"{num} - {dataById.NALBOGJHKLA.EFBNCCHMFCE}", item);
				}
			}
		}
		return valueDropdownList;
	}

	public void FIPOOICAPDL()
	{
		if (!HEDABCODELP(out var JOAGHNNAEOK))
		{
			return;
		}
		JOAGHNNAEOK.JIJDNKIDGBO(AttributeType, WriteValue);
		if (TargetInstanceId == PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.DECAHODEMEC)
		{
			uint num = NBIGHOPNEMG.HJDOGMMOIGF.NJPHIOHJBJJ;
			if (FLMECONOJPA.GPHMCLEADKB(AttributeType))
			{
				num = 0u;
			}
			LMPEDABGEMK.EFGJEDPMABF($"1#GMSetAttribute@{num}@[{(int)AttributeType}]@[{WriteValue}]");
		}
		CEPGCIGABDM("SetDynamic");
	}

	public void COFFIBMGHOK()
	{
		if (HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			int num = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(1001);
			DKCCIKDMMLJ.CCGEDCMGLCK.GMPELDMCFJO(KPNIDJECOML.Hp, -DamageAmount);
			int num2 = DKCCIKDMMLJ.MFIOGNJJLCB.JOKJKBCBJAG(1001);
			Debug.Log($"[AttrGM] DirectDamage Inst={DKCCIKDMMLJ.DECAHODEMEC} Hp {num} → {num2} (Δ={num2 - num})");
		}
	}

	public void DBHCIEBBBOO()
	{
		if (HEDABCODELP(out var JOAGHNNAEOK))
		{
			JOAGHNNAEOK.COANBNHCDIK(RecoverType, NMBFAHLNFFF: true);
			Debug.Log($"[AttrGM] EnableRecover({RecoverType}) on Inst={TargetInstanceId}");
		}
	}

	public void BFEIPIOGNJI()
	{
		KNDJPPJKKPM.GBHKONGBGKN gBHKONGBGKN = KNDJPPJKKPM.BHEBEEDOJAD();
		GHGLIPBDMNA = $"Passed={gBHKONGBGKN.FFLJPLOLPGH}, Failed={gBHKONGBGKN.BAHKNEBAFDF}";
		if (gBHKONGBGKN.BAHKNEBAFDF == 0)
		{
			Debug.Log(gBHKONGBGKN.ToString());
		}
		else
		{
			Debug.LogError(gBHKONGBGKN.ToString());
		}
	}

	private void Update()
	{
		if (AutoRefreshAttributeView && !(Time.unscaledTime < JKHLNDLJLIJ))
		{
			OAPCJJLAALF();
		}
	}

	private string KOHEIINAAKH()
	{
		if (!HEODGCFIIHL.JLJOLABANJN(TargetInstanceId, out var DKCCIKDMMLJ))
		{
			return "—";
		}
		return DKCCIKDMMLJ.MFIOGNJJLCB.BFDBLHIOLJA((int)AttributeType).ToString();
	}

	public void OAPCJJLAALF()
	{
		BBBONDOBOLI = CEJCGEGLMNL();
		JKHLNDLJLIJ = Time.unscaledTime + Mathf.Max(0.01f, AttributeViewRefreshInterval);
	}

	private void CEPGCIGABDM(string NKBLLIDEIHL)
	{
		Debug.Log($"[AttrGM] {NKBLLIDEIHL} target=Inst{TargetInstanceId} type={AttributeType} src={Source}\n" + "  Dynamic=" + FGIFELGHOGC + " | Self=" + MBEIJIEKCIL + " Team=" + ANMLLCAKBEF + " Equip=" + HELEPIKDBCF + "\n  " + ODOMJNOBFFA);
	}

	public void KKPBODFBNCA()
	{
		if (!HOAOCHJOAKC(out var DKCCIKDMMLJ))
		{
			return;
		}
		DMKADGNKAHF mFIOGNJJLCB = DKCCIKDMMLJ.MFIOGNJJLCB;
		List<int> list = new List<int>();
		mFIOGNJJLCB.PPBFAGBCJKP(list);
		list.Sort();
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.AppendLine($"[AttrGM] Dump Inst={DKCCIKDMMLJ.DECAHODEMEC} count={list.Count}");
		foreach (int item in list)
		{
			int num = mFIOGNJJLCB.JOKJKBCBJAG(item);
			if (num != 0 || mFIOGNJJLCB.PHAGACODGNH(item, GBCCFMNBJAG.Self) != 0 || mFIOGNJJLCB.PHAGACODGNH(item, GBCCFMNBJAG.Team) != 0 || mFIOGNJJLCB.PHAGACODGNH(item, GBCCFMNBJAG.Equip) != 0)
			{
				stringBuilder.AppendLine($"  key={item,5} ({(KPNIDJECOML)item}) Dyn={num}" + $"  Self={mFIOGNJJLCB.PHAGACODGNH(item, GBCCFMNBJAG.Self)}" + $"  Team={mFIOGNJJLCB.PHAGACODGNH(item, GBCCFMNBJAG.Team)}" + $"  Equip={mFIOGNJJLCB.PHAGACODGNH(item, GBCCFMNBJAG.Equip)}");
			}
		}
		Debug.Log(stringBuilder.ToString());
	}
}
