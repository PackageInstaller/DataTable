using System;
using System.Collections.Generic;
using System.Reflection;
using CommonFrameWork;
using GF2.FixedMath;
using Sirenix.OdinInspector;
using SkillTimeline;
using UnityEngine;

public class EBCJPHEPGME
{
	private static RaycastHit[] NEKCDOBJNHP = new RaycastHit[32];

	public static BGMCPKPNDBJ OPFIDFOLGOB(GIINKEMJOJA BNNFONMDHPI, PIMILFHPNJI MDOCGFNIDFG)
	{
		if (BNNFONMDHPI == null)
		{
			Debug.LogError("子部件为空");
			return default;
		}
		return OPFIDFOLGOB(BNNFONMDHPI.KANGBKKPBOB(), MDOCGFNIDFG, BNNFONMDHPI.GPNEDNDNELJ);
	}

	public static bool BMEIMECALEG(CostumePartEffectConfig[] KJLDMPIDMEC, OOEDOMCFFAM OKOHJMONMDH, uint JFFCBKFJCGF, out CostumePartEffectConfig BPPGFOMCOOJ)
	{
		if (KJLDMPIDMEC != null && KJLDMPIDMEC.Length != 0 && OKOHJMONMDH != null && OKOHJMONMDH.JAIEIHPFGKG == 1)
		{
			Dictionary<uint, uint> dictionary = OKOHJMONMDH.CLNBDIDKEEM(JFFCBKFJCGF);
			for (int i = 0; i < KJLDMPIDMEC.Length; i++)
			{
				CostumePartEffectConfig costumePartEffectConfig = KJLDMPIDMEC[i];
				if (dictionary.ContainsValue(costumePartEffectConfig.CostumePartId))
				{
					BPPGFOMCOOJ = costumePartEffectConfig;
					return true;
				}
			}
		}
		BPPGFOMCOOJ = default;
		return false;
	}

	public static Vector3 EHPILPICLBP(Vector3 MKEMAJFGGCH, Vector3 BELBFACBIAH, EHPPJJJHBAO OMBJOAJAPKD = EHPPJJJHBAO.eNormal)
	{
		Vector3 vector;
		switch (OMBJOAJAPKD)
		{
		case EHPPJJJHBAO.eNormal:
			vector = new Vector3(UnityEngine.Random.Range(0f - BELBFACBIAH.x, BELBFACBIAH.x), UnityEngine.Random.Range(0f - BELBFACBIAH.y, BELBFACBIAH.y), UnityEngine.Random.Range(0f - BELBFACBIAH.z, BELBFACBIAH.z));
			break;
		case EHPPJJJHBAO.eScratch:
		{
			float x = ((UnityEngine.Random.Range(0, 2) == 0) ? (0f - BELBFACBIAH.x) : BELBFACBIAH.x);
			float y = ((UnityEngine.Random.Range(0, 2) == 0) ? (0f - BELBFACBIAH.y) : BELBFACBIAH.y);
			float z = ((UnityEngine.Random.Range(0, 2) == 0) ? (0f - BELBFACBIAH.z) : BELBFACBIAH.z);
			vector = new Vector3(x, y, z);
			break;
		}
		case EHPPJJJHBAO.eCritical:
			vector = Vector3.zero;
			break;
		default:
			vector = Vector3.zero;
			break;
		}
		return MKEMAJFGGCH + vector;
	}

