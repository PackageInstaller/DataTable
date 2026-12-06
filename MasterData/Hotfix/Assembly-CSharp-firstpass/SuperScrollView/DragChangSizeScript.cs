using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SuperScrollView;

public class DragChangSizeScript : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerEnterHandler, IPointerExitHandler
{
	private bool FBKCDNACDGL;

	public Camera mCamera;

	public float mBorderSize = 10f;

	public Texture2D mCursorTexture;

	public Vector2 mCursorHotSpot = new Vector2(16f, 16f);

	public bool mIsVertical;

	private RectTransform HFNLCJIOMKL;

	public Action mOnDragBeginAction;

	public Action mOnDraggingAction;

	public Action mOnDragEndAction;

	public RectTransform HEBBAPGFALO
	{
		get
		{
			if (HFNLCJIOMKL == null)
			{
				HFNLCJIOMKL = gameObject.GetComponent<RectTransform>();
			}
			return HFNLCJIOMKL;
		}
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(HEBBAPGFALO, IKDKPBFGCLO.position, mCamera, out var localPoint);
		if (mIsVertical)
		{
			if (localPoint.y < 0f)
			{
				HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 0f - localPoint.y);
			}
		}
		else if (localPoint.x > 0f)
		{
			HEBBAPGFALO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, localPoint.x);
		}
		if (mOnDraggingAction != null)
		{
			mOnDraggingAction();
		}
	}

	public void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		AJDMBKIKIJL(mCursorTexture, mCursorHotSpot, CursorMode.Auto);
	}

	private void AJDMBKIKIJL(Texture2D AOADCNPBNJH, Vector2 PDAJJOPJKIM, CursorMode JCFBGJOJOBL)
	{
		if (Input.mousePresent)
		{
			Cursor.SetCursor(AOADCNPBNJH, PDAJJOPJKIM, JCFBGJOJOBL);
		}
	}

	private void LateUpdate()
	{
		if (mCursorTexture == null)
		{
			return;
		}
		Vector2 localPoint;
		if (FBKCDNACDGL)
		{
			AJDMBKIKIJL(mCursorTexture, mCursorHotSpot, CursorMode.Auto);
		}
		else if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(HEBBAPGFALO, Input.mousePosition, mCamera, out localPoint))
		{
			AJDMBKIKIJL(null, mCursorHotSpot, CursorMode.Auto);
		}
		else if (mIsVertical)
		{
			float num = HEBBAPGFALO.rect.height + localPoint.y;
			if (num < 0f)
			{
				AJDMBKIKIJL(null, mCursorHotSpot, CursorMode.Auto);
			}
			else if (num <= mBorderSize)
			{
				AJDMBKIKIJL(mCursorTexture, mCursorHotSpot, CursorMode.Auto);
			}
			else
			{
				AJDMBKIKIJL(null, mCursorHotSpot, CursorMode.Auto);
			}
		}
		else
		{
			float num2 = HEBBAPGFALO.rect.width - localPoint.x;
			if (num2 < 0f)
			{
				AJDMBKIKIJL(null, mCursorHotSpot, CursorMode.Auto);
			}
			else if (num2 <= mBorderSize)
			{
				AJDMBKIKIJL(mCursorTexture, mCursorHotSpot, CursorMode.Auto);
			}
			else
			{
				AJDMBKIKIJL(null, mCursorHotSpot, CursorMode.Auto);
			}
		}
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		FBKCDNACDGL = false;
		if (mOnDragEndAction != null)
		{
			mOnDragEndAction();
		}
	}

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		FBKCDNACDGL = true;
		if (mOnDragBeginAction != null)
		{
			mOnDragBeginAction();
		}
	}

	public void OnPointerExit(PointerEventData IKDKPBFGCLO)
	{
		AJDMBKIKIJL(null, mCursorHotSpot, CursorMode.Auto);
	}
}
