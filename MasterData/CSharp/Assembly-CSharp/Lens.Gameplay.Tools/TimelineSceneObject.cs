using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class TimelineSceneObject : MonoBehaviour
{
	public GameObject sceneObject;

	public string sceneObjectPath;

	public string sceneObjectRuntimePath;

	public GameObject sceneObjectRuntime;

	[Space(8f)]
	public bool isVisible;

	private void OnSceneObjectChanged()
	{
		if (sceneObject != null)
		{
			sceneObjectPath = GetGameObjectPath(sceneObject);
			sceneObjectRuntimePath = ("[RootNode]/pre_settings(Clone)/" + sceneObjectPath).Replace("[Settings]", "setting0");
		}
	}

	private void OnEnable()
	{
		if (sceneObjectPath != null && sceneObject == null)
		{
			sceneObject = GameObject.Find(sceneObjectPath);
		}
		if (Application.isPlaying && sceneObjectRuntimePath != null)
		{
			sceneObjectRuntime = GameObject.Find(sceneObjectRuntimePath);
		}
	}

	public static string GetGameObjectPath(GameObject obj)
	{
		string text = obj.name;
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent.gameObject;
			text = $"{obj.name}/{text}";
		}
		return text;
	}

	private void Update()
	{
		if (!Application.isPlaying)
		{
			if ((bool)sceneObject && sceneObject.activeSelf == !isVisible)
			{
				sceneObject.SetActive(isVisible);
			}
		}
		else if ((bool)sceneObjectRuntime && sceneObjectRuntime.activeSelf == !isVisible)
		{
			sceneObjectRuntime.SetActive(isVisible);
		}
	}

	public void SetSceneObjectVisible(bool visible)
	{
		isVisible = visible;
	}

	public void OnDestroy()
	{
		if (Application.isPlaying && (bool)sceneObjectRuntime)
		{
			sceneObjectRuntime.SetActive(value: true);
		}
	}
}
