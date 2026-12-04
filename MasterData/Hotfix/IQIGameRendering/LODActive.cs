using IQIGame.Rendering;
using UnityEngine;

public class LODActive : MonoBehaviour
{
	[Tooltip("对象保持激活所需的最低 LOD 等级。")]
	public GameRender.LODLevel LODLevel;

	private void Awake()
	{
		GameRenderLOD.Instance.LODLevelChanged += UpdateActive;
		UpdateActive();
	}

	private void OnDestroy()
	{
		GameRenderLOD.Instance.LODLevelChanged -= UpdateActive;
	}

	private void UpdateActive()
	{
		gameObject.SetActive(GameRenderLOD.Instance.LODEnabled(LODLevel));
	}
}
