using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueTalentItemUIController : UIControllerBase
{
	private int m_talentId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public Button m_button;

	[AutoBind("./ValueGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_currencyImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./IconImage_Gray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_grayImage;

	[AutoBind("./ValueGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currencyText;

	[AutoBind("./LockGroup/TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	[AutoBind("./ValueGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_valueRoot;

	public int TalentId => m_talentId;

	public event Action<int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_button == null)
		{
			gameObject.AddComponent<EmptyImage>();
			m_button = gameObject.AddComponent<Button>();
		}
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateItem(int p1)
	{
		m_talentId = p1;
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(p1);
		if (configDataXiyouFacultyInfo == null)
		{
			return;
		}
		m_image.sprite = AssetUtility.GetSprite(configDataXiyouFacultyInfo.Icon);
		m_grayImage.sprite = AssetUtility.GetSprite(configDataXiyouFacultyInfo.IconGray);
		ItemInfo itemInfo = ((configDataXiyouFacultyInfo.NeedItems.Count > 0) ? configDataXiyouFacultyInfo.NeedItems.get_Item(0) : null);
		int p2 = 0;
		GameStaticVar.gamePlayer._0024xGe(m_talentId, out p2);
		bool flag = p2 == 14580;
		bool flag2 = GameStaticVar.gamePlayer._0024yGe(m_talentId, out p2);
		bool flag3 = GameStaticVar.gamePlayer._0024xGe(m_talentId, out p2);
		if (itemInfo != null && !flag)
		{
			m_valueRoot.SetActiveSafely(p2: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			m_currencyImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			long num = ((configDataItemInfo.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ckD((CurrencyType)configDataItemInfo.ID) : GameStaticVar.gamePlayer._0024Sud(configDataItemInfo.ID, configDataItemInfo.ItemType));
			m_currencyText.text = $"{num}/{itemInfo.Count.ToString()}";
		}
		else
		{
			m_valueRoot.SetActiveSafely(p2: false);
		}
		m_lockText.text = ((p2 == 14582) ? string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XiyouTalentTotalLevelRequireTip), configDataXiyouFacultyInfo.UnlockFacultyTotalLevel) : configDataXiyouFacultyInfo.UnlockTip);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p3;
		if (flag2)
		{
			if (flag)
			{
				p3 = "Normal";
			}
			else
			{
				p3 = (flag3 ? "Obtainable" : "Gray");
			}
		}
		else
		{
			p3 = "Lock";
		}
		stateCtrl.SetToUIStateExtra(p3);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_talentId);
		}
	}
}
