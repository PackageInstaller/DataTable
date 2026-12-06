using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class Bullet : MonoBehaviour
{
	public int damage;

	public float speed = 200f;

	public float maxDistance = 100f;

	private Character NDAJIJLLPDN;

	private Vector3 MNINGHEOHOK;

	private Vector3 HJLOLBKCMOJ;

	private Vector3 JBMLGDMNKAH;

	private List<Character> MNJJMPPPNLD = new List<Character>();

	private bool FBLFCFIAOBO;

	public bool isExtraBullet;

	public List<uint> _buffs = new List<uint>();

	public void LPGHBBNLIFA(Character NDAJIJLLPDN, int LOKMLJIFKIO, Transform MDCCFNMLKHI, Vector3 HJLOLBKCMOJ, bool IIHFNBFIEOO)
	{
		if (MDCCFNMLKHI == null)
		{
			LoggerHelper.Error("子弹初始化失败，枪口挂点为空");
			MLMCLCIFFBP();
			return;
		}
		this.NDAJIJLLPDN = NDAJIJLLPDN;
		damage = LOKMLJIFKIO;
		this.HJLOLBKCMOJ = HJLOLBKCMOJ;
		isExtraBullet = IIHFNBFIEOO;
		MNINGHEOHOK = MDCCFNMLKHI.position;
		transform.position = MNINGHEOHOK;
		transform.localScale = Vector3.one;
		transform.forward = HJLOLBKCMOJ;
		JBMLGDMNKAH = MNINGHEOHOK;
		MNJJMPPPNLD.Clear();
		FBLFCFIAOBO = false;
		_buffs.Clear();
		if (NDAJIJLLPDN.characterType != NCKABGIEEJD.Player)
		{
			return;
		}
		foreach (KeyValuePair<uint, MILOOLGACKD> item in MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.EJPEBFLLLEB)
		{
			_buffs.Add(item.Value.JDIOPLGDMBD);
		}
	}

	private void MLMCLCIFFBP()
	{
		FBLFCFIAOBO = true;
	}

	private void Awake()
	{
		speed = LKPKEOCIFAI.ANBAOBPFKMD.OPLGEDKHLAJ;
	}

	private void PINCLEFNGPK(RaycastHit HCAMKFEPJJI)
	{
		HitFx hitFx = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.JBBEAJKPKMH();
		if (hitFx != null)
		{
			hitFx.transform.position = HCAMKFEPJJI.point;
			hitFx.transform.forward = new Vector3(UnityEngine.Random.Range(-1, 1), UnityEngine.Random.Range(-1, 1), UnityEngine.Random.Range(-1, 1));
		}
	}

	private void KDPPFFDLKHE(Character NLGGLEIHEGG, Collider FECLPCNNACO, RaycastHit GHNKNAOKKJB)
	{
		int num = damage;
		Enemy enemy = NLGGLEIHEGG as Enemy;
		foreach (uint buff in _buffs)
		{
			BNKDCBLCCDK dataById = LKPKEOCIFAI.LAEOHPCPPNO.GetDataById(buff);
			switch ((FJFPLIBNPEL)dataById.IEELGIJIDAL)
			{
			case FJFPLIBNPEL.RangeDamage:
			{
				float num3 = dataById.BLBAOLKJKLI[0];
				float num4 = dataById.BLBAOLKJKLI[1];
				float num5 = dataById.BLBAOLKJKLI[2];
				foreach (Enemy item in MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.enemySpawner.PBJKKAAOABA())
				{
					if (!(item == NLGGLEIHEGG) && item.transform.position.x > GHNKNAOKKJB.point.x - num3 && item.transform.position.x < GHNKNAOKKJB.point.x + num3 && item.transform.position.y > GHNKNAOKKJB.point.y - num4 && item.transform.position.y < GHNKNAOKKJB.point.y + num4 && item.transform.position.z > GHNKNAOKKJB.point.z - num5 && item.transform.position.z < GHNKNAOKKJB.point.z + num5)
					{
						item.BEOJMBBFPAO(NDAJIJLLPDN, damage, FECLPCNNACO, (item.bindInfo.foibleRoot.Count > 0) ? item.bindInfo.foibleRoot.get_Item(0).transform.position : item.transform.position, JHAPPHGCCFJ: false, JIBHGPEMHLB.Secondary);
					}
				}
				break;
			}
			case FJFPLIBNPEL.BreakSheildDamage:
			{
				float num6 = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.buffManager.IALIEBPEAHA();
				if (NLGGLEIHEGG.shield > 0 && (float)NLGGLEIHEGG.shield <= (float)num * num6 && enemy.enemyType != ADMJFBJEAGF.Boss)
				{
					float num7 = (float)dataById.BLBAOLKJKLI[0] / 100f * (float)NLGGLEIHEGG.maxHp;
					num = (int)((float)num + num7);
				}
				break;
			}
			case FJFPLIBNPEL.LowHpDamage:
				if (enemy.enemyType != ADMJFBJEAGF.Boss)
				{
					float num2 = (float)dataById.BLBAOLKJKLI[0] * (1f - (float)NLGGLEIHEGG.hp / (float)NLGGLEIHEGG.maxHp);
					num = (int)Mathf.Ceil((float)num + num2);
				}
				break;
			}
		}
		NLGGLEIHEGG.BEOJMBBFPAO(NDAJIJLLPDN, num, FECLPCNNACO, GHNKNAOKKJB.point, JHAPPHGCCFJ: false, (!isExtraBullet) ? JIBHGPEMHLB.Primary : JIBHGPEMHLB.Secondary);
	}

	private void Update()
	{
		if (FBLFCFIAOBO)
		{
			MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.MLMCLCIFFBP(this);
			FBLFCFIAOBO = false;
			return;
		}
		Vector3 vector = transform.position + HJLOLBKCMOJ * speed * Time.deltaTime;
		Vector3 direction = vector - JBMLGDMNKAH;
		RaycastHit[] array = Physics.RaycastAll(JBMLGDMNKAH, direction, Vector3.Distance(JBMLGDMNKAH, vector), LayerMask.GetMask("Friend", "Enemy", "DynamicEnvironment", "Summon"));
		Array.Sort(array, (RaycastHit x, RaycastHit y) => x.distance.CompareTo(y.distance));
		RaycastHit[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			RaycastHit raycastHit = array2[num];
			if (raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("Friend") || raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
			{
				if (NDAJIJLLPDN.characterType == NCKABGIEEJD.Enemy && raycastHit.collider.gameObject.CompareTag("Player"))
				{
					transform.position = raycastHit.point;
					Player player = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.player;
					if (player != null && player.playerState == FDIMOPHBINN.InBunker)
					{
						MLMCLCIFFBP();
						return;
					}
					player.BEOJMBBFPAO(NDAJIJLLPDN, damage, null, player.transform.position);
					MLMCLCIFFBP();
					return;
				}
				Character character = LAAOOEIGHKJ.HNHGCLLFBGC<Character>(raycastHit.collider.transform);
				if (!(character != null) || character.characterType == NDAJIJLLPDN.characterType || character.isDie || MNJJMPPPNLD.Contains(character))
				{
					continue;
				}
				Collider collider = null;
				if (character.characterType == NCKABGIEEJD.Enemy)
				{
					Enemy enemy = character as Enemy;
					collider = ((character.bindInfo != null && character.bindInfo.MLOENDMIBCJ(raycastHit.collider, NDAJIJLLPDN)) ? raycastHit.collider : null);
					if (collider == null)
					{
						float num2 = ((enemy != null && enemy.enemyType == ADMJFBJEAGF.Boss) ? 3f : 1f);
						RaycastHit[] array3 = Physics.RaycastAll(raycastHit.point, direction, num2, LayerMask.GetMask("Enemy"));
						Array.Sort(array3, (RaycastHit x, RaycastHit y) => x.distance.CompareTo(y.distance));
						RaycastHit[] array4 = array3;
						for (int num3 = 0; num3 < array4.Length; num3++)
						{
							RaycastHit raycastHit2 = array4[num3];
							if (!(raycastHit2.collider == raycastHit.collider) && raycastHit2.collider.gameObject.layer == KBEBLHEANKM.EKCHDEJJGGA)
							{
								Character character2 = LAAOOEIGHKJ.HNHGCLLFBGC<Character>(raycastHit2.collider.transform);
								if (character2 != null && character == character2 && character2.characterType != NDAJIJLLPDN.characterType && !character.isDie && character2.bindInfo != null && character2.bindInfo.MLOENDMIBCJ(raycastHit2.collider, NDAJIJLLPDN))
								{
									collider = raycastHit2.collider;
									break;
								}
							}
						}
					}
					PINCLEFNGPK(raycastHit);
				}
				else if (character.characterType == NCKABGIEEJD.Player)
				{
					Player player2 = character as Player;
					if (player2 != null && player2.playerState == FDIMOPHBINN.InBunker)
					{
						transform.position = raycastHit.point;
						MLMCLCIFFBP();
						return;
					}
				}
				KDPPFFDLKHE(character, collider, raycastHit);
				MNJJMPPPNLD.Add(character);
				if (character.characterType == NCKABGIEEJD.Enemy)
				{
					MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.GGNIPNCMNGJ(collider != null);
				}
				if (!(NDAJIJLLPDN.gun is KCCNJPMMHIE kCCNJPMMHIE))
				{
					transform.position = raycastHit.point;
					MLMCLCIFFBP();
					return;
				}
				if (!kCCNJPMMHIE.OMIHKEHMPAI)
				{
					transform.position = raycastHit.point;
					MLMCLCIFFBP();
					return;
				}
			}
			else
			{
				if (NDAJIJLLPDN.characterType != NCKABGIEEJD.Player)
				{
					continue;
				}
				bool flag = false;
				if (raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("DynamicEnvironment"))
				{
					Shelter shelter = LAAOOEIGHKJ.HNHGCLLFBGC<Shelter>(raycastHit.collider.transform);
					if (shelter != null)
					{
						shelter.PFNMINLLJFD(damage, NDAJIJLLPDN);
						flag = true;
					}
				}
				else if (raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("Summon"))
				{
					Missile missile = LAAOOEIGHKJ.HNHGCLLFBGC<Missile>(raycastHit.collider.transform);
					if (missile != null)
					{
						missile.BEOJMBBFPAO(damage);
						flag = true;
					}
				}
				if (flag)
				{
					MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.GIECKMGGMLJ(raycastHit, damage, OAPPFGCJBJJ: false, EOODJGMBMDG: false);
					MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.GGNIPNCMNGJ(OAPPFGCJBJJ: false);
					PINCLEFNGPK(raycastHit);
					transform.position = raycastHit.point;
					MLMCLCIFFBP();
					return;
				}
			}
		}
		transform.position = vector;
		JBMLGDMNKAH = transform.position;
		if (Vector3.Distance(MNINGHEOHOK, JBMLGDMNKAH) > maxDistance)
		{
			MLMCLCIFFBP();
		}
	}
}
