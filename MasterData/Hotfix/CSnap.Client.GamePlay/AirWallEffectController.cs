using UnityEngine;

public class AirWallEffectController : MonoBehaviour
{
	private Material m_Material;

	private int m_ColorID = Shader.PropertyToID("_BaseColor");

	private int m_TexID = Shader.PropertyToID("_MainTex");

	private int m_DistanceID = Shader.PropertyToID("_ClipDistance");

	private int m_UseSingleForwardId = Shader.PropertyToID("_UseSingleForward");

	private float m_CurrentDistance;

	private Color m_OriginColor;

	public float m_Distance;

	public AnimationCurve m_Curve;

	[SerializeField]
	public Vector2 m_TillingScale;

	[SerializeField]
	public Vector2 m_TillingOffset;

	private bool isOpened;

	public void OnOpen(Vector2 scale, Vector2 offset, bool singleForward)
	{
	}

	public void OnClose()
	{
	}
}
