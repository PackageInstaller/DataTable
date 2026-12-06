using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KitItem : HotBehaviour
{
	public GameObject Panel;

	public GameObject BoardPanel;

	public Image Self;

	private KitData _kitData;

	private Canvas _canvas;

	private Vector2 _beforePos;

	public void Init(int x, int y)
	{
		_canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
		_beforePos = transform.localPosition;
	}

	public KitData GetData()
	{
		return _kitData;
	}

	public void OnDrag(PointerEventData data)
	{
		transform.SetParent(Panel.transform);
		Vector2 sizeDelta = _canvas.GetComponent<RectTransform>().sizeDelta;
		Vector2 vector = Input.mousePosition;
		Vector2 vector2 = default;
		vector2.x = vector.x - (float)(Screen.width / 2);
		vector2.y = vector.y - (float)(Screen.height / 2);
		Vector2 vector3 = default;
		vector3.x = vector2.x * (sizeDelta.x / (float)Screen.width);
		vector3.y = vector2.y * (sizeDelta.y / (float)Screen.height);
		transform.localPosition = vector3;
		if (transform.GetComponent<Image>().raycastTarget)
		{
			transform.GetComponent<Image>().raycastTarget = false;
		}
		GameObject gameObject = data.pointerCurrentRaycast.gameObject;
		if (gameObject != null && gameObject.tag == "Platform")
		{
			CellData data2 = gameObject.GetHotComponent<KitCellItem>().GetData();
			if (BoardManager.Inst.CanAddKit(data2.Position, _kitData))
			{
				Self.color = Color.red;
			}
			else
			{
				Self.color = Color.black;
			}
		}
	}

	public void OnEndDrag(PointerEventData data)
	{
		GameObject gameObject = data.pointerCurrentRaycast.gameObject;
		if (gameObject != null && gameObject.CompareTag("Platform"))
		{
			Debug.LogError(gameObject.tag);
			CellData data2 = gameObject.GetHotComponent<KitCellItem>().GetData();
			Debug.LogError(BoardManager.Inst.CanAddKit(data2.Position, _kitData));
			if (BoardManager.Inst.CanAddKit(data2.Position, _kitData))
			{
				Vector2 vector = gameObject.transform.localPosition;
				transform.SetParent(BoardPanel.transform);
				transform.localPosition = vector - _kitData.CenterMove;
				BoardManager.Inst.AddKit(data2.Position, _kitData);
			}
			else
			{
				SetPosAndParent();
			}
			transform.GetComponent<Image>().raycastTarget = true;
		}
		else
		{
			SetPosAndParent();
			transform.GetComponent<Image>().raycastTarget = true;
		}
	}

	private void SetPosAndParent()
	{
		transform.SetParent(Panel.transform);
		transform.localPosition = _beforePos;
	}
}
