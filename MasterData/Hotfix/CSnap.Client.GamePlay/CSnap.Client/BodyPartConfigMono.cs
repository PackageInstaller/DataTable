using UnityEngine;

namespace CSnap.Client;

public class BodyPartConfigMono : MonoBehaviour
{
	[Header("使用的受击配置")]
	public BodyPartConfigSO BodyPartConfigSo;

	public void InitBodyPartConfig()
	{
		Transform[] componentsInChildren = base.transform.GetComponentsInChildren<Transform>();
		if (componentsInChildren == null)
		{
			return;
		}
		BodyPartConfigSO bodyPartConfigSo = BodyPartConfigSo;
		for (int i = 0; i < bodyPartConfigSo.BodyPartConfigs.Count; i++)
		{
			FBodyPartConfig fBodyPartConfig = bodyPartConfigSo.BodyPartConfigs.get_Item(i);
			foreach (Transform transform in componentsInChildren)
			{
				if (transform.gameObject.name.Equals(fBodyPartConfig.Name))
				{
					transform.gameObject.tag = fBodyPartConfig.TagName;
				}
			}
		}
	}
}
