using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSkinUIController : UIControllerBase
{
	public struct CharacterSkinItemInfo(ConfigDataCharacterGroupSkinInfo p1, ConfigDataCharacterSkinInfo p2)
	{
		public ConfigDataCharacterGroupSkinInfo m_groupConf = p1;

		public ConfigDataCharacterSkinInfo m_skinConf = p2;
	}

	private List<int> m_skinCanShowIds = new List<int>();

	private GameObject m_skinObj;

	private readonly string RedColor = "<color=red>{0}</color>/{1}";

	private readonly string GreenColor = "<color=\"#00ff00\">{0}</color>/{1}";

	public CharacterSkinShowMode m_showMode;

	private ConfigDataCharacterSkinInfo m_skinConfInfo;

	public CharacterMode m_characterMode;

	private bool m_beginBgDrag;

	private CharacterShowInfo m_characterShowInfo;

	private GameObjectPool<CharacterSkinItemUIController> m_skinItemPool = new GameObjectPool<CharacterSkinItemUIController>();

	private CharacterSkinItemUIController m_curSkinItemCtrl;

	private bool m_hasVisibleSkin = true;

	private int m_showGroupIndex;

	public VideoCtrl m_videoCtrl;

	public CharacterDialogUIController m_dialogUICtrl;

	public int m_cost;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Video", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_videoGo;

	[AutoBind("./BlackCover", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_blackCover;

	[AutoBind("./Char/0", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./HeroNamePanel/NameTextDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTextDummy;

	[AutoBind("./HeroNamePanel/QaulityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qaulityImage;

	[AutoBind("./HeroNamePanel/StarBGGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starBGGroup;

	[AutoBind("./HeroNamePanel/StarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_starGroup;

	[AutoBind("./HeroNamePanel/CvInfoGourp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cvInfoGourp;

	[AutoBind("./HeroNamePanel/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText1;

	[AutoBind("./Margin/SkinDescPanel/DescText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText1;

	[AutoBind("./Margin/SkinDescPanel/DescText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText2;

	[AutoBind("./Margin/SkinDescPanel/DescText3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText3;

	[AutoBind("./Margin/SkinDescPanel/DescText4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText4;

	[AutoBind("./Margin/SkinDescPanel/NameTextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrouptext1;

	[AutoBind("./Margin/SkinDescPanel/NameTextGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrouptext2;

	[AutoBind("./Margin/SkinDescPanel/NameTextGroup/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrouptext3;

	[AutoBind("./Margin/SkinDescPanel/NameTextGroup/Text4", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameGrouptext4;

	[AutoBind("./Margin/SkinDescPanel/NameTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_nameTextGroup;

	[AutoBind("./Margin/SkinDescPanel/TitleTextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Margin/ModelShowPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_modelShowPanel;

	[AutoBind("./Margin/ModelShowPanel/RawImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./Margin/ModelShowPanel/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_modelShowImage;

	[AutoBind("./Margin/ModelShowPanel/TouchImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_modelTouchImage;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./Margin/SkinChoosePanel", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_skinChoosePanel;

	[AutoBind("./Margin/SkinChoosePanel/Viewport/ItemList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemList;

	[AutoBind("./Dialog", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_dialog;

	[AutoBind("./HeroNamePanel/CvInfoGourp/CVText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cVText;

	[AutoBind("./StateGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateGroup;

	[AutoBind("./StateGroup/AlreadyWear", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_alreadyWear;

	[AutoBind("./StateGroup/WearButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_wearButton;

	[AutoBind("./StateGroup/BuyButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_buyButton;

	[AutoBind("./StateGroup/GetPath", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getPath;

	[AutoBind("./StateGroup/GetPath/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_getPathText;

	[AutoBind("./StateGroup/BuyButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_buyIconImage;

	[AutoBind("./StateGroup/BuyButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_buyCostText;

	[AutoBind("./StateGroup/UnlockConditionGroup/UnlockCondition/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockConditionGroupText;

	[AutoBind("./StateGroup/UnlockConditionGroup/UnlockButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_unlockButton;

	[AutoBind("./StateGroup/UnlockConditionGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_unlockConditionGroup;

	[AutoBind("./StateGroup/UnlockConditionGroup/UnlockCondition/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_unlockItem;

	[AutoBind("./StateGroup/UnlockConditionGroup/UnlockCondition/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unlockItemBtn;

	[AutoBind("./StateGroup/UnlockConditionGroup/UnlockCondition/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_unlockItemIcon;

	[AutoBind("./StateGroup/UnlockConditionGroup/UnlockCondition/IconGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_unlockItemCount;

	[AutoBind("./StateGroup/ChangeSkin", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_changeSkin;

	[AutoBind("./StateGroup/ChangeSkin/ChangeSkinGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_changeSkinGroup;

	[AutoBind("./StateGroup/ChangeSkin/ChangeSkinGroup/Skin1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skin1;

	[AutoBind("./StateGroup/ChangeSkin/ChangeSkinGroup/Skin2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skin2;

	[AutoBind("./StateGroup/ChangeSkin/ChangeSkinGroup/Skin3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_skin3;

	[AutoBind("./PanelTitle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelTitle;

	public StaticActor StaticActor
	{
		get
		{
			if (m_showMode == CharacterSkinShowMode.CharcterShow)
			{
				return m_characterShowInfo.m_info;
			}
			return m_playerContext.GamePlayer._0024snD(m_skinConfInfo.OwnCharShowInfo.OwnerCharId) as StaticActor;
		}
	}

	public ConfigDataCharacterInfo CharacterInfo
	{
		get
		{
			if (m_showMode == CharacterSkinShowMode.CharcterShow)
			{
				return m_characterShowInfo.m_confInfo;
			}
			return ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_skinConfInfo.OwnCharShowInfo.OwnerCharId);
		}
	}

	public int CurSelSkinId
	{
		get
		{
			if (!m_hasVisibleSkin)
			{
				return 0;
			}
			if (m_showMode == CharacterSkinShowMode.CharcterShow)
			{
				if (m_curSkinItemCtrl == null)
				{
					return m_characterShowInfo.m_info._0024JJC();
				}
				if (m_curSkinItemCtrl.SkinItemInfo.m_groupConf != null && IsGroupSkinVisible(m_curSkinItemCtrl.SkinItemInfo.m_groupConf, m_showGroupIndex))
				{
					return m_curSkinItemCtrl.SkinItemInfo.m_groupConf.SKinIds.get_Item(m_showGroupIndex);
				}
				return m_curSkinItemCtrl.SkinConf.ID;
			}
			if (!(m_curSkinItemCtrl == null))
			{
				return m_curSkinItemCtrl.SkinConf.ID;
			}
			return m_skinConfInfo.ID;
		}
	}

	public ConfigDataCharacterSkinInfo CurSelSkinConf
	{
		get
		{
			int curSelSkinId = CurSelSkinId;
			return ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(curSelSkinId);
		}
	}

	protected ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnClose;

	public event Action<ConfigDataCharacterSkinInfo> EventOnPutOn;

	public event Action<ConfigDataCharacterSkinInfo> EventOnBuy;

	public event Action<ConfigDataCharacterSkinInfo, CurrencyType> EventOnCurrency;

	public event Action<Vector3> EventOnOffset;

	public event Action EventOnChangeSkin;

	public UIProcess CreateShowPanelState(CharacterSkinShowMode p1)
	{
		string p2 = null;
		switch (p1)
		{
		case CharacterSkinShowMode.CharcterShow:
			p2 = "Show";
			break;
		case CharacterSkinShowMode.StoreBuy:
		case CharacterSkinShowMode.SkinShow:
			p2 = "Show1";
			break;
		case CharacterSkinShowMode.KillEffectShow:
		case CharacterSkinShowMode.StoreKillEffectShow:
			p2 = "Show2";
			break;
		case CharacterSkinShowMode.BattleEffectShow:
		case CharacterSkinShowMode.CheckBattleEffectShow:
			p2 = "Show2";
			break;
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p2, p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateClosePanelState()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(CharacterShowInfo p1, ConfigDataCharacterSkinInfo p2, CharacterSkinShowMode p3, CharacterMode p4)
	{
		m_characterShowInfo = p1;
		m_skinConfInfo = p2;
		m_showMode = p3;
		m_characterMode = p4;
		CharacterUtil.GetCanShowSkinId(ref m_skinCanShowIds);
		UpdateCardList();
		m_staticHeroWrap.SetActiveSafely(m_hasVisibleSkin);
		m_descText1.transform.parent.gameObject.SetActiveSafely(m_hasVisibleSkin);
		if (!m_hasVisibleSkin)
		{
			m_videoCtrl.TryEnd();
			m_blackCover.SetActiveSafely(p2: false);
			m_stateGroup.SetActiveSafely(p2: false);
		}
		else
		{
			UpdateBasicInfo();
			UpdateCharacterModel();
			UpdateCharacterVideo();
			UpdateStateGroup();
			UpdateGroupBtn();
		}
	}

	public void CleanCache()
	{
		m_curSkinItemCtrl = null;
		m_showGroupIndex = 0;
		m_hasVisibleSkin = true;
	}

	private void UpdateCharacterModel()
	{
		if (CurSelSkinConf != null)
		{
			m_heroWrap.SetActor(CurSelSkinConf.ID, EFlatActorRootType.ActorSkin, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
			m_heroWrap.SetNormalColor();
			m_heroWrap.Stop(0f);
		}
	}

	private void UpdateCharacterVideo()
	{
		int num = 0;
		if (CurSelSkinConf != null)
		{
			num = CurSelSkinConf.VideoId;
		}
		if (num == 0 && m_skinConfInfo != null)
		{
			num = m_skinConfInfo.VideoId;
		}
		if (num == 0 && m_characterShowInfo != null && m_characterShowInfo.m_confInfo.CharacterShowId == CurSelSkinId)
		{
			num = m_characterShowInfo.m_confInfo.GetCharacterShowInfo()?.VideoId ?? 0;
		}
		if (num == 0)
		{
			m_videoCtrl.TryEnd();
			m_blackCover.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(num);
		if (configDataCutInVideo != null)
		{
			if (m_videoGo.activeSelf)
			{
				m_videoCtrl.OnSkip();
			}
			m_videoCtrl.StartPlayVideo(configDataCutInVideo, VideoPlayEnd, p3: false);
			m_videoCtrl.CanSkip = false;
			m_videoCtrl.AutoFitScreenRatio = true;
			m_blackCover.SetActiveSafely(p2: true);
		}
	}

	private void VideoPlayEnd()
	{
		m_blackCover.SetActiveSafely(p2: false);
	}

	private void GetAllSkin(ref List<CharacterSkinItemInfo> p1)
	{
		if (m_showMode == CharacterSkinShowMode.CharcterShow)
		{
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(m_characterShowInfo.m_confInfo.ID);
			if (configDataCharacterBaseInfo != null)
			{
				foreach (int item4 in configDataCharacterBaseInfo.AllSkin)
				{
					ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(item4);
					if (configDataCharacterSkinInfo != null && !CheckOpenGmt(configDataCharacterSkinInfo.OpenGMT) && !IsSkinHiddenByGmt(configDataCharacterSkinInfo) && !CheckoutGroupForbiddenHide(configDataCharacterSkinInfo))
					{
						if (!CheckGroupValid(configDataCharacterSkinInfo))
						{
							CharacterSkinItemInfo item = new CharacterSkinItemInfo(null, configDataCharacterSkinInfo);
							p1.Add(item);
						}
						else
						{
							bool flag = false;
							foreach (CharacterSkinItemInfo item5 in p1)
							{
								if (item5.m_groupConf != null && item5.m_groupConf.Equals(configDataCharacterSkinInfo.SkinGroupConf))
								{
									flag = true;
								}
							}
							if (!flag)
							{
								CharacterSkinItemInfo item2 = new CharacterSkinItemInfo(configDataCharacterSkinInfo.SkinGroupConf, configDataCharacterSkinInfo);
								p1.Add(item2);
							}
						}
					}
				}
				return;
			}
			Debug.LogError("in UpdateCardList, get conf error !");
		}
		else
		{
			CharacterSkinItemInfo item3 = new CharacterSkinItemInfo(null, m_skinConfInfo);
			p1.Add(item3);
		}
	}

	private bool CheckGroupValid(ConfigDataCharacterSkinInfo p1)
	{
		if (p1.SkinGroupConf == null)
		{
			return false;
		}
		ConfigDataCharacterGroupSkinInfo skinGroupConf = p1.SkinGroupConf;
		int num = 1;
		foreach (int sKinId in skinGroupConf.SKinIds)
		{
			if (sKinId != p1.ID)
			{
				ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(sKinId);
				if (configDataCharacterSkinInfo != null && !CheckOpenGmt(configDataCharacterSkinInfo.OpenGMT) && !IsSkinHiddenByGmt(configDataCharacterSkinInfo) && !CheckForbidden(configDataCharacterSkinInfo))
				{
					num++;
				}
			}
		}
		return num > 1;
	}

	private bool IsSkinHiddenByGmt(ConfigDataCharacterSkinInfo p1)
	{
		if (m_showMode == CharacterSkinShowMode.CharcterShow && p1 != null)
		{
			return m_playerContext.GamePlayer._0024ZQe(p1.OwnCharShowInfo.OwnerCharId, p1.ID);
		}
		return false;
	}

	private bool IsGroupSkinVisible(ConfigDataCharacterGroupSkinInfo p1, int p2)
	{
		if (p2 >= 0 && p2 < p1.SKinIds.Count)
		{
			return !IsSkinHiddenByGmt(ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p1.SKinIds.get_Item(p2)));
		}
		return false;
	}

	private bool CheckOpenGmt(string p1)
	{
		DateTime result = DateTime.MinValue;
		if (!string.IsNullOrEmpty(p1))
		{
			DateTime.TryParse(p1, out result);
			if (result > m_playerContext.GamePlayer._0024sJD())
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckForbidden(ConfigDataCharacterSkinInfo p1)
	{
		if (m_showMode == CharacterSkinShowMode.CharcterShow && !IsGetSkin(p1.ID) && !m_skinCanShowIds.Contains(p1.ID))
		{
			return true;
		}
		return false;
	}

	private bool CheckoutGroupForbiddenHide(ConfigDataCharacterSkinInfo p1)
	{
		if (m_showMode == CharacterSkinShowMode.CharcterShow && !IsGetSkin(p1.ID) && p1.SkinGroupConf != null && p1.SkinGroupConf.SKinIds.Count > 0 && p1.SkinGroupConf.SKinIds.get_Item(0) != p1.ID)
		{
			ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p1.SkinGroupConf.SKinIds.get_Item(0));
			if (!m_skinCanShowIds.Contains(configDataCharacterSkinInfo.ID) || !m_skinCanShowIds.Contains(p1.ID))
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateCardList()
	{
		m_skinItemPool.Deactive();
		m_skinChoosePanel.SetActiveSafely(p2: true);
		int curSelectSkintId = CurSelSkinId;
		ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(curSelectSkintId);
		List<CharacterSkinItemInfo> p = new List<CharacterSkinItemInfo>();
		HashSet<int> hashSet = new HashSet<int>();
		StaticActor staticActor = StaticActor;
		GetAllSkin(ref p);
		m_hasVisibleSkin = p.Count > 0;
		m_curSkinItemCtrl = null;
		if (m_showMode == CharacterSkinShowMode.CharcterShow && (configDataCharacterSkinInfo == null || IsSkinHiddenByGmt(configDataCharacterSkinInfo)))
		{
			configDataCharacterSkinInfo = ((p.Count > 0) ? p.get_Item(0).m_skinConf : null);
			curSelectSkintId = configDataCharacterSkinInfo?.ID ?? 0;
			m_showGroupIndex = ((configDataCharacterSkinInfo != null && configDataCharacterSkinInfo.SkinGroupConf != null) ? configDataCharacterSkinInfo.SkinGroupConf.SKinIds.IndexOf(curSelectSkintId) : 0);
		}
		if (staticActor != null)
		{
			hashSet = staticActor._0024Nmd();
		}
		foreach (CharacterSkinItemInfo item in p)
		{
			ConfigDataCharacterSkinInfo skinConf = item.m_skinConf;
			bool p2 = false;
			CharacterSkinItemUIController characterSkinItemUIController = m_skinItemPool.Allocate(out p2);
			if (p2)
			{
				characterSkinItemUIController.EventOnItemClick += SkinItemClick;
			}
			bool flag = item.m_groupConf != null;
			if (m_curSkinItemCtrl == null && (curSelectSkintId == skinConf.ID || (flag && configDataCharacterSkinInfo != null && configDataCharacterSkinInfo.SkinGroupConf != null && item.m_groupConf.ID == configDataCharacterSkinInfo.SkinGroupConf.ID)))
			{
				m_curSkinItemCtrl = characterSkinItemUIController;
				if ((m_showGroupIndex == 0) & flag)
				{
					int num = item.m_groupConf.SKinIds.FindIndex((int num2) => num2 == curSelectSkintId);
					m_showGroupIndex = ((num > 0) ? num : 0);
				}
			}
			ConfigDataCharacterSkinInfo itemHeadShowSkinConf = GetItemHeadShowSkinConf(item, configDataCharacterSkinInfo);
			if (((m_curSkinItemCtrl == characterSkinItemUIController) & flag) && !IsGroupSkinVisible(item.m_groupConf, m_showGroupIndex))
			{
				m_showGroupIndex = item.m_groupConf.SKinIds.IndexOf(itemHeadShowSkinConf.ID);
			}
			bool p3 = itemHeadShowSkinConf != null && hashSet.Contains(itemHeadShowSkinConf.ID);
			bool p4 = false;
			characterSkinItemUIController.ShowItem(item, p3, p3: false, p4: false, p5: true, p6: false, itemHeadShowSkinConf);
			if (staticActor != null)
			{
				if (!flag)
				{
					p4 = itemHeadShowSkinConf != null && staticActor._0024JJC() == itemHeadShowSkinConf.ID;
				}
				else
				{
					ConfigDataCharacterSkinInfo configDataCharacterSkinInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(staticActor._0024JJC());
					if (itemHeadShowSkinConf != null && (staticActor._0024JJC() == itemHeadShowSkinConf.ID || (configDataCharacterSkinInfo2 != null && configDataCharacterSkinInfo2.SkinGroupConf != null && itemHeadShowSkinConf.SkinGroupConf != null && configDataCharacterSkinInfo2.SkinGroupConf.ID == itemHeadShowSkinConf.SkinGroupConf.ID && configDataCharacterSkinInfo2.PutInIdentityTag != 0 && configDataCharacterSkinInfo2.PutInIdentityTag == itemHeadShowSkinConf.PutInIdentityTag)))
					{
						p4 = true;
					}
				}
			}
			characterSkinItemUIController.UpdatePutOn(p4);
			characterSkinItemUIController.SetSelect(curSelectSkintId == characterSkinItemUIController.SkinConf.ID || (configDataCharacterSkinInfo != null && configDataCharacterSkinInfo.SkinGroupConf != null && configDataCharacterSkinInfo.SkinGroupConf == characterSkinItemUIController.SkinConf.SkinGroupConf));
			characterSkinItemUIController.SetForbidden(CheckForbidden(itemHeadShowSkinConf ?? skinConf));
		}
		if (m_showMode == CharacterSkinShowMode.StoreBuy || m_showMode == CharacterSkinShowMode.SkinShow)
		{
			m_skinChoosePanel.SetActiveSafely(p2: false);
		}
	}

	private ConfigDataCharacterSkinInfo GetItemHeadShowSkinConf(CharacterSkinItemInfo p1, ConfigDataCharacterSkinInfo p2)
	{
		if (p1.m_groupConf == null)
		{
			return p1.m_skinConf;
		}
		if (p2 == null || p2.SkinGroupConf == null || p2.SkinGroupConf.ID != p1.m_groupConf.ID)
		{
			return p1.m_skinConf;
		}
		if (!IsGroupSkinVisible(p1.m_groupConf, m_showGroupIndex))
		{
			return p1.m_skinConf;
		}
		return ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p1.m_groupConf.SKinIds.get_Item(m_showGroupIndex)) ?? p1.m_skinConf;
	}

	private void UpdateGroupBtn()
	{
		if (!(m_curSkinItemCtrl == null) && m_showMode == CharacterSkinShowMode.CharcterShow)
		{
			CharacterSkinItemInfo skinItemInfo = m_curSkinItemCtrl.SkinItemInfo;
			if (skinItemInfo.m_groupConf == null)
			{
				m_changeSkin.SetActiveSafely(p2: false);
				return;
			}
			m_changeSkin.SetActiveSafely(p2: true);
			m_skin1.SetActiveSafely(IsGroupSkinVisible(skinItemInfo.m_groupConf, 0));
			m_skin2.SetActiveSafely(IsGroupSkinVisible(skinItemInfo.m_groupConf, 1));
			m_skin3.SetActiveSafely(IsGroupSkinVisible(skinItemInfo.m_groupConf, 2));
			SetIndexItemSel(m_showGroupIndex);
		}
	}

	private bool IsGetSkin(int p1)
	{
		StaticActor staticActor = null;
		return (((m_showMode != CharacterSkinShowMode.CharcterShow) ? (m_playerContext.GamePlayer._0024snD(m_skinConfInfo.OwnCharShowInfo.OwnerCharId) as StaticActor) : ((m_characterMode != CharacterMode.MyCharacter) ? (m_playerContext.GamePlayer._0024snD(m_characterShowInfo.m_confInfo.ID) as StaticActor) : m_characterShowInfo.m_info))?._0024Nmd())?.Contains(p1) ?? false;
	}

	private void SetIndexItemSel(int p1)
	{
		IEnumerable<GameObject> children = m_changeSkinGroup.GetChildren();
		if (children == null)
		{
			return;
		}
		int num = 0;
		foreach (GameObject item in children)
		{
			CommonUIStateController component = item.GetComponent<CommonUIStateController>();
			if (item.activeSelf && component != null)
			{
				component.SetToUIStateExtra((p1 == num) ? "Selected" : "Unselected");
			}
			num++;
		}
	}

	private void SkinItemClick(CharacterSkinItemUIController p1)
	{
		if (m_curSkinItemCtrl == p1)
		{
			return;
		}
		if (CheckForbidden(p1.SkinConf))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SkinTip1);
			return;
		}
		m_curSkinItemCtrl = p1;
		if (EventOnChangeSkin != null)
		{
			EventOnChangeSkin();
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroWrap.Init(m_staticHeroWrap);
		m_heroWrap.actionOnClick = OnActorClick;
		m_backButton.onClick.AddListener(OnBackCb);
		m_buyButton.onClick.AddListener(OnBuyCb);
		m_wearButton.onClick.AddListener(OnPutOnCb);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterSkinItemResPath);
		m_skinItemPool.Setup(asset, m_itemList);
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialog.gameObject);
		EventTriggerDragListener orAddComponent = m_modelTouchImage.GetOrAddComponent<EventTriggerDragListener>();
		if (orAddComponent != null)
		{
			orAddComponent.onDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(orAddComponent.onDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerDrag));
			orAddComponent.onBeginDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(orAddComponent.onBeginDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerBeginDrag));
			orAddComponent.onEndDrag = (EventTriggerDragListener.VoidDelegate)Delegate.Combine(orAddComponent.onEndDrag, new EventTriggerDragListener.VoidDelegate(OnBgTriggerEndDrag));
		}
		m_skin1.onClick.AddListener(OnSkin1Cb);
		m_skin2.onClick.AddListener(OnSkin2Cb);
		m_skin3.onClick.AddListener(OnSkin3Cb);
		m_unlockItemBtn.AddClickListener(OnUnlockItemClick);
		m_videoCtrl = GameObjectUtility.AddControllerToGameObject<VideoCtrl>(m_videoGo);
		m_videoCtrl.CanSkip = false;
		m_videoCtrl.AutoFitScreenRatio = true;
	}

	private void OnBgTriggerDrag(GameObject p1, PointerEventData p2)
	{
		Vector3 vector = new Vector3(p2.delta.x, p2.delta.y);
		RectTransform component = gameObject.transform.GetComponent<RectTransform>();
		Vector2 vector2 = UIUtility.ScreenToLocalPosition(Vector2.zero, component, GetComponentInParent<Camera>());
		vector = UIUtility.ScreenToLocalPosition(vector, component, GetComponentInParent<Camera>()) - vector2;
		if (EventOnOffset != null)
		{
			EventOnOffset(vector);
		}
	}

	private void OnBgTriggerBeginDrag(GameObject p1, PointerEventData p2)
	{
		m_beginBgDrag = true;
	}

	private void OnBgTriggerEndDrag(GameObject p1, PointerEventData p2)
	{
		m_beginBgDrag = false;
	}

	private void UpdateBasicInfo()
	{
		Rarity p = CharacterInfo.Rarity;
		int p2 = CharacterInfo.InitStar;
		int num = 0;
		if (StaticActor != null)
		{
			p = StaticActor._0024aGC();
			p2 = StaticActor._0024xgC();
			num = StaticActor._0024IJC();
		}
		else
		{
			num = m_skinConfInfo.OwnCharShowInfo.OwnerCharId;
		}
		UIUtility.SetRareImg(m_qaulityImage, p, num);
		UIUtility.SetGameObjectChildrenActive(m_starGroup.gameObject, p2);
		if (CurSelSkinConf != null)
		{
			m_nameText.text = ConfigDataUtils._0024Shb(CurSelSkinConf.NameStrKey);
			string[] p3 = ConfigDataUtils._0024Shb(CurSelSkinConf.DescStrKey).Split('|');
			SetSingleText(m_descText1, 0, p3);
			SetSingleText(m_descText2, 1, p3);
			SetSingleText(m_descText3, 2, p3);
			SetSingleText(m_descText4, 3, p3);
			UIUtility.SetCharacterName(m_nameTextDummy.transform, CurSelSkinConf.OwnCharShowInfo);
			m_nameTextGroup.SetActiveSafely(p2: false);
			if (!string.IsNullOrEmpty(ConfigDataUtils._0024Shb(CurSelSkinConf.PeakLabelDescStrKey)))
			{
				SetDescVisible(p1: false);
				m_nameTextGroup.SetActiveSafely(p2: true);
				string[] p4 = ConfigDataUtils._0024Shb(CurSelSkinConf.PeakLabelDescStrKey).Split('|');
				SetSingleText(m_nameGrouptext1, 0, p4);
				SetSingleText(m_nameGrouptext2, 1, p4);
				SetSingleText(m_nameGrouptext3, 2, p4);
				SetSingleText(m_nameGrouptext4, 3, p4);
			}
			else
			{
				SetDescVisible(p1: true);
			}
			m_nameText1.text = CurSelSkinConf.OwnCharShowInfo.NamePingYing;
			m_cVText.text = ConfigDataUtils._0024Shb(CurSelSkinConf.OwnCharShowInfo.CVNameStrKey);
			m_dialogUICtrl.InitDialog(CurSelSkinConf.OwnCharShowInfo.ID, CharacterDialogUIController.DialogShowState.OverView, m_heroWrap);
		}
	}

	private void SetDescVisible(bool p1)
	{
		m_descText1.SetActiveSafely(p1);
		m_descText2.SetActiveSafely(p1);
		m_descText3.SetActiveSafely(p1);
		m_descText4.SetActiveSafely(p1);
	}

	private void UpdateStateGroup()
	{
		if (CurSelSkinConf == null)
		{
			return;
		}
		m_getPathText.text = ConfigDataUtils._0024Shb(CurSelSkinConf.SourceStrKey);
		m_buyButton.SetActiveSafely(p2: false);
		m_unlockConditionGroup.SetActiveSafely(p2: false);
		m_changeSkin.SetActiveSafely(p2: false);
		m_unlockItem.SetActiveSafely(p2: false);
		m_unlockConditionGroupText.SetActiveSafely(p2: false);
		int curSelSkinId = CurSelSkinId;
		if (m_showMode == CharacterSkinShowMode.StoreBuy)
		{
			if (m_playerContext.GamePlayer._0024END(curSelSkinId))
			{
				m_stateGroup.SetActiveSafely(p2: false);
				return;
			}
			m_stateGroup.SetToUIStateExtra("Buy");
			UpdateCostBuyBtn();
			return;
		}
		if (m_showMode == CharacterSkinShowMode.SkinShow)
		{
			m_stateGroup.SetToUIStateExtra("GetPath");
			return;
		}
		bool flag = StaticActor._0024JJC() == curSelSkinId;
		bool flag2 = StaticActor._0024Nmd().Contains(curSelSkinId);
		bool flag3 = m_characterMode == CharacterMode.MyCharacter;
		if (flag)
		{
			m_stateGroup.SetToUIStateExtra("AlreadyWear");
			return;
		}
		if (flag2)
		{
			m_stateGroup.SetToUIStateExtra("Wear");
			return;
		}
		int unlockItemId = CurSelSkinConf.UnlockItemId;
		int missionId = CurSelSkinConf.MissionId;
		if (!flag3)
		{
			m_stateGroup.SetToUIStateExtra("GetPath", p2: true);
		}
		else if (unlockItemId > 0)
		{
			m_stateGroup.SetToUIStateExtra("Condition", p2: true);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(unlockItemId);
			if (configDataItemInfo != null)
			{
				int num = GameStaticVar.gamePlayer._0024Sud(unlockItemId, configDataItemInfo.ItemType);
				int num2 = 1;
				bool flag4 = num >= num2;
				m_unlockConditionGroup.SetToUIStateExtra(flag4 ? "Unlock" : "Lock");
				m_unlockItemIcon.SetSpriteSafely(AssetUtility.GetSprite(configDataItemInfo.ItemIcon));
				m_unlockItemCount.SetTextSafely(string.Format(flag4 ? GreenColor : RedColor, num, num2));
				m_unlockItem.SetActiveSafely(p2: true);
			}
		}
		else if (missionId > 0)
		{
			m_stateGroup.SetToUIStateExtra("Condition", p2: true);
			bool flag5 = GameStaticVar.gamePlayer._0024oyD(missionId)?._0024ije() ?? false;
			m_unlockConditionGroup.SetToUIStateExtra(flag5 ? "Unlock" : "Lock");
			m_unlockConditionGroupText.text = ConfigDataUtils._0024Shb(CurSelSkinConf.SourceStrKey);
			m_unlockConditionGroupText.SetActiveSafely(p2: true);
		}
		else
		{
			m_stateGroup.SetToUIStateExtra("GetPath", p2: true);
			UpdateCostBuyBtn();
		}
	}

	private void UpdateCostBuyBtn()
	{
		m_cost = 0;
		CurrencyType p = CurrencyType.CurrencyType_Crystal;
		if (CharacterUtil.GetCharSkinCostInStore(CurSelSkinConf, ref m_cost, ref p))
		{
			m_buyButton.SetActiveSafely(p2: true);
			m_buyCostText.text = m_cost.ToString();
			UIUtility.SetItemIcon(m_buyIconImage, (int)p, ItemType.ItemType_Currency);
		}
	}

	private void SetSingleText(Text p1, int p2, string[] p3)
	{
		if (p2 < p3.Length)
		{
			p1.text = p3[p2];
		}
		else
		{
			p1.text = "";
		}
	}

	private void OnActorClick(FlatActorWrap p1)
	{
		m_dialogUICtrl.PlayOneRandomPerformance();
	}

	private void OnBackCb()
	{
		if (EventOnClose != null)
		{
			EventOnClose();
		}
	}

	private void OnPutOnCb()
	{
		if (CurSelSkinConf != null && EventOnPutOn != null)
		{
			EventOnPutOn(CurSelSkinConf);
		}
	}

	private void OnBuyCb()
	{
		if (CurSelSkinConf == null)
		{
			return;
		}
		CurrencyType p = CurrencyType.CurrencyType_SkinTicket;
		if (!CharacterUtil.GetCharSkinCostInStore(CurSelSkinConf, ref m_cost, ref p))
		{
			return;
		}
		if (m_cost > m_playerContext.GamePlayer._0024ckD(p))
		{
			if (EventOnCurrency != null)
			{
				EventOnCurrency(CurSelSkinConf, p);
			}
		}
		else if (EventOnBuy != null)
		{
			EventOnBuy(CurSelSkinConf);
		}
	}

	private void OnSkin1Cb()
	{
		SetGroupIndex(0);
	}

	private void OnSkin2Cb()
	{
		SetGroupIndex(1);
	}

	private void OnSkin3Cb()
	{
		SetGroupIndex(2);
	}

	private void SetGroupIndex(int p1)
	{
		ConfigDataCharacterGroupSkinInfo configDataCharacterGroupSkinInfo = ((m_curSkinItemCtrl != null) ? m_curSkinItemCtrl.SkinItemInfo.m_groupConf : null);
		if (configDataCharacterGroupSkinInfo != null && p1 >= 0 && p1 < configDataCharacterGroupSkinInfo.SKinIds.Count && p1 != m_showGroupIndex)
		{
			m_showGroupIndex = p1;
			if (EventOnChangeSkin != null)
			{
				EventOnChangeSkin();
			}
		}
	}

	private void OnUnlockItemClick()
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(CurSelSkinConf.UnlockItemId);
		if (configDataItemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, m_unlockItem);
		}
	}
}
