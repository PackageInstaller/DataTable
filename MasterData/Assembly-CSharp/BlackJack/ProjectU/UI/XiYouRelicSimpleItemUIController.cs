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

	public static XiYouRelicSimpleItemUIController CreateUIController(Transform _1)
	{
		return UIUtility.CreateUIController<XiYouRelicSimpleItemUIController>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRelicSimpleItemPrefab.prefab", _1);
	}

	public void Init()
	{
		m_button.AddClickListener(OnClickItem);
		m_descText.OnLinkClick.AddListener(OnContentLinkTextClick);
	}

	public void UpdateView(XiyouRelicInfo _1, bool _1 = true)
	{
		UpdateView(_1._0024onb(), _1);
	}

	public void UpdateView(int _1, bool _1 = true)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(_1);
		UpdateView(configDataXiyouRelicsInfo, _1);
	}

	public void UpdateView(ConfigDataXiyouRelicsInfo _1, bool _1 = true)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		m_nameText.text = configDataItemInfo.ItemName;
		m_descText.SetContentText(configDataItemInfo.ItemDesc);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		XiYouRogueUIUtil.SetRelicRarityImage(configDataItemInfo.Rarity, m_rarityImage, null);
		m_rarityStateCtrl.SetToUIStateExtra(UIUtility.GetRarityStateName(configDataItemInfo.Rarity));
		if (_1)
		{
			m_descScrollRect.ScrollToTop();
		}
	}

	public void SetSelected(bool _1, bool _1)
	{
		m_selectStateCtrl.SetToUIStateExtra(_1 ? "Select" : "Normal", _1);
	}

	private void OnClickItem()
	{
		if (EventOnClickItem != null)
		{
			EventOnClickItem(this);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (_1.Equals("skill"))
		{
			int num = int.Parse(_1);
			SkillTypeEnum skillTypeEnum = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(num) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			CommonSkillDescUITask.StartUITask(num, skillTypeEnum);
		}
		else if (_1.Equals("buff"))
		{
			CommonSkillDescUITask.StartUITaskForSingleBuff(int.Parse(_1));
		}
		else if (_1.Equals("soushenCard"))
		{
			int num2 = int.Parse(_1);
			SouShenCardDetailUITask.StartUITask(null, 0, num2, false, false, true);
		}
	}
}
