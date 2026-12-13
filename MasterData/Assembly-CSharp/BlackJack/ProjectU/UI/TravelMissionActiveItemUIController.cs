using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelMissionActiveItemUIController : UIControllerBase
{
	private int m_id;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./TagGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_value;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redMask;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public event Action<int, GameObject> EventOnButtonClick;

	public void Init()
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int _1)
	{
		m_id = _1;
		ConfigDataSouShenActiveTaskRewardInfo configDataSouShenActiveTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenActiveTaskRewardInfo(m_id);
		ActiveRewardInfo activeRewardInfo = ((configDataSouShenActiveTaskRewardInfo.Rewards.Count > 0) ? configDataSouShenActiveTaskRewardInfo.Rewards.get_Item(0) : null);
		if (activeRewardInfo != null)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(activeRewardInfo.ItemId);
			m_image.sprite = AssetUtility.GetSprite(configDataItemInfo?.ItemIcon);
			m_numText.SetTextSafely(activeRewardInfo.Num);
			m_value.SetTextSafely(configDataSouShenActiveTaskRewardInfo.ActiveNum);
		}
	}

	public void RefreshItem(int _1, int _1)
	{
		ConfigDataSouShenActiveTaskRewardInfo configDataSouShenActiveTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenActiveTaskRewardInfo(m_id);
		string text = "Normal";
		if (_1 >= configDataSouShenActiveTaskRewardInfo.ActiveNum)
		{
			text = "Acquire";
		}
		else if (_1 >= configDataSouShenActiveTaskRewardInfo.ActiveNum)
		{
			text = "Tip";
		}
		m_stateCtrl.SetToUIStateExtra(text);
	}

	public void UpdatePos(int _1)
	{
		ConfigDataSouShenActiveTaskRewardInfo configDataSouShenActiveTaskRewardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenActiveTaskRewardInfo(m_id);
		float x = (gameObject.transform.parent as RectTransform).rect.width * ((float)configDataSouShenActiveTaskRewardInfo.ActiveNum * 1f) / (float)_1;
		RectTransform obj = gameObject.transform as RectTransform;
		Vector2 anchoredPosition = obj.anchoredPosition;
		anchoredPosition.x = x;
		obj.anchoredPosition = anchoredPosition;
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_id, gameObject);
		}
	}
}
