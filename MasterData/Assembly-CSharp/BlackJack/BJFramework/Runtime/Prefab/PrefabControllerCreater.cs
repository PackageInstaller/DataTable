using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.Prefab;

public class PrefabControllerCreater : MonoBehaviour
{
	public List<ControllerDesc> CtrlDescList = new List<ControllerDesc>();

	public List<PrefabControllerBase> CtrlList = new List<PrefabControllerBase>();

	public static bool CreateAllControllers(GameObject p1)
	{
		bool result = true;
		PrefabControllerCreater[] componentsInChildren = p1.GetComponentsInChildren<PrefabControllerCreater>(includeInactive: true);
		if (componentsInChildren == null)
		{
			return true;
		}
		PrefabControllerCreater[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].CreateAllControllers(p1: false))
			{
				result = false;
			}
		}
		array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			foreach (PrefabControllerBase ctrl in array[i].CtrlList)
			{
				ctrl.BindFields();
			}
		}
		return result;
	}

	public bool CreateAllControllers(bool p1 = true)
	{
		bool result = true;
		CtrlList.Clear();
		foreach (ControllerDesc ctrlDesc in CtrlDescList)
		{
			PrefabControllerBase prefabControllerBase = PrefabControllerBase.AddControllerToGameObject(gameObject, ctrlDesc.m_attachPath, ctrlDesc.m_ctrlTypeDNName, ctrlDesc.m_ctrlName, ctrlDesc.m_luaModuleName);
			if (prefabControllerBase == null)
			{
				Debug.LogError($"PrefabControllerCreater.CreateAllControllers AddControllerToGameObject fail {ctrlDesc.m_ctrlName} {ctrlDesc.m_attachPath} {ctrlDesc.m_ctrlTypeDNName}");
			}
			CtrlList.Add(prefabControllerBase);
		}
		if (p1)
		{
			foreach (PrefabControllerBase ctrl in CtrlList)
			{
				if (ctrl != null)
				{
					ctrl.BindFields();
				}
				else
				{
					result = false;
				}
			}
		}
		return result;
	}

	public PrefabControllerBase GetControllerByName(string p1)
	{
		foreach (PrefabControllerBase ctrl in CtrlList)
		{
			if (ctrl.CtrlName == p1)
			{
				return ctrl;
			}
		}
		return null;
	}
}
