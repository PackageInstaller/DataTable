using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyUIHeroFettersPropPanel : UIControllerBase
{
	private UIItemList<DestinyUIHeroFettersItem> m_heroItems = new UIItemList<DestinyUIHeroFettersItem>();

	private ConfigDataCharacterFettersGroupInfo m_Cfg;

	public int m_iTotalStarCount;

	public int m_iActiveLevel;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./HeadGroup/IconBGImage1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconItem;

	[AutoBind("./HeadGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroIconRoot;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_TitleText;

	[AutoBind("./DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_DescText;

	[AutoBind("./StarText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_StarText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiState;

	[AutoBind("./ScrollView/Viewport/Content/TitleGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propCur;

	[AutoBind("./ScrollView/Viewport/Content/TitleGroup1/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle1;

	[AutoBind("./ScrollView/Viewport/Content/TitleGroup1/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle2;

	[AutoBind("./ScrollView/Viewport/Content/LineText1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propDesCur;

	[AutoBind("./ScrollView/Viewport/Content/LineText1/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProp1;

	[AutoBind("./ScrollView/Viewport/Content/LineText1/DescText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProp2;

	[AutoBind("./ScrollView/Viewport/Content/TitleGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propNext;

	[AutoBind("./ScrollView/Viewport/Content/TitleGroup2/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtnextTitle1;

	[AutoBind("./ScrollView/Viewport/Content/TitleGroup2/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtnextTitle2;

	[AutoBind("./ScrollView/Viewport/Content/LineText2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propDesNext;

	[AutoBind("./ScrollView/Viewport/Content/LineText2/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtnextProp1;

	[AutoBind("./ScrollView/Viewport/Content/LineText2/DescText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtnextProp2;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroItems.Create(gameObject, m_heroIconRoot, m_heroIconItem, 10);
		m_closeBtn.OnClick.AddListener(Close);
	}

	public void Close()
	{
		m_uiState.SetToUIStateExtra("Close");
	}

	public void Show()
	{
		m_uiState.SetToUIStateExtra("Show");
	}

	public void ShowCfg(ConfigDataCharacterFettersGroupInfo _1)
	{
		m_Cfg = _1;
		m_heroItems.ClearItem();
		int num = 0;
		for (int i = 0; i < m_Cfg.Characters.Count; i++)
		{
			DestinyUIHeroFettersItem destinyUIHeroFettersItem = m_heroItems.CreateItem();
			IStaticActor staticActor = PlayerContext.GamePlayer._0024ahD(m_Cfg.Characters.get_Item(i));
			destinyUIHeroFettersItem.Show(m_Cfg.Characters.get_Item(i), staticActor);
			if (staticActor != null)
			{
				num += staticActor._0024FbC();
			}
		}
		m_iTotalStarCount = num;
		m_TitleText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		m_DescText.text = ConfigDataUtils._0024kGb(_1.DescStrKey);
		m_StarText.text = num.ToString();
		CharacterFetterInfo characterFetterInfo = PlayerContext.GamePlayer._0024UhD(_1.ID);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		if (characterFetterInfo.StarIndex >= 0)
		{
			num2 = _1.ConditionInfo.get_Item(characterFetterInfo.StarIndex).PropertyGroupId;
			num4 = characterFetterInfo.StarIndex;
			if (characterFetterInfo.StarIndex + 1 < _1.ConditionInfo.Count)
			{
				num5 = characterFetterInfo.StarIndex + 1;
				num3 = _1.ConditionInfo.get_Item(characterFetterInfo.StarIndex + 1).PropertyGroupId;
			}
		}
		else if (_1.ConditionInfo.Count > 0)
		{
			num3 = _1.ConditionInfo.get_Item(0).PropertyGroupId;
			num5 = 0;
		}
		m_iActiveLevel = characterFetterInfo.StarIndex + 1;
		if (num2 > 0)
		{
			m_propCur.SetActiveSafely(_1: true);
			m_propDesCur.SetActiveSafely(_1: true);
			ConfigDataCommonPropertyGroupInfo configDataCommonPropertyGroupInfo = ConfigDataLoader.Instance.GetConfigDataCommonPropertyGroupInfo(num2);
			if (configDataCommonPropertyGroupInfo != null)
			{
				if (configDataCommonPropertyGroupInfo.Properties.Count > 0)
				{
					ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)configDataCommonPropertyGroupInfo.Properties.get_Item(0).Id);
					m_txtProp1.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey) + " + " + CharacterUtil.GetPropertyValueById((int)configDataCommonPropertyGroupInfo.Properties.get_Item(0).Id, configDataCommonPropertyGroupInfo.Properties.get_Item(0).Value);
				}
				else
				{
					m_txtProp1.text = "";
				}
				if (configDataCommonPropertyGroupInfo.Properties.Count > 1)
				{
					ConfigDataPropertiesInfo configDataPropertiesInfo2 = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)configDataCommonPropertyGroupInfo.Properties.get_Item(1).Id);
					m_txtProp2.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo2.NameStrKey) + " + " + CharacterUtil.GetPropertyValueById((int)configDataCommonPropertyGroupInfo.Properties.get_Item(1).Id, configDataCommonPropertyGroupInfo.Properties.get_Item(1).Value);
				}
				else
				{
					m_txtProp2.text = "";
				}
			}
			m_txtTitle1.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FetterLevel), num4 + 1);
			m_txtTitle2.text = _1.ConditionInfo.get_Item(num4).P1.ToString();
		}
		else
		{
			m_propCur.SetActiveSafely(_1: false);
			m_propDesCur.SetActiveSafely(_1: false);
		}
		if (num3 > 0)
		{
			m_propNext.SetActiveSafely(_1: true);
			m_propDesNext.SetActiveSafely(_1: true);
			m_txtnextTitle1.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FetterLevel), num5 + 1);
			m_txtnextTitle2.text = _1.ConditionInfo.get_Item(num5).P1.ToString();
			ConfigDataCommonPropertyGroupInfo configDataCommonPropertyGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataCommonPropertyGroupInfo(num3);
			if (configDataCommonPropertyGroupInfo2 != null)
			{
				if (configDataCommonPropertyGroupInfo2.Properties.Count > 0)
				{
					ConfigDataPropertiesInfo configDataPropertiesInfo3 = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)configDataCommonPropertyGroupInfo2.Properties.get_Item(0).Id);
					m_txtnextProp1.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo3.NameStrKey) + " + " + CharacterUtil.GetPropertyValueById((int)configDataCommonPropertyGroupInfo2.Properties.get_Item(0).Id, configDataCommonPropertyGroupInfo2.Properties.get_Item(0).Value);
				}
				else
				{
					m_txtnextProp1.text = "";
				}
				if (configDataCommonPropertyGroupInfo2.Properties.Count > 1)
				{
					ConfigDataPropertiesInfo configDataPropertiesInfo4 = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)configDataCommonPropertyGroupInfo2.Properties.get_Item(1).Id);
					m_txtnextProp2.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo4.NameStrKey) + " + " + CharacterUtil.GetPropertyValueById((int)configDataCommonPropertyGroupInfo2.Properties.get_Item(1).Id, configDataCommonPropertyGroupInfo2.Properties.get_Item(1).Value);
				}
				else
				{
					m_txtnextProp2.text = "";
				}
			}
		}
		else
		{
			m_propNext.SetActiveSafely(_1: false);
			m_propDesNext.SetActiveSafely(_1: false);
		}
	}
}
