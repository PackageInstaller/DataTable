using System;
using System.Collections.Generic;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class HNDLGGLPIJP
{
	private GameObject HKHNLOMKDMN;

	private Transform PKPFJFKJEPM;

	private Transform INAGFNMNGNE;

	private Transform GKFHOAAOHIL;

	private Transform IGBDIEAPOOD;

	public Transform EBFHLGEJHFO;

	public Transform AFMPNGFFIPF;

	public Transform OLINGBJNGLJ;

	public Transform NACPLCDFOLA;

	public Transform JECAKIAOABP;

	public Transform MNMNPMEKPDO;

	public Transform IBBOPMCCNBP;

	public Transform MFNCMHBPHAK;

	public Transform GJHDGFHAADI;

	public Transform HOGNGLLAJGC;

	public Transform PGLDMJFOMPC;

	public Transform GDMDGKOBIOB;

	public Transform DCCBMLEOHCN;

	public Transform HCLMCIDNMFL;

	public Transform LKPPCIKEKCO;

	public Transform JLFHLFAJNMG;

	public Transform GHHMHNCOFIJ;

	public Transform AMBAAAGCCKO;

	private List<GameObject> HCPHPKAEPOH = new List<GameObject>();

	public Transform POFECBHPAEO;

	public Transform LKGHIOJKBMO;

	public Transform BKOIGCDFAGA;

	public Transform FKOAKGILHAG;

	private float JHAPPEPODDK = 0.3f;

	public PJLBEMJEBEL MBINNBJANMJ;

	public AOALLMGELOF EFDJMJEPBCF;

	private bool ALMKFJOMKJN;

	private bool IEFMBBMNFDM;

	private JJOADGHFLBG GJPIIABPFKH;

	private bool FLAMEJAMMIM;

	private List<GameObject> OKKDNMOILJI = new List<GameObject>();

	public void OBOONDNMPED(PJLBEMJEBEL CANCDAMJPBC, bool LIGNEHLDCCF = true)
	{
		if (MBINNBJANMJ == PJLBEMJEBEL.None)
		{
			int num = 24;
			for (int i = 1; i < num; i++)
			{
				BHBFPPOLDFG((PJLBEMJEBEL)i, LIGNEHLDCCF: false);
			}
		}
		else
		{
			BHBFPPOLDFG(MBINNBJANMJ, LIGNEHLDCCF: false);
			ABMBEAOGANE();
		}
		BHBFPPOLDFG(CANCDAMJPBC);
		MBINNBJANMJ = CANCDAMJPBC;
	}

	public void NALMLFBHNBK()
	{
		MBINNBJANMJ = PJLBEMJEBEL.None;
		EFDJMJEPBCF = AOALLMGELOF.None;
		ABMBEAOGANE();
		ALMKFJOMKJN = false;
		FPNPPHIPMGF(ECACABAAFDJ: false);
	}

	private void CFFAGODHFKD(ref Transform JGKAHBPHPFO, string CBGAOPINCND, string AHEIGFLMOBP, bool KIAPMHDPFBP)
	{
		if (JGKAHBPHPFO != null || HKHNLOMKDMN == null)
		{
			return;
		}
		string n = ((AHEIGFLMOBP != null) ? (CBGAOPINCND + "/" + AHEIGFLMOBP) : CBGAOPINCND);
		Transform transform = HKHNLOMKDMN.transform.Find(n);
		if (transform != null)
		{
			JGKAHBPHPFO = transform;
		}
		else
		{
			if (!KIAPMHDPFBP)
			{
				return;
			}
			Transform transform2 = GDEGOPBOMJI(CBGAOPINCND);
			if (transform2 == null)
			{
				return;
			}
			if (AHEIGFLMOBP == null)
			{
				JGKAHBPHPFO = transform2;
				return;
			}
			Transform transform3 = transform2.Find(AHEIGFLMOBP);
			if (transform3 != null)
			{
				JGKAHBPHPFO = transform3;
			}
			else
			{
				Debug.LogWarning("Child '" + AHEIGFLMOBP + "' not found under loaded top '" + CBGAOPINCND);
			}
		}
	}

	private void MAGALKNMLEJ(string OBPFFNOFNIO, Transform HPJNLNJFDIB)
	{
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/Effect/Effect_sum/Buff/" + OBPFFNOFNIO + ".prefab");
		gameObject.transform.localEulerAngles = new Vector3(270f, 0f, 0f);
		gameObject.transform.SetParent(HPJNLNJFDIB, worldPositionStays: false);
		HCPHPKAEPOH.Add(gameObject);
	}

	private Transform GDEGOPBOMJI(string CBGAOPINCND)
	{
		if (HKHNLOMKDMN == null)
		{
			return null;
		}
		Transform transform = HKHNLOMKDMN.transform.Find(CBGAOPINCND);
		if (transform != null)
		{
			return transform;
		}
		UnityEngine.Object obj = null;
		try
		{
			switch (CBGAOPINCND)
			{
			case "move_first_grid":
			case "defend_first_area":
			case "attack_first_target":
				obj = Singleton<JIHMNDGPNMF>.Instance.LOEAKIEGMMD(CBGAOPINCND);
				((GameObject)obj).transform.SetParent(HKHNLOMKDMN.transform);
				break;
			case "PreAttackGrid":
				obj = Singleton<JIHMNDGPNMF>.Instance.KJCMGKJDPIF("GridSfx/" + CBGAOPINCND, HKHNLOMKDMN.transform);
				break;
			default:
				obj = Singleton<JIHMNDGPNMF>.Instance.KJCMGKJDPIF("GridSfx/CombatGridSub/" + CBGAOPINCND, HKHNLOMKDMN.transform);
				break;
			}
		}
		catch (Exception ex)
		{
			Debug.LogWarning("Failed to load " + CBGAOPINCND + " prefab: " + ex.Message);
			obj = null;
		}
		GameObject gameObject = null;
		if (obj != null)
		{
			gameObject = obj as GameObject;
			if (gameObject == null && obj is Component component)
			{
				gameObject = component.gameObject;
			}
		}
		if (gameObject != null)
		{
			gameObject.name = CBGAOPINCND;
			OKKDNMOILJI.Add(gameObject);
			transform = gameObject.transform;
		}
		return transform;
	}

	private void LHHDDALIPAJ(Transform OFMMBJAKPIN, string FALFMKDLGOP, Color DEMILDDLMBN)
	{
		Renderer[] componentsInChildren = OFMMBJAKPIN.GetComponentsInChildren<Renderer>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].material?.SetColor(FALFMKDLGOP, DEMILDDLMBN);
		}
	}

	private void ABMBEAOGANE()
	{
		for (int num = HCPHPKAEPOH.Count - 1; num >= 0; num--)
		{
			if (HCPHPKAEPOH.get_Item(num) != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HCPHPKAEPOH.get_Item(num));
			}
		}
		HCPHPKAEPOH.Clear();
	}

	public void BHBFPPOLDFG(PJLBEMJEBEL CANCDAMJPBC, bool LIGNEHLDCCF = true)
	{
		switch (CANCDAMJPBC)
		{
		case PJLBEMJEBEL.NormalSelected:
			CFFAGODHFKD(ref AFMPNGFFIPF, "Normal", "Selected", LIGNEHLDCCF);
			MLPELCADNJE(AFMPNGFFIPF, LIGNEHLDCCF, "_FixColor", 0.878f);
			break;
		case PJLBEMJEBEL.NormalUnselected:
			CFFAGODHFKD(ref EBFHLGEJHFO, "Normal", "Unselected", LIGNEHLDCCF);
			MLPELCADNJE(EBFHLGEJHFO, LIGNEHLDCCF, "_TintColor", 0f);
			break;
		case PJLBEMJEBEL.NormalMoveRange:
			CFFAGODHFKD(ref OLINGBJNGLJ, "Normal", "MoveRange", LIGNEHLDCCF);
			MLPELCADNJE(OLINGBJNGLJ, LIGNEHLDCCF, "_TintColor", 0.219f);
			break;
		case PJLBEMJEBEL.NormalPrepareMove:
			CFFAGODHFKD(ref NACPLCDFOLA, "Normal", "PrepareMove", LIGNEHLDCCF);
			MLPELCADNJE(NACPLCDFOLA, LIGNEHLDCCF, "_FixColor");
			break;
		case PJLBEMJEBEL.NormalSkill:
			CFFAGODHFKD(ref JECAKIAOABP, "Normal", "skill", LIGNEHLDCCF);
			MLPELCADNJE(JECAKIAOABP, LIGNEHLDCCF, "_FixColor");
			if (LIGNEHLDCCF)
			{
				if ((GJPIIABPFKH & JJOADGHFLBG.BuffPanel) == JJOADGHFLBG.BuffPanel)
				{
					MAGALKNMLEJ("BuffPlate", JECAKIAOABP);
				}
				if ((GJPIIABPFKH & JJOADGHFLBG.DebuffPanel) == JJOADGHFLBG.DebuffPanel)
				{
					MAGALKNMLEJ("DebuffPlate", JECAKIAOABP);
				}
			}
			break;
		case PJLBEMJEBEL.OnlyBuffPanel:
			CFFAGODHFKD(ref GKFHOAAOHIL, "BuffPlateRoot", null, LIGNEHLDCCF);
			MLPELCADNJE(GKFHOAAOHIL, LIGNEHLDCCF, "_FixColor");
			if (LIGNEHLDCCF)
			{
				if ((GJPIIABPFKH & JJOADGHFLBG.BuffPanel) == JJOADGHFLBG.BuffPanel)
				{
					MAGALKNMLEJ("BuffPlate", GKFHOAAOHIL);
				}
				if ((GJPIIABPFKH & JJOADGHFLBG.DebuffPanel) == JJOADGHFLBG.DebuffPanel)
				{
					MAGALKNMLEJ("DebuffPlate", GKFHOAAOHIL);
				}
			}
			break;
		case PJLBEMJEBEL.AoeSkillRange:
			CFFAGODHFKD(ref DCCBMLEOHCN, "AOESkillRange", null, LIGNEHLDCCF);
			MLPELCADNJE(DCCBMLEOHCN, LIGNEHLDCCF, "_FixColor");
			if (LIGNEHLDCCF)
			{
				if ((GJPIIABPFKH & JJOADGHFLBG.BuffPanel) == JJOADGHFLBG.BuffPanel)
				{
					MAGALKNMLEJ("BuffPlate", DCCBMLEOHCN);
				}
				if ((GJPIIABPFKH & JJOADGHFLBG.DebuffPanel) == JJOADGHFLBG.DebuffPanel)
				{
					MAGALKNMLEJ("DebuffPlate", DCCBMLEOHCN);
				}
			}
			break;
		case PJLBEMJEBEL.EnemySelected:
			CFFAGODHFKD(ref IBBOPMCCNBP, "Enemy", "Selected", LIGNEHLDCCF);
			MLPELCADNJE(IBBOPMCCNBP, LIGNEHLDCCF, "_FixColor");
			break;
		case PJLBEMJEBEL.EnemyUnselected:
			CFFAGODHFKD(ref MNMNPMEKPDO, "Enemy", "Unselected", LIGNEHLDCCF);
			MLPELCADNJE(MNMNPMEKPDO, LIGNEHLDCCF, "_TintColor", 0f);
			break;
		case PJLBEMJEBEL.EnemyAttackable:
			CFFAGODHFKD(ref MFNCMHBPHAK, "Enemy", "Attacked", LIGNEHLDCCF);
			MLPELCADNJE(MFNCMHBPHAK, LIGNEHLDCCF, "_TintColor", 0.65f);
			break;
		case PJLBEMJEBEL.EnemyUnattackable:
			CFFAGODHFKD(ref GJHDGFHAADI, "Enemy", "UnAttacked", LIGNEHLDCCF);
			MLPELCADNJE(GJHDGFHAADI, LIGNEHLDCCF, "_TintColor");
			break;
		case PJLBEMJEBEL.EnemySkill:
			CFFAGODHFKD(ref HOGNGLLAJGC, "Enemy", "skill", LIGNEHLDCCF);
			if (LIGNEHLDCCF)
			{
				if ((GJPIIABPFKH & JJOADGHFLBG.BuffPanel) == JJOADGHFLBG.BuffPanel)
				{
					MAGALKNMLEJ("BuffPlate", HOGNGLLAJGC);
				}
				if ((GJPIIABPFKH & JJOADGHFLBG.DebuffPanel) == JJOADGHFLBG.DebuffPanel)
				{
					MAGALKNMLEJ("DebuffPlate", HOGNGLLAJGC);
				}
			}
			MLPELCADNJE(HOGNGLLAJGC, LIGNEHLDCCF, "_FixColor");
			break;
		case PJLBEMJEBEL.SkillGridRange:
			CFFAGODHFKD(ref PGLDMJFOMPC, "SkillGridRange", null, LIGNEHLDCCF);
			MLPELCADNJE(PGLDMJFOMPC, LIGNEHLDCCF, "_TintColor", 0.25f);
			break;
		case PJLBEMJEBEL.SkillAOEGridRange:
			CFFAGODHFKD(ref GDMDGKOBIOB, "SkillAOEGridRange", null, LIGNEHLDCCF);
			MLPELCADNJE(GDMDGKOBIOB, LIGNEHLDCCF, "_TintColor", 0.25f);
			break;
		case PJLBEMJEBEL.BestSkillRange:
			CFFAGODHFKD(ref HCLMCIDNMFL, "best_range", null, LIGNEHLDCCF);
			MLPELCADNJE(HCLMCIDNMFL, LIGNEHLDCCF, "_FixColor", 0.18f);
			break;
		case PJLBEMJEBEL.FriendMagicField:
			CFFAGODHFKD(ref LKPPCIKEKCO, "Cellshow", "friend_camp", LIGNEHLDCCF);
			MLPELCADNJE(LKPPCIKEKCO, LIGNEHLDCCF, "_TintColor", 0.65f);
			break;
		case PJLBEMJEBEL.EnemyMagicField:
			CFFAGODHFKD(ref JLFHLFAJNMG, "Cellshow", "enemy_camp", LIGNEHLDCCF);
			MLPELCADNJE(JLFHLFAJNMG, LIGNEHLDCCF, "_TintColor", 0.65f);
			break;
		case PJLBEMJEBEL.HealingFriendly:
			CFFAGODHFKD(ref AMBAAAGCCKO, "Healing", "Friendly", LIGNEHLDCCF);
			MLPELCADNJE(AMBAAAGCCKO, LIGNEHLDCCF, "_FixColor", 0.878f);
			break;
		case PJLBEMJEBEL.HealingSelected:
			CFFAGODHFKD(ref GHHMHNCOFIJ, "Healing", "Selected", LIGNEHLDCCF);
			MLPELCADNJE(GHHMHNCOFIJ, LIGNEHLDCCF, "_FixColor");
			break;
		case PJLBEMJEBEL.MoveFirst:
			CFFAGODHFKD(ref POFECBHPAEO, "move_first_grid", null, LIGNEHLDCCF);
			if (LIGNEHLDCCF)
			{
				switch (EFDJMJEPBCF)
				{
				case AOALLMGELOF.Red:
					LHHDDALIPAJ(POFECBHPAEO, "_FixColor", OGHFECDKBND.NGJNFAKPBPH);
					break;
				case AOALLMGELOF.Blue:
					LHHDDALIPAJ(POFECBHPAEO, "_FixColor", OGHFECDKBND.AGJGONINOHJ);
					break;
				case AOALLMGELOF.Yellow:
					LHHDDALIPAJ(POFECBHPAEO, "_FixColor", OGHFECDKBND.MPLICGJKDAF);
					break;
				case AOALLMGELOF.Green:
					LHHDDALIPAJ(POFECBHPAEO, "_FixColor", OGHFECDKBND.BALOPJCJIGE);
					break;
				}
			}
			MLPELCADNJE(POFECBHPAEO, LIGNEHLDCCF, "_FixColor");
			break;
		case PJLBEMJEBEL.DefendFirst:
			CFFAGODHFKD(ref LKGHIOJKBMO, "defend_first_area", null, LIGNEHLDCCF);
			if (LIGNEHLDCCF)
			{
				switch (EFDJMJEPBCF)
				{
				case AOALLMGELOF.Red:
					LHHDDALIPAJ(LKGHIOJKBMO, "_FixColor", OGHFECDKBND.LEGINAEEACI);
					break;
				case AOALLMGELOF.Blue:
					LHHDDALIPAJ(LKGHIOJKBMO, "_FixColor", OGHFECDKBND.AHOBIIPALBF);
					break;
				case AOALLMGELOF.Yellow:
					LHHDDALIPAJ(LKGHIOJKBMO, "_FixColor", OGHFECDKBND.CMDLPONDPJE);
					break;
				case AOALLMGELOF.Green:
					LHHDDALIPAJ(LKGHIOJKBMO, "_FixColor", OGHFECDKBND.CJNOMMJDLNK);
					break;
				}
			}
			MLPELCADNJE(LKGHIOJKBMO, LIGNEHLDCCF, "_FixColor");
			break;
		case PJLBEMJEBEL.AttackFirst:
			CFFAGODHFKD(ref BKOIGCDFAGA, "attack_first_target", null, LIGNEHLDCCF);
			if (LIGNEHLDCCF)
			{
				switch (EFDJMJEPBCF)
				{
				case AOALLMGELOF.Red:
					LHHDDALIPAJ(BKOIGCDFAGA, "_FixColor", OGHFECDKBND.EPFMLNCCCBJ);
					break;
				case AOALLMGELOF.Blue:
					LHHDDALIPAJ(BKOIGCDFAGA, "_FixColor", OGHFECDKBND.CBOABIDFNOM);
					break;
				case AOALLMGELOF.Yellow:
					LHHDDALIPAJ(BKOIGCDFAGA, "_FixColor", OGHFECDKBND.CHHNMKLMPFI);
					break;
				case AOALLMGELOF.Green:
					LHHDDALIPAJ(BKOIGCDFAGA, "_FixColor", OGHFECDKBND.JBKAJGDJCBL);
					break;
				}
			}
			MLPELCADNJE(BKOIGCDFAGA, LIGNEHLDCCF, "_FixColor");
			break;
		case PJLBEMJEBEL.FlyUnit:
			CFFAGODHFKD(ref FKOAKGILHAG, "PreAttackGrid", null, LIGNEHLDCCF);
			MLPELCADNJE(FKOAKGILHAG, LIGNEHLDCCF, "_FixColor");
			break;
		}
	}

	private void MLPELCADNJE(Transform OFMMBJAKPIN, bool LIGNEHLDCCF, string FALFMKDLGOP = "", float GMOBBPEAJFL = 1f)
	{
		if (OFMMBJAKPIN == null || OFMMBJAKPIN.gameObject == null)
		{
			if (LIGNEHLDCCF)
			{
				Debug.LogError("CombatGrid lack trans !");
			}
		}
		else if (LIGNEHLDCCF)
		{
			if (IEFMBBMNFDM && !ALMKFJOMKJN)
			{
				MeshRenderer[] components = OFMMBJAKPIN.GetComponents<MeshRenderer>();
				foreach (MeshRenderer obj in components)
				{
					obj.material.DOFade(0f, FALFMKDLGOP, 0f);
					obj.material.DOFade(GMOBBPEAJFL, FALFMKDLGOP, JHAPPEPODDK).SetEase(Ease.Linear);
				}
			}
			if (!OFMMBJAKPIN.gameObject.activeSelf)
			{
				OFMMBJAKPIN.gameObject.SetActive(value: true);
			}
		}
		else if (OFMMBJAKPIN.gameObject.activeSelf)
		{
			OFMMBJAKPIN.gameObject.SetActive(value: false);
		}
	}

	public void GCOIBHGFMOC()
	{
		ABMBEAOGANE();
		DPMILAIDIDN();
		FLAMEJAMMIM = false;
	}

	public void LPGHBBNLIFA(GameObject BPNAMLNEDMJ, PJLBEMJEBEL MEOLEAEMMPN, bool LELAAMKKANP, bool CAGPDHGMGEG, JJOADGHFLBG KNAFEKNFMMI, Vector3 HIBJHKBGELE)
	{
		if (BPNAMLNEDMJ != HKHNLOMKDMN)
		{
			FLAMEJAMMIM = false;
		}
		HKHNLOMKDMN = BPNAMLNEDMJ;
		ALMKFJOMKJN = LELAAMKKANP;
		IEFMBBMNFDM = CAGPDHGMGEG;
		JHAPPEPODDK = (float)LKPKEOCIFAI.CAHFMCNKGKL.NPGJGEGCAJI;
		GJPIIABPFKH = KNAFEKNFMMI;
		OBOONDNMPED(MEOLEAEMMPN);
		FLAMEJAMMIM = true;
	}

	public Material OANOGMJOJMG()
	{
		if (OLINGBJNGLJ != null)
		{
			return OLINGBJNGLJ.GetComponent<Renderer>().sharedMaterial;
		}
		return null;
	}

	private void DPMILAIDIDN()
	{
		if (OKKDNMOILJI == null || OKKDNMOILJI.Count == 0)
		{
			return;
		}
		foreach (GameObject item in OKKDNMOILJI)
		{
			if (item == null)
			{
				Singleton<AHLDGDCHIPA>.Instance.AEFDHAGGANH(item);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
			}
		}
		OKKDNMOILJI.Clear();
		PKPFJFKJEPM = null;
		INAGFNMNGNE = null;
		GKFHOAAOHIL = null;
		IGBDIEAPOOD = null;
		EBFHLGEJHFO = null;
		AFMPNGFFIPF = null;
		OLINGBJNGLJ = null;
		NACPLCDFOLA = null;
		JECAKIAOABP = null;
		MNMNPMEKPDO = null;
		IBBOPMCCNBP = null;
		MFNCMHBPHAK = null;
		GJHDGFHAADI = null;
		HOGNGLLAJGC = null;
		PGLDMJFOMPC = null;
		GDMDGKOBIOB = null;
		DCCBMLEOHCN = null;
		HCLMCIDNMFL = null;
		LKPPCIKEKCO = null;
		JLFHLFAJNMG = null;
		GHHMHNCOFIJ = null;
		AMBAAAGCCKO = null;
		POFECBHPAEO = null;
		LKGHIOJKBMO = null;
		BKOIGCDFAGA = null;
		FKOAKGILHAG = null;
	}

	public void FPNPPHIPMGF(bool ECACABAAFDJ)
	{
		if (HKHNLOMKDMN == null)
		{
			return;
		}
		if (ECACABAAFDJ)
		{
			if (!HKHNLOMKDMN.activeSelf)
			{
				HKHNLOMKDMN.SetActive(ECACABAAFDJ);
			}
		}
		else
		{
			HKHNLOMKDMN.SetActive(ECACABAAFDJ);
		}
	}
}
