using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace GF.DarKov.AVG;

[AddComponentMenu("新暗区AVG/预览控制器")]
public sealed class DarKovAVGPreviewController : MonoBehaviour
{
	private const float EAKLPJIDJKI = 1920f;

	private const float PEAGPDALPHM = 1080f;

	[SerializeField]
	private string _plotId = "T00101";

	[SerializeField]
	private bool _playByPlotTable;

	[SerializeField]
	private uint _avgId = 100101u;

	[SerializeField]
	private bool _autoPlayOnStart = true;

	[SerializeField]
	private Texture _background;

	[SerializeField]
	private Color _backgroundColor = new Color(0.1f, 0.11f, 0.12f, 1f);

	[SerializeField]
	[Range(0f, 1f)]
	private int _commanderGender;

	[Range(0f, 2f)]
	[SerializeField]
	private int _voiceLanguage = 1;

	[SerializeField]
	private DMKMMCGGAKC _textLanguage;

	private FPMDKMGFNJP PJJNOGMNMOP;

	private Camera LBNDDBFPMOE;

	private RawImage MLKDCDILCNJ;

	private AspectRatioFitter JOOFAOJMNAA;

	private bool LOPIAIPFIMD;

	private bool? OMMAOLPJAJE;

	public string PGOIBKFGLIA => _plotId;

	public bool FHOJGECAEMM => _playByPlotTable;

	public uint DMHCKOJOPNN => _avgId;

	public void PADJHECFOCO()
	{
		PEOBFLFJBMD();
		if (!LICLEKAMOIL(out var PGJKIKKCAPJ))
		{
			Debug.LogError("[新暗区AVG] 播放失败：" + PGJKIKKCAPJ);
		}
		else
		{
			IAFHPJLODNP();
		}
	}

	public void MCHDLFOLIFB()
	{
		IFEILMLFNEN();
		PJJNOGMNMOP.MCHDLFOLIFB();
	}

	public void PEOBFLFJBMD()
	{
		_plotId = (string.IsNullOrWhiteSpace(_plotId) ? "T00101" : _plotId.Trim());
		_commanderGender = Mathf.Clamp(_commanderGender, 0, 1);
		_voiceLanguage = Mathf.Clamp(_voiceLanguage, 0, 2);
		JFBHLHMMKNP();
		NOBAGEHAKEC();
		IFEILMLFNEN();
		PJJNOGMNMOP.NOMCJFLBEOE(DOPNDNCHIAB: true);
		PJJNOGMNMOP.JAEPLMBLFGM(_textLanguage);
	}

	private void BMMPBACLAKE()
	{
		if (!(LBNDDBFPMOE != null))
		{
			GameObject gameObject = new GameObject("预览相机");
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			LBNDDBFPMOE = gameObject.AddComponent<Camera>();
			LBNDDBFPMOE.clearFlags = CameraClearFlags.Color;
			LBNDDBFPMOE.backgroundColor = _backgroundColor;
			int num = LayerMask.NameToLayer("UI");
			LBNDDBFPMOE.cullingMask = ((num < 0) ? 1 : (1 << num));
			LBNDDBFPMOE.depth = -1000f;
			LBNDDBFPMOE.orthographic = true;
			LBNDDBFPMOE.allowHDR = false;
			LBNDDBFPMOE.enabled = true;
			UniversalAdditionalCameraData universalAdditionalCameraData = gameObject.AddComponent<UniversalAdditionalCameraData>();
			universalAdditionalCameraData.renderType = CameraRenderType.CustomUILinear;
			universalAdditionalCameraData.SetRenderer(1);
			universalAdditionalCameraData.needAlpha = false;
			universalAdditionalCameraData.requiresColorTexture = false;
			universalAdditionalCameraData.requiresDepthTexture = false;
		}
	}

