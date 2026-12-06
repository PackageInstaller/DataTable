using System.Collections.Generic;
using UnityEngine;

namespace GF.DarKov.Test;

public class BulletManager : MonoBehaviour
{
	private static BulletManager HIBKCGELMJI;

	private static string[] ODJAKCAMAHF = new string[2] { "Assets/ArtsResource/Effect/Effect_sum/Weapon/Common_Bullet_ker_fire.prefab", "Assets/ArtsResource/Effect/Effect_sum/Weapon/Common_Bullet_ker_Poison.prefab" };

	public Transform PoolRoot;

	public GameObject bulletPrefab;

	private Queue<Bullet> EGFKNPCBIEC = new Queue<Bullet>();

	public Bullet DGNOIAMIIEE()
	{
		Bullet bullet;
		if (EGFKNPCBIEC.Count > 0)
		{
			bullet = EGFKNPCBIEC.Dequeue();
			bullet.transform.SetParent(null);
		}
		else
		{
			bullet = Object.Instantiate(bulletPrefab).AddComponent<Bullet>();
		}
		return bullet;
	}

	public void NIJCKENBIHJ()
	{
		int count = EGFKNPCBIEC.Count;
		for (int i = 0; i < count; i++)
		{
			Object.Destroy(EGFKNPCBIEC.Dequeue().gameObject);
		}
	}

	public static void MLMCLCIFFBP(Bullet HHBFCFFGAPI)
	{
		HIBKCGELMJI.NALMLFBHNBK(HHBFCFFGAPI);
	}

	public void NALMLFBHNBK(Bullet HHBFCFFGAPI)
	{
		EGFKNPCBIEC.Enqueue(HHBFCFFGAPI);
		HHBFCFFGAPI.transform.SetParent(PoolRoot);
	}

	private void Awake()
	{
		HIBKCGELMJI = this;
		PoolRoot = new GameObject("PoolRoot").transform;
		PoolRoot.parent = HIBKCGELMJI.transform;
		PoolRoot.gameObject.SetActive(value: false);
	}

	public static Bullet LGFCGMDCJPN()
	{
		if (HIBKCGELMJI == null)
		{
			HIBKCGELMJI = new GameObject("BulletManager").AddComponent<BulletManager>();
		}
		return HIBKCGELMJI.DGNOIAMIIEE();
	}
}
