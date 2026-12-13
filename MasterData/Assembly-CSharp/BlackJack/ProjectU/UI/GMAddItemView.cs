using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMAddItemView : MonoBehaviour
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GMAddItemView.prefab";

	private Action<int> m_onSendGMCmdEnd;

	public int ItemId;

	public bool EnableHoverItemDetail;

	public Button BtnClose;

	public Button BtnAdd;

	public InputField InputCount;

	public Text TextDetail;

	public Text TextAddBtn;

	public static GMAddItemView Create(Transform _1, Vector2 _1, string _1 = "GMAddItemView")
	{
		Transform transform = _1.Find(_1);
		if (!transform)
		{
			transform = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GMAddItemView.prefab"), _1, _1: false).transform;
		}
		transform.name = _1;
		transform.SetParent(_1, worldPositionStays: false);
		(transform as RectTransform).anchoredPosition = _1;
		GMAddItemView gMAddItemView = transform.gameObject.GetComponent<GMAddItemView>();
		if (!gMAddItemView)
		{
			gMAddItemView = transform.gameObject.AddComponent<GMAddItemView>();
		}
		return gMAddItemView;
	}

	private void Start()
	{
		try
		{
			if (!BtnClose)
			{
				BtnClose = transform.Find("btnClose").GetComponent<Button>();
			}
			BtnClose.onClick.AddListener(OnBtnCloseClicked);
			if (!BtnAdd)
			{
				BtnAdd = transform.Find("btnAdd").GetComponent<Button>();
			}
			BtnAdd.onClick.AddListener(OnBtnAddClicked);
			EventTriggerListener.Get(BtnAdd.gameObject).onEnter = OnEnterBtnAdd;
			EventTriggerListener.Get(BtnAdd.gameObject).onExit = OnExitBtnAdd;
			if (!InputCount)
			{
				InputCount = transform.Find("InputField").GetComponent<InputField>();
			}
			if (!TextDetail)
			{
				TextDetail = transform.Find("TextDetail").GetComponent<Text>();
			}
			if ((bool)TextDetail)
			{
				TextDetail.gameObject.SetActive(value: false);
			}
			if (!TextAddBtn)
			{
				TextAddBtn = transform.Find("btnAdd/Text").GetComponent<Text>();
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	private void OnBtnCloseClicked()
	{
		gameObject.SetActive(value: false);
	}

	private void OnBtnAddClicked()
	{
		int.TryParse(InputCount.text, out var result);
		if (result > 0)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(ItemId);
			if (configDataItemInfo != null)
			{
				string text = $"AddItem {(int)configDataItemInfo.ItemType} {ItemId} {result}";
				Debug.Log("[GMAddItemView] Cmd: " + text);
				CommandLineModuleNet.GMCmd.SendGMCmdReq(text, OnSendGMCmdEndInternal);
			}
		}
	}

	private void OnSendGMCmdEndInternal(int _1)
	{
		if (_1 == 0)
		{
			Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
		}
		if (m_onSendGMCmdEnd != null)
		{
			m_onSendGMCmdEnd(_1);
		}
	}

	private void OnEnterBtnAdd(GameObject _1)
	{
		if (EnableHoverItemDetail && (bool)TextDetail)
		{
			TextDetail.text = "ID " + ItemId;
			TextDetail.gameObject.SetActive(value: true);
		}
	}

	private void OnExitBtnAdd(GameObject _1)
	{
		if ((bool)TextDetail)
		{
			TextDetail.gameObject.SetActive(value: false);
		}
	}

	public GMAddItemView SetItemId(int _1)
	{
		ItemId = _1;
		return this;
	}

	public GMAddItemView SetEnableHoverItemDetail(bool _1)
	{
		EnableHoverItemDetail = _1;
		return this;
	}

	public GMAddItemView SetOnSendGMCmdEnd(Action<int> _1)
	{
		m_onSendGMCmdEnd = _1;
		return this;
	}

	public GMAddItemView SetAddBtnText(string _1)
	{
		if ((bool)TextAddBtn)
		{
			TextAddBtn.text = _1;
		}
		return this;
	}
}
