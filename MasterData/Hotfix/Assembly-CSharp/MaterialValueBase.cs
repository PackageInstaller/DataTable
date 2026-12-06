using UnityEngine;

public abstract class MaterialValueBase
{
	public bool restore = true;

	public string propertyName = "_";

	[SerializeField]
	protected string _typeName;

	protected bool _tickForMaterial = true;

	public string TypeName => _typeName;

	public bool TickForMaterial => _tickForMaterial;

	public abstract void Init();

	public abstract void Tick(Material mat, float time);

	public abstract void Tick(Renderer renderer, float time);

	public virtual object GetValue(Material item)
	{
		return string.Empty;
	}

	public virtual object GetValue(Renderer item)
	{
		return string.Empty;
	}

	protected void SetColorChannel(Material mat, string colorName, Color col, string channel, float value)
	{
		if (mat != null)
		{
			switch (channel)
			{
			case "r":
				col.set_Item(0, value);
				break;
			case "g":
				col.set_Item(1, value);
				break;
			case "b":
				col.set_Item(2, value);
				break;
			case "a":
				col.set_Item(3, value);
				break;
			case "h":
			{
				DecomposeHdrColor(ref col, out var exposure3);
				Color.RGBToHSV(col, out var H3, out var S3, out var V3);
				H3 = value;
				col = Color.HSVToRGB(H3, S3, V3) * Mathf.Pow(2f, exposure3);
				break;
			}
			case "s":
			{
				DecomposeHdrColor(ref col, out var exposure2);
				Color.RGBToHSV(col, out var H2, out var S2, out var V2);
				S2 = value;
				col = Color.HSVToRGB(H2, S2, V2) * Mathf.Pow(2f, exposure2);
				break;
			}
			case "v":
			{
				DecomposeHdrColor(ref col, out var exposure);
				Color.RGBToHSV(col, out var H, out var S, out var V);
				V = value;
				col = Color.HSVToRGB(H, S, V) * Mathf.Pow(2f, exposure);
				break;
			}
			}
			mat.SetColor(colorName, col);
		}
	}

	internal static void DecomposeHdrColor(ref Color colorHdr, out float exposure)
	{
		float maxColorComponent = colorHdr.maxColorComponent;
		if (maxColorComponent == 0f || (maxColorComponent <= 1f && maxColorComponent >= 1f / 255f))
		{
			exposure = 0f;
			colorHdr.r = (float)Mathf.RoundToInt(colorHdr.r * 255f) / 255f;
			colorHdr.g = (float)Mathf.RoundToInt(colorHdr.g * 255f) / 255f;
			colorHdr.b = (float)Mathf.RoundToInt(colorHdr.b * 255f) / 255f;
		}
		else
		{
			float num = 191f / maxColorComponent;
			exposure = Mathf.Log(255f / num) / Mathf.Log(2f);
			colorHdr.r = (float)Mathf.Min(191, Mathf.CeilToInt(num * colorHdr.r)) / 255f;
			colorHdr.g = (float)Mathf.Min(191, Mathf.CeilToInt(num * colorHdr.g)) / 255f;
			colorHdr.b = (float)Mathf.Min(191, Mathf.CeilToInt(num * colorHdr.b)) / 255f;
		}
	}
}
