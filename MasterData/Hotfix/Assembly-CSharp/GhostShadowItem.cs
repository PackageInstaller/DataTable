using UnityEngine;

public class GhostShadowItem : MonoBehaviour
{
	public float duration;

	private float NILEEKBAFOE;

	public MeshFilter meshFilter;

	public Material material;

	public Gradient color;

	public int propertyID;

	public GhostShadow parent;

	private void OnEnable()
	{
		NILEEKBAFOE = 0f;
		if (material != null)
		{
			material.SetColor(propertyID, color.Evaluate(0f));
		}
	}

	private void OnDisable()
	{
		if (parent != null)
		{
			parent.NALMLFBHNBK(this);
		}
		else
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
		NILEEKBAFOE += Time.deltaTime;
		if (NILEEKBAFOE > duration)
		{
			gameObject.SetActive(value: false);
		}
		else if (material != null)
		{
			float time = Mathf.Clamp01(NILEEKBAFOE / duration);
			material.SetColor(propertyID, color.Evaluate(time));
		}
	}

	public GhostShadowItem()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
