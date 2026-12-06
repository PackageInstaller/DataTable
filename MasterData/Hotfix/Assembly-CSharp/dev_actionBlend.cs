using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class dev_actionBlend : MonoBehaviour
{
	private List<CommonModel> _listModel = new List<CommonModel>();

	private Dictionary<CommonModel, Vector3> _dictStartPosition = new Dictionary<CommonModel, Vector3>();

	private Dictionary<CommonModel, Quaternion> _dictStartRotation = new Dictionary<CommonModel, Quaternion>();

	private void Start()
	{
	}

	private void Update()
	{
		_listModel.Clear();
		int sceneCount = SceneManager.sceneCount;
		for (int i = 0; i < sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (!(sceneAt.name == "dev_actionBlend"))
			{
				continue;
			}
			GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
			for (int j = 0; j < rootGameObjects.Length; j++)
			{
				CommonModel[] componentsInChildren = rootGameObjects[j].GetComponentsInChildren<CommonModel>();
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					_listModel.Add(componentsInChildren[k]);
					if (!_dictStartPosition.ContainsKey(componentsInChildren[k]))
					{
						_dictStartPosition.Add(componentsInChildren[k], componentsInChildren[k].transform.position);
						_dictStartRotation.Add(componentsInChildren[k], componentsInChildren[k].transform.rotation);
					}
				}
			}
			break;
		}
		for (int l = 0; l < _listModel.Count; l++)
		{
			_listModel.get_Item(l).ModelUpdate(Time.deltaTime, Time.deltaTime);
		}
	}

	public void ResetCoordinate(CommonModel mo_model)
	{
		if (!(mo_model == null) && _dictStartPosition.ContainsKey(mo_model))
		{
			mo_model.transform.position = _dictStartPosition.get_Item(mo_model);
			mo_model.transform.rotation = _dictStartRotation.get_Item(mo_model);
		}
	}
}
