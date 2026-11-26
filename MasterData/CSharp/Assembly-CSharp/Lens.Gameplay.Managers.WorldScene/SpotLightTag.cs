using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Managers.WorldScene;

[ExecuteAlways]
public class SpotLightTag : MonoBehaviour
{
	public UniversalAdditionalLightData universalAdditionalLightData;

	public string errorInfo;

	private int m_triggerEnterCount;

	private static int m_characterLayer;

	private void OnEnable()
	{
		m_triggerEnterCount = 0;
		m_characterLayer = LayerMask.NameToLayer("Character");
	}

	public void Init()
	{
		CustomCollider[] componentsInChildren = GetComponentsInChildren<CustomCollider>();
		int num = 0;
		CustomCollider[] array = componentsInChildren;
		foreach (CustomCollider customCollider in array)
		{
			if (customCollider.ColliderTypeByPlatform == EColliderType.Mesh)
			{
				errorInfo = "SpotLightTag 触发器 colliderType不支持Mesh类型";
				Debug.LogError(errorInfo + "：" + gameObject.name);
				continue;
			}
			customCollider.isTrigger = true;
			SpotLightTrigger spotLightTrigger = customCollider.GetComponent<SpotLightTrigger>();
			if (spotLightTrigger == null)
			{
				spotLightTrigger = customCollider.gameObject.AddComponent<SpotLightTrigger>();
			}
			spotLightTrigger.spotLightTag = this;
			num++;
		}
		if (num <= 0)
		{
			errorInfo = "SpotLightTag 子节点下没有触发器，请添加";
			Debug.LogError(errorInfo + "：" + gameObject.name);
			return;
		}
		Light componentInChildren = GetComponentInChildren<Light>();
		if (componentInChildren == null || componentInChildren.type != LightType.Spot)
		{
			errorInfo = "SpotLightTag 子节点下没找到聚光灯";
			Debug.LogError(errorInfo + "：" + gameObject.name);
			return;
		}
		if (componentInChildren.shadows == LightShadows.None)
		{
			errorInfo = "SpotLightTag 子节点下聚光灯没有开启阴影";
			Debug.LogError(errorInfo + "：" + gameObject.name);
			return;
		}
		Collider[] components = componentInChildren.GetComponents<Collider>();
		if (components != null && components.Length != 0)
		{
			errorInfo = "SpotLightTag 下light节点上不能挂Collider";
			Debug.LogError(errorInfo + "：" + gameObject.name);
			return;
		}
		universalAdditionalLightData = componentInChildren.GetComponent<UniversalAdditionalLightData>();
		if (universalAdditionalLightData == null)
		{
			universalAdditionalLightData = componentInChildren.gameObject.AddComponent<UniversalAdditionalLightData>();
		}
		if (transform.childCount != componentsInChildren.Length + 1)
		{
			errorInfo = "SpotLightTag 子节点数量和trigger、light数量不一致，可能有多余的节点";
			Debug.LogError(errorInfo + " ：" + gameObject.name);
		}
		else
		{
			errorInfo = null;
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.layer == m_characterLayer && !(universalAdditionalLightData == null))
		{
			m_triggerEnterCount++;
			if (m_triggerEnterCount > 0)
			{
				universalAdditionalLightData.dynamicShadowCaster = true;
			}
		}
	}

	public void OnTriggerExit(Collider other)
	{
		if (other.gameObject.layer == m_characterLayer && !(universalAdditionalLightData == null))
		{
			m_triggerEnterCount--;
			if (m_triggerEnterCount <= 0)
			{
				universalAdditionalLightData.dynamicShadowCaster = false;
			}
		}
	}
}
