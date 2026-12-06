using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using GF2.Timeline;
using Google.Protobuf.Collections;
using Lobby.World;
using LogEngine;
using UI._3DModel.FacilityBarrack.FacilityLoungeModelInteract;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class BNBIEELLEML
{
	[CompilerGenerated]
	private sealed class PBNCGMOLKFC
	{
		public GameObject itemGameObject;

		internal bool HIEGPFMGACB(char c, int i)
		{
			if (c == 'P' && i + 1 < itemGameObject.name.Length && char.IsDigit(itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0)
			{
				return itemGameObject.name.get_Chars(i - 1) == '_';
			}
			return false;
		}

		public PBNCGMOLKFC()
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

	public static bool MOKABIGGLDM = true;

	public static Dictionary<uint, uint> NAFBHCIJFJI = new Dictionary<uint, uint>();

	public static bool PICLCNLIOEC = true;

	public static string OLPHGHFLCMI = "ClothRecordPartKey_{0}";

	public static bool HOJCICBCBJB(FOGKDJMNAMG IMLHJMNMDNG, FOGKDJMNAMG APCFKILEPDO)
	{
		if (IMLHJMNMDNG == null && APCFKILEPDO == null)
		{
			return true;
		}
		if (IMLHJMNMDNG == null || APCFKILEPDO == null)
		{
			return false;
		}
		if (IMLHJMNMDNG.NNLNCDFHMCM.Count != APCFKILEPDO.NNLNCDFHMCM.Count)
		{
			return false;
		}
		foreach (LPOKFKHMMPO item in IMLHJMNMDNG.NNLNCDFHMCM)
		{
			if (!APCFKILEPDO.NNLNCDFHMCM.Contains(item))
			{
				return false;
			}
		}
		if (IMLHJMNMDNG.INOJKGDIODI.Count != APCFKILEPDO.INOJKGDIODI.Count)
		{
			return false;
		}
		foreach (KeyValuePair<uint, LPOKFKHMMPO> item2 in IMLHJMNMDNG.INOJKGDIODI)
		{
			if (!APCFKILEPDO.INOJKGDIODI.ContainsKey(item2.Key))
			{
				return false;
			}
			if (!APCFKILEPDO.INOJKGDIODI[item2.Key].Equals(item2.Value))
			{
				return false;
			}
		}
		return true;
	}

	public static void KHIIIPDKHIF(PlayableDirector GJLMNAGABCP, ModelLgpBehaviour IEACMKBNCLB, OOEDOMCFFAM OKOHJMONMDH = null, bool DCPGPOMFNNA = true)
	{
		if (GJLMNAGABCP == null)
		{
			return;
		}
		PlayableAsset playableAsset = GJLMNAGABCP.playableAsset;
		if (!(playableAsset != null))
		{
			return;
		}
		foreach (PlayableBinding output in playableAsset.outputs)
		{
			if (!(output.outputTargetType == typeof(ModelLgpBehaviour)))
			{
				continue;
			}
			GJLMNAGABCP.SetGenericBinding(output.sourceObject, IEACMKBNCLB);
			if (OKOHJMONMDH == null)
			{
				continue;
			}
			LoadEffectTrack loadEffectTrack = output.sourceObject as LoadEffectTrack;
			if (!(loadEffectTrack != null))
			{
				continue;
			}
			foreach (TimelineClip clip in loadEffectTrack.GetClips())
			{
				if (clip.asset is LoadEffectClip loadEffectClip && DCPGPOMFNNA)
				{
					loadEffectClip.DLMMFBOMLCK(OKOHJMONMDH.HACANAMJBIG);
				}
			}
		}
	}

	public static void PBBKHEMLAHM(PlayableDirector GJLMNAGABCP, Animator ACGPHFICHPG, OOEDOMCFFAM OKOHJMONMDH, List<AnimationClip> CIGJAILODAJ)
	{
		if (GJLMNAGABCP == null || OKOHJMONMDH == null)
		{
			return;
		}
		PlayableAsset playableAsset = GJLMNAGABCP.playableAsset;
		if (!(playableAsset != null))
		{
			return;
		}
		foreach (PlayableBinding output in playableAsset.outputs)
		{
			if (!(output.outputTargetType == typeof(Animator)))
			{
				continue;
			}
			UnityEngine.Object genericBinding = GJLMNAGABCP.GetGenericBinding(output.sourceObject);
			if (genericBinding == null)
			{
				continue;
			}
			if (genericBinding is GameObject gameObject)
			{
				if (gameObject.GetComponent<Camera>() == null)
				{
					continue;
				}
			}
			else if (!(genericBinding is Animator animator) || animator.gameObject.GetComponent<Camera>() == null)
			{
				continue;
			}
			AnimationTrack animationTrack = output.sourceObject as AnimationTrack;
			if (animationTrack == null)
			{
				continue;
			}
			{
				foreach (TimelineClip clip in animationTrack.GetClips())
				{
					string displayName = clip.displayName;
					AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.DMGDHINPKAL(OKOHJMONMDH.HACANAMJBIG, displayName);
					if (animationClip != null)
					{
						CIGJAILODAJ?.Add(animationClip);
						if (clip.asset is AnimationPlayableAsset animationPlayableAsset)
						{
							animationPlayableAsset.clip = animationClip;
						}
					}
				}
				break;
			}
		}
	}

	public static List<T> KHGMCOKBBNE<T>(List<T> JPFCMHEDDEJ)
	{
		for (int num = JPFCMHEDDEJ.Count - 1; num > 0; num--)
		{
			int num2 = (int)Mathf.Floor(UnityEngine.Random.value * (float)(num + 1));
			int index = num;
			int index2 = num2;
			T val = JPFCMHEDDEJ.get_Item(num2);
			T val2 = JPFCMHEDDEJ.get_Item(num);
			T val3;
			JPFCMHEDDEJ.set_Item(index, val3 = val);
			JPFCMHEDDEJ.set_Item(index2, val3 = val2);
		}
		return JPFCMHEDDEJ;
	}

	public static void IBMIDNOOKLF(PlayableDirector GJLMNAGABCP, Animator ACGPHFICHPG, string JANFKIIFBHG = "", OOEDOMCFFAM OKOHJMONMDH = null, List<AnimationClip> CIGJAILODAJ = null)
	{
		if (GJLMNAGABCP == null)
		{
			return;
		}
		PlayableAsset playableAsset = GJLMNAGABCP.playableAsset;
		if (!(playableAsset != null))
		{
			return;
		}
		foreach (PlayableBinding output in playableAsset.outputs)
		{
			if (!(output.outputTargetType == typeof(Animator)) || (!string.IsNullOrEmpty(JANFKIIFBHG) && output.sourceObject.name != JANFKIIFBHG))
			{
				continue;
			}
			GJLMNAGABCP.SetGenericBinding(output.sourceObject, ACGPHFICHPG);
			if (OKOHJMONMDH == null)
			{
				break;
			}
			AnimationTrack animationTrack = output.sourceObject as AnimationTrack;
			if (!(animationTrack != null))
			{
				break;
			}
			{
				foreach (TimelineClip clip in animationTrack.GetClips())
				{
					string displayName = clip.displayName;
					AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.DMGDHINPKAL(OKOHJMONMDH.HACANAMJBIG, displayName);
					if (animationClip != null)
					{
						CIGJAILODAJ?.Add(animationClip);
						if (clip.asset is AnimationPlayableAsset animationPlayableAsset)
						{
							animationPlayableAsset.clip = animationClip;
						}
					}
				}
				break;
			}
		}
	}

	public static void GEFDPHEJLLL(LODCustomGroup MJJHHHAMIGO, bool BIADIIAIDHG = false)
	{
		if (AFNAEDFAIAI.PHJBGAHBAPM.Count > 0)
		{
			MJJHHHAMIGO.EBGKLAPGHNF(0, AFNAEDFAIAI.PHJBGAHBAPM.get_Item(0));
		}
		if (AFNAEDFAIAI.PHJBGAHBAPM.Count > 1)
		{
			if (MJJHHHAMIGO.KDMBKIDEFDC(5))
			{
				MJJHHHAMIGO.EBGKLAPGHNF(5, AFNAEDFAIAI.PHJBGAHBAPM.get_Item(1));
			}
			else
			{
				MJJHHHAMIGO.EBGKLAPGHNF(0, AFNAEDFAIAI.PHJBGAHBAPM.get_Item(1));
			}
		}
		if (AFNAEDFAIAI.PHJBGAHBAPM.Count > 2)
		{
			MJJHHHAMIGO.EBGKLAPGHNF(1, AFNAEDFAIAI.PHJBGAHBAPM.get_Item(2));
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null && MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr != null)
		{
			MJJHHHAMIGO.CFPLPPJHHFG(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.IDIFDAKBCOE);
		}
		if (BIADIIAIDHG)
		{
			MJJHHHAMIGO.GGGBADMCHAC(OLNJLCGMCGL: true);
		}
		else
		{
			MJJHHHAMIGO.GGGBADMCHAC(!AFNAEDFAIAI.MMOKBKIKKDE);
		}
	}

	public static bool NFPCBJLKFBL(Camera NBKOHMKKJII, GameObject LLJMDMEOLKJ)
	{
		MeshRenderer[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<MeshRenderer>();
		if (componentsInChildren.Length == 0)
		{
			return false;
		}
		Vector3 center = componentsInChildren[0].bounds.center;
		Vector3 vector = NBKOHMKKJII.WorldToViewportPoint(center);
		if (vector.z > 0f && vector.x > 0f && vector.x < 1f && vector.y > 0f)
		{
			return vector.y < 1f;
		}
		return false;
	}

	public static HHLEDEFBCLL CHHLGPGMKJD(uint GMLNMKJCLGK)
	{
		foreach (HHLEDEFBCLL item in LKPKEOCIFAI.MMJDJILAKCO.GetList())
		{
			if (item.JIFBANCPDBM.Contains(GMLNMKJCLGK))
			{
				return item;
			}
		}
		return null;
	}

	public static Dictionary<uint, uint> JMIIOBNMBLC(string DBEPIAGFNID)
	{
		return JsonUtility.FromJson<ClothChoosePartWrapper>(DBEPIAGFNID)?.KBFLBPNCODD() ?? new Dictionary<uint, uint>();
	}

	public BNBIEELLEML()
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

	public static bool JHCNOAHBGPO(GameObject NBMNFGMMBOH, bool LABOCOANOLJ, FacilityLoungeModelShoe JLCOPEPDPIA = null)
	{
		if (NBMNFGMMBOH == null)
		{
			return LABOCOANOLJ;
		}
		DormMeshInfo component = NBMNFGMMBOH.GetComponent<DormMeshInfo>();
		if (component == null)
		{
			return LABOCOANOLJ;
		}
		bool flag = LABOCOANOLJ;
		if (JLCOPEPDPIA != null)
		{
			flag = JLCOPEPDPIA.ShowCoat;
		}
		List<string> list = new List<string>();
		if (component != null && component.ControlVisibleNodes != null && component.ControlVisibleNodes.Count > 0)
		{
			foreach (Transform controlVisibleNode in component.ControlVisibleNodes)
			{
				if (controlVisibleNode != null && controlVisibleNode.gameObject != null)
				{
					if (!DFKNNHKDNHA(controlVisibleNode.gameObject))
					{
						controlVisibleNode.KJKHOEOBEPE(flag);
					}
					else
					{
						list.Add(controlVisibleNode.gameObject.name);
					}
				}
			}
		}
		ReplaceableModel component2 = NBMNFGMMBOH.GetComponent<ReplaceableModel>();
		if (component2 != null)
		{
			component2.MJLBMFMNINB(list, flag);
		}
		return flag;
	}

	public static void APJAKCKLBKP(uint PAPJDGEPNMB, RepeatedField<uint> BLBAOLKJKLI, Action<bool> JJKNCOLEFOO)
	{
		if (BLBAOLKJKLI.Count <= 0)
		{
			LoggerHelper.Info("目前没有不需要参数的情况");
			JJKNCOLEFOO?.Invoke(obj: true);
			return;
		}
		switch (PAPJDGEPNMB)
		{
		case 6u:
			MOKABIGGLDM = BLBAOLKJKLI[0] == 0;
			JJKNCOLEFOO?.Invoke(obj: true);
			break;
		case 7u:
		{
			uint num2 = BLBAOLKJKLI[0];
			EOGOIPPBKML dataById3 = LKPKEOCIFAI.GLPFDNJANDC.GetDataById(num2);
			IMDMKIDNBDE dataById4 = LKPKEOCIFAI.FKIBPNEIPHK.GetDataById(dataById3.BPOLPJFNNCJ);
			RepeatedField<uint> repeatedField2 = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(dataById4.ELMFPICBGKN).IEFEGJGGKMH;
			if (repeatedField2 != null)
			{
				for (int j = 0; j < repeatedField2.Count; j++)
				{
					NAFBHCIJFJI.set_Item(repeatedField2[j], dataById3.MBFMPGDLIKN);
				}
			}
			JJKNCOLEFOO?.Invoke(obj: true);
			break;
		}
		case 8u:
			PICLCNLIOEC = BLBAOLKJKLI[0] == 0;
			JJKNCOLEFOO?.Invoke(obj: true);
			break;
		case 17u:
		{
			uint num = BLBAOLKJKLI[0];
			EOGOIPPBKML dataById = LKPKEOCIFAI.GLPFDNJANDC.GetDataById(num);
			LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(dataById.BPOLPJFNNCJ);
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.FLPCOBADCDF.GetDataById(dataById2.ELMFPICBGKN)?.IEFEGJGGKMH;
			if (repeatedField != null)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					NAFBHCIJFJI.set_Item(repeatedField[i], dataById.MBFMPGDLIKN);
				}
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.FurnitureMgr.IEIAFCGFBHG(dataById2.ONFNKGIOIAH)?.EKAIALCAEOO();
			break;
		}
		}
	}

	public static string GAFDJMEFEJO()
	{
		string text = (LobbyHelper.ELPMFBDPLID() ? "_day" : "_night");
		return "_GFPC" + text;
	}

	public static Sprite LDKCPAPPAEM(uint GMLNMKJCLGK)
	{
		foreach (HHLEDEFBCLL item in LKPKEOCIFAI.MMJDJILAKCO.GetList())
		{
			if (item.JIFBANCPDBM.Contains(GMLNMKJCLGK))
			{
				return APCFNMEIDEM.DJGMDMENJDO(item.EGAFBPABJHB);
			}
		}
		return null;
	}

	public static DMJKOKHDICF APDODDOFJCF(string MCIGEDGMPKK)
	{
		if (MCIGEDGMPKK.Contains("_Sit_"))
		{
			return DMJKOKHDICF.GunSit;
		}
		if (MCIGEDGMPKK.Contains("_Lie_"))
		{
			return DMJKOKHDICF.GunLie;
		}
		if (MCIGEDGMPKK.Contains("_Idle_"))
		{
			return DMJKOKHDICF.GunIdle;
		}
		if (MCIGEDGMPKK.Contains("_Kneel_"))
		{
			return DMJKOKHDICF.GunKneel;
		}
		if (MCIGEDGMPKK.Contains("_Lie_"))
		{
			return DMJKOKHDICF.GunLie;
		}
		if (MCIGEDGMPKK.Contains("_LongIdle_"))
		{
			return DMJKOKHDICF.GunLongIdle;
		}
		if (MCIGEDGMPKK.Contains("_Happy_"))
		{
			return DMJKOKHDICF.GunHappy;
		}
		if (MCIGEDGMPKK.Contains("_Sad_"))
		{
			return DMJKOKHDICF.GunSad;
		}
		if (MCIGEDGMPKK.Contains("_Angry_"))
		{
			return DMJKOKHDICF.GunAngry;
		}
		if (MCIGEDGMPKK.Contains("_Shy_"))
		{
			return DMJKOKHDICF.GunShy;
		}
		if (MCIGEDGMPKK.Contains("_Surprise_"))
		{
			return DMJKOKHDICF.GunSurprise;
		}
		if (MCIGEDGMPKK.Contains("_Confused_"))
		{
			return DMJKOKHDICF.GunConfused;
		}
		return DMJKOKHDICF.None;
	}

	public static uint HHDLIAPMGCE(KIFAHDCJPML JNDFOMBONDE, KLDJMLMACHB KKLDDNLAGHN)
	{
		if (JNDFOMBONDE.FIPEMHKGJEO.Count != JNDFOMBONDE.ELICMKOKKFL.Count)
		{
			return 0u;
		}
		for (int i = 0; i < JNDFOMBONDE.FIPEMHKGJEO.Count; i++)
		{
			if (JNDFOMBONDE.FIPEMHKGJEO[i] == (uint)KKLDDNLAGHN)
			{
				return JNDFOMBONDE.ELICMKOKKFL[i];
			}
		}
		return 0u;
	}

	public static ANPEJKABBJA MNCMHKPLCMO(ANPEJKABBJA IMLHJMNMDNG)
	{
		ANPEJKABBJA aNPEJKABBJA = new ANPEJKABBJA();
		foreach (KeyValuePair<uint, FOGKDJMNAMG> item in IMLHJMNMDNG.JHBJIBCCILG)
		{
			FOGKDJMNAMG fOGKDJMNAMG = new FOGKDJMNAMG();
			foreach (KeyValuePair<uint, uint> item2 in item.Value.GPENOCLDAFF)
			{
				fOGKDJMNAMG.GPENOCLDAFF.Add(item2.Key, item2.Value);
			}
			foreach (KeyValuePair<uint, BMCDGBPFMNH> item3 in item.Value.DDOHBPOFMJF)
			{
				BMCDGBPFMNH bMCDGBPFMNH = new BMCDGBPFMNH();
				bMCDGBPFMNH.BKGGEFEJHCM = item3.Value.BKGGEFEJHCM;
				bMCDGBPFMNH.KCAMJGOCJMB.AddRange(item3.Value.KCAMJGOCJMB);
				foreach (KeyValuePair<uint, uint> item4 in item3.Value.JHPOKIEFDAF)
				{
					bMCDGBPFMNH.JHPOKIEFDAF.Add(item4.Key, item4.Value);
				}
				fOGKDJMNAMG.DDOHBPOFMJF.Add(item3.Key, bMCDGBPFMNH);
			}
			aNPEJKABBJA.JHBJIBCCILG.Add(item.Key, fOGKDJMNAMG);
		}
		return aNPEJKABBJA;
	}

	public static string KIDHAELLMDL()
	{
		return string.Format(OLPHGHFLCMI, Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK);
	}

	public static uint LGGDHPHJAGG(KIFAHDCJPML JNDFOMBONDE)
	{
		RepeatedField<uint> repeatedField = BAPPFLKMIFO(JNDFOMBONDE);
		uint result = 0u;
		if (JNDFOMBONDE.NEFOGMJNOGK == 1 && repeatedField.IndexOf(101u) > -1)
		{
			result = 101u;
		}
		else if (JNDFOMBONDE.NEFOGMJNOGK == 2 && repeatedField.IndexOf(102u) > -1)
		{
			result = 102u;
		}
		else if (JNDFOMBONDE.NEFOGMJNOGK == 4 && repeatedField.IndexOf(103u) > -1)
		{
			result = 103u;
		}
		return result;
	}

	public static DKBJPIPBDLG PEGMCKKFPEO(GameObject NBMNFGMMBOH, DKBJPIPBDLG LABOCOANOLJ, FacilityLoungeModelShoe JLCOPEPDPIA = null, bool GNCJPHAPFOE = false)
	{
		if (NBMNFGMMBOH == null)
		{
			return LABOCOANOLJ;
		}
		DormHideMeshInfo component = NBMNFGMMBOH.GetComponent<DormHideMeshInfo>();
		if (component != null)
		{
			component.LobbyHideEnable = !(JLCOPEPDPIA != null) || JLCOPEPDPIA.LobbyHideEnable;
		}
		DormMeshInfo component2 = NBMNFGMMBOH.GetComponent<DormMeshInfo>();
		if (component2 == null)
		{
			return LABOCOANOLJ;
		}
		DKBJPIPBDLG dKBJPIPBDLG = LABOCOANOLJ;
		if (JLCOPEPDPIA != null)
		{
			dKBJPIPBDLG = ((!JLCOPEPDPIA.ShowShoe) ? DKBJPIPBDLG.Dorm : DKBJPIPBDLG.Fight);
		}
		LODCustomGroup component3 = NBMNFGMMBOH.GetComponent<LODCustomGroup>();
		bool flag = ((object)component3 != null && component3.FMCPIGLPNFB() == 0) | GNCJPHAPFOE;
		if (component2.DormNodes != null && component2.DormNodes.Count > 0)
		{
			foreach (Transform dormNode in component2.DormNodes)
			{
				if (!(dormNode == null) && !DFKNNHKDNHA(dormNode.gameObject))
				{
					dormNode.KJKHOEOBEPE(flag && dKBJPIPBDLG == DKBJPIPBDLG.Dorm);
				}
			}
		}
		if (component2.FightNodes != null && component2.FightNodes.Count > 0)
		{
			foreach (Transform fightNode in component2.FightNodes)
			{
				if (!(fightNode == null) && !DFKNNHKDNHA(fightNode.gameObject))
				{
					fightNode.KJKHOEOBEPE(flag && dKBJPIPBDLG == DKBJPIPBDLG.Fight);
				}
			}
		}
		if (component2.DormNodes_M0 != null && component2.DormNodes_M0.Count > 0)
		{
			foreach (Transform item in component2.DormNodes_M0)
			{
				if (!(item == null) && !DFKNNHKDNHA(item.gameObject))
				{
					item.KJKHOEOBEPE(!flag && dKBJPIPBDLG == DKBJPIPBDLG.Dorm);
				}
			}
		}
		if (component2.FightNodes_M0 != null && component2.FightNodes_M0.Count > 0)
		{
			foreach (Transform item2 in component2.FightNodes_M0)
			{
				if (!(item2 == null) && !DFKNNHKDNHA(item2.gameObject))
				{
					item2.KJKHOEOBEPE(!flag && dKBJPIPBDLG == DKBJPIPBDLG.Fight);
				}
			}
		}
		if (JLCOPEPDPIA != null)
		{
			string[] showNodesList = JLCOPEPDPIA.ShowNodesList;
			foreach (string lOFOELMBDBM in showNodesList)
			{
				GameObject gameObject = NBMNFGMMBOH.LMJLCJPLEBA(lOFOELMBDBM);
				if (!DFKNNHKDNHA(gameObject))
				{
					gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
			showNodesList = JLCOPEPDPIA.HideNodesList;
			foreach (string lOFOELMBDBM2 in showNodesList)
			{
				GameObject gameObject2 = NBMNFGMMBOH.LMJLCJPLEBA(lOFOELMBDBM2);
				if (!DFKNNHKDNHA(gameObject2))
				{
					gameObject2.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}
		ReplaceableModel component4 = NBMNFGMMBOH.GetComponent<ReplaceableModel>();
		if (component4 != null)
		{
			string[] nGJBOFNBPLH = ((JLCOPEPDPIA != null) ? JLCOPEPDPIA.ShowNodesList : new string[0]);
			string[] bIOHCECEMDF = ((JLCOPEPDPIA != null) ? JLCOPEPDPIA.HideNodesList : new string[0]);
			component4.BPNILKLILMH(nGJBOFNBPLH, bIOHCECEMDF);
			component4.BNIOFKDKPDG(dKBJPIPBDLG == DKBJPIPBDLG.Fight);
		}
		return dKBJPIPBDLG;
	}

	public static float GBAEPEIHKLE(float DHGMFPJDFNG)
	{
		if (DHGMFPJDFNG < -180f)
		{
			DHGMFPJDFNG += 360f;
		}
		if (DHGMFPJDFNG > 180f)
		{
			DHGMFPJDFNG -= 360f;
		}
		return DHGMFPJDFNG;
	}

	public static bool BGEKJGFPAPK(GameObject CLIPFBGCKLL, float CKIMDIAEOPF = 0f)
	{
		GameObject gameObject = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.PKHPMBECICJ();
		if (gameObject == null)
		{
			return false;
		}
		float num = LKPKEOCIFAI.IHMIGPPBMCB.MJHJDFCMLIO;
		if (CKIMDIAEOPF > 0f)
		{
			num = CKIMDIAEOPF;
		}
		Vector3 vector = new Vector3(CLIPFBGCKLL.transform.position.x, gameObject.transform.position.y, CLIPFBGCKLL.transform.position.z);
		if (Vector3.Distance(vector, gameObject.transform.position) > num)
		{
			return false;
		}
		if (Vector3.Dot(gameObject.transform.forward, vector - gameObject.transform.position) <= 0f)
		{
			return false;
		}
		float num2 = Vector3.Angle(gameObject.transform.forward, vector - gameObject.transform.position);
		uint num3 = LKPKEOCIFAI.IHMIGPPBMCB.JGMKLMGHFHK;
		if ((double)num2 > (double)num3 * 0.5)
		{
			return false;
		}
		return true;
	}

	public static List<uint> DEPBNNPGCDC(KIFAHDCJPML JNDFOMBONDE)
	{
		RepeatedField<uint> repeatedField = BAPPFLKMIFO(JNDFOMBONDE);
		List<uint> list = new List<uint>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (KODADNOCELN.DDJOICBAOMO(repeatedField[i]))
			{
				list.Add(repeatedField[i]);
			}
		}
		return list;
	}

	public static List<uint> IGNHHCOBFPC(MapField<uint, FOGKDJMNAMG> IMLHJMNMDNG, MapField<uint, FOGKDJMNAMG> APCFKILEPDO)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, FOGKDJMNAMG> item in IMLHJMNMDNG)
		{
			foreach (LPOKFKHMMPO item2 in item.Value.NNLNCDFHMCM)
			{
				list.Add(item2.OMPKIALFHKL);
			}
		}
		List<uint> list2 = new List<uint>();
		foreach (KeyValuePair<uint, FOGKDJMNAMG> item3 in APCFKILEPDO)
		{
			foreach (LPOKFKHMMPO item4 in item3.Value.NNLNCDFHMCM)
			{
				list2.Add(item4.OMPKIALFHKL);
			}
		}
		List<uint> first = list.Except(list2).ToList();
		List<uint> second = list2.Except(list).ToList();
		return first.Union(second).ToList();
	}

	public static string GBHJGAJCFED(Dictionary<uint, uint> DMLAAAJAFLL)
	{
		return JsonUtility.ToJson(new ClothChoosePartWrapper(DMLAAAJAFLL));
	}

	public static void GGMBBFPLMHH()
	{
		MOKABIGGLDM = true;
		NAFBHCIJFJI.Clear();
		PICLCNLIOEC = true;
	}

	public static bool JANOEIHONCA(FOGKDJMNAMG IMLHJMNMDNG, FOGKDJMNAMG APCFKILEPDO)
	{
		if (IMLHJMNMDNG == null && APCFKILEPDO == null)
		{
			return true;
		}
		if (IMLHJMNMDNG == null || APCFKILEPDO == null)
		{
			return false;
		}
		if (IMLHJMNMDNG.GPENOCLDAFF.Count != APCFKILEPDO.GPENOCLDAFF.Count)
		{
			return false;
		}
		foreach (KeyValuePair<uint, uint> item in IMLHJMNMDNG.GPENOCLDAFF)
		{
			if (!APCFKILEPDO.GPENOCLDAFF.ContainsKey(item.Key))
			{
				return false;
			}
			if (APCFKILEPDO.GPENOCLDAFF[item.Key] != item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public static bool DFKNNHKDNHA(GameObject ELHJALOELPM)
	{
		PBNCGMOLKFC CS_0024_003C_003E8__locals6 = new PBNCGMOLKFC();
		CS_0024_003C_003E8__locals6.itemGameObject = ELHJALOELPM;
		if (CS_0024_003C_003E8__locals6.itemGameObject == null)
		{
			return false;
		}
		return CS_0024_003C_003E8__locals6.itemGameObject.name.Where((char c, int i) => c == 'P' && i + 1 < CS_0024_003C_003E8__locals6.itemGameObject.name.Length && char.IsDigit(CS_0024_003C_003E8__locals6.itemGameObject.name.get_Chars(i + 1)) && i - 1 >= 0 && CS_0024_003C_003E8__locals6.itemGameObject.name.get_Chars(i - 1) == '_').Any();
	}

	public static RepeatedField<uint> BAPPFLKMIFO(KIFAHDCJPML JNDFOMBONDE)
	{
		if (JNDFOMBONDE == null)
		{
			return new RepeatedField<uint>();
		}
		if (NAFBHCIJFJI.TryGetValue(JNDFOMBONDE.IEFEGJGGKMH, out var value) && value != 0)
		{
			return new RepeatedField<uint> { value };
		}
		return JNDFOMBONDE.FIPEMHKGJEO;
	}

	public static void LMGCMGJHMHP(string JJHIEGJDPCP, Dictionary<uint, uint> DMLAAAJAFLL)
	{
		string value = GBHJGAJCFED(DMLAAAJAFLL);
		PlayerPrefs.SetString(JJHIEGJDPCP, value);
	}
}
