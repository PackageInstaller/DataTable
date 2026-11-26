using System;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class RectDirectorUtility : MonoBehaviour
{
	private float deltaDegSides = 0.08726646f;

	private float outerRadius;

	private float outerSideRadius;

	private float innerSideRadius;

	private float innerRadius;

	private float lineWidth;

	private float lintWidthUV;

	private float degFan;

	private Vector3[] Vertices;

	private int[] Triangles;

	private Vector2[] UVs;

	private float deg360 = MathF.PI * 2f;

	private float deg90 = MathF.PI / 2f;

	private float deg180 = MathF.PI;

	private const float degMinFan = MathF.PI / 6f;

	private const float minRadius = 1f;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	public void Create(float innerRadius, float outerRadius, float lineWidth, float lineWidthUV, float deltaDegSides, float degFan)
	{
		Mesh mesh = AssetManager.Instance.NewMesh("RectDirectorUtility");
		GetComponent<MeshFilter>().mesh = mesh;
		Build(innerRadius, outerRadius, lineWidth, lineWidthUV, deltaDegSides, degFan);
		BuildMeshComponents();
		mesh.vertices = Vertices;
		mesh.triangles = Triangles;
		mesh.uv = UVs;
	}

	public void Build(float innerRadius, float outerRadius, float lineWidth, float lineWidthUV, float deltaDegSides, float degFan, Material meshMatt = null)
	{
		name = "ExFanMesh";
		this.deltaDegSides = deltaDegSides;
		this.outerRadius = Mathf.Max(1f, outerRadius);
		innerSideRadius = Mathf.Max(0f, innerRadius);
		outerSideRadius = Mathf.Max(innerRadius, this.outerRadius - lineWidth);
		this.innerRadius = Mathf.Min(outerSideRadius, innerSideRadius + lineWidth);
		this.lineWidth = lineWidth;
		lintWidthUV = lineWidthUV;
		this.degFan = Mathf.Max(MathF.PI / 6f, degFan);
	}

	public void SetLayer(int layer)
	{
		transform.gameObject.layer = layer;
		foreach (Transform item in transform)
		{
			item.gameObject.layer = layer;
		}
	}

	private void BuildMeshComponents()
	{
		bool flag = Mathf.Min(degFan, deg360) < deg360;
		bool flag2 = !flag && innerSideRadius == 0f;
		float num = (flag2 ? 0.32725f : 1.309f);
		float num2 = (flag2 ? 0.6545f : 2.618f);
		float num3 = deg360 * outerRadius;
		float num4 = deg360 / (num3 / num);
		float num5 = deg360 / (num3 / num2);
		if (flag2)
		{
			float num6 = Mathf.Clamp(deg90 - 2f * num4, 0f, deg90);
			int num7 = Mathf.Max(1, Mathf.FloorToInt(num4 / deltaDegSides));
			int num8 = Mathf.Max(1, Mathf.FloorToInt(num6 / deltaDegSides));
			int num9 = num7 * 2 + num8;
			int num10 = num9 * 4;
			int num11 = num9 >> 1;
			int num12 = num10;
			int num13 = num12 * 2 + 1;
			int num14 = num10 * 9;
			Vertices = new Vector3[num13];
			Triangles = new int[num14];
			UVs = new Vector2[num13];
			float num15 = 0f;
			int num16 = 0;
			int num17 = 0;
			int num18 = 0;
			int num19 = 0;
			Vertices[num16++] = Vector3.zero;
			UVs[num18++] = new Vector2(0f, 0f);
			float num20 = 0f;
			float num21 = 0.3333f / (float)num7;
			float num22 = num4 / (float)num7;
			for (int i = 0; i < num12; i++)
			{
				if (num19 == num7 + num8)
				{
					num20 = 0.3333f;
					num21 = 0.3333f / (float)num7;
					num22 = num4 / (float)num7;
				}
				else if (num19 == num9)
				{
					num19 = 0;
					num20 = 0f;
					num21 = 0.3333f / (float)num7;
					num22 = num4 / (float)num7;
				}
				else if (num19 == num7)
				{
					num20 = 0.3333f;
					num21 = 0.6666f / (float)num8;
					num22 = num6 / (float)num8;
				}
				UVs[num18++] = new Vector2(num20, 1f);
				UVs[num18++] = new Vector2(num20, lintWidthUV);
				num20 = ((num19 >= num11) ? Mathf.Abs(num20 - num21) : Mathf.Abs(num20 + num21));
				num19++;
				Vector3 vector = new Vector3(Mathf.Cos(num15), Mathf.Sin(num15));
				Vector3 vector2 = vector * outerRadius;
				Vector3 vector3 = vector * outerSideRadius;
				num15 += num22;
				int num23 = num16;
				Vertices[num16++] = vector2;
				Vertices[num16++] = vector3;
				int num24 = num23;
				int num25 = num23 + 1;
				int num26 = num16 % num13;
				num26 = ((num26 < num16) ? (num26 + 1) : num26);
				int num27 = (num16 + 1) % num13;
				num27 = ((num27 < num16) ? (num27 + 1) : num27);
				Triangles[num17++] = num25;
				Triangles[num17++] = num27;
				Triangles[num17++] = num26;
				Triangles[num17++] = num26;
				Triangles[num17++] = num24;
				Triangles[num17++] = num25;
				Triangles[num17++] = num25;
				Triangles[num17++] = 0;
				Triangles[num17++] = num27;
			}
			return;
		}
		if (!flag && !flag2)
		{
			float num28 = Mathf.Clamp(deg90 - 2f * num4, 0f, deg90);
			int num29 = Mathf.Max(1, Mathf.FloorToInt(num4 / deltaDegSides));
			int num30 = Mathf.Max(1, Mathf.FloorToInt(num28 / deltaDegSides));
			int num31 = num29 * 2 + num30;
			int num32 = num31 * 4;
			int num33 = num31 >> 1;
			int num34 = num32;
			int num35 = num34 * 4;
			int num36 = num32 * 6 * 3;
			Vertices = new Vector3[num35];
			Triangles = new int[num36];
			UVs = new Vector2[num35];
			int num37 = 0;
			int num38 = 0;
			int num39 = 0;
			int num40 = 0;
			float num41 = 0f;
			float num42 = 0.3333f / (float)num29;
			float num43 = num4 / (float)num29;
			float num44 = 0f;
			for (int j = 0; j < num34; j++)
			{
				if (num40 == num29 + num30)
				{
					num41 = 0.3333f;
					num42 = 0.3333f / (float)num29;
					num43 = num4 / (float)num29;
				}
				else if (num40 == num31)
				{
					num40 = 0;
					num41 = 0f;
					num42 = 0.3333f / (float)num29;
					num43 = num4 / (float)num29;
				}
				else if (num40 == num29)
				{
					num41 = 0.3333f;
					num42 = 0.6666f / (float)num30;
					num43 = num28 / (float)num30;
				}
				UVs[num39++] = new Vector2(num41, 1f);
				UVs[num39++] = new Vector2(num41, 0.666f);
				UVs[num39++] = new Vector2(num41, 0.333f);
				UVs[num39++] = new Vector2(num41, 0f);
				num41 = ((num40 >= num33) ? Mathf.Abs(num41 - num42) : Mathf.Abs(num41 + num42));
				num40++;
				Vector3 vector4 = new Vector3(Mathf.Cos(num44), Mathf.Sin(num44));
				num44 += num43;
				Vector3 vector5 = vector4 * outerRadius;
				Vector3 vector6 = vector4 * outerSideRadius;
				Vector3 vector7 = vector4 * innerRadius;
				Vector3 vector8 = vector4 * innerSideRadius;
				int num45 = num37;
				Vertices[num37++] = vector5;
				Vertices[num37++] = vector6;
				Vertices[num37++] = vector7;
				Vertices[num37++] = vector8;
				int num46 = num45;
				int num47 = num45 + 1;
				int num48 = num37 % num35;
				int num49 = (num37 + 1) % num35;
				int num50 = num45 + 2;
				int num51 = (num37 + 2) % num35;
				int num52 = num45 + 3;
				int num53 = (num37 + 3) % num35;
				Triangles[num38++] = num47;
				Triangles[num38++] = num46;
				Triangles[num38++] = num49;
				Triangles[num38++] = num49;
				Triangles[num38++] = num46;
				Triangles[num38++] = num48;
				Triangles[num38++] = num47;
				Triangles[num38++] = num49;
				Triangles[num38++] = num50;
				Triangles[num38++] = num49;
				Triangles[num38++] = num51;
				Triangles[num38++] = num50;
				Triangles[num38++] = num50;
				Triangles[num38++] = num51;
				Triangles[num38++] = num52;
				Triangles[num38++] = num52;
				Triangles[num38++] = num51;
				Triangles[num38++] = num53;
			}
			return;
		}
		float num54 = degFan * 0.5f;
		float num55 = Mathf.Clamp(num54 - (num5 + num4), 0f, deg180);
		int num56 = Mathf.Max(1, Mathf.FloorToInt(num5 / deltaDegSides));
		int num57 = Mathf.Max(1, Mathf.FloorToInt(num4 / deltaDegSides));
		int num58 = Mathf.Max(1, Mathf.FloorToInt(num55 / deltaDegSides));
		int num59 = num56 + num58 + num57;
		int num60 = num59 << 1;
		int num61 = (num60 + 1) * 4;
		int num62 = num60 * 6 * 3;
		Vertices = new Vector3[num61];
		Triangles = new int[num62];
		UVs = new Vector2[num61];
		int num63 = 0;
		int num64 = 0;
		int num65 = 0;
		float num66 = 0f;
		float num67 = 0.3333f / (float)num56;
		float num68 = num5 / (float)num56;
		float num69 = num54;
		int num70 = num60 + 1;
		for (int k = 0; k < num70; k++)
		{
			if (k == num56 + num58)
			{
				num66 = 0.6666f;
				num67 = 0.3333f / (float)num57;
				num68 = num4 / (float)num57;
			}
			else if (k == num60 - num56)
			{
				num66 = 0.3333f;
				num67 = 0.3333f / (float)num56;
				num68 = num5 / (float)num56;
			}
			else if (k == num56 || k == num59 + num57)
			{
				num66 = ((k == num56) ? 0.3333f : 0.6666f);
				num67 = 0.3333f / (float)num58;
				num68 = num55 / (float)num58;
			}
			UVs[num65++] = new Vector2(num66, 1f);
			UVs[num65++] = new Vector2(num66, 0.666f);
			UVs[num65++] = new Vector2(num66, 0.333f);
			UVs[num65++] = new Vector2(num66, 0f);
			num66 = ((k >= num59) ? Mathf.Abs(num66 - num67) : Mathf.Abs(num66 + num67));
			Vector3 vector9 = new Vector3(Mathf.Cos(num69), Mathf.Sin(num69));
			num69 -= num68;
			Vector3 vector10 = vector9 * outerRadius;
			Vector3 vector11 = vector9 * outerSideRadius;
			Vector3 vector12 = vector9 * innerRadius;
			Vector3 vector13 = vector9 * innerSideRadius;
			int num71 = num63;
			Vertices[num63++] = vector10;
			Vertices[num63++] = vector11;
			Vertices[num63++] = vector12;
			Vertices[num63++] = vector13;
			if (num64 < num62)
			{
				int num72 = num71;
				int num73 = num71 + 1;
				int num74 = num63;
				int num75 = num63 + 1;
				int num76 = num71 + 2;
				int num77 = num63 + 2;
				int num78 = num71 + 3;
				int num79 = num63 + 3;
				if (num59 > k)
				{
					Triangles[num64++] = num73;
					Triangles[num64++] = num72;
					Triangles[num64++] = num74;
					Triangles[num64++] = num74;
					Triangles[num64++] = num75;
					Triangles[num64++] = num73;
					Triangles[num64++] = num73;
					Triangles[num64++] = num75;
					Triangles[num64++] = num76;
					Triangles[num64++] = num75;
					Triangles[num64++] = num77;
					Triangles[num64++] = num76;
					Triangles[num64++] = num76;
					Triangles[num64++] = num77;
					Triangles[num64++] = num78;
					Triangles[num64++] = num78;
					Triangles[num64++] = num77;
					Triangles[num64++] = num79;
				}
				else
				{
					Triangles[num64++] = num73;
					Triangles[num64++] = num72;
					Triangles[num64++] = num75;
					Triangles[num64++] = num75;
					Triangles[num64++] = num72;
					Triangles[num64++] = num74;
					Triangles[num64++] = num73;
					Triangles[num64++] = num75;
					Triangles[num64++] = num76;
					Triangles[num64++] = num75;
					Triangles[num64++] = num77;
					Triangles[num64++] = num76;
					Triangles[num64++] = num76;
					Triangles[num64++] = num77;
					Triangles[num64++] = num78;
					Triangles[num64++] = num78;
					Triangles[num64++] = num77;
					Triangles[num64++] = num79;
				}
				continue;
			}
			break;
		}
	}
}
