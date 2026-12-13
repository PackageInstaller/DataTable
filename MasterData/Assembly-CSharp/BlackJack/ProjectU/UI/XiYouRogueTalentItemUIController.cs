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

	public void UpdateItem(int _1)
	{
		m_talentId = _1;
		ConfigDataXiyouFacultyInfo configDataXiyouFacultyInfo = ConfigDataLoader.Instance.GetConfigDataXiyouFacultyInfo(_1);
		if (configDataXiyouFacultyInfo == null)
		{
			return;
		}
		m_image.sprite = AssetUtility.GetSprite(configDataXiyouFacultyInfo.Icon);
		m_grayImage.sprite = AssetUtility.GetSprite(configDataXiyouFacultyInfo.IconGray);
		ItemInfo itemInfo = ((configDataXiyouFacultyInfo.NeedItems.Count > 0) ? configDataXiyouFacultyInfo.NeedItems.get_Item(0) : null);
		int _2 = 0;
		GameStaticVar.gamePlayer._0024MFe(m_talentId, out _2);
		bool flag = _2 == 14580;
		bool flag2 = GameStaticVar.gamePlayer._0024NFe(m_talentId, out _2);
		bool flag3 = GameStaticVar.gamePlayer._0024MFe(m_talentId, out _2);
		if (itemInfo != null && !flag)
		{
			m_valueRoot.SetActiveSafely(_1: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemInfo.ItemId);
			m_currencyImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
			long num = ((configDataItemInfo.ItemType == ItemType.ItemType_Currency) ? GameStaticVar.gamePlayer._0024ajD((CurrencyType)configDataItemInfo.ID) : GameStaticVar.gamePlayer._0024Qtd(configDataItemInfo.ID, configDataItemInfo.ItemType));
			m_currencyText.text = $"{num}/{itemInfo.Count.ToString()}";
		}
		else
		{
			m_valueRoot.SetActiveSafely(_1: false);
		}
		m_lockText.text = ((_2 == 14582) ? string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_XiyouTalentTotalLevelRequireTip), configDataXiyouFacultyInfo.UnlockFacultyTotalLevel) : configDataXiyouFacultyInfo.UnlockTip);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag2)
		{
			if (flag)
			{
				text = "Normal";
			}
			else
			{
				text = (flag3 ? "Obtainable" : "Gray");
			}
		}
		else
		{
			text = "Lock";
		}
		stateCtrl.SetToUIStateExtra(text);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_talentId);
		}
	}
}
