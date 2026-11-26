using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CreateAssetMenu(fileName = "HomeDormRoleInteractPointData", menuName = "Home/HomeDormRoleInteractPointData", order = 1)]
public class HomeDormRoleInteractPointDatasScriptableObject : ScriptableObject
{
	[SerializeField]
	private List<string> m_interactPointNameList = new List<string>();

	[SerializeField]
	private List<string> m_interactPointRootNameList = new List<string>();

	[SerializeField]
	private List<Vector3> m_localPositionVector3List = new List<Vector3>();

	[SerializeField]
	private List<Vector3> m_localRotationVector3List = new List<Vector3>();

	[SerializeField]
	private List<Vector3> m_boxColliderSizeVector3List = new List<Vector3>();

	private List<InteractPointData> m_interactPointDataList = new List<InteractPointData>();

	public List<InteractPointData> GetInteractPointDataList()
	{
		if (m_interactPointDataList.Count != 0)
		{
			return m_interactPointDataList;
		}
		m_interactPointDataList = new List<InteractPointData>();
		foreach (string interactPointName in m_interactPointNameList)
		{
			InteractPointData item = default;
			int index = m_interactPointNameList.IndexOf(interactPointName);
			item.InteractPointName = interactPointName;
			item.InteractPointRootName = m_interactPointRootNameList.get_Item(index);
			item.LocalPosition = m_localPositionVector3List.get_Item(index);
			item.LocalRotation = m_localRotationVector3List.get_Item(index);
			item.BoxColliderSize = m_boxColliderSizeVector3List.get_Item(index);
			m_interactPointDataList.Add(item);
		}
		return m_interactPointDataList;
	}

	public void ResetData()
	{
		m_interactPointNameList.Clear();
		m_interactPointRootNameList.Clear();
		m_localPositionVector3List.Clear();
		m_localRotationVector3List.Clear();
		m_boxColliderSizeVector3List.Clear();
		m_interactPointDataList.Clear();
	}

	public void ExportInteractPointData(Transform interactPointTrans, string interactPointRootName)
	{
		if (interactPointTrans == null)
		{
			Debug.LogError("ExportInteractPointData 传入的Transform参数为空");
			return;
		}
		if (interactPointTrans.GetComponent<BoxCollider>() == null)
		{
			Debug.LogError(interactPointTrans.name + " 没有BoxCollider组件");
			return;
		}
		string item = interactPointTrans.name;
		Vector3 localPosition = interactPointTrans.localPosition;
		Vector3 eulerAngles = interactPointTrans.localRotation.eulerAngles;
		Vector3 size = interactPointTrans.GetComponent<BoxCollider>().size;
		m_interactPointNameList.Add(item);
		m_interactPointRootNameList.Add(interactPointRootName);
		m_localPositionVector3List.Add(localPosition);
		m_localRotationVector3List.Add(eulerAngles);
		m_boxColliderSizeVector3List.Add(size);
	}
}
