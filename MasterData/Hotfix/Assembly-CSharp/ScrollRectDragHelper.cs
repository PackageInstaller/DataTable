using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollRectDragHelper : DragHelper
{
	private enum KGHJJAGMGGA
	{
		None,
		Left,
		Right,
		Top,
		Bottom
	}

	private float KBIJKDBNKAE = 20f;

	private float DDIBPKKMLDC = 3f;

	private ScrollRect FBOPGJMJECH;

	private bool CJCCNJFMFMC;

	private bool LKLHAPCEIBI;

	private KGHJJAGMGGA KBINMNOHNOM;

	private static Vector3[] CENICMFEJMM = new Vector3[4];

	private float COCLJEPMNJF;

	private float INOAPLGLFBK;

	private RectTransform FGIMJDNHOCC;

	private Camera CHDILGJOOFN;

	public override void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		base.OnEndDrag(IKDKPBFGCLO);
		FBOPGJMJECH.OnEndDrag(IKDKPBFGCLO);
		LKLHAPCEIBI = false;
		IAILPILPLIJ = false;
	}

	protected override void Start()
	{
		base.Start();
		FBOPGJMJECH = gameObject.GetComponentInParent<ScrollRect>();
		if ((FBOPGJMJECH.vertical && FBOPGJMJECH.horizontal) || (!FBOPGJMJECH.vertical && !FBOPGJMJECH.horizontal))
		{
			Debug.LogError("the ScrollRect should be vertical or horizontal,not both or none!");
			enabled = false;
			return;
		}
		COCLJEPMNJF = (float)Screen.width * 0.5f;
		INOAPLGLFBK = (float)Screen.height * 0.5f;
		Canvas rootCanvas = gameObject.GetComponentInParent<Canvas>().rootCanvas;
		if (rootCanvas != null)
		{
			CHDILGJOOFN = rootCanvas.worldCamera;
			FGIMJDNHOCC = rootCanvas.GetComponent<RectTransform>();
			FGIMJDNHOCC.GetWorldCorners(CENICMFEJMM);
			COCLJEPMNJF = (CENICMFEJMM[0].x + CENICMFEJMM[2].x) * 0.5f;
			INOAPLGLFBK = (CENICMFEJMM[0].y + CENICMFEJMM[2].y) * 0.5f;
		}
		FBOPGJMJECH.viewport.GetWorldCorners(CENICMFEJMM);
		if (FBOPGJMJECH.horizontal)
		{
			if (CENICMFEJMM[0].y > INOAPLGLFBK)
			{
				KBINMNOHNOM = KGHJJAGMGGA.Bottom;
			}
			else if (CENICMFEJMM[1].y < INOAPLGLFBK)
			{
				KBINMNOHNOM = KGHJJAGMGGA.Top;
			}
			else
			{
				KBINMNOHNOM = KGHJJAGMGGA.None;
			}
		}
		else if (CENICMFEJMM[0].x > COCLJEPMNJF)
		{
			KBINMNOHNOM = KGHJJAGMGGA.Left;
		}
		else if (CENICMFEJMM[2].x < COCLJEPMNJF)
		{
			KBINMNOHNOM = KGHJJAGMGGA.Right;
		}
		else
		{
			KBINMNOHNOM = KGHJJAGMGGA.None;
		}
	}

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (KBINMNOHNOM == KGHJJAGMGGA.None)
		{
			FBOPGJMJECH.viewport.GetWorldCorners(CENICMFEJMM);
			if (FBOPGJMJECH.horizontal)
			{
				if (CENICMFEJMM[0].y > INOAPLGLFBK && IKDKPBFGCLO.delta.y > 0f)
				{
					CJCCNJFMFMC = false;
				}
				else if (CENICMFEJMM[1].y < INOAPLGLFBK && IKDKPBFGCLO.delta.y < 0f)
				{
					CJCCNJFMFMC = false;
				}
				else
				{
					float x = CENICMFEJMM[0].x;
					float x2 = CENICMFEJMM[2].x;
					float num = Mathf.Abs((IKDKPBFGCLO.position.x - x) / (x2 - x) - 0.5f) * (KBIJKDBNKAE - DDIBPKKMLDC) * 2f + DDIBPKKMLDC;
					CJCCNJFMFMC = Mathf.Abs(IKDKPBFGCLO.delta.x) < Mathf.Abs(IKDKPBFGCLO.delta.y) * num;
				}
			}
			else if (CENICMFEJMM[0].x > COCLJEPMNJF && IKDKPBFGCLO.delta.x > 0f)
			{
				CJCCNJFMFMC = false;
			}
			else if (CENICMFEJMM[2].x < COCLJEPMNJF && IKDKPBFGCLO.delta.x < 0f)
			{
				CJCCNJFMFMC = false;
			}
			else
			{
				float y = CENICMFEJMM[0].y;
				float y2 = CENICMFEJMM[2].y;
				float num2 = Mathf.Abs((IKDKPBFGCLO.position.y - y) / (y2 - y) - 0.5f) * (KBIJKDBNKAE - DDIBPKKMLDC) * 2f + DDIBPKKMLDC;
				CJCCNJFMFMC = Mathf.Abs(IKDKPBFGCLO.delta.y) < Mathf.Abs(IKDKPBFGCLO.delta.x) * num2;
			}
		}
		else
		{
			CJCCNJFMFMC = false;
		}
		if (CJCCNJFMFMC)
		{
			base.OnBeginDrag(IKDKPBFGCLO);
			LKLHAPCEIBI = true;
		}
		else
		{
			if (IAILPILPLIJ && LKLHAPCEIBI)
			{
				base.OnEndDrag(IKDKPBFGCLO);
			}
			FBOPGJMJECH.OnBeginDrag(IKDKPBFGCLO);
			LKLHAPCEIBI = false;
		}
		IAILPILPLIJ = true;
	}

	public override void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (CJCCNJFMFMC)
		{
			base.OnDrag(IKDKPBFGCLO);
			return;
		}
		FBOPGJMJECH.OnDrag(IKDKPBFGCLO);
		if (KBINMNOHNOM == KGHJJAGMGGA.None)
		{
			return;
		}
		APGDOBGPBLP.GetWorldCorners(CENICMFEJMM);
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(FGIMJDNHOCC, IKDKPBFGCLO.position, CHDILGJOOFN, out var worldPoint))
		{
			if (KBINMNOHNOM == KGHJJAGMGGA.Left)
			{
				if (CENICMFEJMM[0].x > worldPoint.x)
				{
					CJCCNJFMFMC = true;
				}
			}
			else if (KBINMNOHNOM == KGHJJAGMGGA.Right)
			{
				if (CENICMFEJMM[2].x < worldPoint.x)
				{
					CJCCNJFMFMC = true;
				}
			}
			else if (KBINMNOHNOM == KGHJJAGMGGA.Top)
			{
				if (CENICMFEJMM[2].y < worldPoint.y)
				{
					CJCCNJFMFMC = true;
				}
			}
			else if (KBINMNOHNOM == KGHJJAGMGGA.Bottom && CENICMFEJMM[0].y > worldPoint.y)
			{
				CJCCNJFMFMC = true;
			}
		}
		if (CJCCNJFMFMC)
		{
			base.OnBeginDrag(IKDKPBFGCLO);
			LKLHAPCEIBI = true;
		}
	}

	public override void CJFFHFJDNJJ()
	{
		base.CJFFHFJDNJJ();
		FBOPGJMJECH.OnEndDrag(new PointerEventData(EventSystem.current));
		LKLHAPCEIBI = false;
		IAILPILPLIJ = false;
	}

	public new static ScrollRectDragHelper GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		ScrollRectDragHelper scrollRectDragHelper = PJIBLJBPEAO.GetComponent<ScrollRectDragHelper>();
		if (scrollRectDragHelper == null)
		{
			scrollRectDragHelper = PJIBLJBPEAO.AddComponent<ScrollRectDragHelper>();
			scrollRectDragHelper.FreeDrag = false;
		}
		return scrollRectDragHelper;
	}
}