	public static Vector3 BPNFLDCHICI(bool NFDEHDMKFDG, GDEKFHEBPLB MEDPCNCAIFM, IKCHAJCEOOO IEELGIJIDAL, OIBGDOCOIBC KFBFEDAPKKB, uint FHFIDDKAMJC = 0u, int EKLFLBOKLGH = 0, uint KOKKEMABOMA = 0u)
	{
		NKJHNPPDCKA nKJHNPPDCKA = MEDPCNCAIFM.HHKICOLFNLJ;
		FOLIEOFGDCF fOLIEOFGDCF = nKJHNPPDCKA.JAPGGCOHGOO;
		switch (KFBFEDAPKKB)
		{
		case OIBGDOCOIBC.CasterVolleySummon:
			return (DynamicSkillEffectRoute.KLAPECIODPM(MEDPCNCAIFM) ?? fOLIEOFGDCF).BHHDFGNPJGE.DNDDFBCEICN;
		case OIBGDOCOIBC.Maker:
		case OIBGDOCOIBC.MakerGrid:
			if (NFDEHDMKFDG)
			{
				if (nKJHNPPDCKA.MINFHMOFCML())
				{
					return OPFIDFOLGOB(nKJHNPPDCKA.LLPDLPJILLM, PIMILFHPNJI.RoleFootRootNode).OPADFCOKLIM;
				}
				return OPFIDFOLGOB(fOLIEOFGDCF, PIMILFHPNJI.RoleFootRootNode).OPADFCOKLIM;
			}
			if (nKJHNPPDCKA.MINFHMOFCML())
			{
				return nKJHNPPDCKA.LLPDLPJILLM.BHHDFGNPJGE.DNDDFBCEICN;
			}
			return fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN;
		case OIBGDOCOIBC.Target:
		case OIBGDOCOIBC.TargetGrid:
			if (NFDEHDMKFDG)
			{
				return OPFIDFOLGOB(IEELGIJIDAL.MEPGNAHLAMK, PIMILFHPNJI.RoleFootRootNode).OPADFCOKLIM;
			}
			if (IEELGIJIDAL.NLCEOGLCJCH == IKCHAJCEOOO.ILNCIEAIMOH.Role)
			{
				if (IEELGIJIDAL.MEPGNAHLAMK != null)
				{
					if (IEELGIJIDAL.EKOGLCCPAPK != 0L)
					{
						GIINKEMJOJA gIINKEMJOJA = IEELGIJIDAL.MEPGNAHLAMK.LJLHJLABMOC(IEELGIJIDAL.EKOGLCCPAPK);
						if (gIINKEMJOJA != null)
						{
							return OPFIDFOLGOB(gIINKEMJOJA, PIMILFHPNJI.RoleFootRootNode).OPADFCOKLIM;
						}
					}
					return IEELGIJIDAL.MEPGNAHLAMK.BHHDFGNPJGE.DNDDFBCEICN;
				}
				Debug.LogError("选择为角色 但targetRole为空 选择使用targetPoint容错");
			}
			return IEELGIJIDAL.JBHCKKDDAOO;
		case OIBGDOCOIBC.Camera:
			if ((object)Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE != null)
			{
				return Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE.transform.position;
			}
			break;
		case OIBGDOCOIBC.MultiMainBody:
			if (NFDEHDMKFDG)
			{
				return fOLIEOFGDCF.AOHCGJCCECN(FHFIDDKAMJC)?.BHHDFGNPJGE.DNDDFBCEICN ?? fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN;
			}
			return Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.NDFAPGOGLKI(fOLIEOFGDCF.GPNEDNDNELJ)?.BHHDFGNPJGE.DNDDFBCEICN ?? fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN;
		case OIBGDOCOIBC.MultiPartBody:
		{
			if (NFDEHDMKFDG)
			{
				return fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN;
			}
			GIINKEMJOJA gIINKEMJOJA2 = fOLIEOFGDCF.AOHCGJCCECN(FHFIDDKAMJC);
			if (gIINKEMJOJA2 != null)
			{
				return gIINKEMJOJA2.BHHDFGNPJGE.DNDDFBCEICN;
			}
			Debug.LogError($"配置错误： 主体 id {fOLIEOFGDCF.GPNEDNDNELJ} 找不到 子部件 childId {FHFIDDKAMJC} 使用主体进行容错");
			return fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN;
		}
		case OIBGDOCOIBC.CameraEffectRoot:
			if (Singleton<OGNDAJIEOHA>.Instance?.IMGJCKONECM?.KPLCJBKBDIC != null)
			{
				return Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.KPLCJBKBDIC.MDLHGGKNLML(CPGAMMLPOOP.eSkill)?.position ?? Vector3.zero;
			}
			if (NFDEHDMKFDG)
			{
				if (!(Camera.main == null))
				{
					return Camera.main.transform.position;
				}
				return Vector3.zero;
			}
			break;
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
			return GLHBOKJOJNL(MEDPCNCAIFM, IEELGIJIDAL.JBHCKKDDAOO, EKLFLBOKLGH);
		case OIBGDOCOIBC.BattleItem:
		{
			CLLPPPOHJCM cLLPPPOHJCM = nKJHNPPDCKA?.BJNINIMICCC(KOKKEMABOMA, MEDPCNCAIFM?.FOJAPDMNOAP ?? 0);
			if (cLLPPPOHJCM == null)
			{
				Debug.LogError($"物件为空 无法获取节点位置 {KFBFEDAPKKB}");
				return IEELGIJIDAL.JBHCKKDDAOO;
			}
			return OPFIDFOLGOB(cLLPPPOHJCM.AEMIODFJKKJ, PIMILFHPNJI.ChestNode, 0L).OPADFCOKLIM;
		}
		case OIBGDOCOIBC.TriggerBuffOwner:
		{
			FOLIEOFGDCF fOLIEOFGDCF2 = MEDPCNCAIFM.GPNGAKCBBHE;
			if (fOLIEOFGDCF2 == null)
			{
				Debug.LogError("选择为触发当前技能的buff持有者 但buff持有者为空 选择使用施法者容错");
				return fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN;
			}
			return OPFIDFOLGOB(fOLIEOFGDCF2, PIMILFHPNJI.RoleFootRootNode).OPADFCOKLIM;
		}
		case OIBGDOCOIBC.BattleFieldCenterGrid:
		{
			int pFNPEEJGDCC = MEDPCNCAIFM.BNFMIPDHKBK;
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(pFNPEEJGDCC);
			int num = (pJMCJFAEDFP.KCEBGBAJOJJ + pJMCJFAEDFP.OCOKJBLDFFD) / 2;
			int num2 = (pJMCJFAEDFP.AFLNLPINBHC + pJMCJFAEDFP.BEMNKOPKJAG) / 2;
			return pJMCJFAEDFP.KOABAJHAPNJ((ushort)num, (ushort)num2).DNDDFBCEICN;
		}
		}
		throw new Exception($"无法获取节点位置 {KFBFEDAPKKB}");
	}

	public static bool KOONIKCJGCB(GradeEffectConfig[] KJLDMPIDMEC, uint MFEDIPDEJIO, out GradeEffectConfig BPPGFOMCOOJ)
	{
		if (KJLDMPIDMEC != null && KJLDMPIDMEC.Length != 0)
		{
			for (int i = 0; i < KJLDMPIDMEC.Length; i++)
			{
				GradeEffectConfig gradeEffectConfig = KJLDMPIDMEC[i];
				Vector2Int gradeRange = gradeEffectConfig.GradeRange;
				if (gradeRange.x <= MFEDIPDEJIO)
				{
					ulong num = MFEDIPDEJIO;
					gradeRange = gradeEffectConfig.GradeRange;
					if ((long)num <= (long)gradeRange.y)
					{
						BPPGFOMCOOJ = gradeEffectConfig;
						return true;
					}
				}
			}
		}
		BPPGFOMCOOJ = default;
		return false;
	}

	private static bool FCFHFFHLLOI(BFMOFAPDGPC JMKHLOFFJFJ, out List<long> FCCLKAPJDNH)
	{
		FCCLKAPJDNH = global::CBJBMMNFNCJ<List<long>>.BPNNBLKPKGL();
		FCCLKAPJDNH.Clear();
		foreach (LFFDHJPLGPD item in JMKHLOFFJFJ.FKAKMCJCOMF)
		{
			FCCLKAPJDNH.Add(item.AFAIODMAPHE.NNABKFKCLGO);
		}
		return FCCLKAPJDNH.Count > 0;
	}

