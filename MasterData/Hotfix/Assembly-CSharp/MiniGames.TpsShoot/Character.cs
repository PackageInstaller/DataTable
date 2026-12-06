using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class Character : MonoBehaviour
{
	public NCKABGIEEJD characterType;

	public new string name;

	public int maxHp;

	public int hp;

	public int maxShield;

	public int shield;

	public int atk;

	public int def;

	public Animator animator;

	public GFAnimationEvent animationEvent;

	public BHJNPKAMMBF gun;

	public BindInfo bindInfo;

	public AHCLGBHAOKD tpsShootHUDNameplate;

	public KIOINEHAAON materialCtrl;

	public float exAtkRate;

	public int exShieldRecover;

	public bool isDie;

	public float dieBeginTime;

	private List<Material> GADFFGCHOLG = new List<Material>();

	public int MINGDLJDFFO
	{
		get
		{
			if (characterType == NCKABGIEEJD.Player)
			{
				return Mathf.RoundToInt((float)MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.MADNJMAPIHA().FBGGANHPOHP * (1f + exAtkRate));
			}
			return Mathf.RoundToInt((float)atk * (1f + exAtkRate));
		}
	}

	public unsafe void ADLBGNDDGPG(int DMPPOHIHHBJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xC9*/;
	}

	protected virtual void HDOGLJFOJCP(float PHLIBECGKMO)
	{
	}

	protected int PFNMINLLJFD(Character NDAJIJLLPDN, int LOKMLJIFKIO, Collider BNJHBAFAOPD, bool JHAPPHGCCFJ, JIBHGPEMHLB DGPICDJFGHJ)
	{
		LOKMLJIFKIO -= def;
		if (BNJHBAFAOPD != null)
		{
			float num = 1f;
			if (NDAJIJLLPDN is Player player)
			{
				num += player.playerGun.LKLEPHHDJGC;
			}
			if (this is Enemy enemy)
			{
				switch (DGPICDJFGHJ)
				{
				case JIBHGPEMHLB.Primary:
				{
					float num3 = enemy.AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.Primary_Crit_Injured_Up);
					num += num3 * 0.01f;
					break;
				}
				case JIBHGPEMHLB.Secondary:
				{
					float num2 = enemy.AEDFHHMOFEA<FPFJNNFJKFB>().JOKJKBCBJAG(NANILKEGECB.Secondary_Crit_Injured_Up);
					num += num2 * 0.01f;
					break;
				}
				}
			}
			LOKMLJIFKIO = (int)((float)LOKMLJIFKIO * num);
		}
		LOKMLJIFKIO = Mathf.Max(LOKMLJIFKIO, 0);
		LoggerHelper.Info(string.Format("{0}受到{1}点{2}伤害，剩余血量：{3}，剩余护盾：{4}，忽略护盾：{5}", name, LOKMLJIFKIO, (BNJHBAFAOPD != null) ? "弱点" : "", hp, shield, JHAPPHGCCFJ));
		if (!JHAPPHGCCFJ)
		{
			float num4 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.IALIEBPEAHA();
			if (this is Enemy { enemyType: ADMJFBJEAGF.Boss })
			{
				num4 = (float)LKPKEOCIFAI.ANBAOBPFKMD.ANHFMEKGDHK / 100f;
			}
			if ((float)shield > (float)LOKMLJIFKIO * num4)
			{
				shield = (int)((float)shield - (float)LOKMLJIFKIO * num4);
				LOKMLJIFKIO = 0;
			}
			else
			{
				LOKMLJIFKIO = (int)((float)LOKMLJIFKIO - (float)shield / num4);
				shield = 0;
				KABKHIHOFJM(LOKMLJIFKIO);
			}
		}
		else
		{
			KABKHIHOFJM(LOKMLJIFKIO);
		}
		return LOKMLJIFKIO;
	}

	public void IJFLEMHKFGF(string LOFOELMBDBM, int KOALGAPPHMK, int BFEBCENKOJC, int PDAFHICGPFD, int IEMBGKKIHJK)
	{
		name = LOFOELMBDBM;
		maxHp = KOALGAPPHMK;
		hp = KOALGAPPHMK;
		maxShield = BFEBCENKOJC;
		shield = BFEBCENKOJC;
		atk = PDAFHICGPFD;
		def = IEMBGKKIHJK;
		exAtkRate = 0f;
		exShieldRecover = 0;
		isDie = false;
		dieBeginTime = 0f;
	}

	protected void NIIEPDIHKLE()
	{
		tpsShootHUDNameplate = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.MNKILNIKKEI();
		tpsShootHUDNameplate.KFPGBENBMNM(this);
	}

	public void JNGEEGEOFCI()
	{
		animator.enabled = true;
	}

	protected virtual void AJDJGIBPJBJ()
	{
	}

	public void NIHPKCLCANI(string GCCCBHHKFIM)
	{
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>();
		string text = GCCCBHHKFIM + " (Instance)";
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] array = componentsInChildren[i].materials;
			bool flag = false;
			for (int j = 0; j < array.Length; j++)
			{
				if ((array[j].name == text) | flag)
				{
					flag = true;
					if (j < array.Length - 1)
					{
						array[j] = array[j + 1];
					}
				}
			}
			if (flag)
			{
				Array.Resize(ref array, array.Length - 1);
				componentsInChildren[i].materials = array;
			}
		}
	}

	public void OPAGPJNHFGA(int BGDNJLJBGHF)
	{
		hp += BGDNJLJBGHF;
		hp = Mathf.Clamp(hp, 0, maxHp);
	}

	protected virtual void KHOEHCOAEHE()
	{
	}

	public void MKFMLDNKIPB(string GCCCBHHKFIM)
	{
		if (characterType != NCKABGIEEJD.Enemy || (this as Enemy).enemyType == ADMJFBJEAGF.Buff)
		{
			return;
		}
		SkinnedMeshRenderer[] componentsInChildren = GetComponentsInChildren<SkinnedMeshRenderer>();
		string text = GCCCBHHKFIM + " (Instance)";
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] array = componentsInChildren[i].materials;
			bool flag = true;
			for (int j = 0; j < array.Length; j++)
			{
				if (array[j].name == text)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				Array.Resize(ref array, array.Length + 1);
				Material material = Singleton<JIHMNDGPNMF>.Instance.ODKNJMMCOKB(GCCCBHHKFIM);
				array[array.Length - 1] = material;
				GADFFGCHOLG.Add(material);
				componentsInChildren[i].materials = array;
			}
		}
	}

	protected virtual void HAIABPHKMIA(Transform MDCCFNMLKHI, Vector3 HJLOLBKCMOJ, bool MNPOKNDMJLB)
	{
		gun.DPEPAMAHHCO(this, MINGDLJDFFO, MDCCFNMLKHI, HJLOLBKCMOJ, MNPOKNDMJLB);
	}

	private void KABKHIHOFJM(int PEKLGBHAABD)
	{
		if (hp <= PEKLGBHAABD)
		{
			hp = 0;
			if (!isDie)
			{
				ICNEAHCIBDP();
			}
		}
		else
		{
			hp -= PEKLGBHAABD;
		}
	}

	protected virtual void Awake()
	{
		animator = GetComponent<Animator>();
		animationEvent = GetComponent<GFAnimationEvent>() ?? gameObject.AddComponent<GFAnimationEvent>();
		JPEBBLBBPFD lBAGFFMFJLC = JPEBBLBBPFD.HKLKNDGMIDF(gameObject, KLFLCLAAAAC.eEnemy, StageSide.NAN, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Normal);
		materialCtrl = KIOINEHAAON.MPENGAFKFIL(lBAGFFMFJLC);
		bindInfo = GetComponent<BindInfo>();
		if (bindInfo == null)
		{
			bindInfo = gameObject.AddComponent<BindInfo>();
		}
	}

	public void COPDHIACDBJ(float PHLIBECGKMO)
	{
		if (MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.gameState == PDHODOACMJP.Playing)
		{
			if (isDie)
			{
				HDOGLJFOJCP(PHLIBECGKMO);
			}
			else
			{
				LKOLLIOIEBI(PHLIBECGKMO);
			}
		}
	}

	protected virtual void OnDestroy()
	{
	}

	protected virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		gun?.Update();
	}

	public unsafe void MKLLEIHIKMG(int BGDNJLJBGHF)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(uint*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xC9*/;
	}

	protected void BFJKDBJJFIO()
	{
		if (tpsShootHUDNameplate != null)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.ECLAIEECBPB(tpsShootHUDNameplate);
			tpsShootHUDNameplate = null;
		}
	}

	public virtual int BEOJMBBFPAO(Character NDAJIJLLPDN, int LOKMLJIFKIO, Collider BNJHBAFAOPD, Vector3 LNANAAHCIPK, bool JHAPPHGCCFJ = false, JIBHGPEMHLB DGPICDJFGHJ = JIBHGPEMHLB.Primary)
	{
		return PFNMINLLJFD(NDAJIJLLPDN, LOKMLJIFKIO, BNJHBAFAOPD, JHAPPHGCCFJ, DGPICDJFGHJ);
	}

	protected virtual void JBLDOCAHDPC()
	{
	}

	public void KDMCNCLOLBH(float ENOIGIGFLFJ)
	{
		hp += (int)((float)maxHp * ENOIGIGFLFJ);
		hp = Mathf.Clamp(hp, 0, maxHp);
	}

	public void KGEKJHIDDJN()
	{
	}

	protected virtual void ICNEAHCIBDP()
	{
		isDie = true;
		dieBeginTime = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		KGEKJHIDDJN();
	}

	public Transform LNBPCIDIPBG(int JFDBEBMJNEE)
	{
		if (bindInfo != null && bindInfo.LNBPCIDIPBG(JFDBEBMJNEE) != null)
		{
			return bindInfo.LNBPCIDIPBG(JFDBEBMJNEE);
		}
		return transform;
	}

	public void NIIEPDIHKLE(AHCLGBHAOKD APANMOBJMMA)
	{
		tpsShootHUDNameplate = APANMOBJMMA;
		tpsShootHUDNameplate.KFPGBENBMNM(this);
	}

	public void HEAHGBMBIPL()
	{
		animator.enabled = false;
	}
}
