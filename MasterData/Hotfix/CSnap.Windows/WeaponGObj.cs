using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using UnityEngine;

public class WeaponGObj
{
	public GameObject gObj;

	public bool bIsDual;

	public bool bIsCreateNew;

	public bool bLoadedFinished;

	public Animator animator;

	public TransformSocketMap socketMap;

	private Dictionary<string, List<Material>> materialsMap;

	public Vector3 initPos;

	public Vector3 initRot;

	public Vector3 initScale;

	public WeaponGObj(GameObject gameObject, bool bIsNew, bool bIsDual)
	{
		this.bIsDual = bIsDual;
		bIsCreateNew = bIsNew;
		bLoadedFinished = true;
		RefreshGObj(gameObject);
	}

	public void SetInitTrans(Vector3 pos, Vector3 rot, Vector3 scale)
	{
		initPos = pos;
		initRot = rot;
		initScale = scale;
		if (!(gObj == null))
		{
			gObj.transform.localPosition = initPos;
			gObj.transform.localEulerAngles = initRot;
			gObj.transform.localScale = initScale;
		}
	}

	public void RefreshGObj(GameObject gameObject)
	{
		gObj = gameObject;
		if (gObj != null)
		{
			gObj.transform.SetParent(null);
			socketMap = gObj.GetComponent<TransformSocketMap>();
			gObj.SetActive(value: true);
			InitMaterials();
			animator = gObj.transform.GetComponent<Animator>();
			if (animator != null)
			{
				animator.writeDefaultValuesOnDisable = true;
				animator.Rebind();
			}
		}
	}

	private void InitMaterials()
	{
		if (socketMap == null)
		{
			return;
		}
		if (materialsMap == null)
		{
			materialsMap = new Dictionary<string, List<Material>>();
		}
		materialsMap.Clear();
		for (int i = 0; i < socketMap.m_SkinedMeshRendererList.Count; i++)
		{
			string name = socketMap.m_SkinedMeshRendererList.get_Item(i).name;
			Renderer[] componentsInChildren = socketMap.m_SkinedMeshRendererList.get_Item(i).GetComponentsInChildren<Renderer>();
			materialsMap.set_Item(name, new List<Material>());
			Renderer[] array = componentsInChildren;
			for (int j = 0; j < array.Length; j++)
			{
				Material[] sharedMaterials = array[j].sharedMaterials;
				for (int k = 0; k < sharedMaterials.Length; k++)
				{
					materialsMap.get_Item(name).Add(sharedMaterials[k]);
				}
			}
		}
	}

	public void ChangeMaterials(bool isDownloadMat)
	{
		if (socketMap == null || socketMap.m_SkinedMeshRendererList == null || socketMap.m_SkinedMeshRendererList.Count == 0)
		{
			return;
		}
		if (isDownloadMat)
		{
			Material downloadingMat = MonoSingleton<LobbyFactory>.Instance.GetDownloadingMat();
			for (int i = 0; i < socketMap.m_SkinedMeshRendererList.Count; i++)
			{
				if (socketMap.m_SkinedMeshRendererList.get_Item(i) == null)
				{
					continue;
				}
				Renderer[] componentsInChildren = socketMap.m_SkinedMeshRendererList.get_Item(i).GetComponentsInChildren<Renderer>();
				_ = socketMap.m_SkinedMeshRendererList.get_Item(i).name;
				Renderer[] array = componentsInChildren;
				foreach (Renderer renderer in array)
				{
					Material[] sharedMaterials = renderer.sharedMaterials;
					for (int k = 0; k < sharedMaterials.Length; k++)
					{
						sharedMaterials[k] = downloadingMat;
					}
					renderer.sharedMaterials = sharedMaterials;
				}
			}
			return;
		}
		for (int l = 0; l < socketMap.m_SkinedMeshRendererList.Count; l++)
		{
			if (socketMap.m_SkinedMeshRendererList.get_Item(l) == null)
			{
				continue;
			}
			Renderer[] componentsInChildren2 = socketMap.m_SkinedMeshRendererList.get_Item(l).GetComponentsInChildren<Renderer>();
			string name = socketMap.m_SkinedMeshRendererList.get_Item(l).name;
			Renderer[] array = componentsInChildren2;
			foreach (Renderer renderer2 in array)
			{
				Material[] sharedMaterials2 = renderer2.sharedMaterials;
				for (int m = 0; m < sharedMaterials2.Length; m++)
				{
					sharedMaterials2[m] = materialsMap.get_Item(name).get_Item(m);
				}
				renderer2.sharedMaterials = sharedMaterials2;
			}
		}
	}

	public void Clear()
	{
		if (animator != null)
		{
			animator.Play(0, -1, 0f);
			animator.Update(0f);
		}
	}

	public void SetParent()
	{
	}
}
