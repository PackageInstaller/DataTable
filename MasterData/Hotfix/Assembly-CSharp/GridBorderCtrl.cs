using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.FixedMath;
using UnityEngine;

public class GridBorderCtrl : MonoBehaviour
{
	private Color NDLAGPIBJPA = new Color(1f, 1f, 1f, 0.75f);

	public Material material;

	private Dictionary<Vector2Int, int> CJGGMGEDAPJ = new Dictionary<Vector2Int, int>();

	private static List<uint> MCNOOCINHDE = new List<uint>();

	private MeshFilter HMMCEEELJBL;

	private MeshRenderer PCMMFMEGIJJ;

	private Material DJAILHAMJOD;

	private Material BDAMDOBHMJP;

	private const float MKEMAJFGGCH = 1f / 3f;

	private const float PDPLKDNBIMG = 0.01f;

	private static Vector2[] PMEGPPDGCNL = new Vector2[9]
	{
		new Vector2(0f, 0f),
		new Vector2(1f / 3f, 0f),
		new Vector2(2f / 3f, 0f),
		new Vector2(0f, 1f / 3f),
		new Vector2(1f / 3f, 1f / 3f),
		new Vector2(2f / 3f, 1f / 3f),
		new Vector2(0f, 2f / 3f),
		new Vector2(1f / 3f, 2f / 3f),
		new Vector2(2f / 3f, 2f / 3f)
	};

	private static int[] MECPNLIKNDK = new int[14]
	{
		4, 3, 5, 7, 8, 0, 6, 6, 1, 8,
		7, 5, 3, 4
	};

	private Coroutine NLCAJIAPCAM;

	private TweenerCore<Color, Color, ColorOptions> HKOLPDLFMDI;

	private TweenerCore<Color, Color, ColorOptions> CODFDKPNLFF;

	public Sequence sequence;

	private List<Vector2Int> CKGMJPOMMFN;

	private static readonly int DNJBLHBBCCF = Shader.PropertyToID("_MainColor");

	private Color CHBAFBLFKOC = Color.white;

	private Color KOLDHFKJMOL = Color.black;

