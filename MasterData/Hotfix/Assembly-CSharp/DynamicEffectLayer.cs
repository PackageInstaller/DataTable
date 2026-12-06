using System.Collections.Generic;
using UnityEngine;

public class DynamicEffectLayer : MonoBehaviour
{
	public UIPanel uipanel;

	public int _dynamicOrder;

	private List<ParticleSystemRenderer> alleffect = new List<ParticleSystemRenderer>();

	private List<MeshRenderer> _listMeshRenderer = new List<MeshRenderer>();

	private int _sortingOrder;

	private void Start()
	{
		UpdateData();
	}

	private void OnDestroy()
	{
		uipanel = null;
		alleffect.Clear();
		alleffect = null;
		_listMeshRenderer.Clear();
		_listMeshRenderer = null;
	}

	private void LateUpdate()
	{
		if (uipanel == null || uipanel.drawCalls.Count <= 0)
		{
			return;
		}
		int num = uipanel.drawCalls.get_Item(0).sortingOrder + _dynamicOrder;
		if (_sortingOrder == num)
		{
			return;
		}
		_sortingOrder = num;
		for (int i = 0; i < alleffect.Count; i++)
		{
			if (alleffect.get_Item(i) != null)
			{
				alleffect.get_Item(i).sortingOrder = num;
				alleffect.get_Item(i).sortingLayerName = uipanel.sortingLayerName;
			}
		}
		for (int j = 0; j < _listMeshRenderer.Count; j++)
		{
			_listMeshRenderer.get_Item(j).sortingOrder = num;
			_listMeshRenderer.get_Item(j).sortingLayerName = uipanel.sortingLayerName;
		}
	}

	public void UpdateData()
	{
		alleffect.Clear();
		ParticleSystemRenderer[] componentsInChildren = transform.GetComponentsInChildren<ParticleSystemRenderer>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			alleffect.Add(componentsInChildren[i]);
		}
		_listMeshRenderer.Clear();
		MeshRenderer[] componentsInChildren2 = GetComponentsInChildren<MeshRenderer>();
		if (componentsInChildren2 != null)
		{
			MeshRenderer[] array = componentsInChildren2;
			foreach (MeshRenderer item in array)
			{
				_listMeshRenderer.Add(item);
			}
		}
	}

	public void SetPanel(UIPanel panel)
	{
		if (!(panel == null))
		{
			uipanel = panel;
		}
	}

	public void SetFirstParentPanel()
	{
		UIPanel componentInParent = gameObject.GetComponentInParent<UIPanel>();
		if (componentInParent != null)
		{
			SetPanel(componentInParent);
			UpdateData();
		}
	}
}
