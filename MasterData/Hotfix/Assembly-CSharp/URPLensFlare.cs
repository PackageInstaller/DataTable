using System;
using System.Collections.Generic;
using UnityEngine;

public class URPLensFlare : MonoBehaviour
{
	public bool DebugMode;

	[Space(10f)]
	public List<URPFlareLauncher> lightSource;

	public Material material;

	public float fadeoutTime;

	public List<FlareState> flareDatas;

	private Camera IGDNDKGPKKB;

	private Vector2 CJBECFAJIJN;

	private MaterialPropertyBlock KAOCBMLNOLJ;

	private List<Mesh> IDCKCKFFEEK;

	private List<Vector3> AMCCJDILOEM;

	private List<Vector2> HLLHLKODPDE;

	private List<Color> EAHCLFLNKMA;

	private List<int> MDGOFNOMIND;

	private static readonly int FJBEAFKMIHP = Shader.PropertyToID("_BaseMap");

	private static readonly float CGFDCDACCDO = 1f;

	public URPLensFlare()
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

	public void OGCOPCEHBKN(URPFlareLauncher GNIPJPMEOLL)
	{
		if (DebugMode)
		{
			Debug.Log("Add Light " + GNIPJPMEOLL.gameObject.name + " to FlareList");
		}
		lightSource.Add(GNIPJPMEOLL);
		flareDatas.Add(GONLHDDNLOB(GNIPJPMEOLL));
		if (IDCKCKFFEEK == null)
		{
			IDCKCKFFEEK = new List<Mesh>();
		}
		IDCKCKFFEEK.Add(new Mesh());
	}

	private void Awake()
	{
		AMCCJDILOEM = new List<Vector3>();
		HLLHLKODPDE = new List<Vector2>();
		EAHCLFLNKMA = new List<Color>();
		MDGOFNOMIND = new List<int>();
		IDCKCKFFEEK = new List<Mesh>();
		IGDNDKGPKKB = GetComponent<Camera>();
		if (flareDatas == null)
		{
			flareDatas = new List<FlareState>();
		}
		KAOCBMLNOLJ = new MaterialPropertyBlock();
	}

	private void KOMDMOGLGHE(int KGIAHNLCABG)
	{
		for (int i = 0; i < lightSource.get_Item(KGIAHNLCABG).asset.spriteBlocks.Count; i++)
		{
			Debug.DrawLine(IGDNDKGPKKB.transform.position, IGDNDKGPKKB.ScreenToWorldPoint(flareDatas.get_Item(KGIAHNLCABG).flareWorldPosCenter[i]));
		}
	}

