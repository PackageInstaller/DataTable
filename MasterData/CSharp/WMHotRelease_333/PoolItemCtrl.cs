using UnityEngine;
using UnityEngine.UI;

public class PoolItemCtrl : HotBehaviour
{
	public RawImage SelectImage;

	public RawImage DesSelectImage;

	public Toggle ToggleItem;

	public Transform RedParent;

	private int _poolId;

	private bool _onShowSelectUI;

	private CallBackInt _onSelectCallBack;

	public static PoolItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/DrawCard/PoolItem", -1, string.Empty).GetHotComponent<PoolItemCtrl>();
	}

	public void Init(int poolId, ToggleGroup group, CallBackInt onSelectCallBack)
	{
		_poolId = poolId;
		_onSelectCallBack = onSelectCallBack;
		_onShowSelectUI = false;
		WMClientLanguage.SetLanguageTexture(SelectImage, "ProbabilityDesScene/ui-kc-xk-" + _poolId + ".png", (Texture tex) =>
		{
			SelectImage.gameObject.SetActive(_onShowSelectUI);
		});
		WMClientLanguage.SetLanguageTexture(DesSelectImage, "ProbabilityDesScene/ui-kc-xk-an" + _poolId + ".png", (Texture tex) =>
		{
			DesSelectImage.gameObject.SetActive(!_onShowSelectUI);
			GetComponent<CanvasGroup>().alpha = 1f;
		});
		ToggleItem.onValueChanged.AddListener(ToggleChange);
		ToggleItem.group = group;
		RedPoint.Show(RedParent);
		RedParent.gameObject.SetActive(value: false);
	}

	public void ChangeLight(bool isNew)
	{
		RedParent.gameObject.SetActive(isNew);
	}

	public void ToggleChange(bool isChange)
	{
		if (!_onShowSelectUI && isChange)
		{
			ShowSelectUI();
			if (_onSelectCallBack != null)
			{
				_onSelectCallBack(_poolId);
			}
		}
		else if (_onShowSelectUI && !isChange)
		{
			ShowDeselectUI();
		}
	}

	public void ShowSelectUI()
	{
		_onShowSelectUI = true;
		SelectImage.gameObject.SetActive(value: true);
		DesSelectImage.gameObject.SetActive(value: false);
	}

	public void ShowDeselectUI()
	{
		_onShowSelectUI = false;
		SelectImage.gameObject.SetActive(value: false);
		DesSelectImage.gameObject.SetActive(value: true);
	}
}
