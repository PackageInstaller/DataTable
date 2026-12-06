using UnityEngine;
using UnityEngine.UI;

public class FadeImage : Image
{
	public IKIHGGDGFGG FadeMode;

	public byte FadeStartAlpha;

	public byte FadeEndAlpha = byte.MaxValue;

	protected override void OnPopulateMesh(VertexHelper NPPGMPBJDAF)
	{
		base.OnPopulateMesh(NPPGMPBJDAF);
		UIVertex vertex = default;
		for (int i = 0; i < NPPGMPBJDAF.currentVertCount; i++)
		{
			NPPGMPBJDAF.PopulateUIVertex(ref vertex, i);
			if (FadeMode == IKIHGGDGFGG.UpToDown)
			{
				if (i == 0 || i == 3)
				{
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, FadeStartAlpha);
					NPPGMPBJDAF.SetUIVertex(vertex, i);
				}
				else
				{
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, FadeEndAlpha);
					NPPGMPBJDAF.SetUIVertex(vertex, i);
				}
			}
			else if (FadeMode == IKIHGGDGFGG.LeftTORight)
			{
				if (i == 0 || i == 1)
				{
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, FadeStartAlpha);
					NPPGMPBJDAF.SetUIVertex(vertex, i);
				}
				else
				{
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, FadeEndAlpha);
					NPPGMPBJDAF.SetUIVertex(vertex, i);
				}
			}
			else if (FadeMode == IKIHGGDGFGG.LeftDownTORightUp)
			{
				switch (i)
				{
				case 0:
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, FadeStartAlpha);
					NPPGMPBJDAF.SetUIVertex(vertex, i);
					break;
				case 1:
				case 3:
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, (byte)((FadeEndAlpha + FadeStartAlpha) / 2));
					NPPGMPBJDAF.SetUIVertex(vertex, i);
					break;
				default:
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, FadeEndAlpha);
					NPPGMPBJDAF.SetUIVertex(vertex, i);
					break;
				}
			}
			else if (FadeMode == IKIHGGDGFGG.LeftUpTORightDown)
			{
				switch (i)
				{
				case 1:
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, FadeStartAlpha);
					NPPGMPBJDAF.SetUIVertex(vertex, i);
					break;
				case 0:
				case 2:
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, (byte)((FadeEndAlpha + FadeStartAlpha) / 2));
					NPPGMPBJDAF.SetUIVertex(vertex, i);
					break;
				default:
					vertex.color = new Color32(vertex.color.r, vertex.color.g, vertex.color.b, FadeEndAlpha);
					NPPGMPBJDAF.SetUIVertex(vertex, i);
					break;
				}
			}
		}
	}
}
