using System.Collections.Generic;
using Lens.RenderPipeline.Profiling;
using UnityEngine;

namespace Lens.Simulate.Flock;

[AddComponentMenu("Simulate/Flock/LandspotCtr")]
public class LandspotCtr : MonoBehaviour
{
	[Header("Reference")]
	[SerializeField]
	public FlockCtr flock;

	public AnimType idleMode = AnimType.Idle;

	[SerializeField]
	private List<Transform> landSpots;

	[Header("Params")]
	[SerializeField]
	private LandSetting setting;

	private float landWait;

	public int[] landIndex;

	public int[] scareIndex;

	private int landCount;

	private Bounds bounds;

	private void Start()
	{
		landWait = setting.landFreq;
		CollectSpots();
		landSpots.Sort((Transform a, Transform b) =>
		{
			a.gameObject.SetActive(value: false);
			b.gameObject.SetActive(value: false);
			return Random.Range(-1, 2);
		});
	}

	private void Update()
	{
		using (new ProfilingScope("Flock Landspot"))
		{
			if (flock == null || !flock.gameObject.activeSelf)
			{
				return;
			}
			setting.bounds = bounds;
			flock.landSetting = setting;
			landWait -= Time.deltaTime;
			if (landIndex == null || landIndex.Length != landSpots.Count)
			{
				landIndex = new int[landSpots.Count];
				for (int i = 0; i < landIndex.Length; i++)
				{
					landIndex[i] = -1;
				}
			}
			if (scareIndex == null || scareIndex.Length != landSpots.Count)
			{
				scareIndex = new int[landSpots.Count];
				for (int j = 0; j < scareIndex.Length; j++)
				{
					scareIndex[j] = 0;
				}
			}
			if (setting.landFreq > 0f && landWait <= 0f)
			{
				landWait = setting.landFreq;
				LandABird();
			}
			for (int k = 0; k < landIndex.Length; k++)
			{
				int num = landIndex[k];
				if (num >= 0)
				{
					AnimState value = flock.states.get_Item(num);
					if (value.releaseSpot)
					{
						value.releaseSpot = false;
						flock.states.set_Item(num, value);
						landSpots.get_Item(k).gameObject.SetActive(value: false);
						landIndex[k] = -1;
						landCount--;
					}
				}
			}
		}
	}

	private void LandABird()
	{
		if (landCount >= flock.unitCount)
		{
			return;
		}
		Transform emptySpot = GetEmptySpot();
		if (emptySpot == null)
		{
			return;
		}
		int num = Random.Range(0, flock.unitCount);
		int[] array = landIndex;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == num)
			{
				return;
			}
		}
		AnimState value = flock.states.get_Item(num);
		if (flock.steerSetting.soarLand && !value.landing)
		{
			Vector3 position = emptySpot.position;
			Quaternion rotation = emptySpot.rotation;
			value.LandAtPoint(setting, position, rotation);
			landIndex[emptySpot.GetSiblingIndex()] = num;
			emptySpot.gameObject.SetActive(value: true);
			value.idleAnimState = idleMode;
			landCount++;
		}
		flock.states.set_Item(num, value);
	}

	private Transform GetEmptySpot()
	{
		int count = landSpots.Count;
		int num = Random.Range(0, count);
		for (int i = 0; i < count; i++)
		{
			int index = (i + num) % count;
			Transform transform = landSpots.get_Item(index);
			if (!transform.gameObject.activeSelf && scareIndex[transform.GetSiblingIndex()] == 0)
			{
				return transform;
			}
		}
		return null;
	}

	[ContextMenu("ScareAll")]
	public void ScareAll()
	{
		for (int i = 0; i < flock.unitCount; i++)
		{
			AnimState value = flock.states.get_Item(i);
			value.ScareAtPoint(flock.steerSetting);
			flock.states.set_Item(i, value);
		}
		for (int j = 0; j < landSpots.Count; j++)
		{
			landSpots.get_Item(j).gameObject.SetActive(value: false);
		}
	}

	public void ScareTriggerEnter(Vector3 playerPosition, float radius)
	{
		for (int i = 0; i < landIndex.Length; i++)
		{
			if (Vector3.Distance(playerPosition, transform.GetChild(i).position) <= radius)
			{
				if (landIndex[i] != -1)
				{
					AnimState value = flock.states.get_Item(landIndex[i]);
					value.ScareAtPoint(flock.steerSetting);
					flock.states.set_Item(landIndex[i], value);
					transform.GetChild(i).gameObject.SetActive(value: false);
				}
				scareIndex[i] = 1;
			}
		}
	}

	public void ScareTriggerExit(Vector3 playerPosition, float radius)
	{
		for (int i = 0; i < landIndex.Length; i++)
		{
			if (Vector3.Distance(playerPosition, transform.GetChild(i).position) <= radius)
			{
				scareIndex[i] = 0;
			}
		}
	}

	[ContextMenu("LandAll")]
	public void LandAll()
	{
		for (int i = 0; i < landSpots.Count; i++)
		{
			LandABird();
		}
	}

	[ContextMenu("Init Setting")]
	private void InitSetting()
	{
		setting.posOffset = new Vector3(0f, 0.15f, 0f);
		setting.snapDis = 0.1f;
		setting.timeRange = new Vector2(5f, 15f);
		setting.timeScale = 1f;
		setting.rotateSpeed = 0.1f;
		setting.moveSpeedMul = 0.5f;
		setting.turnSpeedMul = 5f;
		setting.landFreq = 2f;
		setting.landRotate = true;
		setting.landRotDis = 1f;
	}

	[ContextMenu("Collect Spots")]
	private void CollectSpots()
	{
		landSpots = new List<Transform>();
		landSpots.AddRange(transform.GetComponentsInChildren<Transform>(includeInactive: true));
		landSpots.Remove(transform);
		bounds = new Bounds(transform.position, Vector3.zero);
		foreach (Transform landSpot in landSpots)
		{
			bounds.Encapsulate(landSpot.position);
		}
	}

	private void OnDrawGizmos()
	{
		Color color = Gizmos.color;
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.color = new Color(1f, 1f, 0f);
		Gizmos.matrix = Matrix4x4.identity;
		if (landSpots.Count != transform.childCount)
		{
			CollectSpots();
		}
		foreach (Transform landSpot in landSpots)
		{
			if (landSpot == null)
			{
				CollectSpots();
				break;
			}
			Gizmos.DrawWireCube(landSpot.position, Vector3.one * setting.snapDis);
		}
		Gizmos.matrix = matrix;
		Gizmos.color = color;
	}
}
