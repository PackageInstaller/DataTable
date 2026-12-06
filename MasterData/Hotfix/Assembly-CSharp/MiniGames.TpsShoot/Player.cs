using System;
using System.Collections.Generic;
using CommonFrameWork;
using Framework.Model;
using Google.Protobuf.Collections;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class Player : Character
{
	public KCCNJPMMHIE playerGun;

	public BEMGCGEFLBP charData;

	public HIEJIPNLGIL gunData;

	public float lastAttackTime;

	private float KEGKNHAAGBB;

	private FDIMOPHBINN IILOPPJNGDP;

	public FDIMOPHBINN playerState;

	public OOBFANIBCHM aimState;

	private float CMLIBNFBNIN;

	private GFAimIK MGODGAMNDIG;

	private WeaponAssembler PALODHKKFPN;

	private ModelLgpBehaviour IEACMKBNCLB;

	private Transform IPKILEAOPCH;

	private Color PIPHKFIFNID = new Color(0.4157f, 0.0004f, 0.0288f);

	private bool OBMLDKOAAIF;

	private float PEJMNHDOCJA;

	private Action HLPCLLNAJIF;

	private GameObject FPAMJBCFNDH;

	public bool isSkilling;

	private float HKFPMGOHMMA;

	public bool isStun;

	private int AHIMKBJAGAL;

	private float LDCECMNHBGC;

	private List<Material> CIEMPOGFIAE = new List<Material>();

	private GameObject HOPFLKKLKHJ;

	private float HFGHGKMAADF = -999f;

	protected override void ICNEAHCIBDP()
	{
		base.ICNEAHCIBDP();
		animator.speed = 1f;
		AMAIOGNBIPI();
	}

	private void FHPLHHPKAGO()
	{
		animator.ResetTrigger("Reload");
		animator.SetInteger("State", 2);
	}

	private void ANKGAGIMJNA()
	{
		animator.ResetTrigger("Reload");
		animator.SetInteger("State", 0);
	}

	private bool GJGEHKNHIHE()
	{
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("tpsshoot_Reload"))
		{
			return true;
		}
		return false;
	}

	private bool HOPDMDMOPFK()
	{
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName("tpsshoot_Aim") && currentAnimatorStateInfo.normalizedTime >= 0.2f && !animator.IsInTransition(0))
		{
			return true;
		}
		return false;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (HOPFLKKLKHJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HOPFLKKLKHJ);
		}
	}

	public void LPGHBBNLIFA(uint DLCAAJHOCGI, uint GLMHFKJLMDP)
	{
		charData = LKPKEOCIFAI.KCOFINJGOFI.GetDataById(DLCAAJHOCGI);
		gunData = LKPKEOCIFAI.GMHNKBKLEIH.GetDataById(GLMHFKJLMDP);
		IJFLEMHKFGF(JPKBLHJDOAI.MEKONCAOKFG(charData.PIDFFHNKGKK), (int)charData.DFEOLOMNKLF, (int)charData.LCHFINGILBK, 0, 0);
		EMGIGOAJONI();
		AJDJGIBPJBJ();
		AAGFPNLJNJN aAGFPNLJNJN = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.NHKMMFFPIEP();
		if (aAGFPNLJNJN != null)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.BAJAIPPOELF(aAGFPNLJNJN.IHCHOJFOAAJ);
		}
		CIEMPOGFIAE.Clear();
		HOPFLKKLKHJ = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(charData.BHKHODBGHJJ + ".prefab");
		if (!(HOPFLKKLKHJ != null))
		{
			return;
		}
		HOPFLKKLKHJ.SetActive(value: false);
		HOPFLKKLKHJ.transform.parent = null;
		SkinnedMeshRenderer[] componentsInChildren = HOPFLKKLKHJ.GetComponentsInChildren<SkinnedMeshRenderer>();
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			Transform transform = base.transform.Find(skinnedMeshRenderer.gameObject.name);
			if (transform != null && transform.GetComponent<SkinnedMeshRenderer>() != null)
			{
				SkinnedMeshRenderer component = transform.GetComponent<SkinnedMeshRenderer>();
				Material[] array = component.materials;
				Material[] materials = skinnedMeshRenderer.materials;
				foreach (Material material in materials)
				{
					Array.Resize(ref array, array.Length + 1);
					array[array.Length - 1] = material;
					CIEMPOGFIAE.Add(material);
					component.materials = array;
				}
			}
		}
	}

	public void PAGEJLGANJH(MILOOLGACKD HCPOADIFHII)
	{
		tpsShootHUDNameplate.PAGEJLGANJH(HCPOADIFHII);
	}

	private void EMPPDIMLMNF()
	{
		playerGun.MEKJKPBGBIC();
		DOJCNCLABFO();
		CEIPCIEDMJD();
		if (OBJOGANAHLN() || MDFCPAMNBOF())
		{
			if (playerState == FDIMOPHBINN.InBunker)
			{
				lastAttackTime = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
			}
			playerState = FDIMOPHBINN.Attack;
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - lastAttackTime < playerGun.EPGPFCMBOEC)
			{
				aimState = OOBFANIBCHM.AimingCharging;
			}
			else
			{
				aimState = OOBFANIBCHM.AimingCharged;
			}
			MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.AAFFKIDEGPH();
			if (TpsShootGameManager.FJBIJPPMPLK == PNDMODLPAKP.AutoFire)
			{
				LLCOECJFCLM();
			}
		}
	}

	public void EAPKCHJILCB(bool DOJHOMCMCFH)
	{
		if (isStun == DOJHOMCMCFH)
		{
			return;
		}
		if (DOJHOMCMCFH)
		{
			if (playerState == FDIMOPHBINN.Attack)
			{
				isStun = true;
			}
		}
		else
		{
			isStun = false;
		}
	}

	public Transform EDMBEPIGOKE(PIMILFHPNJI PAPJDGEPNMB)
	{
		return IEACMKBNCLB.EDMBEPIGOKE(PAPJDGEPNMB);
	}

	private bool MDFCPAMNBOF()
	{
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("tpsshoot_Shoot"))
		{
			return true;
		}
		return false;
	}

	protected override void AJDJGIBPJBJ()
	{
		base.AJDJGIBPJBJ();
		characterType = NCKABGIEEJD.Player;
		bindInfo.muzzleRoots.Clear();
		bindInfo.muzzleRoots.Add(PALODHKKFPN.SilencerRoot);
		HLPCLLNAJIF = null;
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gunData.FGMDAFAMOFP);
		if (dataById != null)
		{
			animationEvent.audioWeaponTypeId = dataById.GAOLLCBEAPP;
		}
		animationEvent.audioWeaponSkinId = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gunData.IJANCPEJPBA;
		transform.position = MonoSingleton<ScencePoint>.IMEHFOJFKKB.DPNLPHJKCLC().position;
		IPKILEAOPCH = new GameObject("GoalAimPoint").transform;
	}

	private void HLBHLKBCGIJ()
	{
		if (CIEMPOGFIAE.Count <= 0)
		{
			return;
		}
		RepeatedField<double> repeatedField = LKPKEOCIFAI.ANBAOBPFKMD.EHPOLGPDHFD;
		float num = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - HFGHGKMAADF;
		Color color = CIEMPOGFIAE.get_Item(0).GetColor("_HolographicColor1");
		if ((double)num < repeatedField[0])
		{
			color.a = 1f;
		}
		else if ((double)num < repeatedField[0] + repeatedField[1])
		{
			color.a = (float)(repeatedField[0] + repeatedField[1] - (double)num);
		}
		else
		{
			color.a = 0f;
		}
		foreach (Material item in CIEMPOGFIAE)
		{
			item.SetColor("_HolographicColor1", color);
		}
	}

	private void ADNFHNOMEEJ(bool MNPOKNDMJLB = false)
	{
		Vector2 vector = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.NCCCOEBKFGH();
		Ray ray = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.ScreenPointToRay(vector);
		if (Physics.Raycast(ray, out var hitInfo, 1000f, LayerMask.GetMask("Enemy", "DynamicEnvironment", "Summon")))
		{
			if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
			{
				Character character = LAAOOEIGHKJ.HNHGCLLFBGC<Character>(hitInfo.collider.transform);
				if (character != null && !character.isDie)
				{
					AHFNADOMHJN(hitInfo.point, MNPOKNDMJLB);
					return;
				}
			}
			else if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("DynamicEnvironment"))
			{
				Shelter shelter = LAAOOEIGHKJ.HNHGCLLFBGC<Shelter>(hitInfo.collider.transform);
				if (shelter != null && !shelter.FAFFDICNFOP())
				{
					AHFNADOMHJN(hitInfo.point, MNPOKNDMJLB);
					return;
				}
			}
			else if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Summon") && LAAOOEIGHKJ.HNHGCLLFBGC<Missile>(hitInfo.collider.transform) != null)
			{
				AHFNADOMHJN(hitInfo.point, MNPOKNDMJLB);
				return;
			}
		}
		AHFNADOMHJN(ray.GetPoint(100f), MNPOKNDMJLB);
	}

	public void HBPCKJPPLDL()
	{
		animator.ResetTrigger("Shoot");
		animator.SetTrigger("Reload");
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		BNEOMEMGDHB();
		HLBHLKBCGIJ();
		if (IILOPPJNGDP != playerState)
		{
			if (playerState == FDIMOPHBINN.InBunker)
			{
				CMLIBNFBNIN = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
			}
			IILOPPJNGDP = playerState;
		}
		if (playerState == FDIMOPHBINN.InBunker && (double)(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - CMLIBNFBNIN) >= charData.MHMOEJALDNF[0] && shield < maxShield)
		{
			int num = (int)(charData.MHMOEJALDNF[1] + (double)exShieldRecover);
			Debug.Log($"Player：恢复护盾：{num}");
			CMLIBNFBNIN = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
			MKLLEIHIKMG(num);
		}
		if (OBMLDKOAAIF && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - PEJMNHDOCJA >= 0.2f)
		{
			materialCtrl?.BAAPGCDOJJP();
			GameObject gameObject = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.FJHBOPGOIKG();
			if ((object)gameObject != null)
			{
				gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			OBMLDKOAAIF = false;
		}
		ONFLPONCJII();
		if (AHIMKBJAGAL > 0 && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - LDCECMNHBGC >= (float)playerGun.DBCDJHACIAG.HIAEKHMEHAC * 0.001f)
		{
			ADNFHNOMEEJ(MNPOKNDMJLB: true);
			AHIMKBJAGAL--;
			LDCECMNHBGC = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
		}
	}

	protected void EMGIGOAJONI()
	{
		gun = new KCCNJPMMHIE(gunData.IHCHOJFOAAJ, this);
		playerGun = (KCCNJPMMHIE)gun;
	}

	public void LLCOECJFCLM()
	{
		if (playerState == FDIMOPHBINN.Attack && (OBJOGANAHLN() || MDFCPAMNBOF()) && !(MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - lastAttackTime < playerGun.EPGPFCMBOEC))
		{
			ADNFHNOMEEJ();
			AHIMKBJAGAL = (int)playerGun.DBCDJHACIAG.BDAGEGMPNHG;
			lastAttackTime = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
		}
	}

	public void AMLNMHGGPGJ(MILOOLGACKD HCPOADIFHII, bool GGOAIPJMOHC)
	{
		tpsShootHUDNameplate?.AMLNMHGGPGJ(HCPOADIFHII);
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD?.JEECHHBMPHO(HCPOADIFHII);
		if (!string.IsNullOrEmpty(HCPOADIFHII.EAPDALGAFOH.PJNFGDILOBP))
		{
			string text = HCPOADIFHII.EAPDALGAFOH.PJNFGDILOBP;
			if (!text.EndsWith(".prefab"))
			{
				text += ".prefab";
			}
			EffectFx effectFx = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.IFNOGMCLLNE(text);
			Transform transform = IEACMKBNCLB?.EDMBEPIGOKE(PIMILFHPNJI.RoleFootRootNode);
			effectFx.transform.SetParent(transform ?? base.transform);
			effectFx.transform.MDCAEBBOIKK();
			effectFx.LEEGGLBECPL(2f);
		}
	}

	public void NDPMJPLJBJF(AAGFPNLJNJN DFGPLNFHAEB)
	{
		playerGun.NDPMJPLJBJF(DFGPLNFHAEB);
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.PKLDCDCKHLO(DFGPLNFHAEB);
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.BKBEHEHMMCD(DFGPLNFHAEB);
	}

	public void ALKPHMHCNPG()
	{
		HFGHGKMAADF = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
	}

	protected void AMAIOGNBIPI()
	{
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.EKJGLLEMJIA();
	}

	private void CEIPCIEDMJD()
	{
		Vector2 vector = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.NCCCOEBKFGH();
		Ray ray = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.ScreenPointToRay(vector);
		IPKILEAOPCH.position = ray.GetPoint(100f);
		MGODGAMNDIG.solver.target = IPKILEAOPCH;
	}

	protected override void Awake()
	{
		base.Awake();
		MGODGAMNDIG = GetComponent<GFAimIK>();
		PALODHKKFPN = GetComponent<WeaponAssembler>();
		IEACMKBNCLB = GetComponent<ModelLgpBehaviour>();
	}

	private bool OBJOGANAHLN()
	{
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		AnimatorStateInfo nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(0);
		if ((currentAnimatorStateInfo.IsName("tpsshoot_AimStart") && currentAnimatorStateInfo.normalizedTime >= 0.4f) || (currentAnimatorStateInfo.IsName("tpsshoot_Aim") && !nextAnimatorStateInfo.IsName("tpsshoot_AimEnd")))
		{
			return true;
		}
		return false;
	}

	private void AHFNADOMHJN(Vector3 AFEANGCIHIP, bool MNPOKNDMJLB = false)
	{
		lastAttackTime = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
		Transform transform = LNBPCIDIPBG(0);
		Vector3 normalized = (AFEANGCIHIP - transform.position).normalized;
		HAIABPHKMIA(transform, normalized, MNPOKNDMJLB);
		IMBCNNCGIND();
		IPKILEAOPCH.position = AFEANGCIHIP;
		MGODGAMNDIG.solver.target = IPKILEAOPCH;
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.HHNNHAMLIBH();
	}

	private bool CGPMMIKEGMM()
	{
		if (animator.GetCurrentAnimatorStateInfo(0).IsName("tpsshoot_Idle"))
		{
			return true;
		}
		return false;
	}

	private void DOJCNCLABFO()
	{
		animator.ResetTrigger("Reload");
		animator.SetInteger("State", 1);
	}

	private void IMBCNNCGIND()
	{
		animator.SetTrigger("Shoot");
		if (animationEvent != null)
		{
			MapField<uint, uint> mapField = LKPKEOCIFAI.MIMNIEJBLCO.OCENEMJNJJB;
			if (mapField != null && mapField.TryGetValue(animationEvent.audioWeaponTypeId, out var value))
			{
				HMPMFFELAPA.KPCECKEDIJD(animationEvent.audioWeaponTypeId, animationEvent.audioWeaponSkinId, out var NEIECDLMAOC, out var LIGKODKEHFE);
				CGBMGEDJEOK.GIHGGCIHBLK((int)value, null, NEIECDLMAOC, LIGKODKEHFE);
			}
		}
	}

	public float COMIONGDDFM()
	{
		float result = 0f;
		if (aimState == OOBFANIBCHM.AimingCharging)
		{
			result = (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - lastAttackTime) / playerGun.EPGPFCMBOEC;
			result = Mathf.Clamp(result, 0f, 1f);
		}
		else if (aimState == OOBFANIBCHM.AimingCharged)
		{
			result = 1f;
		}
		return result;
	}

	private void COLFMNNJAJJ()
	{
		playerState = FDIMOPHBINN.InBunker;
		if (isStun)
		{
			FHPLHHPKAGO();
		}
		else
		{
			ANKGAGIMJNA();
			if (playerGun.HAEIKNIIDCF())
			{
				HBPCKJPPLDL();
				if (GJGEHKNHIHE())
				{
					playerGun.OKHHPCNMIAC();
				}
			}
		}
		MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.DFNNPNNOIOP();
	}

	public override int BEOJMBBFPAO(Character NDAJIJLLPDN, int LOKMLJIFKIO, Collider FECLPCNNACO, Vector3 LNANAAHCIPK, bool JHAPPHGCCFJ = false, JIBHGPEMHLB DGPICDJFGHJ = JIBHGPEMHLB.Primary)
	{
		materialCtrl?.BNGCAIEBDAE(PIPHKFIFNID);
		GameObject gameObject = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.FJHBOPGOIKG();
		if ((object)gameObject != null)
		{
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		OBMLDKOAAIF = true;
		PEJMNHDOCJA = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
		return PFNMINLLJFD(NDAJIJLLPDN, LOKMLJIFKIO, FECLPCNNACO, JHAPPHGCCFJ, DGPICDJFGHJ);
	}

	private void ONFLPONCJII()
	{
		animator.speed = 1f;
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		AnimatorStateInfo nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.IsName("tpsshoot_Reload"))
		{
			animator.speed = currentAnimatorStateInfo.length / playerGun.COHKGGENHIA;
		}
		else if (currentAnimatorStateInfo.IsName("tpsshoot_Shoot") && !nextAnimatorStateInfo.IsName("tpsshoot_AimEnd"))
		{
			animator.speed = currentAnimatorStateInfo.length / playerGun.EPGPFCMBOEC;
		}
		if ((currentAnimatorStateInfo.IsName("tpsshoot_Reload") && nextAnimatorStateInfo.IsName("tpsshoot_AimStart")) || (currentAnimatorStateInfo.IsName("tpsshoot_Idle") && nextAnimatorStateInfo.IsName("tpsshoot_Aim")))
		{
			float normalizedTime = animator.GetAnimatorTransitionInfo(0).normalizedTime;
			MGODGAMNDIG.solver.IKPositionWeight = normalizedTime;
		}
		else if (currentAnimatorStateInfo.IsName("tpsshoot_Aim") && nextAnimatorStateInfo.IsName("tpsshoot_Idle"))
		{
			float normalizedTime2 = animator.GetAnimatorTransitionInfo(0).normalizedTime;
			MGODGAMNDIG.solver.IKPositionWeight = 1f - normalizedTime2;
		}
		else if (currentAnimatorStateInfo.IsName("tpsshoot_AimStart") || currentAnimatorStateInfo.IsName("tpsshoot_Aim") || currentAnimatorStateInfo.IsName("tpsshoot_Shoot"))
		{
			MGODGAMNDIG.solver.IKPositionWeight = 1f;
		}
		else
		{
			MGODGAMNDIG.solver.IKPositionWeight = 0f;
		}
	}

	private void BNEOMEMGDHB()
	{
		aimState = OOBFANIBCHM.NotReadyToFire;
		if (playerState == FDIMOPHBINN.SkillAttack)
		{
			playerGun.MEKJKPBGBIC();
			DOJCNCLABFO();
			CEIPCIEDMJD();
			if (!HOPDMDMOPFK())
			{
				return;
			}
			Vector3 worldPosition = Vector3.zero;
			bool flag = false;
			Vector2 vector = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.NCCCOEBKFGH();
			Ray ray = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.ScreenPointToRay(vector);
			if (Physics.Raycast(ray, out var hitInfo, 1000f, LayerMask.GetMask("Enemy", "DynamicEnvironment")))
			{
				if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
				{
					Character character = LAAOOEIGHKJ.HNHGCLLFBGC<Character>(hitInfo.collider.transform);
					if (character != null && !character.isDie)
					{
						worldPosition = hitInfo.point;
						flag = true;
					}
				}
				else if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("DynamicEnvironment"))
				{
					Shelter shelter = LAAOOEIGHKJ.HNHGCLLFBGC<Shelter>(hitInfo.collider.transform);
					if (shelter != null && !shelter.FAFFDICNFOP())
					{
						worldPosition = hitInfo.point;
						flag = true;
					}
				}
				else if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Summon") && LAAOOEIGHKJ.HNHGCLLFBGC<Missile>(hitInfo.collider.transform) != null)
				{
					worldPosition = hitInfo.point;
					flag = true;
				}
			}
			if (!flag)
			{
				worldPosition = ray.GetPoint(100f);
			}
			GameObject gameObject = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.MKILCGFNCDI();
			gameObject.transform.position = LNBPCIDIPBG(0).position;
			if (IPKILEAOPCH != null)
			{
				gameObject.transform.LookAt(worldPosition);
			}
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			playerState = FDIMOPHBINN.SkillAttacking;
			KEGKNHAAGBB = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime;
			return;
		}
		if (playerState == FDIMOPHBINN.SkillAttacking)
		{
			if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curUnscaleGameTime - KEGKNHAAGBB > 0.2f)
			{
				HLPCLLNAJIF?.Invoke();
				MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.ECBLAMOCEIE(0.15f, 0.1f);
				GameObject gameObject2 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.FDMMNBCFAOE();
				gameObject2.transform.position = Vector3.zero;
				gameObject2.KJKHOEOBEPE(JLDANEKNAAH: false);
				gameObject2.KJKHOEOBEPE(JLDANEKNAAH: true);
				playerState = FDIMOPHBINN.InBunker;
			}
			return;
		}
		if (isStun)
		{
			COLFMNNJAJJ();
			return;
		}
		if (TpsShootGameManager.KNELMBIGANO)
		{
			if (JADFKFJJPEG.OHFOCPOLLEI)
			{
				EMPPDIMLMNF();
				LLCOECJFCLM();
				return;
			}
		}
		else if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC || Application.isEditor)
		{
			if (TpsShootGameManager.FJBIJPPMPLK == PNDMODLPAKP.ManualFire)
			{
				if (GFInput.GetMouseButtonDown(0) && playerState == FDIMOPHBINN.Attack)
				{
					MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.BHPGBPCEBHD++;
				}
				if (GFInput.GetMouseButton(0) && playerState == FDIMOPHBINN.Attack)
				{
					LLCOECJFCLM();
				}
				if (GFInput.GetMouseButton(1) && playerGun.AJKNLFGKEND())
				{
					EMPPDIMLMNF();
					return;
				}
			}
			if (TpsShootGameManager.FJBIJPPMPLK == PNDMODLPAKP.AutoFire && (GFInput.GetMouseButton(1) || GFInput.GetMouseButton(0)) && playerGun.AJKNLFGKEND())
			{
				EMPPDIMLMNF();
				LLCOECJFCLM();
				return;
			}
		}
		else if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.Mobile && GFInput.GetMouseButton(0) && playerGun.AJKNLFGKEND())
		{
			EMPPDIMLMNF();
			if (TpsShootGameManager.FJBIJPPMPLK == PNDMODLPAKP.AutoFire)
			{
				LLCOECJFCLM();
			}
			return;
		}
		COLFMNNJAJJ();
	}
}
