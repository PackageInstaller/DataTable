using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KitBoardItemCtrl : HotBehaviour
{
	public RawImage Icon;

	public Button CkickBtn;

	public Animator KitAnimator;

	public GameObject EffectParent;

	public GameObject Light;

	public GameObject[] Effects;

	private KitData _kitData;

	private Canvas _canvas;

	private bool _canMove;

	private CallBackString _onEndDrogBack;

	private CallBackIntInt _onDragBack;

	private string _pos;

	private Vector2 _beforePos;

	private CardKitPanel _panel;

	private CallBackStringInt _onSelect;

	private Vector2Int _oneOne = new Vector2Int(1, 1);

	private Vector2Int _twoTwo = new Vector2Int(2, 2);

	private Vector2Int _oneTwo = new Vector2Int(1, 2);

	private Vector2Int _twoOne = new Vector2Int(2, 1);

	private Vector2Int _twothree = new Vector2Int(2, 3);

	private Vector2Int _threeTwo = new Vector2Int(2, 3);

	private Vector2Int _oneFour = new Vector2Int(1, 4);

	private Vector2Int _fourOne = new Vector2Int(4, 1);

	private GameObject _lastEffect;

	private void Awake()
	{
		CkickBtn.onClick.AddListener(OnClickBtn);
	}

	public static KitBoardItemCtrl GetItemParent(GameObject parent, Canvas canvas, CardKitPanel panel)
	{
		KitBoardItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardKit/KitBoardItem", -1, string.Empty).GetHotComponent<KitBoardItemCtrl>();
		hotComponent._canvas = canvas;
		hotComponent._panel = panel;
		return hotComponent;
	}

	public void Init(KitData kitData, string pos, CallBackStringInt onSelect, CallBackIntInt onDragBack, CallBackString onEndDrogBack)
	{
		_kitData = kitData;
		_onSelect = onSelect;
		_onEndDrogBack = onEndDrogBack;
		_onDragBack = onDragBack;
		_pos = pos;
		LogicUtils.LoadTextureToRawImageSync(Icon, _kitData.IconPath);
		Icon.SetNativeSize();
		_canMove = false;
		KitAnimator.enabled = false;
		EffectParent.SetActive(value: false);
		Light.SetActive(value: false);
		ActiveEffect();
	}

	public void ChangeMove(bool _isChange)
	{
		_beforePos = transform.localPosition;
		_canMove = _isChange;
	}

	private void OnClickBtn()
	{
		if (_canMove)
		{
			Icon.color = Color.red;
			if (_onSelect != null)
			{
				_onSelect(_pos, _kitData.KitId);
			}
		}
	}

	public void HideSelectLight(bool isShow = false)
	{
		Icon.color = ((!isShow) ? Color.white : Color.red);
	}

	public void ChangeAnimator(bool isChange)
	{
		KitAnimator.enabled = isChange;
	}

	public void ChangeRaycast(bool isChange)
	{
		Icon.raycastTarget = isChange;
	}

	public void OnBeginDrag(PointerEventData data)
	{
		if (_canMove)
		{
			_panel.NotShowMoveUI(_pos, _kitData.KitId);
			if (_onSelect != null)
			{
				_onSelect(_pos, _kitData.KitId);
			}
			KitAnimator.enabled = false;
			BoardManager.Inst.RemoveKit(CardKitPanel.StringToVectorVector(_pos), _kitData);
		}
	}

	public void OnDrag(PointerEventData data)
	{
		if (!_canMove)
		{
			return;
		}
		Vector2 sizeDelta = _canvas.GetComponent<RectTransform>().sizeDelta;
		Vector2 vector = Input.mousePosition;
		Vector2 vector2 = default;
		vector2.x = vector.x - (float)(Screen.width / 2);
		vector2.y = vector.y - (float)(Screen.height / 2);
		Vector2 vector3 = default;
		vector3.x = vector2.x * (sizeDelta.x / (float)Screen.width);
		vector3.y = vector2.y * (sizeDelta.y / (float)Screen.height);
		transform.localPosition = vector3;
		if (Icon.raycastTarget)
		{
			Icon.raycastTarget = false;
		}
		GameObject gameObject = data.pointerCurrentRaycast.gameObject;
		if (gameObject != null && gameObject.tag == "Platform")
		{
			CellData data2 = gameObject.GetHotComponent<KitCellItem>().GetData();
			if (_onDragBack != null)
			{
				_onDragBack(data2.Position.x, data2.Position.y);
			}
		}
	}

	public void OnEndDrag(PointerEventData data)
	{
		if (!_canMove)
		{
			return;
		}
		GameObject gameObject = data.pointerCurrentRaycast.gameObject;
		if (gameObject != null && gameObject.CompareTag("Platform"))
		{
			CellData data2 = gameObject.GetHotComponent<KitCellItem>().GetData();
			if (CardKitPanel.StringToVectorVector(_pos) == data2.Position)
			{
				if (_onEndDrogBack != null)
				{
					_onEndDrogBack(string.Empty);
				}
				transform.localPosition = _beforePos;
				BoardManager.Inst.AddKit(data2.Position, _kitData);
			}
			if (BoardManager.Inst.CanAddKit(data2.Position, _kitData))
			{
				BoardManager.Inst.AddKit(data2.Position, _kitData);
				if (_onEndDrogBack != null)
				{
					_onEndDrogBack(_pos + ";" + data2.Position.x + "," + data2.Position.y);
				}
			}
			else
			{
				BoardManager.Inst.AddKit(CardKitPanel.StringToVectorVector(_pos), _kitData);
				if (_onEndDrogBack != null)
				{
					_onEndDrogBack(string.Empty);
				}
				transform.localPosition = _beforePos;
			}
			Icon.raycastTarget = true;
		}
		else
		{
			base.gameObject.SetActive(value: false);
			if (_onEndDrogBack != null)
			{
				_onEndDrogBack(_pos);
			}
			Icon.raycastTarget = true;
		}
	}

	private void ActiveEffect()
	{
		if (_lastEffect != null)
		{
			_lastEffect.SetActive(value: false);
		}
		if (_kitData.RectSize == _oneOne)
		{
			_lastEffect = Effects[0];
			Effects[0].SetActive(value: true);
		}
		else if (_kitData.RectSize == _twoTwo)
		{
			_lastEffect = Effects[1];
			Effects[1].SetActive(value: true);
		}
		else if (_kitData.RectSize == _oneTwo)
		{
			_lastEffect = Effects[2];
			Effects[2].SetActive(value: true);
		}
		else if (_kitData.RectSize == _twoOne)
		{
			_lastEffect = Effects[3];
			Effects[3].SetActive(value: true);
		}
		else if (_kitData.RectSize == _twothree)
		{
			_lastEffect = Effects[4];
			Effects[4].SetActive(value: true);
		}
		else if (_kitData.RectSize == _threeTwo)
		{
			_lastEffect = Effects[5];
			Effects[5].SetActive(value: true);
		}
		else if (_kitData.RectSize == _oneFour)
		{
			_lastEffect = Effects[6];
			Effects[6].SetActive(value: true);
		}
		else if (_kitData.RectSize == _fourOne)
		{
			_lastEffect = Effects[7];
			Effects[7].SetActive(value: true);
		}
	}
}
