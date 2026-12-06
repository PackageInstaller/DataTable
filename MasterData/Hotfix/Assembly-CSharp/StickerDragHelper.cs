using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StickerDragHelper : DragHelper, IPointerDownHandler, IEventSystemHandler
{
	public DCHNFNJEBDN onMousePointerDown;

	public DCHNFNJEBDN onMouseClick;

	private ScrollRect MGNMELGJAHL;

	private RectTransform DCJHENFIIGK;

	[CompilerGenerated]
	private bool JJBKAHCFOBD__BackingField;

	private bool EKPLKIGMJEJ;

	private bool OJLPIFONBHB;

	public bool JCAKONIBKAK
	{
		[CompilerGenerated]
		get
		{
			return JJBKAHCFOBD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JJBKAHCFOBD__BackingField = value;
		}
	}

	public override void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		EKPLKIGMJEJ = false;
		if (OJLPIFONBHB)
		{
			MGNMELGJAHL.OnEndDrag(IKDKPBFGCLO);
			OJLPIFONBHB = false;
		}
		else if (MGNMELGJAHL != null && JCAKONIBKAK)
		{
			if (BJBMEFFBNBH(IKDKPBFGCLO))
			{
				base.OnEndDrag(IKDKPBFGCLO);
				return;
			}
			CJFFHFJDNJJ();
			IAILPILPLIJ = false;
		}
		else
		{
			base.OnEndDrag(IKDKPBFGCLO);
		}
	}

	private bool BJBMEFFBNBH(PointerEventData IKDKPBFGCLO)
	{
		if (DCJHENFIIGK == null)
		{
			return false;
		}
		RectTransformUtility.ScreenPointToLocalPointInRectangle(DCJHENFIIGK, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out var localPoint);
		Rect rect = DCJHENFIIGK.rect;
		Vector2 pivot = DCJHENFIIGK.pivot;
		Vector2 vector = new Vector2((0f - pivot.x) * rect.width, (0f - pivot.y) * rect.height);
		Vector2 vector2 = new Vector2((1f - pivot.x) * rect.width, (1f - pivot.y) * rect.height);
		if (!(localPoint.x < vector.x) && !(localPoint.x > vector2.x) && !(localPoint.y < vector.y))
		{
			return localPoint.y > vector2.y;
		}
		return true;
	}

	public override void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		EKPLKIGMJEJ = true;
		if (OJLPIFONBHB)
		{
			MGNMELGJAHL.OnDrag(IKDKPBFGCLO);
		}
		else if (MGNMELGJAHL != null && JCAKONIBKAK)
		{
			if (BJBMEFFBNBH(IKDKPBFGCLO))
			{
				base.OnDrag(IKDKPBFGCLO);
			}
		}
		else
		{
			base.OnDrag(IKDKPBFGCLO);
		}
	}

	protected override void Start()
	{
		base.Start();
		MGNMELGJAHL = GetComponentInParent<ScrollRect>();
		if (MGNMELGJAHL != null)
		{
			DCJHENFIIGK = MGNMELGJAHL.transform as RectTransform;
		}
	}

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerClick(IKDKPBFGCLO);
		if (!EKPLKIGMJEJ && onMouseClick != null)
		{
			onMouseClick?.Invoke(IKDKPBFGCLO, IKDKPBFGCLO.position);
		}
	}

	public new static StickerDragHelper GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		StickerDragHelper stickerDragHelper = PJIBLJBPEAO.GetComponent<StickerDragHelper>();
		if (stickerDragHelper == null)
		{
			stickerDragHelper = PJIBLJBPEAO.AddComponent<StickerDragHelper>();
		}
		return stickerDragHelper;
	}

	public void OnPointerDown(PointerEventData IKDKPBFGCLO)
	{
		onMousePointerDown?.Invoke(IKDKPBFGCLO, IKDKPBFGCLO.position);
	}

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		OJLPIFONBHB = JCAKONIBKAK && MGNMELGJAHL != null && IKDKPBFGCLO.delta.y <= Mathf.Abs(IKDKPBFGCLO.delta.x);
		if (OJLPIFONBHB)
		{
			CJFFHFJDNJJ();
			MGNMELGJAHL.OnBeginDrag(IKDKPBFGCLO);
		}
		else
		{
			base.OnBeginDrag(IKDKPBFGCLO);
		}
	}
}
