using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF.DarKov.AVG;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Utage;

internal sealed class AOFGOJNFGOH
{
	internal const string MKOAPFHOOAG = "Assets/_UI/AVG3D/AVG3DBlackText.prefab";

	private const float LFNCBNCFIEP = 1f / 3f;

	private readonly GameObject JKGCGJEILDL;

	private readonly Animator IOLNINABNNA;

	private readonly ScrollRectWithDragFlag HJKHFGONFPN;

	private readonly CanvasGroup PCHNHBFPLEG;

	private bool AKKKIKBCEPH;

	private float PEGEOPPGGEM;

	private bool KCEDIBNFPBG;

	private bool OCGGANKDEKO;

	private bool ELFLMBIIDHM;

	private float EHBIAKFGLGB;

	[CompilerGenerated]
	private readonly TextMeshProUGUI LKOHEBNEGIM__BackingField;

	[CompilerGenerated]
	private readonly TextMeshProNovelText PBNNJAPAGDB__BackingField;

	[CompilerGenerated]
	private readonly UguiTextFadeTMP GJCJMHPBCHL__BackingField;

	internal TextMeshProUGUI MDLMLFGBILC
	{
		[CompilerGenerated]
		get
		{
			return LKOHEBNEGIM__BackingField;
		}
	}

	internal TextMeshProNovelText DOJCGBBIEPH
	{
		[CompilerGenerated]
		get
		{
			return PBNNJAPAGDB__BackingField;
		}
	}

	internal UguiTextFadeTMP EJBDHNIMHNG
	{
		[CompilerGenerated]
		get
		{
			return GJCJMHPBCHL__BackingField;
		}
	}

	internal bool GHBBPPICJHA => JKGCGJEILDL.activeSelf;

	internal bool GLCBHDHMPPN()
	{
		if (!GHBBPPICJHA)
		{
			return false;
		}
		if (ELFLMBIIDHM)
		{
			return true;
		}
		EJBDHNIMHNG.FANBMNGPLKC = true;
		ELFLMBIIDHM = true;
		EHBIAKFGLGB = 0f;
		IOLNINABNNA.ResetTrigger(UIFadeOutHelper.FadeIn);
		IOLNINABNNA.SetTrigger(UIFadeOutHelper.FadeOut);
		return true;
	}

	internal bool HIJJLECJEHJ(float PHLIBECGKMO)
	{
		if (!ELFLMBIIDHM)
		{
			return true;
		}
		EHBIAKFGLGB += Mathf.Max(0f, PHLIBECGKMO);
		if (JKGCGJEILDL.activeInHierarchy && EHBIAKFGLGB < 1f / 3f)
		{
			return false;
		}
		GGMBBFPLMHH();
		return true;
	}

	internal void FKBEHNIDJED()
	{
		if (JKGCGJEILDL != null)
		{
			DarKovAVGDebugOverlay.NPNALBMDEMA(JKGCGJEILDL);
		}
	}

	internal void FJCKNDEFDKB()
	{
		if (!GHBBPPICJHA || ELFLMBIIDHM)
		{
			ELFLMBIIDHM = false;
			JKGCGJEILDL.SetActive(value: true);
			JKGCGJEILDL.GetComponent<UISortingOrderController>()?.GNFDKJFLNKC(ABGIDPCIHHI: true);
			EJBDHNIMHNG.FANBMNGPLKC = false;
			IOLNINABNNA.ResetTrigger(UIFadeOutHelper.FadeOut);
			IOLNINABNNA.SetTrigger(UIFadeOutHelper.FadeIn);
		}
	}

	internal void LMKNPKMIFCF(bool ABNNCEIBMHB)
	{
		if (AKKKIKBCEPH != ABNNCEIBMHB)
		{
			if (ABNNCEIBMHB)
			{
				PEGEOPPGGEM = PCHNHBFPLEG.alpha;
				KCEDIBNFPBG = PCHNHBFPLEG.blocksRaycasts;
				OCGGANKDEKO = PCHNHBFPLEG.interactable;
				PCHNHBFPLEG.alpha = 0f;
				PCHNHBFPLEG.blocksRaycasts = false;
				PCHNHBFPLEG.interactable = false;
			}
			else
			{
				PCHNHBFPLEG.alpha = PEGEOPPGGEM;
				PCHNHBFPLEG.blocksRaycasts = KCEDIBNFPBG;
				PCHNHBFPLEG.interactable = OCGGANKDEKO;
			}
			AKKKIKBCEPH = ABNNCEIBMHB;
		}
	}

