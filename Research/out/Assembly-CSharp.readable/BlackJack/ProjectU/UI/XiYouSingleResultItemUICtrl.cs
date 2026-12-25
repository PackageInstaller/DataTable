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
		m_descText.OnLinkClick.AddListener((string p1, string p2) =>
		{
			OnContentLinkTextClick(m_descText, p1, p2);
		});
		m_descText.NeedPassClickEvent = true;
	}

	public void UpdateView(int p1, XiyouRewardEventInfo.RewardItem p2)
	{
		m_index = p1;
		if (p2.IsSelect)
		{
			this.SetActiveSafely(p2: false);
			return;
		}
		this.SetActiveSafely(p2: true);
		m_numText.text = p2.Count.ToString();
		switch (p2.Type)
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
			ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(p2.Id);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
			RefreshInfo(configDataItemInfo);
			break;
		}
		case XiyouRewardType.XiyouRewardType_RelicChest:
		{
			ConfigDataXiyouRelicChestInfo configDataXiyouRelicChestInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicChestInfo(p2.Id);
			m_nameText.text = configDataXiyouRelicChestInfo.Name;
			m_descText.text = configDataXiyouRelicChestInfo.Desc;
			m_icon.sprite = AssetUtility.GetSprite(configDataXiyouRelicChestInfo.Icon);
			break;
		}
		case XiyouRewardType.XiyouRewardType_CardPack:
		{
			ConfigDataXiyouCardPackInfo configDataXiyouCardPackInfo = ConfigDataLoader.Instance.GetConfigDataXiyouCardPackInfo(p2.Id);
			m_nameText.text = configDataXiyouCardPackInfo.Name;
			m_descText.text = configDataXiyouCardPackInfo.Desc;
			m_icon.sprite = AssetUtility.GetSprite(configDataXiyouCardPackInfo.IconRes);
			break;
		}
		}
	}

	private void RefreshInfo(ConfigDataItemInfo p1)
	{
		if (p1 != null)
		{
			m_nameText.text = p1.ItemName;
			m_descText.text = p1.ItemDesc;
			m_icon.sprite = AssetUtility.GetSprite(p1.ItemIcon);
		}
	}

	private void OnCollectClick()
	{
		if (ActionOnCollect != null)
		{
			ActionOnCollect(m_index);
		}
	}

	private void OnContentLinkTextClick(Text p1, string p2, string p3)
	{
		if (null == m_rootLayer)
		{
			m_rootLayer = transform.GetComponentInParent<UISceneLayer>();
		}
		RectTransform component = p1.GetComponent<RectTransform>();
		Vector3 vector = m_rootLayer.transform.worldToLocalMatrix.MultiplyPoint3x4(component.position);
		Vector2 p4 = ((vector.x < 0f) ? new Vector2(vector.x + 450f, 0f) : new Vector2(vector.x - 450f, 0f));
		if (p2.Equals("skill"))
		{
			CommonSkillSimpleDescUIController.ShowSkillDesc(p3, m_rootLayer.transform, p4);
		}
		else if (p2.Equals("buff"))
		{
			CommonSkillSimpleDescUIController.ShowBuffDesc(p3, m_rootLayer.transform, p4);
		}
		else if (p2.Equals("soushenCard"))
		{
			int p5 = int.Parse(p3);
			SouShenCardDetailUITask.StartUITask(null, 0, p5, p4: false, p5: false, p6: true);
		}
	}
}
