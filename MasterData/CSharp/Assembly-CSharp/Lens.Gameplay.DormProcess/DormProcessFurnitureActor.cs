using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Unity.Collections;
using UnityEngine;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessFurnitureActor : DormProcessActor, IDormProcessActorDynaPara
{
	[ReadOnly]
	public int DormDurnitureId;

	[HideInInspector]
	public string resPath;

	private Action m_OnLoadComplete;

	private bool m_isInit;

	private GameObject m_tmpSaveEntityGo;

	public override int ConfigId => DormDurnitureId;

	public DormProcessFurnitureAnimancerControl control { get; private set; }

	public override string ToString()
	{
		return $"宿舍家具{id}";
	}

	public void OnDynaBindTrackPara(IDormProcessTrackParam trackParams)
	{
		if (trackParams.TrackType == EDormProcessTrackType.DormFurniture)
		{
			DormProcessDormFurnitureTrackParam dormProcessDormFurnitureTrackParam = (DormProcessDormFurnitureTrackParam)(object)trackParams;
			LoadAssetModelByReference(() =>
			{
				InitComponent();
			}, dormProcessDormFurnitureTrackParam.Target);
		}
	}

	public override void Init()
	{
		base.Init();
		if (m_isInit)
		{
			return;
		}
		m_isInit = true;
		control = gameObject.GetAddComponent<DormProcessFurnitureAnimancerControl>();
		control.CheckActorLoaded();
		if (!DormProcessManager.IsEditingMode && Application.isPlaying)
		{
			bool flag = true;
			if (!LoadAssetModelByReference(() =>
			{
				InitComponent();
			}))
			{
				flag = false;
			}
			if (flag)
			{
				InitComponent();
			}
		}
	}

	public override void Destroy()
	{
		if (!m_IsDestroy)
		{
			m_IsDestroy = true;
			m_OnLoadComplete = null;
		}
	}

	public override void OnBeforeSave()
	{
		if (m_entityGo != null)
		{
			m_entityGo.transform.SetParent(AzurWorld.DormProcessMgr.DormProcessRoot.transform);
			m_tmpSaveEntityGo = m_entityGo;
			SetEntityObj(null);
		}
	}

	public override void OnAfterSave()
	{
		if (m_tmpSaveEntityGo != null)
		{
			SetEntityObj(m_tmpSaveEntityGo);
		}
	}

	private bool LoadAssetModelByReference(Action loadCallback, GameObject target = null)
	{
		if (m_entityGo != null)
		{
			loadCallback?.Invoke();
			return true;
		}
		if (target == null)
		{
			DormProcessLog.LogError("Furniture : LoadAssetModelByReference returned null");
			loadCallback?.Invoke();
			return false;
		}
		SetEntityObj(target, target == null);
		return true;
	}

	private void InitComponent()
	{
		IsLoadCompleted = true;
		m_OnLoadComplete?.Invoke();
	}

	private void SetEntityObj(GameObject obj, bool resetParent = true)
	{
		m_entityGo = obj;
		if (!(obj == null) && resetParent)
		{
			obj.transform.SetParent(transform);
			obj.transform.localPosition = Vector3.zero;
			obj.transform.localRotation = Quaternion.identity;
			obj.transform.localScale = Vector3.one;
		}
	}

	public void AddLoadCompleteAction(Action cb)
	{
		m_OnLoadComplete = (Action)Delegate.Combine(m_OnLoadComplete, cb);
	}

	public void RemoveLoadCompleteAction(Action cb)
	{
		m_OnLoadComplete = (Action)Delegate.Remove(m_OnLoadComplete, cb);
	}

	public GameObject Editor_GetFurniturePrefab()
	{
		return null;
	}
}
