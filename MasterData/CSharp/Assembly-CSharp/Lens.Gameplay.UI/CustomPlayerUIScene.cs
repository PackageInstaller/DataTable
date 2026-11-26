using System.Globalization;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Extension;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CustomPlayerUIScene : UIEntity
{
	private int m_unitId;

	private int m_bgId;

	private string m_Path;

	private bool m_IsCameraLeft;

	private GameObject m_SceneGo;

	private LoadComponent loader;

	private Transform cameraRoot;

	private Transform modelRoot;

	public void InitScene(int bgId)
	{
		m_bgId = bgId;
		loader = AddComponent<LoadComponent>();
		UISceneManager.SetSceneVisible();
		ChangeBg(bgId);
	}

	public void ChangeBg(int bgId)
	{
		m_bgId = bgId;
		string sceneResource = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(bgId).sceneResource;
		LoadBg(sceneResource).Forget();
	}

	private async UniTask LoadBg(string path)
	{
		if (m_Path == path)
		{
			return;
		}
		m_Path = path;
		Transform rootNode = LuaUtility.GetRootNode();
		GameObject gameObject = await loader.LoadAsync(path, rootNode, defaulActive: false, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
		if (gameObject == null)
		{
			return;
		}
		if (m_Path != path)
		{
			Object.Destroy(gameObject);
			return;
		}
		if (m_SceneGo != null)
		{
			Object.Destroy(m_SceneGo);
		}
		m_SceneGo = gameObject;
		TrySetup();
	}

	private void TrySetup()
	{
		if (!(m_SceneGo == null))
		{
			m_SceneGo.SetActive(value: true);
			cameraRoot = m_SceneGo.transform.FindInChildren("camera", includeHidden: true);
			modelRoot = m_SceneGo.transform.FindInChildren("point_charactor", includeHidden: true);
			SetupCamera();
			UpdateModelPos();
		}
	}

	public override void Destroy()
	{
		if (m_SceneGo != null)
		{
			Object.Destroy(m_SceneGo);
			m_SceneGo = null;
		}
	}

	public void SetupCamera()
	{
		TDClothingWardrobeScene data = TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetData(m_bgId);
		string s = (m_IsCameraLeft ? data.skinCameraLeft : data.skinCameraCenter);
		Vector3[] array = ParseVectors(s);
		cameraRoot.transform.localPosition = array[0];
		cameraRoot.transform.rotation = Quaternion.Euler(array[1]);
	}

	private Vector3[] ParseVectors(string s)
	{
		string[] array = s.Split('|');
		Vector3[] array2 = new Vector3[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string[] array3 = array[i].Split('#');
			array2[i] = new Vector3(float.Parse(array3[0], CultureInfo.InvariantCulture), float.Parse(array3[1], CultureInfo.InvariantCulture), float.Parse(array3[2], CultureInfo.InvariantCulture));
		}
		return array2;
	}

	public void UpdateModelPos()
	{
	}
}
