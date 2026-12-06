using System.Collections.Generic;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

public class UICtrl_ServerList : MonoBehaviour
{
	private static readonly float Y_DIS = 200f;

	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	private List<UIComponent_Server> _listItem = new List<UIComponent_Server>();

	public void RefreshData(int itemNum)
	{
		ClearComponent();
		CreateComponent(itemNum);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listItem.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listItem.get_Item(i));
		}
		_listItem.Clear();
	}

	private void CreateComponent(int inNum)
	{
		for (int i = 0; i < inNum; i++)
		{
			UIComponent_Server uIComponent = GLMisc.GetUIComponent<UIComponent_Server>(Name_UIComponent.UIComponent_Server, uiTrans_addTo);
			GameObject gameObject = uIComponent.gameObject;
			gameObject.name = Name_UIComponent.UIComponent_Server + "_" + i;
			gameObject.transform.localPosition = new Vector3(0f, (0f - Y_DIS) * (float)i);
			_listItem.Add(uIComponent);
		}
	}

	public void SetDatas(List<ProtoData_ServerStatus> protoDataServerStatusVar)
	{
		for (int i = 0; i < protoDataServerStatusVar.Count; i++)
		{
			_listItem.get_Item(i).RefreshData(protoDataServerStatusVar.get_Item(i), i);
		}
	}
}
