using UnityEngine;

namespace GF2.GM;

[RequireComponent(typeof(LineRenderer))]
public class SimpleLine : MonoBehaviour
{
	public Vector3 startPoint;

	public Vector3 endPoint;

	public Color lineColor = Color.red;

	public float lineWidth = 0.1f;

	private LineRenderer LMLJCGNANJP;

	private void Awake()
	{
		LMLJCGNANJP = GetComponent<LineRenderer>();
		LMLJCGNANJP.positionCount = 2;
		LMLJCGNANJP.useWorldSpace = true;
		LineRenderer lMLJCGNANJP = LMLJCGNANJP;
		float startWidth = (LMLJCGNANJP.endWidth = lineWidth);
		lMLJCGNANJP.startWidth = startWidth;
		LMLJCGNANJP.material = new Material(Shader.Find("Sprites/Default"));
		LineRenderer lMLJCGNANJP2 = LMLJCGNANJP;
		Color startColor = (LMLJCGNANJP.endColor = lineColor);
		lMLJCGNANJP2.startColor = startColor;
	}

	private void Update()
	{
		LMLJCGNANJP.SetPosition(0, startPoint);
		LMLJCGNANJP.SetPosition(1, endPoint);
	}
}
