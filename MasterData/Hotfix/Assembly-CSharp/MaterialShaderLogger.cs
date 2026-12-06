using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MaterialShaderLogger : MonoBehaviour
{
	private HashSet<Material> KPBILNDFNOI = new HashSet<Material>();

	private HashSet<string> GEMODJNILCK = new HashSet<string>();

	private void NNMNNBBHBJB()
	{
		KPBILNDFNOI.Clear();
		GEMODJNILCK.Clear();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[MaterialLogger] 当前正在使用的Material（去重）：");
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append("[MaterialLogger] 当前正在使用的Shader（去重）：");
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (!sceneAt.isLoaded)
			{
				continue;
			}
			GameObject[] rootGameObjects = sceneAt.GetRootGameObjects();
			for (int j = 0; j < rootGameObjects.Length; j++)
			{
				Renderer[] componentsInChildren = rootGameObjects[j].GetComponentsInChildren<Renderer>(includeInactive: false);
				for (int k = 0; k < componentsInChildren.Length; k++)
				{
					Material[] sharedMaterials = componentsInChildren[k].sharedMaterials;
					foreach (Material material in sharedMaterials)
					{
						if (material != null)
						{
							if (KPBILNDFNOI.Add(material))
							{
								stringBuilder.Append("\n" + material.name);
							}
							if (GEMODJNILCK.Add(material.shader.name))
							{
								stringBuilder2.Append("\n" + material.shader.name);
							}
						}
					}
				}
			}
		}
		Debug.Log(stringBuilder.ToString());
		Debug.Log(stringBuilder2.ToString());
		Debug.Log($"[MaterialLogger] 总共输出{KPBILNDFNOI.Count}个Material，{GEMODJNILCK.Count}个Shader。");
	}
}
