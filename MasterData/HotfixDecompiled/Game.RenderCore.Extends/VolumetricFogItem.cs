[ExecuteInEditMode]
public class VolumetricFogItem : MonoBehaviour
{
	public Vector3 offset = Vector3.zero;

	private void OnEnable()
	{
		((VolumetricFogManager)(VolumetricFogManager.Instance)).AddVolumetricFog((VolumetricFogItem)(this));
	}

	[ContextMenu("随物体移动")]
	public void FollowObject()
	{
		((Material)(((Renderer)(((UnityEngine.Component)(this)).GetComponent<MeshRenderer>())).sharedMaterial)).SetVector((string)("_Center"), ((Vector4)((((Transform)(((UnityEngine.Component)(this)).transform)).position) + (offset))));
	}

	[ContextMenu("不随物体移动")]
	public void NotFollowObject()
	{
		((Material)(((Renderer)(((UnityEngine.Component)(this)).GetComponent<MeshRenderer>())).sharedMaterial)).SetVector((string)("_Center"), ((Vector4)(Vector3.zero)));
	}

	private void OnDisable()
	{
		((VolumetricFogManager)(VolumetricFogManager.Instance)).RemoveVolumetricFog((VolumetricFogItem)(this));
	}
}
