using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class RuntimeCharacterTimelineTestUIManager : MonoBehaviour
{
	private class KCDHDFCONHC
	{
		public GameObject AMGEEMKONGM;

		public CanvasGroup BJHCINKIEBB;

		public Action BCCJGGAOEBJ;

		public KCDHDFCONHC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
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

	[CompilerGenerated]
	private static RuntimeCharacterTimelineTestUIManager DHBKPJJECND__BackingField;

	private static readonly Vector2 HAEDIMDFACM = new Vector2(1920f, 1080f);

	public bool DontDestroy;

	[CompilerGenerated]
	private Camera LEJHAHOILDB__BackingField;

	[CompilerGenerated]
	private RectTransform EIJPCJIILFC__BackingField;

	[CompilerGenerated]
	private RectTransform IFEDMFKHKFP__BackingField;

	private Canvas NCJNIAKGDKG;

	private RectTransform OAHAKKLDOJJ;

	private Transform DNCPDCJEAIG;

	private INMFMEFPLDH MLIOIJHJALP;

	private const int DFJGABECELP = 30000;

	private const int DDAGNAEJNAN = 30010;

	private const float PCMDNLJBLLB = 780f;

	private const float MIGENMEFHBH = 700f;

	private readonly List<KCDHDFCONHC> MFHMNFHDGNG = new List<KCDHDFCONHC>();

	private readonly List<RaycastResult> BLPLCHDGCKA = new List<RaycastResult>();

	private PointerEventData IKJNGDCKFJJ;

	public static RuntimeCharacterTimelineTestUIManager IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public Camera MGMHNNGBGMA
	{
		[CompilerGenerated]
		get
		{
			return LEJHAHOILDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LEJHAHOILDB__BackingField = value;
		}
	}

	public RectTransform MEEDMDMIPFM
	{
		[CompilerGenerated]
		get
		{
			return EIJPCJIILFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EIJPCJIILFC__BackingField = value;
		}
	}

	public RectTransform PGIHJCOCDNN
	{
		[CompilerGenerated]
		get
		{
			return IFEDMFKHKFP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IFEDMFKHKFP__BackingField = value;
		}
	}

	public bool CMAKIJAEHBE
	{
		get
		{
			GameObject gameObject = ((EventSystem.current != null) ? EventSystem.current.currentSelectedGameObject : null);
			if (gameObject != null)
			{
				return gameObject.GetComponent<TMP_InputField>() != null;
			}
			return false;
		}
	}

	private void KGNMELNLGEC()
	{
		for (int i = 0; i < MFHMNFHDGNG.Count; i++)
		{
			if (!(MFHMNFHDGNG.get_Item(i).BJHCINKIEBB == null))
			{
				bool flag = i == MFHMNFHDGNG.Count - 1;
				MFHMNFHDGNG.get_Item(i).BJHCINKIEBB.interactable = flag;
				MFHMNFHDGNG.get_Item(i).BJHCINKIEBB.blocksRaycasts = flag;
			}
		}
	}

	private void OnDestroy()
	{
		ABLHLILHKPO.GCOIBHGFMOC();
		if (IMEHFOJFKKB == this)
		{
			IMEHFOJFKKB = null;
		}
	}

	public void NKNEIOMHCII(INMFMEFPLDH IDENAHGMCBD, Transform AGFOOEIJDHF = null)
	{
		DNCPDCJEAIG = ((AGFOOEIJDHF != null) ? AGFOOEIJDHF : transform);
		TimelineCatalog.HCNACLAIJAB();
		DCDFLJKIOAO();
		DONCPIMLFMA();
		PDJLGIGFFPG();
		if (IDENAHGMCBD != null)
		{
			MHHOGMPLMFE(IDENAHGMCBD);
		}
	}

	private void PDJLGIGFFPG()
	{
		GameObject gameObject = new GameObject("ModalLayer", typeof(RectTransform));
		gameObject.layer = MEEDMDMIPFM.gameObject.layer;
		OAHAKKLDOJJ = (RectTransform)gameObject.transform;
		OAHAKKLDOJJ.SetParent(NCJNIAKGDKG.transform, worldPositionStays: false);
		OAHAKKLDOJJ.anchorMin = Vector2.zero;
		OAHAKKLDOJJ.anchorMax = Vector2.one;
		OAHAKKLDOJJ.offsetMin = Vector2.zero;
		OAHAKKLDOJJ.offsetMax = Vector2.zero;
	}

	public void NFEPNFKPKKJ()
	{
		int num = MFHMNFHDGNG.Count - 1;
		if (num >= 0)
		{
			KCDHDFCONHC kCDHDFCONHC = MFHMNFHDGNG.get_Item(num);
			MFHMNFHDGNG.RemoveAt(num);
			if (kCDHDFCONHC.AMGEEMKONGM != null)
			{
				UnityEngine.Object.Destroy(kCDHDFCONHC.AMGEEMKONGM);
			}
			kCDHDFCONHC.BCCJGGAOEBJ?.Invoke();
			KGNMELNLGEC();
			LoggerHelper.Info($"[TestSceneUI] modal- depth={num}");
		}
	}

	private static void LIAGKOPCCNM(Transform NMMILDIJDLE, int EMGPAPOMHNA)
	{
		if (!(EventSystem.current != null))
		{
			GameObject gameObject = new GameObject("[TestSceneUIEventSystem]", typeof(EventSystem), typeof(StandaloneInputModule));
			gameObject.layer = EMGPAPOMHNA;
			gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
			LoggerHelper.Info("[TestSceneUI] EventSystem.current 为空，自建了一个");
		}
	}

	public bool MIJIPBGMMOP(Vector2 HBNPAMGDNCB)
	{
		if (EventSystem.current == null || NCJNIAKGDKG == null)
		{
			return false;
		}
		if (IKJNGDCKFJJ == null)
		{
			IKJNGDCKFJJ = new PointerEventData(EventSystem.current);
		}
		IKJNGDCKFJJ.position = HBNPAMGDNCB;
		BLPLCHDGCKA.Clear();
		EventSystem.current.RaycastAll(IKJNGDCKFJJ, BLPLCHDGCKA);
		for (int i = 0; i < BLPLCHDGCKA.Count; i++)
		{
			GameObject gameObject = BLPLCHDGCKA.get_Item(i).gameObject;
			if (gameObject != null && gameObject.transform.IsChildOf(NCJNIAKGDKG.transform))
			{
				return true;
			}
		}
		return false;
	}

	public void MHHOGMPLMFE(INMFMEFPLDH MPAEEPBKAFK)
	{
		if (!(MEEDMDMIPFM == null))
		{
			if (MPAEEPBKAFK != null)
			{
				MLIOIJHJALP = MPAEEPBKAFK;
			}
			for (int num = MEEDMDMIPFM.childCount - 1; num >= 0; num--)
			{
				GameObject gameObject = MEEDMDMIPFM.GetChild(num).gameObject;
				gameObject.transform.SetParent(null, worldPositionStays: false);
				UnityEngine.Object.Destroy(gameObject);
			}
			if (MLIOIJHJALP != null)
			{
				PDKKCMKOBFH pDKKCMKOBFH = new PDKKCMKOBFH(this, MEEDMDMIPFM, PKILOEAGIBG: false);
				MLIOIJHJALP.LCDPGLOIAGK(pDKKCMKOBFH);
				pDKKCMKOBFH.HCDNCNAOHCF();
			}
		}
	}

	private static Camera CHEOHJFGEMK(Transform NMMILDIJDLE, int EMGPAPOMHNA)
	{
		GameObject gameObject = new GameObject("[TestSceneUICamera]");
		gameObject.layer = EMGPAPOMHNA;
		gameObject.transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		Camera camera = gameObject.AddComponent<Camera>();
		camera.clearFlags = CameraClearFlags.Nothing;
		camera.fieldOfView = 31.5f;
		camera.nearClipPlane = 0.3f;
		camera.farClipPlane = 1000f;
		camera.depth = 100f;
		camera.cullingMask = 1 << EMGPAPOMHNA;
		camera.allowHDR = false;
		camera.allowMSAA = true;
		UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
		universalAdditionalCameraData.renderType = CameraRenderType.CustomUILinear;
		universalAdditionalCameraData.SetRenderer(1);
		universalAdditionalCameraData.needAlpha = false;
		universalAdditionalCameraData.requiresColorTexture = false;
		universalAdditionalCameraData.requiresDepthTexture = false;
		return camera;
	}

	private void Update()
	{
		if (MFHMNFHDGNG.Count > 0 && Input.GetKeyDown(KeyCode.Escape))
		{
			NFEPNFKPKKJ();
		}
	}

	public void FEIICBGIENJ(HDAEODGPAGK MPAEEPBKAFK, Action LBICNHFEIDA = null)
	{
		if (MPAEEPBKAFK == null)
		{
			return;
		}
		int count = MFHMNFHDGNG.Count;
		int layer = MEEDMDMIPFM.gameObject.layer;
		GameObject gameObject = new GameObject("Modal_" + MPAEEPBKAFK.GetType().Name, typeof(RectTransform));
		gameObject.layer = layer;
		RectTransform rectTransform = (RectTransform)gameObject.transform;
		rectTransform.SetParent(OAHAKKLDOJJ, worldPositionStays: false);
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		Canvas canvas = gameObject.AddComponent<Canvas>();
		canvas.overrideSorting = true;
		canvas.sortingOrder = 30010 + count;
		gameObject.AddComponent<GraphicRaycaster>();
		CanvasGroup bJHCINKIEBB = gameObject.AddComponent<CanvasGroup>();
		LEJFFFDIHEO lEJFFFDIHEO = new LEJFFFDIHEO("Mask", rectTransform, FOILLLMNMHF: true, BBPHIDJDMJC: false);
		lEJFFFDIHEO.CNKNDIFCNKF();
		lEJFFFDIHEO.PKOLECOIGEK(GFHFGNBNGKC.OFEIFPEDEIF, GFHFGNBNGKC.OFEIFPEDEIF, 0, 0);
		lEJFFFDIHEO.LFOBCGNGCPB(NFEPNFKPKKJ);
		RectTransform rectTransform2 = (RectTransform)new GameObject("Content", typeof(RectTransform))
		{
			layer = layer
		}.transform;
		rectTransform2.SetParent(rectTransform, worldPositionStays: false);
		Vector2 anchorMin = (rectTransform2.anchorMax = new Vector2(0.5f, 0.5f));
		rectTransform2.anchorMin = anchorMin;
		rectTransform2.pivot = new Vector2(0.5f, 0.5f);
		rectTransform2.anchoredPosition = Vector2.zero;
		rectTransform2.sizeDelta = new Vector2(780f, 700f);
		MFHMNFHDGNG.Add(new KCDHDFCONHC
		{
			AMGEEMKONGM = gameObject,
			BJHCINKIEBB = bJHCINKIEBB,
			BCCJGGAOEBJ = LBICNHFEIDA
		});
		KGNMELNLGEC();
		LoggerHelper.Info($"[TestSceneUI] modal+ {MPAEEPBKAFK.GetType().Name} depth={count}");
		try
		{
			PDKKCMKOBFH pDKKCMKOBFH = new PDKKCMKOBFH(this, rectTransform2, PKILOEAGIBG: true);
			MPAEEPBKAFK.LCDPGLOIAGK(pDKKCMKOBFH);
			pDKKCMKOBFH.HCDNCNAOHCF();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[TestSceneUI] {MPAEEPBKAFK.GetType().Name}.Build 失败：{arg}");
		}
	}

	private void Awake()
	{
		if (IMEHFOJFKKB != null && IMEHFOJFKKB != this)
		{
			UnityEngine.Object.Destroy(gameObject);
			return;
		}
		IMEHFOJFKKB = this;
		if (DontDestroy)
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	private void DCDFLJKIOAO()
	{
		int num = LayerMask.NameToLayer("UI");
		if (num < 0)
		{
			num = 5;
		}
		MGMHNNGBGMA = CHEOHJFGEMK(DNCPDCJEAIG, num);
		GameObject gameObject = new GameObject("[TestSceneUICanvas]", typeof(RectTransform));
		gameObject.layer = num;
		gameObject.transform.SetParent(DNCPDCJEAIG, worldPositionStays: false);
		NCJNIAKGDKG = gameObject.AddComponent<Canvas>();
		NCJNIAKGDKG.renderMode = RenderMode.ScreenSpaceCamera;
		NCJNIAKGDKG.worldCamera = MGMHNNGBGMA;
		NCJNIAKGDKG.planeDistance = 10f;
		NCJNIAKGDKG.sortingOrder = 30000;
		CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
		canvasScaler.referenceResolution = HAEDIMDFACM;
		canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
		canvasScaler.matchWidthOrHeight = 1f;
		gameObject.AddComponent<GraphicRaycaster>();
		GameObject gameObject2 = new GameObject("Root", typeof(RectTransform));
		gameObject2.layer = num;
		MEEDMDMIPFM = (RectTransform)gameObject2.transform;
		MEEDMDMIPFM.SetParent(gameObject.transform, worldPositionStays: false);
		MEEDMDMIPFM.anchorMin = Vector2.zero;
		MEEDMDMIPFM.anchorMax = Vector2.one;
		MEEDMDMIPFM.offsetMin = Vector2.zero;
		MEEDMDMIPFM.offsetMax = Vector2.zero;
		LIAGKOPCCNM(DNCPDCJEAIG, num);
		Canvas.ForceUpdateCanvases();
		MEEDMDMIPFM.ForceUpdateRectTransforms();
	}

	private void DONCPIMLFMA()
	{
		GameObject gameObject = new GameObject("TouchLayer", typeof(RectTransform));
		gameObject.layer = MEEDMDMIPFM.gameObject.layer;
		PGIHJCOCDNN = (RectTransform)gameObject.transform;
		PGIHJCOCDNN.SetParent(NCJNIAKGDKG.transform, worldPositionStays: false);
		PGIHJCOCDNN.anchorMin = Vector2.zero;
		PGIHJCOCDNN.anchorMax = Vector2.one;
		PGIHJCOCDNN.offsetMin = Vector2.zero;
		PGIHJCOCDNN.offsetMax = Vector2.zero;
	}

	public void CKKEDGJOEAF()
	{
		MHHOGMPLMFE(null);
	}
}