	private void NOBAGEHAKEC()
	{
		if (LBNDDBFPMOE != null)
		{
			LBNDDBFPMOE.backgroundColor = _backgroundColor;
		}
		if (!(MLKDCDILCNJ == null))
		{
			RectTransform rectTransform = MLKDCDILCNJ.rectTransform;
			MLKDCDILCNJ.texture = _background;
			MLKDCDILCNJ.color = ((_background != null) ? Color.white : _backgroundColor);
			if (_background != null && _background.width > 0 && _background.height > 0)
			{
				rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
				rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
				rectTransform.pivot = new Vector2(0.5f, 0.5f);
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.sizeDelta = Vector2.zero;
				JOOFAOJMNAA.enabled = true;
				JOOFAOJMNAA.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
				JOOFAOJMNAA.aspectRatio = (float)_background.width / (float)_background.height;
			}
			else
			{
				JOOFAOJMNAA.enabled = false;
				rectTransform.anchorMin = Vector2.zero;
				rectTransform.anchorMax = Vector2.one;
				rectTransform.offsetMin = Vector2.zero;
				rectTransform.offsetMax = Vector2.zero;
			}
		}
	}

	private void Update()
	{
		PJJNOGMNMOP?.ANFGKNDPANM(Time.unscaledDeltaTime);
		bool flag = LBKIEKEGODH.KAKGOBDGHCI();
		if (!OMMAOLPJAJE.HasValue || OMMAOLPJAJE.Value != flag)
		{
			OMMAOLPJAJE = flag;
			PJJNOGMNMOP?.MBAFICKMGFI(flag);
		}
	}

	public LNBFEPOACDO DELCFLDNKDM()
	{
		IFEILMLFNEN();
		return PJJNOGMNMOP.HFIIKLOKECD();
	}

	public bool LICLEKAMOIL(out string PGJKIKKCAPJ)
	{
		if (_playByPlotTable && _avgId == 0)
		{
			PGJKIKKCAPJ = "通过 Plot 表播放时，AVG ID 不能为 0";
			return false;
		}
		if (!_playByPlotTable && string.IsNullOrWhiteSpace(_plotId))
		{
			PGJKIKKCAPJ = "通过剧情 ID 播放时，剧情 ID 不能为空";
			return false;
		}
		PGJKIKKCAPJ = string.Empty;
		return true;
	}

	private void JFBHLHMMKNP()
	{
		Singleton<AccountNetCmdHandler>.Instance.EOIJJFDJMBA(Mathf.Clamp(_commanderGender, 0, 1));
		Singleton<AccountNetCmdHandler>.Instance.FMGODIJHCAL = Mathf.Clamp(_voiceLanguage, 0, 2);
	}

	private void IFEILMLFNEN()
	{
		if (PJJNOGMNMOP == null)
		{
			LOPIAIPFIMD = false;
			PJJNOGMNMOP = new FPMDKMGFNJP();
			PJJNOGMNMOP.LPGHBBNLIFA();
			PJJNOGMNMOP.KGENPKENDLN(DOPNDNCHIAB: true);
			PJJNOGMNMOP.NOMCJFLBEOE(DOPNDNCHIAB: true);
			PJJNOGMNMOP.JAEPLMBLFGM(_textLanguage);
		}
	}

	public void OFCHJEBIIKP()
	{
		PJJNOGMNMOP?.OFCHJEBIIKP();
	}

	public void IMCEAAIMCFL()
	{
		IFEILMLFNEN();
		PJJNOGMNMOP.IMCEAAIMCFL();
	}

	private void IAFHPJLODNP(string FGLFAKPDCAB = null)
	{
		if (_playByPlotTable)
		{
			if (string.IsNullOrWhiteSpace(FGLFAKPDCAB))
			{
				PJJNOGMNMOP.PADJHECFOCO(_avgId);
			}
			else
			{
				PJJNOGMNMOP.LGGPPNAFBJP(_avgId, FGLFAKPDCAB);
			}
		}
		else if (string.IsNullOrWhiteSpace(FGLFAKPDCAB))
		{
			PJJNOGMNMOP.PADJHECFOCO(_plotId);
		}
		else
		{
			PJJNOGMNMOP.LGGPPNAFBJP(_plotId, FGLFAKPDCAB);
		}
	}

