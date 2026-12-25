using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRelicSimpleItemUIController : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRelicSimpleItemPrefab.prefab";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./Dummy/Root/Detail/TopGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Dummy/Root/Detail/TopGroup/FontImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	[AutoBind("./Dummy/Root/Detail/ScrollView/TopText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Dummy/Root/Detail/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_descText;

	[AutoBind("./Dummy/Root/Detail/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_descScrollRect;

	[AutoBind("./Dummy/Root/QualityState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rarityStateCtrl;

	[AutoBind("./Dummy/SelectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectStateCtrl;

	public int Index { get; set; }

	public event Action<XiYouRelicSimpleItemUIController> EventOnClickItem;

	public static XiYouRelicSimpleItemUIController CreateUIController(Transform p1)
	{
		return UIUtility.CreateUIController<XiYouRelicSimpleItemUIController>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRelicSimpleItemPrefab.prefab", p1);
	}

	public void Init()
	{
		m_button.AddClickListener(OnClickItem);
		m_descText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void UpdateView(XiyouRelicInfo p1, bool p2 = true)
	{
		UpdateView(p1._0024XNb(), p2);
	}

	public void UpdateView(int p1, bool p2 = true)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(p1);
		UpdateView(configDataXiyouRelicsInfo, p2);
	}

	public void UpdateView(ConfigDataXiyouRelicsInfo p1, bool p2 = true)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ItemId);
		m_nameText.text = configDataItemInfo.ItemName;
		m_descText.SetContentText(configDataItemInfo.ItemDesc);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		XiYouRogueUIUtil.SetRelicRarityImage(configDataItemInfo.Rarity, m_rarityImage, null);
		m_rarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataItemInfo.Rarity));
		if (p2)
		{
			m_descScrollRect.ScrollToTop();
		}
	}

	public void SetSelected(bool p1, bool p2)
	{
		m_selectStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Normal", p2);
	}

	private void OnClickItem()
	{
		if (EventOnClickItem != null)
		{
			EventOnClickItem(this);
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (p1.Equals("skill"))
		{
			int p3 = int.Parse(p2);
			SkillTypeEnum p4 = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			CommonSkillDescUITask.StartUITask(p3, p4);
		}
		else if (p1.Equals("buff"))
		{
			CommonSkillDescUITask.StartUITaskForSingleBuff(int.Parse(p2));
		}
		else if (p1.Equals("soushenCard"))
		{
			int p5 = int.Parse(p2);
			SouShenCardDetailUITask.StartUITask(null, 0, p5, p4: false, p5: false, p6: true);
		}
	}
}
