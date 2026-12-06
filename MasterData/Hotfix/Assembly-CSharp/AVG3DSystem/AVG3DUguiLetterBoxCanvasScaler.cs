using LogEngine;
using UnityEngine;
using UnityEngine.UI;

namespace AVG3DSystem;

[ExecuteInEditMode]
[RequireComponent(typeof(Canvas))]
public class AVG3DUguiLetterBoxCanvasScaler : MonoBehaviour, ILayoutController
{
	[SerializeField]
	private bool checkTransformChanged = true;

	private RectTransform OOPIHJKBPEK;

	protected DrivenRectTransformTracker GJIDCODKJDI;

	private Canvas JAOOCHFJHGJ;

	private AVG3DLetterBoxCamera JCAAGLGMEFP;

	private CanvasScaler JOJBPNNBIAC;

	public bool IGFBGAGGKNB
	{
		get
		{
			return checkTransformChanged;
		}
		set
		{
			checkTransformChanged = value;
		}
	}

	public RectTransform HEBBAPGFALO
	{
		get
		{
			if (OOPIHJKBPEK == null)
			{
				OOPIHJKBPEK = GetComponent<RectTransform>();
			}
			return OOPIHJKBPEK;
		}
	}

	public Canvas ANHADEMGJGE
	{
		get
		{
			if (JAOOCHFJHGJ == null)
			{
				JAOOCHFJHGJ = GetComponent<Canvas>();
			}
			return JAOOCHFJHGJ;
		}
	}

	public AVG3DLetterBoxCamera DMOEDEDAFGH
	{
		get
		{
			if (JCAAGLGMEFP == null)
			{
				if (ANHADEMGJGE.worldCamera == null)
				{
					if (!BILAEHLJODM())
					{
						LoggerHelper.Error("AVG3D Canvas worldCamera is null");
					}
				}
				else
				{
					JCAAGLGMEFP = ANHADEMGJGE.worldCamera.GetComponent<AVG3DLetterBoxCamera>();
				}
			}
			return JCAAGLGMEFP;
		}
	}

	public CanvasScaler BDJOCMCOPAF
	{
		get
		{
			if (JOJBPNNBIAC == null)
			{
				JOJBPNNBIAC = gameObject.GetComponent<CanvasScaler>();
			}
			return JOJBPNNBIAC;
		}
	}

	public void SetLayoutVertical()
	{
	}

	protected void Update()
	{
		Vector2 vector = DMOEDEDAFGH.BHNCPMJOAIF;
		if (!Mathf.Approximately(vector.x, HEBBAPGFALO.sizeDelta.x) || !Mathf.Approximately(vector.y, HEBBAPGFALO.sizeDelta.y))
		{
			EFNKABBDJLN();
			return;
		}
		float a = 1f / (float)DMOEDEDAFGH.GAAHJCMGJID;
		if (!Mathf.Approximately(a, HEBBAPGFALO.localScale.x) || !Mathf.Approximately(a, HEBBAPGFALO.localScale.y) || !Mathf.Approximately(a, HEBBAPGFALO.localScale.z))
		{
			EFNKABBDJLN();
		}
	}

	protected void EFNKABBDJLN()
	{
		if (gameObject.activeInHierarchy)
		{
			LayoutRebuilder.MarkLayoutForRebuild(HEBBAPGFALO);
		}
	}

	protected virtual void OnEnable()
	{
		EFNKABBDJLN();
	}

	public void SetLayoutHorizontal()
	{
		GJIDCODKJDI.Clear();
		if (ANHADEMGJGE.renderMode != RenderMode.WorldSpace)
		{
			if (!BILAEHLJODM())
			{
				LoggerHelper.Error("AVG3D LetterBoxCanvas is not RenderMode.World");
			}
			return;
		}
		if (DMOEDEDAFGH == null)
		{
			if (!BILAEHLJODM())
			{
				LoggerHelper.Error("AVG3D LetterBoxCamera is null");
			}
			return;
		}
		GJIDCODKJDI.Add(this, HEBBAPGFALO, DrivenTransformProperties.Anchors | DrivenTransformProperties.Scale | DrivenTransformProperties.SizeDelta);
		RectTransform rectTransform = HEBBAPGFALO;
		Vector2 anchorMin = (HEBBAPGFALO.anchorMax = new Vector2(0.5f, 0.5f));
		rectTransform.anchorMin = anchorMin;
		HEBBAPGFALO.sizeDelta = DMOEDEDAFGH.BHNCPMJOAIF;
		float num = 1f / (float)DMOEDEDAFGH.GAAHJCMGJID;
		HEBBAPGFALO.localScale = Vector3.one * num;
	}

	private bool BILAEHLJODM()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void OnDisable()
	{
		GJIDCODKJDI.Clear();
	}

	private void Start()
	{
		FKCGFDBJFPL();
	}

	private void FKCGFDBJFPL()
	{
		if (BDJOCMCOPAF != null)
		{
			BDJOCMCOPAF.dynamicPixelsPerUnit = (float)Screen.width * (float)Screen.height / (float)DMOEDEDAFGH.EIDIBPDDAPG / (float)DMOEDEDAFGH.HBGMFPIEBEO;
		}
	}
}