	public static string NDDPCPJPECF(string PMJNOBKECCA, bool EAJJOCAOHMK)
	{
		if (EAJJOCAOHMK && (DebugCenter.BGCHEGAFLBB(EBCNKEFEGNE.LowLODMode) || (IFONOONFFFM.NINHLFCPPEE && IFONOONFFFM.DHJHGPKPPKI() && IFONOONFFFM.CEDDLMPJLJD())))
		{
			return PMJNOBKECCA + "_Low";
		}
		return PMJNOBKECCA;
	}

	public static int LCIAOBJOMHJ(int JFDBEBMJNEE, int PKJCOBCGOLD, int GEHEJEKGCGI, JECEHEFJDCF KBCJBOFBAHJ)
	{
		switch (KBCJBOFBAHJ)
		{
		case JECEHEFJDCF.None:
			return 0;
		case JECEHEFJDCF.FixTime:
			if (PKJCOBCGOLD == 0)
			{
				return 0;
			}
			if (GEHEJEKGCGI == 0 || GEHEJEKGCGI == 1)
			{
				return 0;
			}
			return PKJCOBCGOLD / (GEHEJEKGCGI - 1) * JFDBEBMJNEE;
		case JECEHEFJDCF.RandomTime:
		{
			if (PKJCOBCGOLD == 0)
			{
				return 0;
			}
			if (GEHEJEKGCGI == 0)
			{
				return 0;
			}
			int num = PKJCOBCGOLD / GEHEJEKGCGI;
			return new System.Random().Next(JFDBEBMJNEE * num, (JFDBEBMJNEE + 1) * num);
		}
		case JECEHEFJDCF.FixedInterval:
			return PKJCOBCGOLD;
		default:
			return 0;
		}
	}

