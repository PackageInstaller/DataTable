using System.Collections.Generic;
using System.IO;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DestinyUIHeroFettersController : UIControllerBase
{
	private UIItemList<DestinyUIHeroFettersGroupItem> m_HeroGroupToggleItems = new UIItemList<DestinyUIHeroFettersGroupItem>();

	private List<DestinyUIHeroImgItem> m_curShowHero = new List<DestinyUIHeroImgItem>();

	private Dictionary<int, DestinyUIHeroImgItem> m_HeroCtrls = new Dictionary<int, DestinyUIHeroImgItem>();

	private DestinyUIHeroFettersPropPanel m_PropCtrl;

	private ConfigDataCharacterFettersGroupInfo m_grpCfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./BackGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backbtn;

	[AutoBind("./HeroShowPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_HeroShowRoot;

	[AutoBind("./HeroShowPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_HeroShowState;

	[AutoBind("./HeroShowPanel/PoetryTxt", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPoetry;

	[AutoBind("./ListToggleScrollView/Viewport/Content/Toggle1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupItemPrefab;

	[AutoBind("./ListToggleScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_groupItemRoot;

	[AutoBind("./BackGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_backGroup;

	[AutoBind("./PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_titleGroup;

	[AutoBind("./XingYaoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_starBtn;

	[AutoBind("./XingYaoButton/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPropLevel;

	[AutoBind("./XingYaoButton/ValueText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtPropStar;

	[AutoBind("./PopInfoPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_popInfo;

	[AutoBind("./ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shareBtn;

	[AutoBind("./ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shareBtnState;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_HeroGroupToggleItems.Create(gameObject, m_groupItemRoot, m_groupItemPrefab, 12);
		m_PropCtrl = GameObjectUtility.AddControllerToGameObject<DestinyUIHeroFettersPropPanel>(m_popInfo);
		m_starBtn.OnClick.AddListener(OpenStarProp);
		m_shareBtn.OnClick.AddListener(OpenShare);
		m_shareBtnState.SetToUIStateExtra("fenxiang");
	}

	public void Show()
	{
		m_uiStateCtrl.SetToUIStateExtra("Show");
		if (m_HeroGroupToggleItems.m_ItemList.Count == 0)
		{
			foreach (KeyValuePair<int, ConfigDataCharacterFettersGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterFettersGroupInfo())
			{
				DestinyUIHeroFettersGroupItem destinyUIHeroFettersGroupItem = m_HeroGroupToggleItems.CreateItem();
				destinyUIHeroFettersGroupItem.Show(item.Value);
				destinyUIHeroFettersGroupItem.OnSelectToggle = SwitchToGroup;
			}
		}
		else
		{
			for (int i = 0; i < m_HeroGroupToggleItems.m_ItemList.Count; i++)
			{
				m_HeroGroupToggleItems.m_ItemList.get_Item(i).UpdateView();
			}
		}
		if (m_HeroGroupToggleItems.m_ItemList.Count > 0)
		{
			SwitchToGroup(m_HeroGroupToggleItems.m_ItemList.get_Item(0).m_Cfg);
		}
	}

	public void Hide()
	{
		m_uiStateCtrl.SetActiveSafely(_1: false);
	}

	private void SwitchToGroup(ConfigDataCharacterFettersGroupInfo _1)
	{
		for (int i = 0; i < m_HeroGroupToggleItems.m_ItemList.Count; i++)
		{
			m_HeroGroupToggleItems.m_ItemList.get_Item(i).SetSelect(m_HeroGroupToggleItems.m_ItemList.get_Item(i).m_Cfg == _1);
		}
		for (int j = 0; j < m_curShowHero.Count; j++)
		{
			m_curShowHero.get_Item(j).Clear();
		}
		m_curShowHero.Clear();
		ResourceManager.Instance.UnloadUnusedAssets();
		GameObject _2 = null;
		for (int k = 0; k < _1.Characters.Count; k++)
		{
			int num = _1.Characters.get_Item(k);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
			if (configDataCharacterInfo != null)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(configDataCharacterInfo.GetCharacterShowInfo().HeroPainting);
				Transform transform = FindHeroRoot(fileNameWithoutExtension, ref _2);
				if (!m_HeroCtrls.TryGetValue(num, out var value) && transform != null)
				{
					value = GameObjectUtility.AddControllerToGameObject<DestinyUIHeroImgItem>(transform.gameObject);
					m_HeroCtrls.Add(_1.Characters.get_Item(k), value);
				}
				if (value != null)
				{
					value.ShowChr(num);
					value.SetDark(PlayerContext.GamePlayer._0024ahD(num) == null);
					m_curShowHero.Add(value);
				}
			}
		}
		if (_2 != null)
		{
			m_HeroShowState.SetToUIStateExtra(_2.name);
		}
		m_PropCtrl.ShowCfg(_1);
		m_PropCtrl.SetActiveSafely(_1: false);
		m_grpCfg = _1;
		m_txtPropLevel.text = UIUtility.GetSingleChineseNumber(m_PropCtrl.m_iActiveLevel);
		m_txtPropStar.text = m_PropCtrl.m_iTotalStarCount.ToString();
		m_txtPoetry.text = ConfigDataUtils._0024kGb(_1.GroupPoetryStrKey);
	}

	private Transform FindHeroRoot(string _1, ref GameObject _1)
	{
		for (int i = 0; i < m_HeroShowRoot.transform.childCount; i++)
		{
			Transform transform = m_HeroShowRoot.transform.GetChild(i).Find(_1);
			if (transform != null)
			{
				_1 = m_HeroShowRoot.transform.GetChild(i).gameObject;
				return transform;
			}
		}
		return null;
	}

	private void OpenStarProp()
	{
		m_PropCtrl.Show();
	}

	private void OpenShare()
	{
		ShareUITask.StartTask(OnShareCaptureStart, OnShareCaptureEnd, null, OnBeforeShare, null);
	}

	private void OnBeforeShare()
	{
		PlayerContext.SendShareReq(18);
	}

	private void OnShareCaptureStart()
	{
		m_shareBtn.SetActiveSafely(_1: false);
		m_starBtn.SetActiveSafely(_1: false);
		m_groupItemRoot.SetActiveSafely(_1: false);
		m_backGroup.SetActiveSafely(_1: false);
		m_titleGroup.SetActiveSafely(_1: false);
		m_txtPoetry.SetActiveSafely(_1: true);
	}

	private void OnShareCaptureEnd()
	{
		m_groupItemRoot.SetActiveSafely(_1: true);
		m_starBtn.SetActiveSafely(_1: true);
		m_shareBtn.SetActiveSafely(_1: true);
		m_backGroup.SetActiveSafely(_1: true);
		m_titleGroup.SetActiveSafely(_1: true);
		m_txtPoetry.SetActiveSafely(_1: false);
	}
}