	public void BPAHCIDMDLH()
	{
		IFEILMLFNEN();
		PJJNOGMNMOP.GFOCEMKJFPK(LFPOKKAEMHH: true);
	}

	public void IOINMGKJOFF(int JFDBEBMJNEE)
	{
		IFEILMLFNEN();
		PJJNOGMNMOP.IOINMGKJOFF(JFDBEBMJNEE);
	}

	private void ONLJMLCFPMP()
	{
		if (!LOPIAIPFIMD)
		{
			LOPIAIPFIMD = true;
			PJJNOGMNMOP?.GCOIBHGFMOC();
			PJJNOGMNMOP = null;
		}
	}

	private void Start()
	{
		if (_autoPlayOnStart)
		{
			PADJHECFOCO();
		}
	}

	private void COPHJIDHNFM()
	{
		if (!(MLKDCDILCNJ != null))
		{
			GameObject gameObject = new GameObject("预览背景画布", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			int num = LayerMask.NameToLayer("UI");
			if (num < 0)
			{
				num = 0;
			}
			gameObject.layer = num;
			Canvas component = gameObject.GetComponent<Canvas>();
			component.renderMode = RenderMode.ScreenSpaceCamera;
			component.worldCamera = LBNDDBFPMOE;
			component.planeDistance = 1f;
			component.sortingOrder = 0;
			CanvasScaler component2 = gameObject.GetComponent<CanvasScaler>();
			component2.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			component2.referenceResolution = new Vector2(1920f, 1080f);
			component2.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
			component2.matchWidthOrHeight = 1f;
			GameObject gameObject2 = new GameObject("预览背景", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage), typeof(AspectRatioFitter));
			gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
			gameObject2.layer = num;
			MLKDCDILCNJ = gameObject2.GetComponent<RawImage>();
			MLKDCDILCNJ.raycastTarget = false;
			JOOFAOJMNAA = gameObject2.GetComponent<AspectRatioFitter>();
			NOBAGEHAKEC();
		}
	}

	private void Awake()
	{
		BMMPBACLAKE();
		COPHJIDHNFM();
		IFEILMLFNEN();
	}

	private void OnDestroy()
	{
		ONLJMLCFPMP();
	}

	public void OKHHPCNMIAC()
	{
		PEOBFLFJBMD();
		if (!LICLEKAMOIL(out var PGJKIKKCAPJ))
		{
			Debug.LogError("[新暗区AVG] 重新加载失败：" + PGJKIKKCAPJ);
			return;
		}
		PJJNOGMNMOP.FMPODOCCAND();
		IAFHPJLODNP();
	}

	public void LJPNLNDIJEM()
	{
		IFEILMLFNEN();
		PJJNOGMNMOP.GFOCEMKJFPK(LFPOKKAEMHH: false);
	}

	public void OKKCCPOEPCF(string BHOGADKFOCF, bool PEIFGDLLKPB, uint KANBFHACCCK, Texture GMMOMGEMNBG, int EBBPKPIGDNF = 0, int JMEIJPMFFPG = 1, DMKMMCGGAKC AEIHOGJLBCA = DMKMMCGGAKC.CN)
	{
		_plotId = (string.IsNullOrWhiteSpace(BHOGADKFOCF) ? "T00101" : BHOGADKFOCF.Trim());
		_playByPlotTable = PEIFGDLLKPB;
		_avgId = KANBFHACCCK;
		_background = GMMOMGEMNBG;
		_commanderGender = Mathf.Clamp(EBBPKPIGDNF, 0, 1);
		_voiceLanguage = Mathf.Clamp(JMEIJPMFFPG, 0, 2);
		_textLanguage = AEIHOGJLBCA;
		PEOBFLFJBMD();
	}

	public void IBFKJAFJLEN()
	{
		IFEILMLFNEN();
		PJJNOGMNMOP.DEOLKPJOOIJ(CFIGJCCHPIM.BossEncounter);
	}
}
