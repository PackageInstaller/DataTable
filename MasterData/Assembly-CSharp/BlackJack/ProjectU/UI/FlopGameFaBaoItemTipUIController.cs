using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameFaBaoItemTipUIController : UIControllerBase
{
	public ConfigDataTearlessGateFaBaoFacultyInfo m_faBaoConf;

	public ConfigDataItemInfo m_itemConf;

	private GameObjectPoolIns m_bufPoolIns = new GameObjectPoolIns();

	public List<ConfigDataTearlessGateBufInfo> m_bufConfLst = new List<ConfigDataTearlessGateBufInfo>();

	[AutoBind("./Item/SkillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Item/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconFrame;

	[AutoBind("./Range/Image/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rangeText;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propertyGroup;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemNameText;

	[AutoBind("./PaperImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./TianYun/Image/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fireTextNum;

	public ConfigDataTearlessGateItemInfo ConfGateItemInfo { get; private set; }

	public void ShowView(ConfigDataTearlessGateFaBaoFacultyInfo _1)
	{
		m_faBaoConf = _1;
		int num = GameStaticVar.gamePlayer._0024kce(m_faBaoConf.ID);
		ConfGateItemInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateItemInfo(num);
		FlopGameUtils.GetItemBuff(num, m_bufConfLst);
		m_itemConf = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
		gameObject.SetActiveSafely(_1: true);
		ShowInternal();
	}

	public void Hide()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowInternal()
	{
		m_itemNameText.text = ConfigDataUtils._0024MGb(m_itemConf.ItemNameStrKey);
		m_iconImage.sprite = AssetUtility.GetSprite(m_itemConf.ItemIcon);
		m_descText.text = FlopGameUtils.GetFaBaoDesc(m_faBaoConf.ID);
		m_rangeText.text = ConfGateItemInfo.Field;
		int num = GameStaticVar.gamePlayer._0024edD(m_faBaoConf.ID);
		m_fireTextNum.text = num.ToString();
		CharacterUIUtility.ShowSign(ConfGateItemInfo.Sign, m_propertyGroup);
		UIUtility.SetWeakComp(m_propertyGroup.gameObject);
	}
}
