using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class KitResItemCtrl : HotBehaviour
{
	public Image ResRarity;

	public RawImage ResIcon;

	public Text ResCount;

	public GameObject SelectLight;

	public Text Limit;

	public RawImage UseHeadIcon;

	public UIButtonLongPress LongAddBtn;

	public RawImage Rarity;

	public GameObject Lock;

	private int _kitId;

	private KitData _data;

	private CallBackString _onSelect;

	private CallBackString _onEndDrogBack;

	private Canvas _canvas;

	private bool _canMove;

	private bool _canDrag;

	private string _kitStringId;

	private CardKitPanel _panel;

	private CallBackIntInt _onDragBack;

	private Transform _moveUI;

	private bool _isLock;

	private ScrollRect _scrollCtrl;

	public static KitResItemCtrl GetItemParent(GameObject parent, CardKitPanel panel, Canvas canvas)
	{
		KitResItemCtrl hotComponent = LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/CardKit/KitResItem", -1, string.Empty).GetHotComponent<KitResItemCtrl>();
		hotComponent._canvas = canvas;
		hotComponent._panel = panel;
		return hotComponent;
	}

	public void Init(int kitId, string kitStringId, int allUseCount, ScrollRect scrollCtrl, CallBackString onSelect, CallBackIntInt onDragBack, CallBackString onEndDrogBack)
	{
		_kitId = kitId;
		_kitStringId = kitStringId;
		_onSelect = onSelect;
		_onEndDrogBack = onEndDrogBack;
		_onDragBack = onDragBack;
		_scrollCtrl = scrollCtrl;
		_data = new KitData().InitRoleModel(_kitId);
		ResourceModel resById = ClientCache.GetResourceContainer().GetResById(_kitId);
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicResInfo.get_Item(_kitId);
		LogicUtils.LoadTextureToRawImageSync(ResIcon, "Textures/ResTexture/Res96/" + readOnlyDictionary.get_Item("img") + ".png");
		ResIcon.SetNativeSize();
		ResCount.text = (resById.r_num - allUseCount).ToString();
		LogicUtils.RefreshRarityLineColor(ResRarity, readOnlyDictionary.get_Item("rarity"));
		LongAddBtn.TriggerTime = 0.3f;
		LongAddBtn.OnPointerUpCB = OnClickBtn;
		LongAddBtn.SetScrollUI(_scrollCtrl);
		_canMove = true;
		_canDrag = true;
		_isLock = false;
		Lock.SetActive(value: false);
		SelectLight.SetActive(value: false);
	}

	public void ChangeLock(bool isLock)
	{
		_isLock = isLock;
		Lock.SetActive(_isLock);
	}

	private void OnClickBtn()
	{
		SelectLight.SetActive(value: true);
		if (_onSelect != null)
		{
			_onSelect(_kitStringId);
		}
	}

	public void HideSelectLight(bool isShow = false)
	{
		SelectLight.SetActive(isShow);
	}

	public void ShowUseInfo(int useCount = 0, int cardId = 0)
	{
		if (cardId != 0)
		{
			CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardId);
			LogicUtils.LoadTextureToRawImageSync(UseHeadIcon, $"Textures/CardFace/zqbd-tx/zqbd-tx-{cardByCardId.CardId}_{cardByCardId.SkinId}.png");
			_isLock = true;
			Lock.SetActive(value: false);
			ResCount.text = string.Empty;
			Limit.text = "<color=#a9dc21>" + useCount + "</color>/" + _data.LimitCount.ToString();
		}
		else
		{
			UseHeadIcon.gameObject.SetActive(value: false);
			Limit.text = string.Empty;
		}
	}

	public void OnDrag(PointerEventData data)
	{
		if (_isLock)
		{
			return;
		}
		if (Mathf.Abs(data.delta.x) <= Mathf.Abs(data.delta.y) && _canMove)
		{
			_canDrag = false;
		}
		else
		{
			if (!_canDrag)
			{
				return;
			}
			LongAddBtn.CanclelScrollUI();
			if (_moveUI == null)
			{
				_moveUI = _panel.ShowMoveUI(_kitId);
				if (!SelectLight.activeSelf)
				{
					OnClickBtn();
				}
			}
			Vector2 sizeDelta = _canvas.GetComponent<RectTransform>().sizeDelta;
			Vector2 vector = Input.mousePosition;
			Vector2 vector2 = default;
			vector2.x = vector.x - (float)(Screen.width / 2);
			vector2.y = vector.y - (float)(Screen.height / 2);
			Vector2 vector3 = default;
			vector3.x = vector2.x * (sizeDelta.x / (float)Screen.width);
			vector3.y = vector2.y * (sizeDelta.y / (float)Screen.height);
			_moveUI.localPosition = vector3;
			if (Rarity.raycastTarget)
			{
				Rarity.raycastTarget = false;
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
			_canMove = false;
		}
	}

	public void OnEndDrag(PointerEventData data)
	{
		if (_isLock)
		{
			return;
		}
		LongAddBtn.SetScrollUI(_scrollCtrl);
		GameObject gameObject = data.pointerCurrentRaycast.gameObject;
		if (gameObject != null && gameObject.CompareTag("Platform"))
		{
			CellData data2 = gameObject.GetHotComponent<KitCellItem>().GetData();
			if (BoardManager.Inst.CanAddKit(data2.Position, _data))
			{
				if (_onEndDrogBack != null)
				{
					_onEndDrogBack(_kitStringId + ";" + data2.Position.x + "," + data2.Position.y);
				}
			}
			else if (_onEndDrogBack != null)
			{
				_onEndDrogBack(string.Empty);
			}
			Rarity.raycastTarget = true;
		}
		else
		{
			if (_onEndDrogBack != null)
			{
				_onEndDrogBack(string.Empty);
			}
			Rarity.raycastTarget = true;
		}
		_canMove = true;
		_canDrag = true;
		_moveUI = null;
	}
}
