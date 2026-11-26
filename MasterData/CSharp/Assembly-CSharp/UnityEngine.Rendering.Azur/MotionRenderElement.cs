using Runtime;
using Runtime.Geometry;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Azur;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class MotionRenderElement : MonoBehaviour, IAzurMotionRTDynamic, IDynamicRTElementDynamic<AzurMotionRTConfig>, IDynamicRTElement, IAzurMotionRTElement
{
	public int useRaycastFading;

	public float raycastEnd = 1f;

	public float extraIntensity = 1f;

	[Range(0f, 1f)]
	public float borderThickness;

	[Range(0f, 1f)]
	public float borderRange = 1f;

	private MaterialPropertyBlock m_MaterialPropertyBlock;

	private static readonly int _ElementIntensity = Shader.PropertyToID("_ElementIntensity");

	private static readonly int _EdgeMinStrength = Shader.PropertyToID("_EdgeMinStrength");

	private static readonly int _EdgeFadeWidth = Shader.PropertyToID("_EdgeFadeWidth");

	public Renderer m_Renderer { get; private set; }

	[field: SerializeField]
	[field: Readonly]
	public Collider MotionRTCollider { get; set; }

	[field: SerializeField]
	[field: Readonly]
	public float MotionRTRaycastDistance { get; set; }

	private void OnEnable()
	{
		m_MaterialPropertyBlock = new MaterialPropertyBlock();
		m_Renderer = GetComponent<MeshRenderer>();
		((IAzurMotionRTElement)this).Register();
		MeshFilter component = GetComponent<MeshFilter>();
		if ((bool)component.sharedMesh)
		{
			Bounds bounds = component.sharedMesh.bounds;
			m_Renderer.localBounds = new Bounds(bounds.center, new Vector3(bounds.size.x, (bounds.size.x + bounds.size.z) / 2f, bounds.size.z));
			m_Renderer.enabled = true;
		}
	}

	public GBox GetBounds()
	{
		return m_Renderer.bounds;
	}

	protected void OnDisable()
	{
		m_MaterialPropertyBlock.Clear();
		m_MaterialPropertyBlock = null;
		m_Renderer.enabled = false;
		m_Renderer = null;
		((IAzurMotionRTElement)this).Unregister();
	}

	public void SetIgnoreRangeCheck(bool value)
	{
	}

	public void Validate(AzurMotionRTConfig _config)
	{
		float x = 0f;
		MotionRTCollider = null;
		MotionRTRaycastDistance = -1f;
		GBox bounds = ((IDynamicRTElement)this).GetBounds();
		switch (useRaycastFading)
		{
		case 0:
			x = 1f;
			break;
		case 1:
		{
			if ((int)_config.raycastLayer == (int)CullingMask.kNone)
			{
				x = 1f;
				break;
			}
			GLine gLine = GLine.StartEnd(bounds.GetCenteredPoint(kfloat3.up * 0.5f), (float3)transform.position + kfloat3.down * raycastEnd);
			if (Physics.Raycast((GRay)gLine, out var hitInfo, gLine.length, _config.raycastLayer))
			{
				MotionRTCollider = hitInfo.collider;
				MotionRTRaycastDistance = hitInfo.distance;
				x = umath.invLerp(bounds.extent.y + raycastEnd, bounds.extent.y, hitInfo.distance).saturate();
			}
			break;
		}
		}
		Vector4 value = new Vector4(x, 0f, 0f, 0f);
		Vector4 value2 = transform.position;
		MaterialPropertyBlock materialPropertyBlock = m_MaterialPropertyBlock;
		m_Renderer.AZGetPropertyBlock("MotionRenderElement", materialPropertyBlock);
		materialPropertyBlock.SetVector(DynamicRTConstant.kPropertiesID, value);
		materialPropertyBlock.SetVector(DynamicRTConstant.kOriginID, value2);
		materialPropertyBlock.SetFloat(_ElementIntensity, extraIntensity + 1f);
		materialPropertyBlock.SetFloat(_EdgeMinStrength, borderThickness);
		materialPropertyBlock.SetFloat(_EdgeFadeWidth, borderRange);
		m_Renderer.AZSetPropertyBlock("MotionRenderElement", materialPropertyBlock);
	}

	private void OnDrawGizmosSelected()
	{
		GLine gLine = GLine.StartEnd(((IDynamicRTElement)this).GetBounds().GetCenteredPoint(kfloat3.up * 0.5f), (float3)transform.position + kfloat3.down * raycastEnd);
		Gizmos.matrix = Matrix4x4.identity;
		gLine.DrawGizmos();
	}
}
