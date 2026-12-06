using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace MiniGames.TpsShoot;

public class ScencePoint : MonoSingleton<ScencePoint>
{
	[Header("玩家战场点")]
	public Transform playerPoint;

	[Header("玩家导弹受击点")]
	public Transform playerMissileHitPoint;

	[Header("敌人出生点")]
	public List<Transform> enemyBornPoint;

	[Header("敌人战场点")]
	public List<Transform> enemyBattlePoint;

	private Dictionary<uint, Transform> BJAMGLPADNL = new Dictionary<uint, Transform>();

	private Dictionary<uint, Transform> BJFOBKGOLIF = new Dictionary<uint, Transform>();

	public Transform AMPBIDHIFJI(uint CNLGNOEHENM)
	{
		HJNMFGNHLIJ dataById = LKPKEOCIFAI.IONLGBOBMPB.GetDataById(CNLGNOEHENM);
		if (BJAMGLPADNL.TryGetValue(dataById.HKMKBDNAGEA, out var value))
		{
			return value;
		}
		return null;
	}

	public override void Awake()
	{
		base.Awake();
		DNGOOEBKGBL();
		foreach (Transform item in enemyBornPoint)
		{
			if (uint.TryParse(item.name, out var result))
			{
				BJAMGLPADNL.set_Item(result, item);
				item.GetComponent<MeshRenderer>().enabled = false;
			}
		}
		foreach (Transform item2 in enemyBattlePoint)
		{
			if (uint.TryParse(item2.name, out var result2))
			{
				BJFOBKGOLIF.set_Item(result2, item2);
				item2.GetComponent<MeshRenderer>().enabled = false;
			}
		}
	}

	public Transform IMNAHPIGOPA(uint CNLGNOEHENM)
	{
		HJNMFGNHLIJ dataById = LKPKEOCIFAI.IONLGBOBMPB.GetDataById(CNLGNOEHENM);
		if (BJFOBKGOLIF.TryGetValue(dataById.LHENGHIJKFF, out var value))
		{
			return value;
		}
		return null;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawWireSphere(playerPoint.position, 1f);
		Gizmos.color = Color.yellow;
		foreach (Transform item in enemyBornPoint)
		{
			Gizmos.DrawWireSphere(item.position, 1f);
		}
		Plane[] planes = GeometryUtility.CalculateFrustumPlanes(Camera.main);
		Gizmos.color = Color.green;
		foreach (Transform item2 in enemyBattlePoint)
		{
			Bounds bounds = new Bounds(item2.position, Vector3.one * 0.1f);
			if (!GeometryUtility.TestPlanesAABB(planes, bounds))
			{
				Gizmos.color = Color.red;
			}
			Gizmos.DrawWireSphere(item2.position, 1f);
			Gizmos.color = Color.green;
		}
	}

	private void DNGOOEBKGBL()
	{
		playerPoint = base.transform.Find("Player");
		Transform transform = base.transform.Find("Enemy_Born");
		Transform transform2 = base.transform.Find("Enemy_Battle");
		enemyBornPoint = new List<Transform>();
		enemyBattlePoint = new List<Transform>();
		for (int i = 0; i < transform.childCount; i++)
		{
			Transform child = transform.GetChild(i);
			if (uint.TryParse(child.name, out var _))
			{
				enemyBornPoint.Add(child);
			}
		}
		for (int j = 0; j < transform2.childCount; j++)
		{
			Transform child2 = transform2.GetChild(j);
			if (uint.TryParse(child2.name, out var _))
			{
				enemyBattlePoint.Add(child2);
			}
		}
	}

	public Transform FKLCDNHKDDA()
	{
		return playerMissileHitPoint;
	}

	public Transform DPNLPHJKCLC()
	{
		return playerPoint;
	}
}
