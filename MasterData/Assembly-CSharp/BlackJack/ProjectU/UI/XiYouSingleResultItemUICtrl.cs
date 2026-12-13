using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouSingleResultItemUICtrl : UIControllerBase
{
	public Action<int> ActionOnCollect;

	private UISceneLayer m_rootLayer;

	private int m_index;

	[AutoBind("./IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./IconDummy/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_descText;

	[AutoBind("./ChooseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_collectBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_collectBtn.OnClick.AddListener(OnCollectClick);
		m_descText.OnLinkClick.AddListener((string text, string text2) =>
		{
			OnContentLinkTextClick(m_descText, text, text2);
		});
		m_descText.NeedPassClickEvent = true;
	}

	public void UpdateView(int _1, XiyouRewardEventInfo.RewardItem _1)
	{
		m_index = _1;
		if (_1.IsSelect)
		{
			this.SetActiveSafely(_1: false);
			return;
		}
		this.SetActiveSafely(_1: true);
		m_numText.text = _1.Count.ToString();
		switch (_1.Type)
		{
		case XiyouRewardType.XiyouRewardType_Gold:
		{
			ConfigDataItemInfo configDataItemInfo3 = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataXiyouConstInfo.ConstValue.GoldItemId);
			RefreshInfo(configDataItemInfo3);
			break;
		}
		case XiyouRewardType.XiyouRewardType_PackCoin:
		{
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(ConfigDataXiyouConstInfo.ConstValue.PackCoinItemId);
			RefreshInfo(configDataItemInfo2);
			break;
		}
		case XiyouRewardType.XiyouRewardType_Relic:
		{
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(_1.Id);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
			RefreshInfo(configDataItemInfo);
			break;
		}
		case XiyouRewardType.XiyouRewardType_RelicChest:
		{
			ConfigDataXiyouRelicChestInfo configDataXiyouRelicChestInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicChestInfo(_1.Id);
			m_nameText.text = configDataXiyouRelicChestInfo.Name;
			m_descText.text = configDataXiyouRelicChestInfo.Desc;
			m_icon.sprite = AssetUtility.GetSprite(configDataXiyouRelicChestInfo.Icon);
			break;
		}
		case XiyouRewardType.XiyouRewardType_CardPack:
		{
			ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(_1.Id);
			m_nameText.text = configDataXiyouCardPackInfo.Name;
			m_descText.text = configDataXiyouCardPackInfo.Desc;
			m_icon.sprite = AssetUtility.GetSprite(configDataXiyouCardPackInfo.IconRes);
			break;
		}
		}
	}

	private void RefreshInfo(ConfigDataItemInfo _1)
	{
		if (_1 != null)
		{
			m_nameText.text = _1.ItemName;
			m_descText.text = _1.ItemDesc;
			m_icon.sprite = AssetUtility.GetSprite(_1.ItemIcon);
		}
	}

	private void OnCollectClick()
	{
		if (ActionOnCollect != null)
		{
			ActionOnCollect(m_index);
		}
	}

	private void OnContentLinkTextClick(Text _1, string _1, string _1)
	{
		if (null == m_rootLayer)
		{
			m_rootLayer = transform.GetComponentInParent<UISceneLayer>();
		}
		RectTransform component = _1.GetComponent<RectTransform>();
		Vector3 vector = m_rootLayer.transform.worldToLocalMatrix.MultiplyPoint3x4(component.position);
		Vector2 vector2 = ((vector.x < 0f) ? new Vector2(vector.x + 450f, 0f) : new Vector2(vector.x - 450f, 0f));
		if (_1.Equals("skill"))
		{
			CommonSkillSimpleDescUIController.ShowSkillDesc(_1, m_rootLayer.transform, vector2);
		}
		else if (_1.Equals("buff"))
		{
			CommonSkillSimpleDescUIController.ShowBuffDesc(_1, m_rootLayer.transform, vector2);
		}
		else if (_1.Equals("soushenCard"))
		{
			int num = int.Parse(_1);
			SouShenCardDetailUITask.StartUITask(null, 0, num, false, false, true);
		}
	}
}