	internal void GGMBBFPLMHH()
	{
		LMKNPKMIFCF(ABNNCEIBMHB: false);
		ELFLMBIIDHM = false;
		EHBIAKFGLGB = 0f;
		EJBDHNIMHNG.HBBBCLOIDPP();
		EJBDHNIMHNG.FANBMNGPLKC = false;
		DOJCGBBIEPH.Clear();
		MDLMLFGBILC.text = string.Empty;
		HJKHFGONFPN.StopMovement();
		HJKHFGONFPN.EnableDrag = true;
		HJKHFGONFPN.verticalNormalizedPosition = 1f;
		IOLNINABNNA.ResetTrigger(UIFadeOutHelper.FadeIn);
		IOLNINABNNA.ResetTrigger(UIFadeOutHelper.FadeOut);
		JKGCGJEILDL.SetActive(value: false);
	}

	internal static AOFGOJNFGOH CPHAJOBJLKL(Transform NMMILDIJDLE, Action<PointerEventData> HKFCBABODJJ, Camera CHDILGJOOFN, int PGOMLGCDJBA, bool BJOMCKIBMOB)
	{
		GameObject gameObject = new GameObject("DarKovAVGBlackScreenStaging", typeof(RectTransform));
		gameObject.SetActive(value: false);
		GameObject gameObject2 = null;
		try
		{
			gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/AVG3D/AVG3DBlackText.prefab", gameObject.transform);
			if (gameObject2 == null)
			{
				throw new InvalidOperationException("黑屏出字 UI 加载失败 path=Assets/_UI/AVG3D/AVG3DBlackText.prefab");
			}
			DarKovAVGDebugOverlay.CKKGNLJGGJD(gameObject2);
			gameObject2.SetActive(value: false);
			gameObject2.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
			gameObject2.SetActive(value: true);
			return new AOFGOJNFGOH(gameObject2, HKFCBABODJJ, CHDILGJOOFN, PGOMLGCDJBA, BJOMCKIBMOB);
		}
		catch
		{
			DarKovAVGDebugOverlay.NPNALBMDEMA(gameObject2);
			throw;
		}
		finally
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
			}
		}
	}

	private AOFGOJNFGOH(GameObject IIHMKDNGOAA, Action<PointerEventData> HKFCBABODJJ, Camera CHDILGJOOFN, int PGOMLGCDJBA, bool BJOMCKIBMOB)
	{
		JKGCGJEILDL = IIHMKDNGOAA;
		LKOHEBNEGIM__BackingField = IIHMKDNGOAA.GetComponentInChildren<TextMeshProUGUI>(includeInactive: true);
		HJKHFGONFPN = IIHMKDNGOAA.GetComponentInChildren<ScrollRectWithDragFlag>(includeInactive: true);
		IOLNINABNNA = IIHMKDNGOAA.GetComponent<Animator>();
		if (MDLMLFGBILC == null || HJKHFGONFPN == null || HJKHFGONFPN.content == null || HJKHFGONFPN.viewport == null || IOLNINABNNA == null)
		{
			throw new InvalidOperationException("黑屏出字 UI 节点不完整 path=Assets/_UI/AVG3D/AVG3DBlackText.prefab");
		}
		GJCJMHPBCHL__BackingField = MDLMLFGBILC.gameObject.AddComponent<UguiTextFadeTMP>();
		PBNNJAPAGDB__BackingField = MDLMLFGBILC.gameObject.AddComponent<TextMeshProNovelText>();
		EJBDHNIMHNG.JOEICHINGLP(HJKHFGONFPN, HJKHFGONFPN.GetComponent<CanvasGroup>());
		IIHMKDNGOAA.AddComponent<DarKovAVGBlackScreenPointerHandler>().GIGLNEJKIJI = HKFCBABODJJ;
		HJKHFGONFPN.viewport.gameObject.AddComponent<DarKovAVGBlackScreenPointerHandler>().GIGLNEJKIJI = HKFCBABODJJ;
		IOLNINABNNA.updateMode = AnimatorUpdateMode.UnscaledTime;
		PCHNHBFPLEG = IIHMKDNGOAA.GetComponent<CanvasGroup>();
		if (PCHNHBFPLEG == null)
		{
			PCHNHBFPLEG = IIHMKDNGOAA.AddComponent<CanvasGroup>();
		}
		RectTransform rectTransform = (RectTransform)IIHMKDNGOAA.transform;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = (rectTransform.offsetMax = Vector2.zero);
		rectTransform.localScale = Vector3.one;
		rectTransform.localRotation = Quaternion.identity;
		rectTransform.SetAsFirstSibling();
		Transform[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = IIHMKDNGOAA.transform.parent.gameObject.layer;
		}
		DarKovAVGDebugOverlay.BCPNPINKPAA(IIHMKDNGOAA, CHDILGJOOFN, PGOMLGCDJBA, BJOMCKIBMOB);
		GGMBBFPLMHH();
	}
}
