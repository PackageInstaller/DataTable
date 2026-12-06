using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class AANJPBIGDPM
{
	public Stack<PoolObject> OCMCIJEGEKJ = new Stack<PoolObject>();

	private bool NCLNAJKCEMJ;

	private GameObject NOMDPMHNAEI;

	private int MLCMDLNCMBN;

	private GMMGCJNJEAI CJOLBDBFKHN;

	private void NDHFLHAIPFG(GameObject BPNAMLNEDMJ)
	{
		BulletMonster component = BPNAMLNEDMJ.GetComponent<BulletMonster>();
		if (component != null && component.bulletEffect == null)
		{
			GameObject gameObject = Object.Instantiate(Singleton<IAEHKHOJJGL>.Instance.OKHJPJJMGPH);
			gameObject.transform.SetParent(BPNAMLNEDMJ.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			component.bulletEffect = gameObject;
			ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].GetComponent<Renderer>().sortingOrder += 80;
			}
		}
	}

	public void JFICENFDKPJ(PoolObject IIMJMBHHALK)
	{
		if (CJOLBDBFKHN.Equals(IIMJMBHHALK.PoolName))
		{
			_ = IIMJMBHHALK.IsPooled;
			if (!(IIMJMBHHALK == null))
			{
				ILHBLPKHGHH(IIMJMBHHALK);
			}
		}
		else
		{
			Debug.LogError($"Trying to add object to incorrect pool {IIMJMBHHALK.PoolName} {CJOLBDBFKHN}");
		}
	}

	public AANJPBIGDPM(GMMGCJNJEAI CJOLBDBFKHN, GameObject NOMDPMHNAEI, int JHMFBPJEAAG, bool NCLNAJKCEMJ)
	{
		this.CJOLBDBFKHN = CJOLBDBFKHN;
		this.NOMDPMHNAEI = NOMDPMHNAEI;
		MLCMDLNCMBN = JHMFBPJEAAG;
		this.NCLNAJKCEMJ = NCLNAJKCEMJ;
		for (int i = 0; i < JHMFBPJEAAG; i++)
		{
			ILHBLPKHGHH(OHGDCHONMNO());
		}
	}

	private void PBOJCOOONCD(GameObject PJIBLJBPEAO, GMMGCJNJEAI CJOLBDBFKHN)
	{
		switch (CJOLBDBFKHN)
		{
		case GMMGCJNJEAI.WeakEffect:
			Singleton<IAEHKHOJJGL>.Instance.FDOKKMFIPAD(PJIBLJBPEAO);
			break;
		case GMMGCJNJEAI.PoisonEffect:
			Singleton<IAEHKHOJJGL>.Instance.FDOKKMFIPAD(PJIBLJBPEAO);
			break;
		case GMMGCJNJEAI.PalsyEffect:
			Singleton<IAEHKHOJJGL>.Instance.FDOKKMFIPAD(PJIBLJBPEAO);
			break;
		case GMMGCJNJEAI.Poisoning:
			Singleton<IAEHKHOJJGL>.Instance.FDOKKMFIPAD(PJIBLJBPEAO);
			break;
		case GMMGCJNJEAI.BoomSign:
			Singleton<IAEHKHOJJGL>.Instance.FDOKKMFIPAD(PJIBLJBPEAO);
			break;
		case GMMGCJNJEAI.WeakZone:
			Singleton<IAEHKHOJJGL>.Instance.FDOKKMFIPAD(PJIBLJBPEAO);
			break;
		case GMMGCJNJEAI.Exp:
			Singleton<IAEHKHOJJGL>.Instance.FDOKKMFIPAD(PJIBLJBPEAO);
			break;
		case GMMGCJNJEAI.EmptyTransObject:
		case GMMGCJNJEAI.BoomEffect:
			break;
		}
	}

	private void ILHBLPKHGHH(PoolObject IIMJMBHHALK)
	{
		IIMJMBHHALK.gameObject.SetActive(value: false);
		OCMCIJEGEKJ.Push(IIMJMBHHALK);
		IIMJMBHHALK.IsPooled = true;
	}

	private PoolObject OHGDCHONMNO()
	{
		GameObject gameObject = Object.Instantiate(NOMDPMHNAEI);
		PoolObject poolObject = gameObject.GetComponent<PoolObject>();
		if (poolObject == null)
		{
			poolObject = gameObject.AddComponent<PoolObject>();
		}
		poolObject.PoolName = CJOLBDBFKHN;
		PBOJCOOONCD(gameObject, CJOLBDBFKHN);
		if (poolObject.DHCJIBKENDH)
		{
			LLOJJNBBEPO(poolObject.gameObject);
		}
		if (poolObject.DJOEBFNKBHA)
		{
			AHLNGCBMAEC(poolObject.gameObject);
		}
		if (poolObject.KACKNFKJIPL)
		{
			NDHFLHAIPFG(poolObject.gameObject);
		}
		return poolObject;
	}

	public PoolObject KOFBCFIJLFF(Vector3 OPADFCOKLIM, Quaternion LLKOLAIIBDB)
	{
		if (MonsterPointCenter.curMonsterNum >= 60 && CJOLBDBFKHN.ToString().StartsWith("Monster"))
		{
			return null;
		}
		if (CJOLBDBFKHN.ToString().StartsWith("Monster"))
		{
			MonsterPointCenter.curMonsterNum++;
		}
		PoolObject poolObject = null;
		if (OCMCIJEGEKJ.Count > 0)
		{
			poolObject = OCMCIJEGEKJ.Pop();
		}
		else if (!NCLNAJKCEMJ)
		{
			MLCMDLNCMBN++;
			poolObject = OHGDCHONMNO();
		}
		GameObject gameObject = null;
		if (poolObject != null)
		{
			poolObject.IsPooled = false;
			gameObject = poolObject.gameObject;
			gameObject.transform.position = OPADFCOKLIM;
			gameObject.transform.rotation = LLKOLAIIBDB;
			gameObject.SetActive(value: true);
		}
		if (poolObject.DFAFLLLHFFB)
		{
			PCMBDMLOHJP(gameObject, CJOLBDBFKHN);
		}
		return poolObject;
	}

	private void PCMBDMLOHJP(GameObject BPNAMLNEDMJ, GMMGCJNJEAI CJOLBDBFKHN)
	{
		uint num = (uint)CJOLBDBFKHN;
		EGADGHKJCIC dataById = LKPKEOCIFAI.DABAMNIBPNP.GetDataById(num);
		MonsterBase component = BPNAMLNEDMJ.GetComponent<MonsterBase>();
		component.CLPLMABDLHG((int)CJOLBDBFKHN);
		if (dataById == null)
		{
			LoggerHelper.Error("monsterId 找不到 id为：" + num);
		}
		else
		{
			component.PCMBDMLOHJP(dataById);
		}
	}

	private void LLOJJNBBEPO(GameObject BPNAMLNEDMJ)
	{
		Bullet component = BPNAMLNEDMJ.GetComponent<Bullet>();
		if (component != null && component.bulletEffect == null)
		{
			GameObject gameObject = Object.Instantiate(Singleton<IAEHKHOJJGL>.Instance.OKPIFHHGFAN);
			gameObject.transform.SetParent(BPNAMLNEDMJ.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			component.bulletEffect = gameObject;
			ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].GetComponent<Renderer>().sortingOrder += 80;
			}
		}
	}

	private void AHLNGCBMAEC(GameObject BPNAMLNEDMJ)
	{
		BulletGrenade component = BPNAMLNEDMJ.GetComponent<BulletGrenade>();
		if (component != null && component.bulletEffect == null)
		{
			GameObject gameObject = Object.Instantiate(Singleton<IAEHKHOJJGL>.Instance.OKHJPJJMGPH);
			gameObject.transform.SetParent(BPNAMLNEDMJ.transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.SetActive(value: true);
			component.bulletEffect = gameObject;
			ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].GetComponent<Renderer>().sortingOrder += 80;
			}
		}
	}
}
