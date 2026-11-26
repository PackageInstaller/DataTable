using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellJigsawPuzzleBlock : UIModule
{
	private const string BTN_CLICK = "btn_click";

	private const string IMG_BRICK = "img_brick";

	private const string SELECT = "select";

	private LDragButton m_btnClick;

	private LImage m_imgBrick;

	private RectTransform m_select;

	public JigsawPuzzle cellBlockData;

	public int index;

	private new Transform parent;

	private string m_TextureFormatString = "Assets/Arts/UI/Page/Pipepuzzle/tex_pipepuzzle_btn";

	private Vector2 m_dragOffset;

	private UnityAction m_OnDragCallback;

	private UnityAction m_OnClickCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClick = bind.GetComponent<LDragButton>("btn_click");
		m_imgBrick = bind.GetComponent<LImage>("img_brick");
		m_select = bind.GetComponent<RectTransform>("select");
	}

	public override void Created()
	{
	}

	public void InitData(JigsawPuzzle data, int idx, Transform parentTransform, Vector2 localPos, UnityAction onClickCallback, UnityAction onDragCallback)
	{
		cellBlockData = data;
		index = idx;
		m_OnDragCallback = onDragCallback;
		m_OnClickCallback = onClickCallback;
		gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(localPos.x * 140f, localPos.y * -140f);
		parent = parentTransform;
		m_btnClick.DragObjParent = parentTransform.GetComponent<RectTransform>();
		m_btnClick.dragObj = parentTransform.gameObject;
		m_btnClick.onDrag.RemoveAllListeners();
		m_btnClick.onDragBegin.RemoveAllListeners();
		m_btnClick.onDragEnd.RemoveAllListeners();
		m_btnClick.onClick.RemoveAllListeners();
		m_btnClick.onDrag.AddListener(OnDrag);
		m_btnClick.onDragBegin.AddListener(OnDragBegin);
		m_btnClick.onClick.AddListener(OnClick);
		m_imgBrick.LoadSprite(GetSpritePath() + ".png", isAtlas: false);
	}

	public void SetSelected(bool selected)
	{
		m_select.gameObject.SetActive(selected);
	}

	private void OnDragBegin(Vector2 screenPos)
	{
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent.parent.GetComponent<RectTransform>(), screenPos, CameraManager.uiCamera, out var localPoint))
		{
			m_dragOffset = (Vector2)parent.localPosition - localPoint;
		}
	}

	private void OnClick()
	{
		m_OnClickCallback?.Invoke();
	}

	public void SetOnDragBegin(UnityAction<Vector2> callback)
	{
		m_btnClick.onDragBegin.AddListener(callback);
	}

	public void SetOnDragEnd(UnityAction<Vector2> callback)
	{
		m_btnClick.onDragEnd.AddListener(callback);
	}

	private void OnDrag(Vector2 screenPos)
	{
		Vector2 localPoint = screenPos;
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent.parent.GetComponent<RectTransform>(), screenPos, CameraManager.uiCamera, out localPoint))
		{
			parent.localPosition = localPoint + m_dragOffset;
		}
		m_OnDragCallback?.Invoke();
	}

	private string GetSpritePath()
	{
		string text = "darkbrick";
		return m_TextureFormatString + "_" + text + "_blank";
	}
}
