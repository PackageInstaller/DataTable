using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovGunTest : DarKovMonoDebugBase<DebugDarKovGunTest>
{
	[Serializable]
	public class Attribute
	{
		[HideInInspector]
		public KPNIDJECOML Type;

		public int Id;

		public string Name;

		public int Value;

		public Attribute()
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

	private const string AMMLIEJLOEA = "更换枪支";

	public uint overriderWeapon;

	private const string CDOLDLCBOFM = "子弹";

	public string currentType;

	public uint selectedBulletType;

	public uint selectedBulletId;

	public uint sendBulletCount = 50u;

	private Dictionary<uint, string> NGBCGNOPGPM = new Dictionary<uint, string>();

	private Dictionary<uint, Dictionary<uint, string>> ONCENHDPIBK = new Dictionary<uint, Dictionary<uint, string>>();

	private const string MLGHFHGCBCC = "枪支属性";

	public List<Attribute> attributes = new List<Attribute>();

	private uint BEGJILAEJPL;

	private bool GGPCNLGBNII;

	private uint BIKFFPBGJHM;

	public override string NFOHNMBCPAM()
	{
		return "枪械测试";
	}

	private void GEAPFIHHJJL()
	{
		DMKADGNKAHF mFIOGNJJLCB = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.MFIOGNJJLCB;
		PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.CHDAKFFBBOA.OLDDPPFABDO(PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.CCGEDCMGLCK);
		foreach (Attribute attribute in attributes)
		{
			attribute.Value = mFIOGNJJLCB.JOKJKBCBJAG((int)attribute.Type);
		}
	}

	private ValueDropdownList<uint> NFOAHDAPPCC()
	{
		if (NGBCGNOPGPM.Count == 0)
		{
			BHACPJEDEMC();
		}
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		foreach (KeyValuePair<uint, string> item in NGBCGNOPGPM)
		{
			valueDropdownList.Add(item.Value, item.Key);
		}
		return valueDropdownList;
	}

	private ValueDropdownList<uint> HLKDMOGKEDN()
	{
		LKPKEOCIFAI.DKDJNIMAIJM.ForcePreLoadAll();
		List<AFNLIALJFKH> list = LKPKEOCIFAI.DKDJNIMAIJM.GetList();
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		foreach (AFNLIALJFKH item in list)
		{
			valueDropdownList.Add($"{item.MOLMKCBPIAH.EFBNCCHMFCE}_{item.LFGKLDPELDJ.EFBNCCHMFCE}_{item.BJHIGAPDGBP}", item.BJHIGAPDGBP);
		}
		return valueDropdownList;
	}

	private void OBLMONNFNMA()
	{
		if (selectedBulletId != 0)
		{
			JOMAGOAAEGA(selectedBulletId, sendBulletCount);
		}
	}

	private void BHACPJEDEMC()
	{
		NGBCGNOPGPM.Clear();
		ONCENHDPIBK.Clear();
		List<AJAIODNOLND> list = LKPKEOCIFAI.CALAAKDAPNE.GetList();
		list.Sort((AJAIODNOLND a, AJAIODNOLND b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		foreach (AJAIODNOLND item in list)
		{
			NGBCGNOPGPM.Add(item.BJHIGAPDGBP, item.AMBNIINFELC.EFBNCCHMFCE);
			ONCENHDPIBK.Add(item.BJHIGAPDGBP, new Dictionary<uint, string>());
		}
		LKPKEOCIFAI.DDDOJDMMGOJ.ForcePreLoadAll();
		List<PAJJGBBFOKH> list2 = LKPKEOCIFAI.DDDOJDMMGOJ.GetList();
		list2.Sort((PAJJGBBFOKH a, PAJJGBBFOKH b) => a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ));
		foreach (PAJJGBBFOKH item2 in list2)
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2.IHCHOJFOAAJ, ignoreEmpty: true);
			if (dataById != null && ONCENHDPIBK.TryGetValue(item2.PAPJDGEPNMB, out var value))
			{
				value.set_Item(item2.IHCHOJFOAAJ, $"{item2.IHCHOJFOAAJ}-{dataById.LOFOELMBDBM.EFBNCCHMFCE}");
			}
		}
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void OnDrawGizmosSelected()
	{
		KKDIJOBHDDC kKDIJOBHDDC = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.GOOJKACKHMK?.NBMIGHOOAMB;
		uint num = kKDIJOBHDDC?.ECOEIALADGN ?? 0;
		if (selectedBulletType != num)
		{
			selectedBulletType = num;
		}
		uint num2 = kKDIJOBHDDC?.NJDOHPDMNOG ?? 0;
		if (selectedBulletId != num2)
		{
			selectedBulletId = num2;
		}
	}

	private void CAAPOMGKNEC()
	{
		DMKADGNKAHF mFIOGNJJLCB = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.MFIOGNJJLCB;
		foreach (Attribute attribute in attributes)
		{
			mFIOGNJJLCB.JAIJAOGNCNJ((int)attribute.Type, attribute.Value, GBCCFMNBJAG.Equip);
		}
	}

	private void JOMAGOAAEGA(uint AFGIIBLMMGI, uint CCFNJIAIHMB)
	{
		LMPEDABGEMK.EFGJEDPMABF($"1#SendItem@{AFGIIBLMMGI}@{CCFNJIAIHMB}");
	}

	private void NBLCBFDJPEB()
	{
		BEGJILAEJPL = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.CHDAKFFBBOA.BLLDHHKMDKH;
		attributes.Clear();
		foreach (KeyValuePair<int, int> item in PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.MFIOGNJJLCB.JEEFPOGKHCB())
		{
			if (item.Key >= 7001 && item.Key <= 7035)
			{
				Attribute attribute = new Attribute();
				attribute.Type = (KPNIDJECOML)item.Key;
				attribute.Id = item.Key;
				HEOKCNMKBJH dataById = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(item.Key);
				if (dataById != null && dataById.NALBOGJHKLA != null)
				{
					attribute.Name = dataById.NALBOGJHKLA.EFBNCCHMFCE;
				}
				else
				{
					attribute.Name = attribute.Type.ToString();
				}
				attribute.Value = item.Value;
				attributes.Add(attribute);
			}
		}
	}

	private void MGOPHNFALDN()
	{
		if (overriderWeapon != 0)
		{
			AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(overriderWeapon);
			uint num = DMAIBPDOCDD.PFHNHIIOKBJ.ODCBCLAGCEA<NOPECNBKLGJ>().KHJANCFKKLB(dataById.AJGGBAGJJCI);
			uint num2 = NBIGHOPNEMG.HJDOGMMOIGF.NJPHIOHJBJJ;
			FOADDLDEPIB fOADDLDEPIB = new FOADDLDEPIB(num2, dataById);
			if (num != 0)
			{
				fOADDLDEPIB.IIJJPCODFOF(num, dataById.MNNDGMJHKGH, HADLAONLANB.Debug, num2);
			}
			KKDIJOBHDDC jFAPFGPBLIB = new KKDIJOBHDDC(num2, dataById, fOADDLDEPIB);
			PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.HBGBMHBDPGK.EPGGOHOKCAI(jFAPFGPBLIB);
			PHLALMOHEID.NJDAHKKCOKB.OOAMFGHCGLH.FCEHBKMODOC();
			PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.HBGBMHBDPGK.OKHHPCNMIAC();
			NBLCBFDJPEB();
		}
	}

	private ValueDropdownList<uint> KBEGLDMBPBI()
	{
		if (ONCENHDPIBK.Count == 0)
		{
			BHACPJEDEMC();
		}
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		if (selectedBulletType == 0)
		{
			valueDropdownList.Add("无", 0u);
		}
		else
		{
			foreach (KeyValuePair<uint, string> item in ONCENHDPIBK.get_Item(selectedBulletType))
			{
				valueDropdownList.Add(item.Value, item.Key);
			}
		}
		return valueDropdownList;
	}

	private void Update()
	{
		uint num = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL?.GOOJKACKHMK?.NBMIGHOOAMB?.ECOEIALADGN ?? 0;
		if (num != 0 && NGBCGNOPGPM.Count > 0)
		{
			currentType = NGBCGNOPGPM.get_Item(num);
		}
		if (GGPCNLGBNII)
		{
			return;
		}
		if (PHLALMOHEID.NJDAHKKCOKB == null || PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL == null)
		{
			GGPCNLGBNII = false;
			return;
		}
		GGPCNLGBNII = true;
		if (overriderWeapon == 0)
		{
			overriderWeapon = PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.CHDAKFFBBOA.BLLDHHKMDKH;
		}
		if (attributes.Count == 0)
		{
			NBLCBFDJPEB();
		}
		if (BEGJILAEJPL != PHLALMOHEID.NJDAHKKCOKB.AGKLHECLKBL.GOOJKACKHMK.CHDAKFFBBOA.BLLDHHKMDKH)
		{
			NBLCBFDJPEB();
		}
		if (NGBCGNOPGPM.Count == 0)
		{
			BHACPJEDEMC();
		}
	}
}
