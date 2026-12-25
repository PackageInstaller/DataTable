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

	public static GMAddItemView Create(Transform p1, Vector2 p2, string p3 = "GMAddItemView")
	{
		Transform transform = p1.Find(p3);
		if (!transform)
		{
			transform = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/GMAddItemView.prefab"), p1, p3: false).transform;
		}
		transform.name = p3;
		transform.SetParent(p1, worldPositionStays: false);
		(transform as RectTransform).anchoredPosition = p2;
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

	private void OnSendGMCmdEndInternal(int p1)
	{
		if (p1 == 0)
		{
			Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
		}
		if (m_onSendGMCmdEnd != null)
		{
			m_onSendGMCmdEnd(p1);
		}
	}

	private void OnEnterBtnAdd(GameObject p1)
	{
		if (EnableHoverItemDetail && (bool)TextDetail)
		{
			TextDetail.text = "ID " + ItemId;
			TextDetail.gameObject.SetActive(value: true);
		}
	}

	private void OnExitBtnAdd(GameObject p1)
	{
		if ((bool)TextDetail)
		{
			TextDetail.gameObject.SetActive(value: false);
		}
	}

	public GMAddItemView SetItemId(int p1)
	{
		ItemId = p1;
		return this;
	}

	public GMAddItemView SetEnableHoverItemDetail(bool p1)
	{
		EnableHoverItemDetail = p1;
		return this;
	}

	public GMAddItemView SetOnSendGMCmdEnd(Action<int> p1)
	{
		m_onSendGMCmdEnd = p1;
		return this;
	}

	public GMAddItemView SetAddBtnText(string p1)
	{
		if ((bool)TextAddBtn)
		{
			TextAddBtn.text = p1;
		}
		return this;
	}
}
