using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Utage;

[AddComponentMenu("Utage/TemplateUI/UtageUguiCgGalleryViewer")]
public class UtageUguiCgGalleryViewer : UguiView, IPointerClickHandler, IEventSystemHandler, IDragHandler, IPointerDownHandler
{
	public UtageUguiGallery gallery;

	public AdvUguiLoadGraphicFile texture;

	[SerializeField]
	private AdvEngine engine;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private bool applyPosition;

	protected Vector3 HNBDPDNLLNB;

	protected bool BMODGDLMJBH;

	protected bool NHFLLLPAMCB;

	protected AdvCgGalleryData DMLAAAJAFLL;

	protected int AFAIAHOHDHJ;

	public AdvEngine AFCNKFAELJK => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public virtual ScrollRect JCDPLPCPPDA
	{
		get
		{
			if (scrollRect == null)
			{
				scrollRect = GetComponent<ScrollRect>();
				if (scrollRect == null)
				{
					scrollRect = gameObject.AddComponent<ScrollRect>();
					scrollRect.movementType = ScrollRect.MovementType.Clamped;
				}
				if (scrollRect.content == null)
				{
					scrollRect.content = texture.transform as RectTransform;
				}
			}
			return scrollRect;
		}
	}

	protected virtual void FOPHJHIIGNB()
	{
		NHFLLLPAMCB = false;
		BMODGDLMJBH = false;
		JCDPLPCPPDA.enabled = false;
		JCDPLPCPPDA.content.localPosition = HNBDPDNLLNB;
		AdvTextureSettingData dataOpened = DMLAAAJAFLL.GetDataOpened(AFAIAHOHDHJ);
		texture.LoadFile(AFCNKFAELJK.DataManager.SettingDataManager.TextureSetting.LabelToGraphic(dataOpened.Key).Main);
	}

	protected virtual void MBAAKFBMNON()
	{
		NHFLLLPAMCB = true;
		BMODGDLMJBH = false;
		JCDPLPCPPDA.enabled = true;
		if (applyPosition)
		{
			AdvGraphicInfo main = DMLAAAJAFLL.GetDataOpened(AFAIAHOHDHJ).Graphic.Main;
			texture.transform.localPosition = main.Position;
		}
	}

	public virtual void Open(AdvCgGalleryData DMLAAAJAFLL)
	{
		gallery.KCMBLJEFCKF();
		Open();
		this.DMLAAAJAFLL = DMLAAAJAFLL;
		AFAIAHOHDHJ = 0;
		HNBDPDNLLNB = JCDPLPCPPDA.content.localPosition;
		FOPHJHIIGNB();
	}

	public UtageUguiCgGalleryViewer()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (float)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void Update()
	{
		if (InputUtil.IsMouseRightButtonDown())
		{
			Back();
		}
	}

	public virtual void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		BMODGDLMJBH = false;
	}

	public virtual void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		if (NHFLLLPAMCB)
		{
			BMODGDLMJBH = true;
		}
	}

	public virtual void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (BMODGDLMJBH)
		{
			AFAIAHOHDHJ++;
			if (AFAIAHOHDHJ >= DMLAAAJAFLL.NumOpen)
			{
				Back();
			}
			else
			{
				FOPHJHIIGNB();
			}
		}
	}

	protected virtual void FALCDMCOLAO()
	{
		JCDPLPCPPDA.content.localPosition = HNBDPDNLLNB;
		texture.ClearFile();
		gallery.LPOCJENGHDH();
	}

	protected virtual void Awake()
	{
		texture.OnLoadEnd.AddListener(MBAAKFBMNON);
	}
}