	public static Vector3 GLHBOKJOJNL(GDEKFHEBPLB MEDPCNCAIFM, Vector3 KNMLOFDOKMF, int EKLFLBOKLGH)
	{
		int pFNPEEJGDCC = MEDPCNCAIFM.BNFMIPDHKBK;
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(pFNPEEJGDCC);
		NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(MEDPCNCAIFM.ADAMADEHEIE);
		List<NCNLJOAEJGK> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		PLDNADKNAIA.Clear();
		HOOKCBGHHLC hOOKCBGHHLC = MEDPCNCAIFM.GNDOEIPPEHC;
		NCNLJOAEJGK nCNLJOAEJGK2 = MEDPCNCAIFM.HDNOFLPMLOE.BHHDFGNPJGE;
		if (hOOKCBGHHLC.EFCKECFGBJO.HOGLEHGEDLB == 10)
		{
			nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE(MEDPCNCAIFM.CPMCNMMLGNH);
		}
		float iMBDBDFDNLH = GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, nCNLJOAEJGK.FIKBKOKEOIB - nCNLJOAEJGK2.FIKBKOKEOIB);
		CNCNIMPHOAM.ELAEOKOONPP(pJMCJFAEDFP, nCNLJOAEJGK, fix64.MEKONCAOKFG(iMBDBDFDNLH), hOOKCBGHHLC.EFCKECFGBJO, ref PLDNADKNAIA, (int)hOOKCBGHHLC.ANJJMECMLCM, nCNLJOAEJGK2, (CNCNIMPHOAM.KIODIPANMDI?)null);
		Vector3 result = KNMLOFDOKMF;
		if (PLDNADKNAIA.Count > 0)
		{
			int index = (int)((uint)(MEDPCNCAIFM.ADAMADEHEIE + nCNLJOAEJGK2.GPNEDNDNELJ + MEDPCNCAIFM.LOEMDIFCDGE + EKLFLBOKLGH) % PLDNADKNAIA.Count);
			result = PLDNADKNAIA.get_Item(index).DNDDFBCEICN;
		}
		global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.ReleaseGlobal(PLDNADKNAIA);
		return result;
	}

	public static Vector3 EPMPEPIFNOK(Transform KAIONAMHFHK, Vector3 BELBFACBIAH, Vector3 NBNLMDPHNNK)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_0003: Unknown opcode: 0xC0*/;
	}

	public static string ODJHEHGFJAO<T>(T IMBDBDFDNLH)
	{
		LabelTextAttribute customAttribute = typeof(T).GetField(IMBDBDFDNLH.ToString()).GetCustomAttribute<LabelTextAttribute>();
		if (customAttribute != null)
		{
			return customAttribute.Text;
		}
		return IMBDBDFDNLH.ToString();
	}

	public static Vector3 DJNMCDNMBEA(Vector3 CONEILLICCH, Vector3 IHGGDAAAJIO, ENCNFDNCNNN IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null && IEELGIJIDAL.JLJJLHALGAD != null)
		{
			Vector3 nNPJDFNAOIN = IHGGDAAAJIO - CONEILLICCH;
			int num = KBEBLHEANKM.PFFFIPBMDJH(CONEILLICCH, 10000f, KBEBLHEANKM.KAELPOHMDKC(), nNPJDFNAOIN, NEKCDOBJNHP);
			if (num > 0)
			{
				int num2 = Math.Min(num, NEKCDOBJNHP.Length);
				if (IEELGIJIDAL.JLJJLHALGAD is GameObject { transform: var transform })
				{
					for (int i = 0; i < num2; i++)
					{
						if (NEKCDOBJNHP[i].transform != null && NEKCDOBJNHP[i].transform.IsChildOf(transform))
						{
							return NEKCDOBJNHP[i].point;
						}
					}
				}
			}
		}
		return IHGGDAAAJIO;
	}

	public static string BKHMDCAFBGP(DDCPHGEJJEK GDOKHMHOCKH, string NIMLAOKOEIM, string[] OCNMGAPDIGE)
	{
		if (GDOKHMHOCKH == DDCPHGEJJEK.Random && OCNMGAPDIGE != null && OCNMGAPDIGE.Length != 0)
		{
			string text = OCNMGAPDIGE[UnityEngine.Random.Range(0, OCNMGAPDIGE.Length)];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			NKPCJIMOOLG.NHADPLDNKPF("EffectBehaviourUtils random effect path is empty. Use default path: $" + NIMLAOKOEIM);
		}
		return NIMLAOKOEIM;
	}

	public static BGMCPKPNDBJ OPFIDFOLGOB(ENCNFDNCNNN EDMCGLEJNAP, PIMILFHPNJI MDOCGFNIDFG, long IHCHOJFOAAJ)
	{
		if (EDMCGLEJNAP != null)
		{
			PNKNHPBGGFG pNKNHPBGGFG = EDMCGLEJNAP.MPJKALMKEDE(MDOCGFNIDFG);
			if (pNKNHPBGGFG != null && pNKNHPBGGFG.EEICGDNBCHC != null)
			{
				return new BGMCPKPNDBJ(pNKNHPBGGFG.EEICGDNBCHC);
			}
			Debug.LogError($"@生蚝 {EDMCGLEJNAP.GetType()} {IHCHOJFOAAJ} {EDMCGLEJNAP.JLJJLHALGAD} 找不到逻辑节点{ODJHEHGFJAO(MDOCGFNIDFG)}！", EDMCGLEJNAP.JLJJLHALGAD);
		}
		else
		{
			Debug.LogError("找不到逻辑节点" + ODJHEHGFJAO(MDOCGFNIDFG));
		}
		return default;
	}

	public static BGMCPKPNDBJ OPFIDFOLGOB(FOLIEOFGDCF HLENOEFFOKD, PIMILFHPNJI MDOCGFNIDFG)
	{
		if (HLENOEFFOKD == null)
		{
			Debug.LogError("角色为空 找不到逻辑节点" + ODJHEHGFJAO(MDOCGFNIDFG));
			return default;
		}
		return OPFIDFOLGOB(HLENOEFFOKD.JILALONNJLE, MDOCGFNIDFG, HLENOEFFOKD.GPNEDNDNELJ);
	}

	public static Transform POLMOPJNBAA(bool NFDEHDMKFDG, GDEKFHEBPLB MEDPCNCAIFM, IKCHAJCEOOO IEELGIJIDAL, OIBGDOCOIBC KFBFEDAPKKB, PIMILFHPNJI MDOCGFNIDFG, uint FHFIDDKAMJC, uint KOKKEMABOMA)
	{
		NKJHNPPDCKA nKJHNPPDCKA = MEDPCNCAIFM.HHKICOLFNLJ;
		FOLIEOFGDCF fOLIEOFGDCF = nKJHNPPDCKA.JAPGGCOHGOO;
		switch (KFBFEDAPKKB)
		{
		case OIBGDOCOIBC.CasterVolleySummon:
			return PEDHBHMDBEG(DynamicSkillEffectRoute.KLAPECIODPM(MEDPCNCAIFM) ?? fOLIEOFGDCF, MDOCGFNIDFG);
		case OIBGDOCOIBC.MakerGrid:
			return null;
		case OIBGDOCOIBC.TargetGrid:
			return null;
		case OIBGDOCOIBC.Maker:
			if (nKJHNPPDCKA.MINFHMOFCML())
			{
				return PEDHBHMDBEG(nKJHNPPDCKA.LLPDLPJILLM, MDOCGFNIDFG);
			}
			return PEDHBHMDBEG(fOLIEOFGDCF, MDOCGFNIDFG);
		case OIBGDOCOIBC.Target:
			if (IEELGIJIDAL.NLCEOGLCJCH == IKCHAJCEOOO.ILNCIEAIMOH.Role)
			{
				if (IEELGIJIDAL.MEPGNAHLAMK != null)
				{
					if (IEELGIJIDAL.EKOGLCCPAPK != 0L)
					{
						GIINKEMJOJA gIINKEMJOJA3 = IEELGIJIDAL.MEPGNAHLAMK.LJLHJLABMOC(IEELGIJIDAL.EKOGLCCPAPK);
						if (gIINKEMJOJA3 != null)
						{
							return PEDHBHMDBEG(gIINKEMJOJA3, MDOCGFNIDFG);
						}
					}
					return PEDHBHMDBEG(IEELGIJIDAL.MEPGNAHLAMK, MDOCGFNIDFG);
				}
			}
			else if (IEELGIJIDAL.NLCEOGLCJCH == IKCHAJCEOOO.ILNCIEAIMOH.Point)
			{
				return null;
			}
			Debug.LogError("目标并不是角色却尝试获取角色模型节点！！");
			return null;
		case OIBGDOCOIBC.Camera:
			if ((object)Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE != null)
			{
				return Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE.transform;
			}
			break;
		case OIBGDOCOIBC.MultiMainBody:
			if (fOLIEOFGDCF != null)
			{
				return PEDHBHMDBEG(fOLIEOFGDCF, MDOCGFNIDFG);
			}
			break;
		case OIBGDOCOIBC.MultiPartBody:
		{
			if (NFDEHDMKFDG)
			{
				GIINKEMJOJA gIINKEMJOJA = fOLIEOFGDCF.AOHCGJCCECN(FHFIDDKAMJC);
				if (gIINKEMJOJA != null)
				{
					return PEDHBHMDBEG(gIINKEMJOJA, MDOCGFNIDFG);
				}
				return PEDHBHMDBEG(fOLIEOFGDCF, MDOCGFNIDFG);
			}
			GIINKEMJOJA gIINKEMJOJA2 = nKJHNPPDCKA.AOHCGJCCECN(FHFIDDKAMJC);
			if (gIINKEMJOJA2 != null)
			{
				return PEDHBHMDBEG(gIINKEMJOJA2, MDOCGFNIDFG);
			}
			Debug.LogError($"配置错误： 主体 id {fOLIEOFGDCF.GPNEDNDNELJ} 找不到 子部件 childId {FHFIDDKAMJC} 使用主体进行容错");
			return PEDHBHMDBEG(fOLIEOFGDCF, MDOCGFNIDFG);
		}
		case OIBGDOCOIBC.CameraEffectRoot:
			if (Singleton<OGNDAJIEOHA>.Instance?.IMGJCKONECM?.KPLCJBKBDIC != null)
			{
				return Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.KPLCJBKBDIC.MDLHGGKNLML(CPGAMMLPOOP.eSkill);
			}
			if (NFDEHDMKFDG)
			{
				if (!(Camera.main == null))
				{
					return Camera.main.transform;
				}
				return null;
			}
			break;
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
			return null;
		case OIBGDOCOIBC.BattleItem:
		{
			CLLPPPOHJCM cLLPPPOHJCM = nKJHNPPDCKA?.BJNINIMICCC(KOKKEMABOMA, MEDPCNCAIFM?.FOJAPDMNOAP ?? 0);
			if (cLLPPPOHJCM == null)
			{
				Debug.LogError("物件为空 无法获取节点 " + ODJHEHGFJAO(KFBFEDAPKKB) + " " + ODJHEHGFJAO(MDOCGFNIDFG));
				return null;
			}
			return PEDHBHMDBEG(cLLPPPOHJCM.AEMIODFJKKJ, MDOCGFNIDFG, 0L);
		}
		case OIBGDOCOIBC.TriggerBuffOwner:
		{
			FOLIEOFGDCF fOLIEOFGDCF2 = MEDPCNCAIFM.GPNGAKCBBHE;
			if (fOLIEOFGDCF2 == null)
			{
				Debug.LogError("选择为触发当前技能的buff持有者 但buff持有者为空 选择使用施法者容错");
				return PEDHBHMDBEG(fOLIEOFGDCF, MDOCGFNIDFG);
			}
			return PEDHBHMDBEG(fOLIEOFGDCF2, MDOCGFNIDFG);
		}
		case OIBGDOCOIBC.BattleFieldCenterGrid:
			return null;
		}
		throw new Exception("无法获取节点 " + ODJHEHGFJAO(KFBFEDAPKKB) + " " + ODJHEHGFJAO(MDOCGFNIDFG));
	}

	public EBCJPHEPGME()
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

	public static Vector3 EPMPEPIFNOK(BGMCPKPNDBJ KAIONAMHFHK, Vector3 BELBFACBIAH, bool KMIKDPNGDNF)
	{
		if (KMIKDPNGDNF)
		{
			return KAIONAMHFHK.OPADFCOKLIM + BELBFACBIAH;
		}
		return KAIONAMHFHK.OPADFCOKLIM + KAIONAMHFHK.LLKOLAIIBDB * BELBFACBIAH;
	}

	public static Transform PEDHBHMDBEG(FOLIEOFGDCF HLENOEFFOKD, PIMILFHPNJI MDOCGFNIDFG)
	{
		if (HLENOEFFOKD == null)
		{
			Debug.LogError("角色为空 找不到逻辑节点" + ODJHEHGFJAO(MDOCGFNIDFG));
			return null;
		}
		return PEDHBHMDBEG(HLENOEFFOKD.JILALONNJLE, MDOCGFNIDFG, HLENOEFFOKD.GPNEDNDNELJ);
	}

	public static BGMCPKPNDBJ OJFJEEPGFJH(bool NFDEHDMKFDG, GDEKFHEBPLB MEDPCNCAIFM, IKCHAJCEOOO IEELGIJIDAL, OIBGDOCOIBC KFBFEDAPKKB, PIMILFHPNJI MDOCGFNIDFG, uint FHFIDDKAMJC, int EKLFLBOKLGH, uint KOKKEMABOMA)
	{
		NKJHNPPDCKA nKJHNPPDCKA = MEDPCNCAIFM.HHKICOLFNLJ;
		FOLIEOFGDCF fOLIEOFGDCF = nKJHNPPDCKA.JAPGGCOHGOO;
		switch (KFBFEDAPKKB)
		{
		case OIBGDOCOIBC.CasterVolleySummon:
			return new BGMCPKPNDBJ((DynamicSkillEffectRoute.KLAPECIODPM(MEDPCNCAIFM) ?? fOLIEOFGDCF).BHHDFGNPJGE.DNDDFBCEICN);
		case OIBGDOCOIBC.Maker:
		case OIBGDOCOIBC.MakerGrid:
			if (NFDEHDMKFDG)
			{
				if (nKJHNPPDCKA.MINFHMOFCML())
				{
					return OPFIDFOLGOB(nKJHNPPDCKA.LLPDLPJILLM, PIMILFHPNJI.RoleFootRootNode);
				}
				return OPFIDFOLGOB(fOLIEOFGDCF, PIMILFHPNJI.RoleFootRootNode);
			}
			if (nKJHNPPDCKA.MINFHMOFCML())
			{
				return new BGMCPKPNDBJ(nKJHNPPDCKA.LLPDLPJILLM.BHHDFGNPJGE.DNDDFBCEICN);
			}
			return new BGMCPKPNDBJ(fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN);
		case OIBGDOCOIBC.Target:
		case OIBGDOCOIBC.TargetGrid:
			if (NFDEHDMKFDG)
			{
				return OPFIDFOLGOB(IEELGIJIDAL.MEPGNAHLAMK, PIMILFHPNJI.RoleFootRootNode);
			}
			if (IEELGIJIDAL.NLCEOGLCJCH == IKCHAJCEOOO.ILNCIEAIMOH.Point)
			{
				return new BGMCPKPNDBJ(IEELGIJIDAL.JBHCKKDDAOO);
			}
			if (IEELGIJIDAL.EKOGLCCPAPK != 0L)
			{
				GIINKEMJOJA gIINKEMJOJA = IEELGIJIDAL.MEPGNAHLAMK.LJLHJLABMOC(IEELGIJIDAL.EKOGLCCPAPK);
				if (gIINKEMJOJA != null)
				{
					return new BGMCPKPNDBJ(gIINKEMJOJA.BHHDFGNPJGE.DNDDFBCEICN);
				}
			}
			return new BGMCPKPNDBJ(IEELGIJIDAL);
		case OIBGDOCOIBC.Camera:
			if ((object)Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE != null)
			{
				return new BGMCPKPNDBJ(Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE.transform);
			}
			break;
		case OIBGDOCOIBC.MultiMainBody:
			if (fOLIEOFGDCF != null)
			{
				return new BGMCPKPNDBJ(fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN);
			}
			break;
		case OIBGDOCOIBC.MultiPartBody:
		{
			if (NFDEHDMKFDG)
			{
				fOLIEOFGDCF.AOHCGJCCECN(FHFIDDKAMJC);
				return new BGMCPKPNDBJ(fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN);
			}
			GIINKEMJOJA gIINKEMJOJA2 = nKJHNPPDCKA.AOHCGJCCECN(FHFIDDKAMJC);
			if (gIINKEMJOJA2 != null)
			{
				return new BGMCPKPNDBJ(gIINKEMJOJA2.BHHDFGNPJGE.DNDDFBCEICN);
			}
			Debug.LogError($"配置错误： 主体 id {fOLIEOFGDCF.GPNEDNDNELJ} 找不到 子部件 childId {FHFIDDKAMJC} 使用主体进行容错");
			return new BGMCPKPNDBJ(fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN);
		}
		case OIBGDOCOIBC.CameraEffectRoot:
			if (Singleton<OGNDAJIEOHA>.Instance?.IMGJCKONECM?.KPLCJBKBDIC != null)
			{
				return new BGMCPKPNDBJ(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.KPLCJBKBDIC.MDLHGGKNLML(CPGAMMLPOOP.eSkill));
			}
			if (NFDEHDMKFDG && Camera.main != null)
			{
				return new BGMCPKPNDBJ(Camera.main.transform);
			}
			break;
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
			return new BGMCPKPNDBJ(GLHBOKJOJNL(MEDPCNCAIFM, IEELGIJIDAL.JBHCKKDDAOO, EKLFLBOKLGH));
		case OIBGDOCOIBC.BattleItem:
		{
			CLLPPPOHJCM cLLPPPOHJCM = nKJHNPPDCKA?.BJNINIMICCC(KOKKEMABOMA, MEDPCNCAIFM?.FOJAPDMNOAP ?? 0);
			if (cLLPPPOHJCM == null)
			{
				Debug.LogError("物件为空 无法获取节点 " + ODJHEHGFJAO(KFBFEDAPKKB) + " " + ODJHEHGFJAO(MDOCGFNIDFG));
				return new BGMCPKPNDBJ(IEELGIJIDAL);
			}
			return OPFIDFOLGOB(cLLPPPOHJCM.AEMIODFJKKJ, PIMILFHPNJI.ChestNode, 0L);
		}
		case OIBGDOCOIBC.TriggerBuffOwner:
		{
			FOLIEOFGDCF fOLIEOFGDCF2 = MEDPCNCAIFM.GPNGAKCBBHE;
			if (fOLIEOFGDCF2 == null)
			{
				Debug.LogError("选择为触发当前技能的buff持有者 但buff持有者为空 选择使用施法者容错");
				return OPFIDFOLGOB(fOLIEOFGDCF, PIMILFHPNJI.RoleFootRootNode);
			}
			return OPFIDFOLGOB(fOLIEOFGDCF2, PIMILFHPNJI.RoleFootRootNode);
		}
		case OIBGDOCOIBC.BattleFieldCenterGrid:
		{
			int pFNPEEJGDCC = MEDPCNCAIFM.BNFMIPDHKBK;
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(pFNPEEJGDCC);
			int num = (pJMCJFAEDFP.KCEBGBAJOJJ + pJMCJFAEDFP.OCOKJBLDFFD) / 2;
			int num2 = (pJMCJFAEDFP.AFLNLPINBHC + pJMCJFAEDFP.BEMNKOPKJAG) / 2;
			return new BGMCPKPNDBJ(pJMCJFAEDFP.KOABAJHAPNJ((ushort)num, (ushort)num2).DNDDFBCEICN);
		}
		}
		throw new Exception("无法获取节点 " + ODJHEHGFJAO(KFBFEDAPKKB) + " " + ODJHEHGFJAO(MDOCGFNIDFG));
	}

	public static void KFJALABNBPK(bool MJMBCCPLBKD, BFMOFAPDGPC JMKHLOFFJFJ, AFLIOCOOMLP MEEEPLDGHBJ, out IList<FOLIEOFGDCF> IGHLMIFCDPC, out IList<string> GKPCIOPGANA)
	{
		IGHLMIFCDPC = null;
		GKPCIOPGANA = null;
		if ((!MEEEPLDGHBJ.IMEHFOJFKKB.NPMIOJPAAME & MJMBCCPLBKD) && FCFHFFHLLOI(JMKHLOFFJFJ, out var FCCLKAPJDNH))
		{
			MEEEPLDGHBJ.IMEHFOJFKKB.ABEJGPBLGOF.LDDEOKJLFDL(FCCLKAPJDNH, MEEEPLDGHBJ.IMEHFOJFKKB.HMCIPCHCCCH, out IGHLMIFCDPC, out GKPCIOPGANA);
		}
	}

	public static void AFPGLLODOFM(bool MJMBCCPLBKD, BFMOFAPDGPC JMKHLOFFJFJ, AFLIOCOOMLP MEEEPLDGHBJ, out IList<FOLIEOFGDCF> IGHLMIFCDPC, out HGABJMLHEJE[] PIKNFDIEKAG)
	{
		if ((!MEEEPLDGHBJ.IMEHFOJFKKB.NPMIOJPAAME & MJMBCCPLBKD) && FCFHFFHLLOI(JMKHLOFFJFJ, out var FCCLKAPJDNH))
		{
			int num = MEEEPLDGHBJ.IMEHFOJFKKB.ABEJGPBLGOF.LDDEOKJLFDL(FCCLKAPJDNH, MEEEPLDGHBJ.IMEHFOJFKKB.HMCIPCHCCCH, out IGHLMIFCDPC, out var DPNDBEBCAGB);
			if (num > 0)
			{
				PIKNFDIEKAG = new HGABJMLHEJE[num];
				for (int i = 0; i < num; i++)
				{
					PIKNFDIEKAG[i] = MEEEPLDGHBJ.MAGALKNMLEJ(DPNDBEBCAGB.get_Item(i), 0f);
				}
			}
			else
			{
				PIKNFDIEKAG = Array.Empty<HGABJMLHEJE>();
			}
		}
		else
		{
			PIKNFDIEKAG = Array.Empty<HGABJMLHEJE>();
			IGHLMIFCDPC = Array.Empty<FOLIEOFGDCF>();
		}
	}

	public static Transform PEDHBHMDBEG(GIINKEMJOJA BNNFONMDHPI, PIMILFHPNJI MDOCGFNIDFG)
	{
		if (BNNFONMDHPI == null)
		{
			Debug.LogError("子部件为空");
			return null;
		}
		return PEDHBHMDBEG(BNNFONMDHPI.KANGBKKPBOB(), MDOCGFNIDFG, BNNFONMDHPI.GPNEDNDNELJ);
	}

	public static Vector3 DJNMCDNMBEA(Vector3 CONEILLICCH, Vector3 IHGGDAAAJIO, GameObject OIEPJCEEFEJ)
	{
		Vector3 nNPJDFNAOIN = IHGGDAAAJIO - CONEILLICCH;
		KBEBLHEANKM.GFEKCFKIKHP(CONEILLICCH, 10000f, LayerMask.GetMask("TargetPicker", "Enemy", "Friend", "Ground"), nNPJDFNAOIN, out var PFMMHOHNIAA);
		if (PFMMHOHNIAA.collider == null || PFMMHOHNIAA.collider.gameObject != OIEPJCEEFEJ)
		{
			return IHGGDAAAJIO;
		}
		return PFMMHOHNIAA.point;
	}

	public static BGMCPKPNDBJ CODPCDNOOMJ(bool NFDEHDMKFDG, GDEKFHEBPLB MEDPCNCAIFM, IKCHAJCEOOO IEELGIJIDAL, OIBGDOCOIBC KFBFEDAPKKB, PIMILFHPNJI MDOCGFNIDFG, uint FHFIDDKAMJC, int EKLFLBOKLGH, uint KOKKEMABOMA)
	{
		NKJHNPPDCKA nKJHNPPDCKA = MEDPCNCAIFM.HHKICOLFNLJ;
		FOLIEOFGDCF fOLIEOFGDCF = nKJHNPPDCKA.JAPGGCOHGOO;
		switch (KFBFEDAPKKB)
		{
		case OIBGDOCOIBC.CasterVolleySummon:
			return OPFIDFOLGOB(DynamicSkillEffectRoute.KLAPECIODPM(MEDPCNCAIFM) ?? fOLIEOFGDCF, MDOCGFNIDFG);
		case OIBGDOCOIBC.MakerGrid:
			if (NFDEHDMKFDG)
			{
				if (nKJHNPPDCKA.MINFHMOFCML())
				{
					return OPFIDFOLGOB(nKJHNPPDCKA.LLPDLPJILLM, PIMILFHPNJI.RoleFootRootNode);
				}
				return OPFIDFOLGOB(fOLIEOFGDCF, PIMILFHPNJI.RoleFootRootNode);
			}
			if (nKJHNPPDCKA.MINFHMOFCML())
			{
				return new BGMCPKPNDBJ(nKJHNPPDCKA.LLPDLPJILLM.BHHDFGNPJGE.DNDDFBCEICN);
			}
			return new BGMCPKPNDBJ(fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN);
		case OIBGDOCOIBC.TargetGrid:
			if (NFDEHDMKFDG)
			{
				return OPFIDFOLGOB(IEELGIJIDAL.MEPGNAHLAMK, PIMILFHPNJI.RoleFootRootNode);
			}
			if (IEELGIJIDAL.NLCEOGLCJCH == IKCHAJCEOOO.ILNCIEAIMOH.Point)
			{
				return new BGMCPKPNDBJ(IEELGIJIDAL.JBHCKKDDAOO);
			}
			if (IEELGIJIDAL.EKOGLCCPAPK != 0L)
			{
				GIINKEMJOJA gIINKEMJOJA4 = IEELGIJIDAL.MEPGNAHLAMK.LJLHJLABMOC(IEELGIJIDAL.EKOGLCCPAPK);
				if (gIINKEMJOJA4 != null)
				{
					return new BGMCPKPNDBJ(gIINKEMJOJA4.BHHDFGNPJGE.DNDDFBCEICN);
				}
			}
			return new BGMCPKPNDBJ(IEELGIJIDAL);
		case OIBGDOCOIBC.Maker:
			if (nKJHNPPDCKA.MINFHMOFCML())
			{
				return OPFIDFOLGOB(nKJHNPPDCKA.LLPDLPJILLM, MDOCGFNIDFG);
			}
			return OPFIDFOLGOB(fOLIEOFGDCF, MDOCGFNIDFG);
		case OIBGDOCOIBC.Target:
			if (IEELGIJIDAL.NLCEOGLCJCH == IKCHAJCEOOO.ILNCIEAIMOH.Role)
			{
				if (IEELGIJIDAL.MEPGNAHLAMK != null)
				{
					if (IEELGIJIDAL.EKOGLCCPAPK != 0L)
					{
						GIINKEMJOJA gIINKEMJOJA = IEELGIJIDAL.MEPGNAHLAMK.LJLHJLABMOC(IEELGIJIDAL.EKOGLCCPAPK);
						if (gIINKEMJOJA != null)
						{
							return OPFIDFOLGOB(gIINKEMJOJA, MDOCGFNIDFG);
						}
					}
					return OPFIDFOLGOB(IEELGIJIDAL.MEPGNAHLAMK, MDOCGFNIDFG);
				}
			}
			else if (IEELGIJIDAL.NLCEOGLCJCH == IKCHAJCEOOO.ILNCIEAIMOH.Point)
			{
				return new BGMCPKPNDBJ(IEELGIJIDAL);
			}
			Debug.LogError("目标并不是角色却尝试获取角色模型节点！！");
			return new BGMCPKPNDBJ(IEELGIJIDAL);
		case OIBGDOCOIBC.Camera:
			if ((object)Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE != null)
			{
				return new BGMCPKPNDBJ(Singleton<INILNBIPACN>.Instance.IDIFDAKBCOE.transform);
			}
			break;
		case OIBGDOCOIBC.MultiMainBody:
			if (fOLIEOFGDCF != null)
			{
				return OPFIDFOLGOB(fOLIEOFGDCF, MDOCGFNIDFG);
			}
			break;
		case OIBGDOCOIBC.MultiPartBody:
		{
			if (NFDEHDMKFDG)
			{
				GIINKEMJOJA gIINKEMJOJA2 = fOLIEOFGDCF.AOHCGJCCECN(FHFIDDKAMJC);
				if (gIINKEMJOJA2 != null)
				{
					return OPFIDFOLGOB(gIINKEMJOJA2, MDOCGFNIDFG);
				}
				return OPFIDFOLGOB(fOLIEOFGDCF, MDOCGFNIDFG);
			}
			GIINKEMJOJA gIINKEMJOJA3 = nKJHNPPDCKA.AOHCGJCCECN(FHFIDDKAMJC);
			if (gIINKEMJOJA3 != null)
			{
				return OPFIDFOLGOB(gIINKEMJOJA3, MDOCGFNIDFG);
			}
			Debug.LogError($"配置错误： 主体 id {fOLIEOFGDCF.GPNEDNDNELJ} 找不到 子部件 childId {FHFIDDKAMJC} 使用主体进行容错");
			return OPFIDFOLGOB(fOLIEOFGDCF, MDOCGFNIDFG);
		}
		case OIBGDOCOIBC.CameraEffectRoot:
			if (Singleton<OGNDAJIEOHA>.Instance?.IMGJCKONECM?.KPLCJBKBDIC != null)
			{
				return new BGMCPKPNDBJ(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.KPLCJBKBDIC.MDLHGGKNLML(CPGAMMLPOOP.eSkill));
			}
			if (NFDEHDMKFDG && Camera.main != null)
			{
				return new BGMCPKPNDBJ(Camera.main.transform);
			}
			break;
		case OIBGDOCOIBC.SkillRangeShapeRandomGrid:
			return new BGMCPKPNDBJ(GLHBOKJOJNL(MEDPCNCAIFM, IEELGIJIDAL.JBHCKKDDAOO, EKLFLBOKLGH));
		case OIBGDOCOIBC.BattleItem:
		{
			CLLPPPOHJCM cLLPPPOHJCM = nKJHNPPDCKA?.BJNINIMICCC(KOKKEMABOMA, MEDPCNCAIFM?.FOJAPDMNOAP ?? 0);
			if (cLLPPPOHJCM == null)
			{
				Debug.LogError("物件为空 无法获取节点 " + ODJHEHGFJAO(KFBFEDAPKKB) + " " + ODJHEHGFJAO(MDOCGFNIDFG));
				return new BGMCPKPNDBJ(IEELGIJIDAL);
			}
			return OPFIDFOLGOB(cLLPPPOHJCM.AEMIODFJKKJ, MDOCGFNIDFG, 0L);
		}
		case OIBGDOCOIBC.TriggerBuffOwner:
		{
			FOLIEOFGDCF fOLIEOFGDCF2 = MEDPCNCAIFM.GPNGAKCBBHE;
			if (fOLIEOFGDCF2 == null)
			{
				Debug.LogError("选择为触发当前技能的buff持有者 但buff持有者为空 选择使用施法者容错");
				return OPFIDFOLGOB(fOLIEOFGDCF, MDOCGFNIDFG);
			}
			return OPFIDFOLGOB(fOLIEOFGDCF2, MDOCGFNIDFG);
		}
		case OIBGDOCOIBC.BattleFieldCenterGrid:
		{
			int pFNPEEJGDCC = MEDPCNCAIFM.BNFMIPDHKBK;
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(pFNPEEJGDCC);
			int num = (pJMCJFAEDFP.KCEBGBAJOJJ + pJMCJFAEDFP.OCOKJBLDFFD) / 2;
			int num2 = (pJMCJFAEDFP.AFLNLPINBHC + pJMCJFAEDFP.BEMNKOPKJAG) / 2;
			return new BGMCPKPNDBJ(pJMCJFAEDFP.KOABAJHAPNJ((ushort)num, (ushort)num2).DNDDFBCEICN);
		}
		}
		throw new Exception("无法获取节点 " + ODJHEHGFJAO(KFBFEDAPKKB) + " " + ODJHEHGFJAO(MDOCGFNIDFG));
	}

	public static Transform PEDHBHMDBEG(ENCNFDNCNNN EDMCGLEJNAP, PIMILFHPNJI MDOCGFNIDFG, long IHCHOJFOAAJ)
	{
		if (EDMCGLEJNAP != null)
		{
			PNKNHPBGGFG pNKNHPBGGFG = EDMCGLEJNAP.MPJKALMKEDE(MDOCGFNIDFG);
			if (pNKNHPBGGFG != null && pNKNHPBGGFG.EEICGDNBCHC != null)
			{
				return pNKNHPBGGFG.EEICGDNBCHC;
			}
			Debug.LogError($"@生蚝 {EDMCGLEJNAP.GetType()} {IHCHOJFOAAJ} {EDMCGLEJNAP.JLJJLHALGAD} 找不到逻辑节点{ODJHEHGFJAO(MDOCGFNIDFG)}！", EDMCGLEJNAP.JLJJLHALGAD);
		}
		else
		{
			Debug.LogError("找不到逻辑节点" + ODJHEHGFJAO(MDOCGFNIDFG));
		}
		return null;
	}
}
