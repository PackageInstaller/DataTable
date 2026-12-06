using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FunctionPanelCtrl : HotBehaviour
{
	public CanvasGroup PanelCanvas;

	public RectTransform PanelRec;

	public GameObject MiningWorkInfo;

	public GameObject MinningGroup;

	public Text MiningWorkCount;

	public GameObject TRWorkInfo;

	public GameObject TRGroup;

	public Text TRWorkCount;

	public Text TRTitle1;

	public Text TRTitle2;

	private Vector2 _panelPos;

	private float _sizex = 400f;

	private PlatformBaseData _data;

	private PlatformType _type;

	private IReadOnlyDictionary<string, string> _config;

	private Dictionary<int, MiningOilItemCtrl> _oilItemDic = new Dictionary<int, MiningOilItemCtrl>();

	private Dictionary<int, TransportLineItemCtrl> _trItemDic = new Dictionary<int, TransportLineItemCtrl>();

	private UIItemPoolComponentV2 _oilItemPool;

	private UIItemPoolComponentV2 _trItemPool;

	private bool isMoveOut;

	private void Awake()
	{
		_oilItemPool = new UIItemPoolComponentV2(CreateOilItem);
		_trItemPool = new UIItemPoolComponentV2(CreateTRItem);
	}

	private void OnDestroy()
	{
		_oilItemPool.Clear();
		_trItemPool.Clear();
	}

	private void OnEnable()
	{
		ClientCache.GetInfrasContainer().OnPlatfromChildWorkStateChanged += CheckRefreshInfo;
	}

	private void OnDisable()
	{
		ClientCache.GetInfrasContainer().OnPlatfromChildWorkStateChanged -= CheckRefreshInfo;
	}

	private MiningOilItemCtrl CreateOilItem()
	{
		return MiningOilItemCtrl.GetItem(MinningGroup);
	}

	private TransportLineItemCtrl CreateTRItem()
	{
		return TransportLineItemCtrl.GetItem(TRGroup);
	}

	public void Show(PlatformBaseData data)
	{
		_data = data;
		_type = _data.TypeId;
		_config = _data.PlatformConfig;
		if (_type != PlatformType.Mining && _type != PlatformType.Transport && _type != PlatformType.Refinery)
		{
			return;
		}
		MoveIn();
		MiningWorkInfo.SetActive(_type == PlatformType.Mining);
		TRWorkInfo.SetActive(_type == PlatformType.Transport || _type == PlatformType.Refinery);
		_oilItemDic.Clear();
		_trItemDic.Clear();
		_oilItemPool.RecycleAll();
		_trItemPool.RecycleAll();
		if (_type == PlatformType.Mining)
		{
			MiningPlatformData miningPlatformData = _data as MiningPlatformData;
			foreach (KeyValuePair<int, PlatformChildData> item in miningPlatformData.ChildDataDic)
			{
				MiningOilItemCtrl miningOilItemCtrl = _oilItemPool.GetObject() as MiningOilItemCtrl;
				miningOilItemCtrl.Show(item.Value);
				_oilItemDic.Add(item.Key, miningOilItemCtrl);
			}
			RefreshOilWorkCount();
		}
		else if (_type == PlatformType.Transport)
		{
			TransportPlatformData transportPlatformData = _data as TransportPlatformData;
			foreach (KeyValuePair<int, PlatformChildData> item2 in transportPlatformData.ChildDataDic)
			{
				TransportLineItemCtrl transportLineItemCtrl = _trItemPool.GetObject() as TransportLineItemCtrl;
				transportLineItemCtrl.Init(PlatformType.Transport, item2.Value);
				_trItemDic.Add(item2.Key, transportLineItemCtrl);
			}
			RefreshTWorkCount();
			TRTitle1.text = HotBehaviour.LANG("1427");
			TRTitle2.text = HotBehaviour.LANG("1428");
		}
		else
		{
			if (_type != PlatformType.Refinery)
			{
				return;
			}
			RefineryPlatformData refineryPlatformData = _data as RefineryPlatformData;
			foreach (KeyValuePair<int, PlatformChildData> item3 in refineryPlatformData.ChildDataDic)
			{
				TransportLineItemCtrl transportLineItemCtrl2 = _trItemPool.GetObject() as TransportLineItemCtrl;
				transportLineItemCtrl2.Init(PlatformType.Refinery, item3.Value);
				_trItemDic.Add(item3.Key, transportLineItemCtrl2);
			}
			RefreshRWorkCount();
			TRTitle1.text = HotBehaviour.LANG("1425");
			TRTitle2.text = HotBehaviour.LANG("1426");
		}
	}

	private void RefreshOilWorkCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, MiningOilItemCtrl> item in _oilItemDic)
		{
			if (item.Value.ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
			{
				num++;
			}
		}
		MiningWorkCount.text = "<color=#ea6d08>" + num + "</color>/" + _config.get_Item("product_postion");
	}

	public void RefreshRWorkCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, TransportLineItemCtrl> item in _trItemDic)
		{
			if (item.Value.ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
			{
				num++;
			}
		}
		RefineryPlatformData refineryPlatformData = _data as RefineryPlatformData;
		TRWorkCount.text = "<color=#ea6d08>" + num + "</color>/" + refineryPlatformData.GetUnlockChildCount();
	}

	public void RefreshTWorkCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, TransportLineItemCtrl> item in _trItemDic)
		{
			if (item.Value.ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Work)
			{
				num++;
			}
		}
		TransportPlatformData transportPlatformData = _data as TransportPlatformData;
		TRWorkCount.text = "<color=#ea6d08>" + num + "</color>/" + transportPlatformData.GetUnlockChildCount();
	}

	private void MoveIn()
	{
		if (!isMoveOut)
		{
			PanelRec.gameObject.SetActive(value: true);
			_panelPos = PanelRec.localPosition;
			PanelCanvas.DOFade(1f, 0.15f);
			PanelRec.DOLocalMoveX(123f, 0.15f);
		}
	}

	public void HideSelf()
	{
		if (_panelPos == Vector2.zero)
		{
			_panelPos = PanelRec.localPosition;
		}
		isMoveOut = true;
		PanelCanvas.DOFade(0f, 0.15f).OnComplete(() =>
		{
			isMoveOut = false;
		});
		PanelRec.DOLocalMoveX(0f - _sizex, 0.15f);
		PanelRec.gameObject.SetActive(value: false);
	}

	public void OnClickTransport()
	{
		if (_type == PlatformType.Refinery)
		{
			RefineryChangePanelCtrl.Show();
		}
		else if (_type == PlatformType.Transport)
		{
			TransportChangePanelCtrl.Show();
		}
	}

	private void CheckRefreshInfo(int platformId, int childId)
	{
		switch (platformId)
		{
		case 2:
			if (_oilItemDic.ContainsKey(childId))
			{
				_oilItemDic.get_Item(childId).Refresh();
			}
			RefreshOilWorkCount();
			break;
		case 6:
			if (_trItemDic.ContainsKey(childId))
			{
				_trItemDic.get_Item(childId).RefreshUI();
			}
			RefreshTWorkCount();
			break;
		case 5:
			if (_trItemDic.ContainsKey(childId))
			{
				_trItemDic.get_Item(childId).RefreshUI();
			}
			RefreshRWorkCount();
			break;
		}
	}
}
