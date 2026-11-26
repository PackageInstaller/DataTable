using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleHomeInfoTip : UILuaModule
{
	private static ModuleHomeInfoTip _instance;

	public static ModuleHomeInfoTip Instance => _instance;

	public override void SetUiName()
	{
		uiName = "moduleHomeInfoTip";
	}

	public override void OnClose()
	{
		base.OnClose();
		_instance = null;
	}

	public void Reset()
	{
		scriptObject.DoAction("reset");
	}

	public void SetData(int type, int id)
	{
		scriptObject.DoAction("setData", type, id);
	}

	public override void SetOptions(UIModuleOptions options)
	{
		_instance = this;
		base.SetOptions(options);
		HomeInfoParams homeInfoParams = options as HomeInfoParams;
		Reset();
		SetData(homeInfoParams.GetModuleType(), homeInfoParams.id);
	}

	private void SetSortingOrder()
	{
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer obj in componentsInChildren)
		{
			LSortingOrderFromCanvas component = obj.transform.parent.GetComponent<LSortingOrderFromCanvas>();
			obj.sortingLayerID = component.selfCanvas.sortingLayerID;
			obj.sortingOrder = component.selfCanvas.sortingOrder;
			obj.gameObject.layer = component.selfCanvas.gameObject.layer;
		}
	}
}
