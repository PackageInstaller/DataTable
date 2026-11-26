using System.Collections.Generic;
using Cinemachine;
using Lens.Gameplay.Managers.WorldScene.Plant;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Test;

public class MonoDebugPlant : MonoBehaviour
{
	public static MonoDebugPlant Inst;

	public bool RefreshConfigs;

	public bool SupportSubupdate = true;

	public bool UseMatrixIndices = true;

	public int MatrixNumScale = 4;

	public float ResizeRatio = 0.5f;

	public bool UpdateDirtyOnlyMatrices = true;

	public int NumPerFrame = -1;

	public bool ForceUpdateAll;

	public bool UpdateAllWhenPoolIsInvalid = true;

	public bool ForceIdentity;

	public bool OpenLog;

	[Header("CachePool")]
	public bool DebugCachePool;

	public int PoolCapacity = 100;

	public List<DebugCachePoolPrm> Prms = new List<DebugCachePoolPrm>();

	[Header("Buffer")]
	public bool TriggerOutputIndices;

	public bool TriggerLogArgs;

	[Header("Show")]
	public bool TriggerHide;

	public bool TriggerShow;

	[Header("Override")]
	public Material OverrideMat;

	[Header("Pipeline")]
	public bool PlantFirst;

	[Header("Unload")]
	public bool Unload;

	[Header("Camera")]
	public Camera TargetCamera;

	public CinemachineBrain TargetBrain;

	public bool Rotate;

	public bool Move;

	public Vector3 MoveBias = new Vector3(200f, 0f, 200f);

	public float RotateSpeed = 2f;

	public float MoveSpeed = 0.15f;

	public Vector3 CenterPos = Vector3.zero;

	public Vector3 Bias = Vector3.zero;

	public float Timer;

	public bool ControlCamera;

	public Vector3 SrcPos = Vector3.zero;

	public Vector3 DstPos = Vector3.zero;

	public bool TriggerControl;

	public bool OutControl;

	public static void InitInst()
	{
		if (Controlling())
		{
			SBackControl();
			return;
		}
		if (null == Inst)
		{
			Transform transform = Camera.main.transform;
			MonoDebugPlant monoDebugPlant = transform.GetComponent<MonoDebugPlant>();
			if (null == monoDebugPlant)
			{
				monoDebugPlant = transform.gameObject.AddComponent<MonoDebugPlant>();
			}
			Inst = monoDebugPlant;
		}
		Inst.TakeControlOfMainCamera();
	}

	public static void SBackControl()
	{
		if (null != Inst)
		{
			Inst.BackControl();
		}
	}

	public static bool Controlling()
	{
		if (null == Inst)
		{
			return false;
		}
		return Inst.ControlCamera;
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
		if (null != OverrideMat)
		{
			PlantConstants.USE_OVERRIDE = true;
			PlantConstants.OVERRIDE_MAT = OverrideMat;
		}
		else
		{
			PlantConstants.USE_OVERRIDE = false;
		}
	}

	private void NewDst()
	{
		float num = Random.Range(MoveBias.x, MoveBias.x * 1.5f);
		float num2 = Random.Range(MoveBias.z, MoveBias.z * 1.5f);
		bool flag = Random.Range(0f, 1f) > 0.5f;
		bool flag2 = Random.Range(0f, 1f) > 0.5f;
		num *= (flag ? (-1f) : 1f);
		num2 *= (flag2 ? (-1f) : 1f);
		DstPos = new Vector3(num, SrcPos.y, num2);
	}

	public void TakeControlOfMainCamera()
	{
		TargetCamera = Camera.main;
		if (!(null == TargetCamera))
		{
			CenterPos = TargetCamera.transform.position;
			SrcPos = CenterPos;
			NewDst();
			Bias = Vector3.zero;
			Timer = 0f;
			TargetBrain = TargetCamera.GetComponent<CinemachineBrain>();
			if (null != TargetBrain)
			{
				TargetBrain.enabled = false;
			}
			ControlCamera = true;
		}
	}

	public void BackControl()
	{
		ControlCamera = false;
		if (null != TargetBrain)
		{
			TargetBrain.enabled = true;
		}
	}

	private void Update()
	{
		if (TriggerControl)
		{
			TriggerControl = false;
			TakeControlOfMainCamera();
		}
		if (OutControl)
		{
			OutControl = false;
			BackControl();
		}
		UpdateCamera();
	}

	private void UpdateCamera()
	{
		if (ControlCamera && !(null == TargetCamera))
		{
			Transform transform = TargetCamera.transform;
			transform.Rotate(Vector3.up, RotateSpeed);
			Timer += Time.deltaTime * MoveSpeed;
			if (Timer >= 1f)
			{
				Timer = 0f;
				transform.position = DstPos;
				SrcPos = transform.position;
				NewDst();
			}
			else
			{
				transform.position = Vector3.Lerp(SrcPos, DstPos, Timer);
			}
		}
	}

	private void DoSyncConfigs()
	{
	}

	private void DoDebugCachePool()
	{
		CachePool cachePool = new CachePool();
		cachePool.Init(PoolCapacity);
		List<Interval> list = new List<Interval>();
		for (int i = 0; i < Prms.Count; i++)
		{
			DebugCachePoolPrm debugCachePoolPrm = Prms.get_Item(i);
			if (debugCachePoolPrm.Fetch)
			{
				list.Add(cachePool.Fetch(debugCachePoolPrm.Num));
			}
			else if (debugCachePoolPrm.Num >= list.Count)
			{
				Debug.LogError($"index {debugCachePoolPrm.Num} is out of range {list.Count}");
			}
			else
			{
				cachePool.Remove(list.get_Item(debugCachePoolPrm.Num));
			}
		}
		string text = "Num: " + cachePool.Intervals.Count + "\r\n";
		for (int j = 0; j < cachePool.Intervals.Count; j++)
		{
			Interval interval = cachePool.Intervals.get_Item(j);
			text = text + j + ", s: " + interval.Start + ", " + interval.Count + ", " + interval.Used + "\r\n";
		}
	}
}
