using Azur.Gameplay.Core.Asset;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Framework.GuideSystem;

public class GuideArrowUtility : MonoBehaviour
{
	private GameObject arrow;

	public Vector3 targetPos;

	private bool isUpdateTarget;

	public void ShowArrow()
	{
		arrow = PrefabManager.Instance.Instantiate("Effect/Common/pre_common_zhiyin.prefab", EAssetOperationModule.UI);
		arrow.transform.SetParent(transform);
		arrow.transform.localPosition = Vector3.zero;
		arrow.transform.localRotation = quaternion.identity;
		arrow.transform.localScale = Vector3.one;
	}

	private void OnDestroy()
	{
		CloseArrow();
	}

	public void CloseArrow()
	{
		Object.Destroy(arrow);
	}

	public void UpdateTargetPos(Vector3 targetPos)
	{
		isUpdateTarget = true;
		this.targetPos = targetPos;
	}

	public void Update()
	{
		if (arrow != null)
		{
			targetPos.y = arrow.transform.position.y;
			arrow.transform.LookAt(targetPos);
		}
	}
}
