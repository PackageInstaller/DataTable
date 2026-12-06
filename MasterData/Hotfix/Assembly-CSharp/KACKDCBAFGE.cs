using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class KACKDCBAFGE : Singleton<KACKDCBAFGE>
{
	private readonly Dictionary<string, UnityEngine.Object> HJBBGAKGHDC = new Dictionary<string, UnityEngine.Object>(32);

	private readonly Action<string, UnityEngine.Object, object> FDOENFCBGKE;

	private readonly HashSet<string> FAHILEIFNCD = new HashSet<string>();

	private readonly List<UnityEngine.Object> LOHJODLINMG = new List<UnityEngine.Object>();

	private void HMNDNDLBDDD<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		if (!FAHILEIFNCD.Contains(LJOKKHADJFE) && !HJBBGAKGHDC.ContainsKey(LJOKKHADJFE))
		{
			FAHILEIFNCD.Add(LJOKKHADJFE);
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<T>(LJOKKHADJFE, FDOENFCBGKE);
		}
	}

	public void IDJLLAONGIH()
	{
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/BtnCombatRTSTargetItem.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/NameplateBuffShowItemV3.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/OTSNameplateV3.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/CombatSkillEstimate.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/BtnComBatSkillItem.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/CombatTacticSkillItemV2.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/ComBatElementItem.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/NameplateElementShowItemV3.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/ComBatElementItemTips.prefab"));
		HMNDNDLBDDD<GameObject>(EDLCGCOJHEO("Combat/Btn_EmbattleChrGridDirectionItem.prefab"));
		HMNDNDLBDDD<Sprite>(EDLCGCOJHEO("UIRes/Atlas/Icon/Attribute/Icon_Steady_0.png"));
		HMNDNDLBDDD<Sprite>(EDLCGCOJHEO("UIRes/Atlas/Icon/Attribute/Icon_Steady_1.png"));
		HMNDNDLBDDD<Sprite>(EDLCGCOJHEO("UIRes/Atlas/Icon/Attribute/Icon_Steady_2.png"));
		HMNDNDLBDDD<Sprite>(EDLCGCOJHEO("UIRes/Atlas/Icon/Element/Icon_BulletHit_Poison_Weakpoint.png"));
		HMNDNDLBDDD<Sprite>(EDLCGCOJHEO("UIRes/Atlas/Icon/Element/Icon_BulletHit_Fire_Weakpoint.png"));
		HMNDNDLBDDD<Sprite>(EDLCGCOJHEO("UIRes/Atlas/Icon/Element/Icon_BulletHit_Water_Weakpoint.png"));
		COBKNBNLCOB();
		PKDNIGHKFKJ();
	}

	public void MAHOEIKNBOG(DDGJKDGNNNK MFCGMLMNPFL)
	{
		JPIBEPHOMCD jPIBEPHOMCD = MFCGMLMNPFL?.LEADNIFHFPD?.EMLACPILNKI()?.NKGFNBPBCGI<JPIBEPHOMCD>();
		if (jPIBEPHOMCD == null)
		{
			return;
		}
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		jPIBEPHOMCD.FIODGKHBNAF(MFCGMLMNPFL.LEADNIFHFPD.PLPMIMIMGCB, list);
		foreach (HCMEGELGGDA item in list)
		{
			if (!string.IsNullOrEmpty(item.BOJNNPENBGF.NMNNDHHFFIC) && !string.IsNullOrEmpty(item.BOJNNPENBGF.BFBADFOJAOI))
			{
				string lJOKKHADJFE = "Assets/_UI/UIRes/Atlas/Icon/Avatar/" + item.BOJNNPENBGF.NMNNDHHFFIC + "_Head_" + item.BOJNNPENBGF.BFBADFOJAOI + ".png";
				HMNDNDLBDDD<Sprite>(lJOKKHADJFE);
			}
			foreach (KeyValuePair<JBIKOJNGKIP, HKGPJAKNMDP> item2 in item.DBIMOKCMKLN)
			{
				JBIKOJNGKIP key = item2.Key;
				if ((uint)key <= 4u && !string.IsNullOrEmpty(item2.Value.OHJJNCNJCCN.HJANMMINPGN))
				{
					HMNDNDLBDDD<Sprite>("Assets/_UI/UIRes/Atlas/Icon/Skill/" + item2.Value.OHJJNCNJCCN.HJANMMINPGN + ".png");
				}
			}
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
	}

	public void PKDNIGHKFKJ()
	{
		foreach (EOICOPLMKAL item in Singleton<JPNCPBHPNLA>.Instance.AIHNOHMJAKL)
		{
			foreach (HOOKCBGHHLC item2 in item.ALACNBEDHAP)
			{
				switch ((GDIDJEPPIEM)item2.JBIKOJNGKIP)
				{
				case GDIDJEPPIEM.Manual:
				case GDIDJEPPIEM.Fire:
				case GDIDJEPPIEM.ActiveOne:
				case GDIDJEPPIEM.ActiveTwo:
				case GDIDJEPPIEM.PassiveGift:
				case GDIDJEPPIEM.PassiveWeapon:
				case GDIDJEPPIEM.PassiveAccessories:
					if (!string.IsNullOrEmpty(item2.HJANMMINPGN))
					{
						HMNDNDLBDDD<Sprite>("Assets/_UI/UIRes/Atlas/Icon/Skill/" + item2.HJANMMINPGN + ".png");
					}
					break;
				}
			}
		}
	}

	public T ICJCDDFABGP<T>(string DAHFGBJIGNM, Transform NMMILDIJDLE = null, bool ANFFBACGNCB = false, bool BCGKACOOODF = true) where T : UnityEngine.Object
	{
		try
		{
			if (!HJBBGAKGHDC.TryGetValue(DAHFGBJIGNM, out var value))
			{
				if (!BCGKACOOODF)
				{
					return null;
				}
				value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<T>(DAHFGBJIGNM);
				if (value == null)
				{
					Debug.LogError("Load UI Asset Failed: " + DAHFGBJIGNM);
					return null;
				}
				HJBBGAKGHDC.Add(DAHFGBJIGNM, value);
			}
			if (value is GameObject)
			{
				return UnityEngine.Object.Instantiate(value, NMMILDIJDLE, ANFFBACGNCB) as T;
			}
			return value as T;
		}
		catch (Exception ex)
		{
			Debug.LogError("Load UI Asset Failed: " + DAHFGBJIGNM + " Error" + ex.ToString());
			return null;
		}
	}

	public KACKDCBAFGE()
	{
		FDOENFCBGKE = (string DAHFGBJIGNM, UnityEngine.Object BHHKIKCCONP, object NAPOICNDPCB) =>
		{
			if (BHHKIKCCONP != null)
			{
				if (!HJBBGAKGHDC.ContainsKey(DAHFGBJIGNM))
				{
					HJBBGAKGHDC.Add(DAHFGBJIGNM, BHHKIKCCONP);
				}
				else
				{
					LOHJODLINMG.Add(BHHKIKCCONP);
				}
			}
			FAHILEIFNCD.Remove(DAHFGBJIGNM);
		};
	}

	private static string EDLCGCOJHEO(string AIAFJJENNMK)
	{
		return "Assets/_UI/" + AIAFJJENNMK;
	}

	private void COBKNBNLCOB()
	{
		APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eArrowLine);
		APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eMoveLine);
		APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eAllEnemyAttack);
		APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eFriendSupportAttack);
		APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eEnemyTransparent);
		APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eEnvTransparent);
		APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eUnattackLine);
		HMNDNDLBDDD<GameObject>("Assets/Cutscene/3D/Common/Timeline/AutoMoveB.prefab");
		HMNDNDLBDDD<GameObject>("Assets/Cutscene/3D/Common/Timeline/OnPreAimB.prefab");
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(string DAHFGBJIGNM, UnityEngine.Object BHHKIKCCONP, object NAPOICNDPCB)
	{
		if (BHHKIKCCONP != null)
		{
			if (!HJBBGAKGHDC.ContainsKey(DAHFGBJIGNM))
			{
				HJBBGAKGHDC.Add(DAHFGBJIGNM, BHHKIKCCONP);
			}
			else
			{
				LOHJODLINMG.Add(BHHKIKCCONP);
			}
		}
		FAHILEIFNCD.Remove(DAHFGBJIGNM);
	}

	public T LPDINHOOIPE<T>(string LJOKKHADJFE, Transform NMMILDIJDLE = null, bool ANFFBACGNCB = false) where T : UnityEngine.Object
	{
		return ICJCDDFABGP<T>(EDLCGCOJHEO(LJOKKHADJFE), NMMILDIJDLE, ANFFBACGNCB);
	}

	public void DGOEOCCBPME()
	{
		foreach (KeyValuePair<string, UnityEngine.Object> item in HJBBGAKGHDC)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item.Value);
		}
		HJBBGAKGHDC.Clear();
		foreach (UnityEngine.Object item2 in LOHJODLINMG)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2);
		}
		LOHJODLINMG.Clear();
	}
}
