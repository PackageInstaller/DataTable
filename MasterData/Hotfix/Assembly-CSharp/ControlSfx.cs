using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("UI/ControlSfx")]
public class ControlSfx : MonoBehaviour
{
	public enum OOBBBAKPIIF
	{
		eDefault,
		eClipAll,
		eClip,
		eMaskClip,
		eMaskColor
	}

	public Transform root;

	public Graphic[] controls;

	public Graphic bottomControl;

	public Ease[] easetypes;

	public OOBBBAKPIIF[] sfxtypes;

	public Vector2[] sfxdirs;

	public float[] delays;

	public float[] durations;

	public float[] starts;

	public float[] ends;

	public Color[] sfxcolors;

	private List<Material> KNLMAPGMFMC;

	private Tweener BNBMFFOPDEL;

	private static int IKNPHJPIOEC = Shader.PropertyToID("_SfxBound");

	private static Shader NCCDOIGNCJE;

	private int FHLGOHKAPFD = -1;

	private bool AOHKMKLIPAJ;

	private void IMBNOJPPOKE()
	{
		if (controls == null || controls.Length == 0 || root == null)
		{
			return;
		}
		if (KNLMAPGMFMC == null)
		{
			KNLMAPGMFMC = new List<Material>();
		}
		if (KNLMAPGMFMC.Count != controls.Length)
		{
			if (NCCDOIGNCJE == null)
			{
				NCCDOIGNCJE = Shader.Find("gf_shader/ui/ctrlsfx");
			}
			for (int i = KNLMAPGMFMC.Count; i < controls.Length; i++)
			{
				KNLMAPGMFMC.Add(new Material(NCCDOIGNCJE));
			}
		}
		for (int j = 0; j < KNLMAPGMFMC.Count; j++)
		{
			controls[j].material = KNLMAPGMFMC.get_Item(j);
		}
	}

	private void NIGGHKOKBIE()
	{
		if (sfxtypes != null && sfxtypes.Length > ++FHLGOHKAPFD)
		{
			AOODAIDBDNB(FHLGOHKAPFD);
			return;
		}
		FHLGOHKAPFD = -1;
		BNBMFFOPDEL.OnComplete(null);
		BNBMFFOPDEL.Kill();
		BNBMFFOPDEL = null;
		for (int i = 0; i < controls.Length; i++)
		{
			if (controls[i] != null)
			{
				controls[i].material = null;
			}
		}
	}

	private void AOODAIDBDNB(int JFDBEBMJNEE)
	{
		if (BNBMFFOPDEL != null)
		{
			BNBMFFOPDEL.Kill();
		}
		BNBMFFOPDEL = DOTween.To(DMFFIJFGLOD, starts[JFDBEBMJNEE], ends[JFDBEBMJNEE], durations[JFDBEBMJNEE]);
		for (int i = 0; i < KNLMAPGMFMC.Count; i++)
		{
			Material material = KNLMAPGMFMC.get_Item(i);
			material.SetColor("_SfxColor", sfxcolors[JFDBEBMJNEE]);
			material.SetFloat("_SfxType", (float)sfxtypes[JFDBEBMJNEE] + 0.01f);
			material.SetColor("_SfxVar", new Vector4(starts[JFDBEBMJNEE], 0f, sfxdirs[JFDBEBMJNEE].x, sfxdirs[JFDBEBMJNEE].y));
		}
		BNBMFFOPDEL.SetDelay(delays[JFDBEBMJNEE]);
		BNBMFFOPDEL.SetEase(easetypes[JFDBEBMJNEE]);
		BNBMFFOPDEL.Play();
		BNBMFFOPDEL.OnComplete(NIGGHKOKBIE);
		FHLGOHKAPFD = JFDBEBMJNEE;
	}

	private void DMFFIJFGLOD(float GIANBBJADPH)
	{
		if (sfxtypes != null && FHLGOHKAPFD >= 0 && FHLGOHKAPFD < sfxtypes.Length)
		{
			for (int i = 0; i < KNLMAPGMFMC.Count; i++)
			{
				KNLMAPGMFMC.get_Item(i).SetVector("_SfxVar", new Vector4(GIANBBJADPH, 0f, sfxdirs[FHLGOHKAPFD].x, sfxdirs[FHLGOHKAPFD].y));
			}
		}
	}

	private void LEELMONCMHB()
	{
		NHIMGBBPGFB();
	}

	private void Update()
	{
		if (AOHKMKLIPAJ)
		{
			AOHKMKLIPAJ = false;
			NHIMGBBPGFB();
		}
	}

	private void NHIMGBBPGFB()
	{
		Bounds bounds = default;
		if (bottomControl != null)
		{
			bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(root, bottomControl.transform);
		}
		for (int i = 0; i < KNLMAPGMFMC.Count; i++)
		{
			if (bottomControl != null)
			{
				KNLMAPGMFMC.get_Item(i).SetVector(IKNPHJPIOEC, new Vector4(bounds.min.x, bounds.min.y, bounds.size.x, bounds.size.y));
				continue;
			}
			Bounds bounds2 = RectTransformUtility.CalculateRelativeRectTransformBounds(root, controls[i].transform);
			KNLMAPGMFMC.get_Item(i).SetVector(IKNPHJPIOEC, new Vector4(bounds2.min.x, bounds2.min.y, bounds2.size.x, bounds2.size.y));
		}
		if (sfxtypes != null && sfxtypes.Length != 0)
		{
			AOODAIDBDNB(0);
		}
	}

	private void OnEnable()
	{
		IMBNOJPPOKE();
		FHLGOHKAPFD = -1;
		AOHKMKLIPAJ = true;
		LEELMONCMHB();
	}
}
