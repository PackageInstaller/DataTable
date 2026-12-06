using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(NavMeshSurface))]
public class SimplePolygonVolumeSaver : MonoBehaviour
{
	private NavMeshSurface AEBNHOBAMIG;

	public float cellSize = 5f;

	[Header("保存设置")]
	public string saveFolderName = "PolygonVolumeSaves";

	public bool autoCreateDirectory = true;

	public void DAICAMFBBDJ()
	{
		PolygonVolume[] array = Object.FindObjectsOfType<PolygonVolume>();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			Object.DestroyImmediate(array[num].gameObject);
		}
	}

	private string IOOMMKOIKBB()
	{
		string text = SceneManager.GetActiveScene().name;
		if (string.IsNullOrEmpty(text))
		{
			text = "UntitledScene";
		}
		string text2 = Path.Combine(Application.dataPath, saveFolderName);
		if (autoCreateDirectory && !Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
		}
		return Path.Combine(text2, text + "_Volumes.asset");
	}

	private void MCAKAMBPNGB()
	{
		PolygonVolume[] array = Object.FindObjectsOfType<PolygonVolume>();
		for (int i = 0; i < array.Length; i++)
		{
			Object.DestroyImmediate(array[i].gameObject);
		}
	}

	private void AJFHAGDBOFM(PolygonVolumeSaveData.VolumeData DMLAAAJAFLL)
	{
		GameObject gameObject = new GameObject(DMLAAAJAFLL.volumeName);
		gameObject.transform.position = DMLAAAJAFLL.position;
		gameObject.transform.rotation = DMLAAAJAFLL.rotation;
		gameObject.transform.localScale = DMLAAAJAFLL.scale;
		if (!string.IsNullOrEmpty(DMLAAAJAFLL.tag))
		{
			gameObject.tag = DMLAAAJAFLL.tag;
		}
		gameObject.layer = DMLAAAJAFLL.layer;
		gameObject.AddComponent<PolygonVolume>().LOBFPGNIHNE(DMLAAAJAFLL);
	}

	public void IKGEAKLKCJG()
	{
		Debug.LogWarning("ScriptableObject加载功能仅在Editor模式下可用");
	}

	public void IFFGHGFKGOH()
	{
		PolygonVolume[] array = Object.FindObjectsOfType<PolygonVolume>();
		List<PolygonVolumeSaveData.VolumeData> list = new List<PolygonVolumeSaveData.VolumeData>();
		PolygonVolume[] array2 = array;
		foreach (PolygonVolume polygonVolume in array2)
		{
			PolygonVolumeSaveData.VolumeData volumeData = new PolygonVolumeSaveData.VolumeData
			{
				volumeName = polygonVolume.gameObject.name,
				position = polygonVolume.transform.position,
				rotation = polygonVolume.transform.rotation,
				scale = polygonVolume.transform.localScale,
				height = polygonVolume.boxHeight,
				layer = polygonVolume.gameObject.layer,
				tag = polygonVolume.gameObject.tag
			};
			volumeData.vertices.AddRange(polygonVolume.points);
			list.Add(volumeData);
		}
		string contents = JsonUtility.ToJson(new SerializableList<PolygonVolumeSaveData.VolumeData>(list), prettyPrint: true);
		string text = IOOMMKOIKBB().Replace(".asset", ".json");
		File.WriteAllText(text, contents);
		Debug.Log($"已保存 {list.Count} 个PolygonVolume到: {text}");
	}

	public void LCDPGLOIAGK()
	{
		AEBNHOBAMIG = GetComponent<NavMeshSurface>();
		List<NavMeshBuildSource> NAIJCLKMPEF = new List<NavMeshBuildSource>();
		List<NavMeshBuildMarkup> markups = new List<NavMeshBuildMarkup>();
		NavMeshBuilder.CollectSources((AEBNHOBAMIG.HKFFBAGGKLP == BEBKEJEFDPL.Children) ? AEBNHOBAMIG.transform : null, AEBNHOBAMIG.BJEEFAMCJLI, AEBNHOBAMIG.DDKIHLNGBGA, AEBNHOBAMIG.CJJMFGAFDOH, markups, NAIJCLKMPEF);
		PolygonVolume[] array = Object.FindObjectsOfType<PolygonVolume>();
		foreach (PolygonVolume polygonVolume in array)
		{
			if (!(polygonVolume.JFBCAEAKBII() == null))
			{
				polygonVolume.CCPACBKBIMC(polygonVolume.transform);
				PolygonFiller polygonFiller = polygonVolume.GetComponent<PolygonFiller>();
				if (polygonFiller == null)
				{
					polygonFiller = polygonVolume.gameObject.AddComponent<PolygonFiller>();
				}
				polygonFiller.MCAJDBKABIB(polygonVolume.points, polygonVolume.transform, cellSize);
			}
		}
		AEBNHOBAMIG.DIIJLBHLPGC(ref NAIJCLKMPEF);
		NavMeshData iMBDBDFDNLH = NavMeshBuilder.BuildNavMeshData(AEBNHOBAMIG.NKODOAGFFPL(), localBounds: new Bounds(AEBNHOBAMIG.transform.position, new Vector3(2000f, 2000f, 2000f)), sources: NAIJCLKMPEF, position: AEBNHOBAMIG.transform.position, rotation: AEBNHOBAMIG.transform.rotation);
		AEBNHOBAMIG.DAOJPPHNMNE();
		AEBNHOBAMIG.AGOMJJPIGOP = iMBDBDFDNLH;
		AEBNHOBAMIG.AKHINCPIMIJ();
	}

	public void OKJEDEBECBL()
	{
		string text = IOOMMKOIKBB().Replace(".asset", ".json");
		if (!File.Exists(text))
		{
			Debug.LogWarning("保存文件不存在: " + text);
			return;
		}
		SerializableList<PolygonVolumeSaveData.VolumeData> serializableList = JsonUtility.FromJson<SerializableList<PolygonVolumeSaveData.VolumeData>>(File.ReadAllText(text));
		MCAKAMBPNGB();
		foreach (PolygonVolumeSaveData.VolumeData item in serializableList.items)
		{
			AJFHAGDBOFM(item);
		}
		Debug.Log($"已加载 {serializableList.items.Count} 个PolygonVolume");
	}

	public void GOIOCFALKCK()
	{
		Debug.LogWarning("ScriptableObject保存功能仅在Editor模式下可用");
	}
}