	public Color DEMILDDLMBN
	{
		get
		{
			return NDLAGPIBJPA;
		}
		set
		{
			NDLAGPIBJPA = value;
			MeshRenderer component = GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.material.SetColor("_MainColor", value);
			}
		}
	}

	private float PKJMDEPILBI
	{
		get
		{
			return CHBAFBLFKOC.a;
		}
		set
		{
			if (CHBAFBLFKOC.a != value)
			{
				if (value < 0.01f)
				{
					CHBAFBLFKOC.a = 0f;
				}
				else
				{
					CHBAFBLFKOC.a = value;
				}
				BDAMDOBHMJP.SetColor(DNJBLHBBCCF, CHBAFBLFKOC);
			}
		}
	}

	private float PIPCPHCGDPM
	{
		get
		{
			return KOLDHFKJMOL.a;
		}
		set
		{
			if (KOLDHFKJMOL.a != value)
			{
				KOLDHFKJMOL.a = value;
				DJAILHAMJOD.SetColor(DNJBLHBBCCF, KOLDHFKJMOL);
			}
		}
	}

	[CompilerGenerated]
	private float NLKEEBGEEIL()
	{
		return PKJMDEPILBI;
	}

	private void OOJMCKNLEAC()
	{
		List<Vector2Int> list = new List<Vector2Int>(CJGGMGEDAPJ.Keys);
		MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
		if (CKGMJPOMMFN != null && ((IEnumerable<Vector2Int>)CKGMJPOMMFN).OrderBy((Func<Vector2Int, int>)((Vector2Int t) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		})).SequenceEqual(((IEnumerable<Vector2Int>)list).OrderBy((Func<Vector2Int, int>)((Vector2Int t) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Invalid branch target*/;
		}))))
		{
			BAHLDGBAKIF(meshRenderer);
			return;
		}
		CKGMJPOMMFN = list;
		MeshFilter meshFilter = GetComponent<MeshFilter>();
		if (meshFilter == null)
		{
			meshFilter = gameObject.AddComponent<MeshFilter>();
		}
		if (meshRenderer == null)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.material = material;
		BDAMDOBHMJP = meshRenderer.material;
		BDAMDOBHMJP.SetColor(DNJBLHBBCCF, NDLAGPIBJPA);
		int count = CJGGMGEDAPJ.Count;
		Vector3[] array = new Vector3[count * 4];
		Vector3[] array2 = new Vector3[count * 4];
		Vector2[] array3 = new Vector2[count * 4];
		int[] array4 = new int[count * 6];
		for (int num = 0; num < count; num++)
		{
			array2[num * 4] = new Vector3(0f, 0f, -1f);
			array2[num * 4 + 1] = new Vector3(0f, 0f, -1f);
			array2[num * 4 + 2] = new Vector3(0f, 0f, -1f);
			array2[num * 4 + 3] = new Vector3(0f, 0f, -1f);
			array4[num * 6] = num * 4;
			array4[num * 6 + 1] = num * 4 + 3;
			array4[num * 6 + 2] = num * 4 + 1;
			array4[num * 6 + 3] = num * 4 + 2;
			array4[num * 6 + 4] = num * 4 + 1;
			array4[num * 6 + 5] = num * 4 + 3;
			Vector2Int key = list.get_Item(num);
			int num2 = CJGGMGEDAPJ.get_Item(key);
			fix64 fix65 = fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG((float)key.x * 1.8f), OEOECJDKKGM.LCHIKOHPDMJ);
			fix64 fix66 = fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG((float)key.y * 1.8f), OEOECJDKKGM.LCHIKOHPDMJ);
			fix64 fix67 = fix64.PFGINIDOEPH(fix64.MEKONCAOKFG((float)key.x * 1.8f), OEOECJDKKGM.LCHIKOHPDMJ);
			fix64 fix68 = fix64.PFGINIDOEPH(fix64.MEKONCAOKFG((float)key.y * 1.8f), OEOECJDKKGM.LCHIKOHPDMJ);
			array[num * 4] = new Vector3(fix65.AEGDKGKFIEC(), 0f, fix66.AEGDKGKFIEC());
			array[num * 4 + 1] = new Vector3(fix67.AEGDKGKFIEC(), 0f, fix66.AEGDKGKFIEC());
			array[num * 4 + 2] = new Vector3(fix67.AEGDKGKFIEC(), 0f, fix68.AEGDKGKFIEC());
			array[num * 4 + 3] = new Vector3(fix65.AEGDKGKFIEC(), 0f, fix68.AEGDKGKFIEC());
			Vector2 vector = PMEGPPDGCNL[MECPNLIKNDK[num2 - 1]];
			array3[num * 4] = new Vector2(vector.x + 0.01f, vector.y + 0.01f);
			array3[num * 4 + 1] = new Vector2(vector.x + 1f / 3f - 0.01f, vector.y + 0.01f);
			array3[num * 4 + 2] = new Vector2(vector.x + 1f / 3f - 0.01f, vector.y + 1f / 3f - 0.01f);
			array3[num * 4 + 3] = new Vector2(vector.x + 0.01f, vector.y + 1f / 3f - 0.01f);
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.normals = array2;
		mesh.uv = array3;
		mesh.triangles = array4;
		meshFilter.mesh = mesh;
		HMMCEEELJBL.mesh = mesh;
		BAHLDGBAKIF(meshRenderer);
	}

	[CompilerGenerated]
	private void KHCPADNHKPP(float MDLJCPCEJCM)
	{
		PKJMDEPILBI = MDLJCPCEJCM;
	}

	[CompilerGenerated]
	private void LDJHFDMOKJJ()
	{
		CHBAFBLFKOC = BDAMDOBHMJP.GetColor(DNJBLHBBCCF);
		PKJMDEPILBI = 0f;
		KOLDHFKJMOL = DJAILHAMJOD.GetColor(DNJBLHBBCCF);
		PIPCPHCGDPM = 0f;
		gameObject.SetActive(value: true);
	}

	[CompilerGenerated]
	private void IJJMMDHPHII(float MDLJCPCEJCM)
	{
		PIPCPHCGDPM = MDLJCPCEJCM;
	}

	public void GPNFPMLCOFO(List<NCNLJOAEJGK> FMDDONDECMJ)
	{
		CJGGMGEDAPJ.Clear();
		MCNOOCINHDE.Clear();
		for (int i = 0; i < FMDDONDECMJ.Count; i++)
		{
			if (!MCNOOCINHDE.Contains(FMDDONDECMJ.get_Item(i).GPNEDNDNELJ))
			{
				MCNOOCINHDE.Add(FMDDONDECMJ.get_Item(i).GPNEDNDNELJ);
				DLNDBBIBGJH(FMDDONDECMJ.get_Item(i).HMAFMFPMMAA, FMDDONDECMJ.get_Item(i).PDJKLHDPGMC);
			}
		}
		OOJMCKNLEAC();
	}

	private void Awake()
	{
		Transform transform = base.transform.Find("GridBorderShadow");
		HMMCEEELJBL = transform.GetComponent<MeshFilter>();
		PCMMFMEGIJJ = transform.GetComponent<MeshRenderer>();
		DJAILHAMJOD = UnityEngine.Object.Instantiate(material);
		PCMMFMEGIJJ.material = DJAILHAMJOD;
		DJAILHAMJOD.SetColor("_MainColor", Color.black);
	}

	[CompilerGenerated]
	private float FLGFKKJOCPI()
	{
		return PIPCPHCGDPM;
	}

	public void IBJPMLOIFML()
	{
		if (sequence != null && sequence.active && sequence.IsPlaying())
		{
			sequence.Kill();
		}
	}

	public void GPNFPMLCOFO(uint GPEPHNPEFBF, uint KDCACLGINIJ, uint APAPJKFDJEA, uint IEBGPGACIFF)
	{
		CJGGMGEDAPJ.Clear();
		MCNOOCINHDE.Clear();
		for (uint num = GPEPHNPEFBF; num <= KDCACLGINIJ; num++)
		{
			for (uint num2 = APAPJKFDJEA; num2 <= IEBGPGACIFF; num2++)
			{
				DLNDBBIBGJH((int)num, (int)num2);
			}
		}
		OOJMCKNLEAC();
	}

	private void DLNDBBIBGJH(int MDLJCPCEJCM, int JNMGEKPDOCF)
	{
		Vector2Int key = new Vector2Int(MDLJCPCEJCM, JNMGEKPDOCF + 1);
		Vector2Int key2 = new Vector2Int(MDLJCPCEJCM, JNMGEKPDOCF);
		Vector2Int key3 = new Vector2Int(MDLJCPCEJCM + 1, JNMGEKPDOCF + 1);
		Vector2Int key4 = new Vector2Int(MDLJCPCEJCM + 1, JNMGEKPDOCF);
		if (!CJGGMGEDAPJ.ContainsKey(key))
		{
			CJGGMGEDAPJ.Add(key, 8);
		}
		else if (CJGGMGEDAPJ.get_Item(key) >= 7)
		{
			CJGGMGEDAPJ.Remove(key);
		}
		else
		{
			CJGGMGEDAPJ.get_Item(key) += 8;
		}
		if (!CJGGMGEDAPJ.ContainsKey(key3))
		{
			CJGGMGEDAPJ.Add(key3, 4);
		}
		else if (CJGGMGEDAPJ.get_Item(key3) >= 11)
		{
			CJGGMGEDAPJ.Remove(key3);
		}
		else
		{
			CJGGMGEDAPJ.get_Item(key3) += 4;
		}
		if (!CJGGMGEDAPJ.ContainsKey(key2))
		{
			CJGGMGEDAPJ.Add(key2, 2);
		}
		else if (CJGGMGEDAPJ.get_Item(key2) >= 13)
		{
			CJGGMGEDAPJ.Remove(key2);
		}
		else
		{
			CJGGMGEDAPJ.get_Item(key2) += 2;
		}
		if (!CJGGMGEDAPJ.ContainsKey(key4))
		{
			CJGGMGEDAPJ.Add(key4, 1);
		}
		else if (CJGGMGEDAPJ.get_Item(key4) >= 14)
		{
			CJGGMGEDAPJ.Remove(key4);
		}
		else
		{
			CJGGMGEDAPJ.get_Item(key4)++;
		}
	}

	public void BAHLDGBAKIF(MeshRenderer CCBEAOLAHEG)
	{
		BDAMDOBHMJP = CCBEAOLAHEG.material;
		if (sequence != null && sequence.IsPlaying())
		{
			sequence.Kill();
		}
		gameObject.SetActive(value: false);
		sequence = DOTween.Sequence();
		sequence.InsertCallback(0f, () =>
		{
			CHBAFBLFKOC = BDAMDOBHMJP.GetColor(DNJBLHBBCCF);
			PKJMDEPILBI = 0f;
			KOLDHFKJMOL = DJAILHAMJOD.GetColor(DNJBLHBBCCF);
			PIPCPHCGDPM = 0f;
			gameObject.SetActive(value: true);
		});
		sequence.AppendInterval(0.3f);
		sequence.Append(DOTween.To(() => PKJMDEPILBI, (float MDLJCPCEJCM) =>
		{
			PKJMDEPILBI = MDLJCPCEJCM;
		}, 0.716f, (float)LKPKEOCIFAI.CAHFMCNKGKL.NPGJGEGCAJI).SetEase(Ease.Linear));
		sequence.Join(DOTween.To(() => PIPCPHCGDPM, (float MDLJCPCEJCM) =>
		{
			PIPCPHCGDPM = MDLJCPCEJCM;
		}, 0.6f, (float)LKPKEOCIFAI.CAHFMCNKGKL.NPGJGEGCAJI).SetEase(Ease.Linear));
		sequence.PlayForward();
	}
}
