using IQIGame.Rendering;
using UnityEngine;

[ExecuteAlways]
public class TemplateLODDriver : MonoBehaviour
{
	public LODSetting lod;

	private void OnEnable()
	{
		GameRenderLOD.Instance.SetLODSetting(GameRender.LODLevel.PC, lod);
	}
}
