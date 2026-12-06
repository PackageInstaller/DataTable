using UnityEngine;
using UnityEngine.UI;

public class ChapterTypeItemCtrl : HotBehaviour
{
	public Image SelectIamge;

	public Image DeselectImage;

	public Text SelectItemName;

	public Text DeselectItemName;

	public Button Button;

	public GameObject Lock;

	public GameObject New;

	private int _nodeIndex;

	private bool _onShowSelectUI;

	private CallBackInt _onSelectCallBack;

	private FeatureType _featureType;

	private bool _isLock;

	private string _newCookie;

	public static ChapterTypeItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ChapterScene/ChapterTypeItem.prefab", -1, string.Empty).GetHotComponent<ChapterTypeItemCtrl>();
	}

	private void Awake()
	{
		Button.onClick.AddListener(OnSelect);
	}

	private void OnDestroy()
	{
		Button.onClick.RemoveAllListeners();
	}

	public void Init(int nodeIndex, string name, FeatureType featureType, CallBackInt onSelectCallBack)
	{
		WMResourcesHelper.LoadSpriteToImage(SelectIamge, "ChapterStoryLine", "ui-xzy-btn-l" + nodeIndex);
		SelectIamge.SetNativeSize();
		WMResourcesHelper.LoadSpriteToImage(DeselectImage, "ChapterStoryLine", "ui-xzy-btn-h" + nodeIndex);
		DeselectImage.SetNativeSize();
		_nodeIndex = nodeIndex;
		_onSelectCallBack = onSelectCallBack;
		SelectItemName.text = name;
		DeselectItemName.text = name;
		_featureType = featureType;
		_isLock = FeatureUnlockManager.FeatureLocked(featureType);
		Lock.SetActive(_isLock);
		SelectIamge.gameObject.SetActive(value: false);
		DeselectImage.gameObject.SetActive(value: true);
	}

	public void ChangeNew(string newCookie)
	{
		if (!_isLock)
		{
			_newCookie = newCookie;
			New.SetActive(bool.Parse(Cookie.GetPrivate(_newCookie, "true")));
		}
	}

	public void OnSelect()
	{
		if (_isLock)
		{
			FeatureUnlockManager.FeatureLocked(_featureType, showTips: true);
		}
		else if (!_onShowSelectUI)
		{
			ShowSelectUI();
			if (_onSelectCallBack != null)
			{
				_onSelectCallBack(_nodeIndex);
			}
		}
	}

	public void ShowSelectUI()
	{
		_onShowSelectUI = true;
		SelectIamge.gameObject.SetActive(value: true);
		DeselectImage.gameObject.SetActive(value: false);
		if (!string.IsNullOrEmpty(_newCookie) && bool.Parse(Cookie.GetPrivate(_newCookie, "true")))
		{
			Cookie.SetPrivate(_newCookie, "false");
			New.SetActive(value: false);
		}
	}

	public void ShowDeselectUI()
	{
		_onShowSelectUI = false;
		SelectIamge.gameObject.SetActive(value: false);
		DeselectImage.gameObject.SetActive(value: true);
	}
}
