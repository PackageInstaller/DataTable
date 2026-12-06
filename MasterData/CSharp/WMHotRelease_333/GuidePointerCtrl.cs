using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GuidePointerCtrl : HotBehaviour
{
	private string GuideGridePrefab = "Effect/BattleFieldEffect/tishi.prefab";

	public GameObject pointerAnchor;

	public Text Tip;

	public RectTransform tipRect;

	public GameObject TipAnchor;

	public GameObject mask;

	public RawImage HeadImage;

	public Text CardName;

	private static GuidePointerCtrl _instance;

	private Queue<CallbackVoid> _closeCNQue = new Queue<CallbackVoid>();

	private List<string> _tips = new List<string>();

	private List<GameObject> _recycledGrids = new List<GameObject>();

	private List<GameObject> _usedGrids = new List<GameObject>();

	private Transform _arror;

	private bool _showArror;

	private GridVector _arrorPos;

	private Dictionary<GuideHeadType, string> _type2NameMap = new Dictionary<GuideHeadType, string>();

	public static GuidePointerCtrl Inst
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = LogicUtils.CreatePrefab(UIRootCtrl.inst.defaultCanvas.transform, "ScenePrefabs/Guide/GuidePointer.prefab");
				gameObject.transform.localEulerAngles = Vector3.zero;
				_instance = gameObject.GetHotComponent<GuidePointerCtrl>();
				_instance.Hide();
			}
			return _instance;
		}
	}

	public void ShowClickGrids(List<GridVector> grids)
	{
		for (int i = 0; i < grids.Count; i++)
		{
			ShowClickGrid(grids.get_Item(i));
		}
	}

	public void ShowClickGrid(GridVector pos)
	{
		ShowGridClickTip(pos);
	}

	private void ShowGridClickTip(GridVector pos)
	{
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		if (byPos != null)
		{
			GameObject one = GetOne();
			Transform transform = one.transform;
			transform.position = MapGridLayout.inst.ToWorldPosWithHeight(pos, offsetForZFight: true);
			BaseSelectGrid.GridProcessWithSlope(byPos.data, transform, needAnim: false);
		}
	}

	private GameObject GetOne()
	{
		GameObject gameObject;
		if (_recycledGrids.Count > 0)
		{
			gameObject = _recycledGrids.get_Item(0);
			_recycledGrids.RemoveAt(0);
			if (gameObject != null)
			{
				_usedGrids.Add(gameObject);
				gameObject.transform.localEulerAngles = Vector3.zero;
				return gameObject;
			}
		}
		gameObject = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(GuideGridePrefab));
		gameObject.transform.SetParent(MapCtrl.inst.transform);
		_usedGrids.Add(gameObject);
		return gameObject;
	}

	public void RecycleAllGrids()
	{
		while (_usedGrids.Count > 0)
		{
			GameObject gameObject = _usedGrids.get_Item(0);
			_usedGrids.RemoveAt(0);
			gameObject.transform.position = Define.HIDE_POS;
			_recycledGrids.Add(gameObject);
		}
		if (_arror != null)
		{
			_showArror = false;
			_arror.position = Define.HIDE_POS;
		}
	}

	public void ShowClickUnitTipOnUI(GridVector pos)
	{
		if (_arror == null)
		{
			_arror = Common.AddChild(BattleUI.inst.transform, Define.UIEffect_GuideArror);
		}
		_showArror = true;
		_arrorPos = pos;
	}

	public override void Update()
	{
		if (_showArror && !(_arror == null))
		{
			Vector3 worldPoint = MapGridLayout.inst.ToWorldPos(_arrorPos);
			worldPoint.y++;
			Vector3 vector = RectTransformUtility.WorldToScreenPoint(UIRootCtrl.inst.defaultCamera, worldPoint);
			RectTransform component = transform.parent.GetComponent<RectTransform>();
			Vector2 localPoint = Vector2.zero;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(component, vector, UIRootCtrl.inst.uiCamera, out localPoint);
			_arror.localPosition = localPoint;
		}
	}

	public void ShowTip(List<string> tips, bool needMask, AnchorType anchor, Vector3 position, GuideHeadType guideHeadType, CallbackVoid closeCB = null)
	{
		SetUIAdaptation();
		WMResourcesHelper.LoadTextureToRawImage(HeadImage, GetHeadPath(guideHeadType), (Texture tex) =>
		{
			HeadImage.SetNativeSize();
		});
		_tips = tips;
		CardName.text = GetHeadName(guideHeadType);
		transform.SetAsLastSibling();
		gameObject.SetActive(value: true);
		TipAnchor.SetActive(value: true);
		SetAnchor(tipRect, anchor);
		tipRect.anchoredPosition3D = position;
		if (_tips.get_Item(0).Length > 45)
		{
			Tip.fontSize = 25;
		}
		else
		{
			Tip.fontSize = 30;
		}
		Tip.text = _tips.get_Item(0);
		_tips.RemoveAt(0);
		mask.SetActive(needMask);
		_closeCNQue.Enqueue(closeCB);
	}

	private void SetUIAdaptation()
	{
		float num = float.Parse(Cookie.GetPublic("UIAdaptation", "0"));
		RectTransform rectTransform = transform as RectTransform;
		rectTransform.offsetMin = new Vector2(num * 100f, 0f);
		rectTransform.offsetMax = new Vector2((0f - num) * 100f, 0f);
	}

	private void SetAnchor(RectTransform rect, AnchorType anchor)
	{
		switch (anchor)
		{
		case AnchorType.Center:
			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
			break;
		case AnchorType.Top:
			rect.anchorMin = new Vector2(0.5f, 1f);
			rect.anchorMax = new Vector2(0.5f, 1f);
			break;
		case AnchorType.Bottom:
			rect.anchorMin = new Vector2(0.5f, 0f);
			rect.anchorMax = new Vector2(0.5f, 0f);
			break;
		case AnchorType.Left:
			rect.anchorMin = new Vector2(0f, 0.5f);
			rect.anchorMax = new Vector2(0f, 0.5f);
			break;
		case AnchorType.Right:
			rect.anchorMin = new Vector2(1f, 0.5f);
			rect.anchorMax = new Vector2(1f, 0.5f);
			break;
		default:
			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
			break;
		}
	}

	private string GetHeadPath(GuideHeadType type)
	{
		return type switch
		{
			GuideHeadType.Tiger1 => "Textures/CardFace/zqbd-tx/zqbd-tx-1001_1.png", 
			GuideHeadType.Alan => "Textures/CardFace/zqbd-tx/zqbd-tx-2002_1.png", 
			GuideHeadType.M3lee => "Textures/CardFace/zqbd-tx-fg/zqbd-tx-fg_1016_1.png", 
			GuideHeadType.JU88 => "Textures/CardFace/zqbd-tx/zqbd-tx-1008_1.png", 
			GuideHeadType.IL => "Textures/CardFace/zqbd-tx/zqbd-tx-1034_1.png", 
			GuideHeadType.BT5 => "Textures/CardFace/zqbd-tx/zqbd-tx-1004_1.png", 
			GuideHeadType.Lita => "Textures/CardFace/zqbd-tx-fg/zqbd-tx-fg_2014_1.png", 
			GuideHeadType.Engineer => "Textures/CardFace/zqbd-tx-fg/zqbd-tx-fg_2005_1.png", 
			GuideHeadType.Archer => "Textures/CardFace/zqbd-tx/zqbd-tx-1061_1.png", 
			GuideHeadType.He112 => "Textures/CardFace/zqbd-tx/zqbd-tx-1002_1.png", 
			GuideHeadType.Wolf => "Textures/CardFace/zqbd-tx/zqbd-tx-1063_1.png", 
			GuideHeadType.SwordFish => "Textures/CardFace/zqbd-tx/zqbd-tx-1085_1.png", 
			GuideHeadType.M16 => "Textures/CardFace/zqbd-tx/zqbd-tx-1003_1.png", 
			GuideHeadType.SU76 => "Textures/CardFace/zqbd-tx/zqbd-tx-1005_1.png", 
			_ => "Textures/CardFace/zqbd-tx/zqbd-tx-1001_1.png", 
		};
	}

	private string GetHeadName(GuideHeadType type)
	{
		if (!_type2NameMap.ContainsKey(type))
		{
			int num = 1001;
			num = type switch
			{
				GuideHeadType.Tiger1 => 1001, 
				GuideHeadType.Alan => 2002, 
				GuideHeadType.M3lee => 1016, 
				GuideHeadType.JU88 => 1008, 
				GuideHeadType.IL => 1034, 
				GuideHeadType.BT5 => 1004, 
				GuideHeadType.Lita => 2014, 
				GuideHeadType.Engineer => 2005, 
				GuideHeadType.Archer => 1061, 
				GuideHeadType.He112 => 1002, 
				GuideHeadType.Wolf => 1063, 
				GuideHeadType.SwordFish => 1085, 
				GuideHeadType.M16 => 1003, 
				GuideHeadType.SU76 => 1005, 
				_ => 1001, 
			};
			string value = string.Empty;
			try
			{
				value = LogicCache.DicCardEliteConfig.get_Item(num).get_Item(0).get_Item("number_basic");
			}
			catch (Exception ex)
			{
				Debug.LogError("获取名字错误：" + ex.ToString());
			}
			_type2NameMap.set_Item(type, value);
		}
		return _type2NameMap.get_Item(type);
	}

	public void Hide()
	{
		if (_tips.Count != 0)
		{
			if (_tips.get_Item(0).Length > 45)
			{
				Tip.fontSize = 25;
			}
			else
			{
				Tip.fontSize = 30;
			}
			Tip.text = _tips.get_Item(0);
			_tips.RemoveAt(0);
			return;
		}
		gameObject.SetActive(value: false);
		pointerAnchor.SetActive(value: false);
		TipAnchor.SetActive(value: false);
		if (_closeCNQue.Count > 0)
		{
			_closeCNQue.Dequeue()?.Invoke();
		}
		if (_arror != null)
		{
			_showArror = false;
			HotBehaviour.Destroy(_arror.gameObject);
		}
		RecycleAllGrids();
	}

	public void Reset()
	{
		_closeCNQue.Clear();
		Hide();
	}
}