	private void LOHCPJMDIFG()
	{
		if (IDCKCKFFEEK.Count <= 0)
		{
			Debug.Log("Not enough source");
			return;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<int> list3 = new List<int>();
		List<Color> list4 = new List<Color>();
		int num = 0;
		Transform transform = IGDNDKGPKKB.transform;
		Vector3 vector = transform.position + transform.forward * 0.1f;
		for (int i = 0; i < lightSource.Count; i++)
		{
			EAHCLFLNKMA.Clear();
			MDGOFNOMIND.Clear();
			AMCCJDILOEM.Clear();
			HLLHLKODPDE.Clear();
			list.Clear();
			list2.Clear();
			list3.Clear();
			list4.Clear();
			if (!(flareDatas.get_Item(i).fadeoutScale > 0f))
			{
				continue;
			}
			URPFlareLauncher uRPFlareLauncher = lightSource.get_Item(i);
			Texture2D flareSprite = uRPFlareLauncher.asset.flareSprite;
			float f = (45f + Vector2.SignedAngle(Vector2.up, new Vector2(flareDatas.get_Item(i).sourceCoordinate.x - CJBECFAJIJN.x, flareDatas.get_Item(i).sourceCoordinate.y - CJBECFAJIJN.y))) / 180f * (float)Math.PI;
			for (int j = 0; j < lightSource.get_Item(i).asset.spriteBlocks.Count; j++)
			{
				Rect block = uRPFlareLauncher.asset.spriteBlocks.get_Item(j).block;
				Vector2 vector2 = new Vector2((float)flareSprite.width * block.width / 2f * uRPFlareLauncher.asset.spriteBlocks.get_Item(j).scale * (uRPFlareLauncher.asset.fadeWithScale ? (flareDatas.get_Item(i).fadeoutScale * 0.5f + 0.5f) : 1f), (float)flareSprite.height * block.height / 2f * uRPFlareLauncher.asset.spriteBlocks.get_Item(j).scale * (uRPFlareLauncher.asset.fadeWithScale ? (flareDatas.get_Item(i).fadeoutScale * 0.5f + 0.5f) : 1f));
				Vector3 vector3 = flareDatas.get_Item(i).flareWorldPosCenter[j];
				if (uRPFlareLauncher.asset.spriteBlocks.get_Item(j).useRotation)
				{
					float num2 = Mathf.Sqrt(vector2.x * vector2.x + vector2.y * vector2.y);
					float num3 = num2 * Mathf.Cos(f);
					float num4 = num2 * Mathf.Sin(f);
					list.Add(IGDNDKGPKKB.ScreenToWorldPoint(new Vector3(vector3.x - num4, vector3.y + num3, vector3.z)) - vector);
					list.Add(IGDNDKGPKKB.ScreenToWorldPoint(new Vector3(vector3.x - num3, vector3.y - num4, vector3.z)) - vector);
					list.Add(IGDNDKGPKKB.ScreenToWorldPoint(new Vector3(vector3.x + num3, vector3.y + num4, vector3.z)) - vector);
					list.Add(IGDNDKGPKKB.ScreenToWorldPoint(new Vector3(vector3.x + num4, vector3.y - num3, vector3.z)) - vector);
				}
				else
				{
					list.Add(IGDNDKGPKKB.ScreenToWorldPoint(new Vector3(vector3.x - vector2.x, vector3.y + vector2.y, vector3.z)) - vector);
					list.Add(IGDNDKGPKKB.ScreenToWorldPoint(new Vector3(vector3.x - vector2.x, vector3.y - vector2.y, vector3.z)) - vector);
					list.Add(IGDNDKGPKKB.ScreenToWorldPoint(new Vector3(vector3.x + vector2.x, vector3.y + vector2.y, vector3.z)) - vector);
					list.Add(IGDNDKGPKKB.ScreenToWorldPoint(new Vector3(vector3.x + vector2.x, vector3.y - vector2.y, vector3.z)) - vector);
				}
				list2.Add(block.position);
				list2.Add(block.position + new Vector2(block.width, 0f));
				list2.Add(block.position + new Vector2(0f, block.height));
				list2.Add(block.position + block.size);
				list3.Add(j * 4);
				list3.Add(j * 4 + 3);
				list3.Add(j * 4 + 1);
				list3.Add(j * 4);
				list3.Add(j * 4 + 2);
				list3.Add(j * 4 + 3);
				Color color = uRPFlareLauncher.asset.spriteBlocks.get_Item(j).color;
				Color color2 = (uRPFlareLauncher.asset.spriteBlocks.get_Item(j).useLightColor ? uRPFlareLauncher.GetComponent<Light>().color : new Color(1f, 1f, 1f, 1f));
				color2 *= (uRPFlareLauncher.useLightIntensity ? uRPFlareLauncher.GetComponent<Light>().intensity : 1f);
				color = (color * (new Vector4(color2.r, color2.g, color2.b, (1.5f - Mathf.Abs(uRPFlareLauncher.asset.spriteBlocks.get_Item(j).offset)) / 1.5f * (1f - Mathf.Min(1f, new Vector2(vector3.x - CJBECFAJIJN.x, vector3.y - CJBECFAJIJN.y).magnitude / new Vector2(CJBECFAJIJN.x, CJBECFAJIJN.y).magnitude))) * (uRPFlareLauncher.asset.fadeWithAlpha ? flareDatas.get_Item(i).fadeoutScale : 1f))).linear;
				list4.Add(color);
				list4.Add(color);
				list4.Add(color);
				list4.Add(color);
			}
			AMCCJDILOEM.AddRange(list);
			HLLHLKODPDE.AddRange(list2);
			MDGOFNOMIND.AddRange(list3);
			EAHCLFLNKMA.AddRange(list4);
			IDCKCKFFEEK.get_Item(num).vertices = AMCCJDILOEM.ToArray();
			IDCKCKFFEEK.get_Item(num).uv = HLLHLKODPDE.ToArray();
			IDCKCKFFEEK.get_Item(num).triangles = MDGOFNOMIND.ToArray();
			IDCKCKFFEEK.get_Item(num).colors = EAHCLFLNKMA.ToArray();
			KAOCBMLNOLJ.SetTexture(FJBEAFKMIHP, uRPFlareLauncher.asset.flareSprite);
			Graphics.DrawMesh(IDCKCKFFEEK.get_Item(num), vector, Quaternion.identity, material, 0, IGDNDKGPKKB, 0, KAOCBMLNOLJ);
			num++;
		}
	}

	private void BNOOKJLINKJ(ref FlareState DCNCKLOKFJM, int KGIAHNLCABG)
	{
		Vector3 vector = IGDNDKGPKKB.WorldToScreenPoint(lightSource.get_Item(KGIAHNLCABG).directionalLight ? (lightSource.get_Item(KGIAHNLCABG).transform.position - lightSource.get_Item(KGIAHNLCABG).transform.forward * 10000f) : lightSource.get_Item(KGIAHNLCABG).transform.position);
		DCNCKLOKFJM.sourceCoordinate = new Vector3(vector.x, vector.y, CGFDCDACCDO);
	}

	private FlareState GONLHDDNLOB(URPFlareLauncher GNIPJPMEOLL)
	{
		return new FlareState
		{
			sourceCoordinate = Vector3.zero,
			flareWorldPosCenter = new Vector3[GNIPJPMEOLL.asset.spriteBlocks.Count],
			fadeoutScale = 0f,
			fadeState = 1
		};
	}

	private void JFLLNHEOPCK(ref FlareState DCNCKLOKFJM, int KGIAHNLCABG)
	{
		Vector3[] array = new Vector3[lightSource.get_Item(KGIAHNLCABG).asset.spriteBlocks.Count];
		bool[] array2 = new bool[lightSource.get_Item(KGIAHNLCABG).asset.spriteBlocks.Count];
		for (int i = 0; i < lightSource.get_Item(KGIAHNLCABG).asset.spriteBlocks.Count; i++)
		{
			Vector2 vector = new Vector2(DCNCKLOKFJM.sourceCoordinate.x - CJBECFAJIJN.x, DCNCKLOKFJM.sourceCoordinate.y - CJBECFAJIJN.y) * lightSource.get_Item(KGIAHNLCABG).asset.spriteBlocks.get_Item(i).offset;
			array[i] = new Vector3(CJBECFAJIJN.x + vector.x, CJBECFAJIJN.y + vector.y, DCNCKLOKFJM.sourceCoordinate.z);
			array2[i] = lightSource.get_Item(KGIAHNLCABG).asset.spriteBlocks.get_Item(i).useLightColor;
		}
		DCNCKLOKFJM.flareWorldPosCenter = array;
	}

	private bool ANPDBMJHFLC(ref FlareState DCNCKLOKFJM, int KGIAHNLCABG)
	{
		if (DCNCKLOKFJM.sourceCoordinate.x < IGDNDKGPKKB.pixelRect.xMin || DCNCKLOKFJM.sourceCoordinate.y < IGDNDKGPKKB.pixelRect.yMin || DCNCKLOKFJM.sourceCoordinate.x > IGDNDKGPKKB.pixelRect.xMax || DCNCKLOKFJM.sourceCoordinate.y > IGDNDKGPKKB.pixelRect.yMax || Vector3.Dot(lightSource.get_Item(KGIAHNLCABG).transform.position - IGDNDKGPKKB.transform.position, IGDNDKGPKKB.transform.forward) < 0.25f)
		{
			return false;
		}
		Vector3 position = IGDNDKGPKKB.transform.position;
		Vector3 vector = (lightSource.get_Item(KGIAHNLCABG).directionalLight ? (-lightSource.get_Item(KGIAHNLCABG).transform.forward * 10000f) : lightSource.get_Item(KGIAHNLCABG).transform.position);
		Physics.Raycast(new Ray(position, vector - position), out var hitInfo);
		if (Vector3.Distance(hitInfo.point, position) < Vector3.Distance(vector, position))
		{
			if (hitInfo.point == Vector3.zero)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private void Update()
	{
		CJBECFAJIJN = new Vector2((float)(IGDNDKGPKKB.scaledPixelWidth / 2) + IGDNDKGPKKB.pixelRect.xMin, (float)(IGDNDKGPKKB.scaledPixelHeight / 2) + IGDNDKGPKKB.pixelRect.yMin);
		foreach (Mesh item in IDCKCKFFEEK)
		{
			item.Clear();
		}
		IDCKCKFFEEK.Clear();
		for (int i = 0; i < lightSource.Count; i++)
		{
			IDCKCKFFEEK.Add(new Mesh());
			FlareState DCNCKLOKFJM = flareDatas.get_Item(i);
			BNOOKJLINKJ(ref DCNCKLOKFJM, i);
			bool flag = ANPDBMJHFLC(ref DCNCKLOKFJM, i);
			if (DCNCKLOKFJM.fadeoutScale > 0f && !flag)
			{
				DCNCKLOKFJM.fadeState = 2;
			}
			if (DCNCKLOKFJM.fadeoutScale < 1f && flag)
			{
				DCNCKLOKFJM.fadeState = 1;
			}
			if (!flag && DCNCKLOKFJM.fadeoutScale <= 0f)
			{
				if (DCNCKLOKFJM.fadeState != 3)
				{
					DCNCKLOKFJM.fadeState = 3;
				}
			}
			else
			{
				JFLLNHEOPCK(ref DCNCKLOKFJM, i);
			}
			switch (DCNCKLOKFJM.fadeState)
			{
			case 1:
				DCNCKLOKFJM.fadeoutScale += Time.deltaTime / fadeoutTime;
				DCNCKLOKFJM.fadeoutScale = Mathf.Clamp(DCNCKLOKFJM.fadeoutScale, 0f, 1f);
				flareDatas.set_Item(i, DCNCKLOKFJM);
				break;
			case 2:
				DCNCKLOKFJM.fadeoutScale -= Time.deltaTime / fadeoutTime;
				DCNCKLOKFJM.fadeoutScale = Mathf.Clamp(DCNCKLOKFJM.fadeoutScale, 0f, 1f);
				flareDatas.set_Item(i, DCNCKLOKFJM);
				break;
			default:
				flareDatas.set_Item(i, DCNCKLOKFJM);
				break;
			case 3:
				break;
			}
		}
		LOHCPJMDIFG();
		if (DebugMode)
		{
			Debug.Log("Lens Flare : " + lightSource.Count + " lights");
			for (int j = 0; j < lightSource.Count; j++)
			{
				KOMDMOGLGHE(j);
			}
		}
	}
}
