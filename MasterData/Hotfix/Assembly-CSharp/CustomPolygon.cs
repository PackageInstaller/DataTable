using System;
using UnityEngine;
using UnityEngine.UI;

public class CustomPolygon : Image
{
	public Vector3[] VertexLocalPos;

	private Vector3[] KENDHBLOKBB = new Vector3[4]
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(0f, 0f, 0f),
		new Vector3(0f, 0f, 0f)
	};

	private void NCCADGALFEJ(Vector3[] HIBJHKBGELE)
	{
		VertexLocalPos = HIBJHKBGELE;
	}

	private new void Start()
	{
		NCCADGALFEJ(KENDHBLOKBB);
	}

	protected override void OnPopulateMesh(VertexHelper IMKMEEMFBJP)
	{
		if (VertexLocalPos != null && VertexLocalPos.Length >= 4)
		{
			Color32 color = this.color;
			IMKMEEMFBJP.Clear();
			IMKMEEMFBJP.AddVert(new Vector3(0f, 0f, 0f), color, new Vector2(0.5f, 0.5f));
			int num = 0;
			float num2 = (float)Math.PI * 2f / (float)VertexLocalPos.Length;
			Vector3[] vertexLocalPos = VertexLocalPos;
			foreach (Vector3 position in vertexLocalPos)
			{
				float x = Mathf.Sin((float)Math.PI * 2f - (float)num * num2);
				float y = Mathf.Cos((float)Math.PI * 2f - (float)num * num2);
				IMKMEEMFBJP.AddVert(position, color, new Vector2(x, y));
			}
			for (int j = 1; j < VertexLocalPos.Length; j++)
			{
				IMKMEEMFBJP.AddTriangle(0, j, j + 1);
			}
			IMKMEEMFBJP.AddTriangle(0, VertexLocalPos.Length, 1);
		}
	}

	private void Update()
	{
		SetAllDirty();
	}
}
