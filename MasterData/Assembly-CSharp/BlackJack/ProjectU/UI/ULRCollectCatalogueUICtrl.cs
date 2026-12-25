using System;
using System.Collections;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCatalogueUICtrl : UIControllerBase
{
	private int m_catalogueId;

	private int m_activityId;

	private int m_boxId;

	private bool m_isActivity;

	private GameObjectPool<ULRCollectLevelItemUICtrl> m_levelItemPool = new GameObjectPool<ULRCollectLevelItemUICtrl>();

	[AutoBind("./DetailGroup/ListScrollView/Viewport/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_detailPanelRoot;

	[AutoBind("./DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public LayoutElement m_detailPanelLayoutElement;

	[AutoBind("./DetailGroup/ListScrollView/Viewport/LevelGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_levelItemObj;

	[AutoBind("./BookFrontImage/CompleteCenter/ChapterGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterCompText;

	[AutoBind("./BookFrontImage/NormalCenter/ChapterText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterText;

	[AutoBind("./BookFrontImage/NormalCenter/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterTitleText;

	[AutoBind("./BookFrontImage/CompleteCenter/Subtitle/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_chapterCompTitleText;

	[AutoBind("./BookFrontImage/ImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bookBackImage;

	[AutoBind("./BookFrontImage/CompleteCenter/Illustrator", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_chapterCompImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BookFrontImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./PlaceholderForBookFront", AutoBindAttribute.InitState.NotInit, false)]
	public LayoutElement m_bookFornt;

	[AutoBind("./BookFrontImage/Openstate", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showStateCtrl;

	[AutoBind("./BookFrontImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bookStateCtrl;

	[AutoBind("./DetailGroup/ListScrollView/Viewport/GetInGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogueDetailRoot;

	[AutoBind("./DetailGroup/ListScrollView/Viewport/GetInGroup/GetInButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_dialogueGoButton;

	[AutoBind("./DetailGroup/ListScrollView/Viewport/GetInGroup/GetInButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dialogueGoButtonRedMark;

	[AutoBind("./DetailGroup/ListScrollView/Viewport/GetInGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dialogueDescText;

	[AutoBind("./BookFrontImage/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPoint;

	[AutoBind("./BookFrontImage", AutoBindAttribute.InitState.NotInit, false)]
	public CanvasGroup m_group;

	public bool IsDetailPanelShow => m_stateCtrl.GetCurrentUIState().StateName == "Show";

	public int CatalogueId => m_catalogueId;

	public float BookWidth => m_bookFornt.preferredWidth;

	public float TotalWidth => m_detailPanelLayoutElement.preferredWidth + m_bookFornt.preferredWidth;

	public event Action<int> EventOnCatalogueClick;

	public event Action<bool, int, int, int> EventOnLevelItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ULRCollectLevelItemUICtrl>(m_levelItemObj);
		m_levelItemObj.SetActiveSafely(p2: false);
	}

	public void Init(bool p1)
	{
		m_isActivity = p1;
		m_button.onClick.RemoveListener(OnCatalogueItemClick);
		m_button.onClick.AddListener(OnCatalogueItemClick);
		m_dialogueGoButton.onClick.RemoveListener(OnDialogueGoButtonClick);
		m_dialogueGoButton.onClick.AddListener(OnDialogueGoButtonClick);
		m_levelItemPool.Setup(m_levelItemObj, m_detailPanelRoot);
	}

	public void UpdateItem(int p1, int p2, int p3)
	{
		m_catalogueId = p3;
		m_activityId = p1;
		m_boxId = p2;
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p3);
		ConfigDataULRCollectUIComplement configDataULRCollectUIComplement = ConfigDataLoader.Instance.GetConfigDataULRCollectUIComplement(p3);
		StringBuilder stringBuilder = new StringBuilder();
		string characterStoryName = configDataULRCollectUIComplement.CharacterStoryName;
		for (int i = 0; i < characterStoryName.Length; i++)
		{
			char value = characterStoryName.get_Chars(i);
			stringBuilder.Append(value);
			stringBuilder.Append("\n");
		}
		m_chapterCompText.SetTextSafely(configDataUnrealSeaInfo.Name);
		m_chapterText.SetTextSafely(configDataUnrealSeaInfo.Name);
		m_chapterTitleText.SetTextSafely(stringBuilder.ToString());
		m_chapterCompTitleText.SetTextSafely(configDataULRCollectUIComplement.CompChapterTitle);
		m_bookBackImage.sprite = AssetUtility.GetSprite(configDataULRCollectUIComplement.BookImage);
		m_chapterCompImage.sprite = AssetUtility.GetSprite(configDataUnrealSeaInfo.Image);
		RefreshItem();
		ShowOrHideLevelList(p1: false, p2: true);
	}

	public void RefreshItem()
	{
		int p = 0;
		bool flag = (m_isActivity ? GameStaticVar.gamePlayer._0024Rae(m_activityId, m_catalogueId, out p) : GameStaticVar.gamePlayer._0024sae(m_activityId, m_catalogueId, out p));
		bool flag2 = GameStaticVar.gamePlayer._0024Qae(m_catalogueId);
		CommonUIStateController bookStateCtrl = m_bookStateCtrl;
		string p2;
		if (flag)
		{
			p2 = (flag2 ? "Compeleted" : "Normal");
		}
		else
		{
			p2 = "Lock";
		}
		bookStateCtrl.SetToUIStateExtra(p2);
	}

	public void UpdateRedPoint(bool p1)
	{
		m_dialogueGoButtonRedMark.SetActiveSafely(p2: false);
		m_redPoint.SetActiveSafely(ULRCollectLevelUtils.HasRedPoint(m_activityId, m_catalogueId, p1));
		UIStateDesc currentUIState = m_stateCtrl.GetCurrentUIState();
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(m_catalogueId);
		if (!(currentUIState.StateName == "Show"))
		{
			return;
		}
		if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			foreach (ULRCollectLevelItemUICtrl item in m_levelItemPool.GetList())
			{
				if (item.gameObject.activeSelf)
				{
					item.UpdateRedPoint(p1);
				}
			}
			return;
		}
		m_dialogueGoButtonRedMark.SetActiveSafely(GameStaticVar.gamePlayer._0024Qae(m_catalogueId));
	}

	public void UpdateLevelList()
	{
		m_detailPanelRoot.SetActiveSafely(p2: false);
		m_dialogueDetailRoot.SetActiveSafely(p2: false);
		m_levelItemPool.Deactive();
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(m_catalogueId);
		if (configDataUnrealSeaInfo.BattleSectionId != 0)
		{
			m_detailPanelRoot.SetActiveSafely(p2: true);
			ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
			for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next))
			{
				bool p = false;
				ULRCollectLevelItemUICtrl uLRCollectLevelItemUICtrl = m_levelItemPool.Allocate(out p);
				if (p)
				{
					uLRCollectLevelItemUICtrl.Init(m_isActivity);
					uLRCollectLevelItemUICtrl.EventOnFightButtonClick = (Action<bool, int, int, int>)Delegate.Combine(uLRCollectLevelItemUICtrl.EventOnFightButtonClick, new Action<bool, int, int, int>(OnLevelItemClick));
				}
				uLRCollectLevelItemUICtrl.UpdateBattleSectionLevelItem(m_boxId, m_activityId, configDataUnrealSeaInfo.ID, configDataUnrealSeaInfo.BattleSectionId, configDataUnrealSeaLevelInfo.ID);
			}
		}
		else if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			m_dialogueDetailRoot.SetActiveSafely(p2: true);
			m_dialogueDescText.SetTextSafely(configDataUnrealSeaInfo.Scenario);
			m_dialogueGoButtonRedMark.SetActiveSafely(!GameStaticVar.gamePlayer._0024Qae(m_catalogueId));
		}
	}

	public void ShowOrHideLevelList(bool p1, bool p2)
	{
		m_stateCtrl.SetToUIStateExtra(p1 ? "Show" : "Close", p2, p3: false);
	}

	public void PlayShowState(float p1)
	{
		m_showStateCtrl.SetActiveSafely(p2: false);
		StopAllCoroutines();
		StartCoroutine(DelayPlayState(p1));
	}

	public void HideItem()
	{
		m_group.alpha = 0f;
	}

	private IEnumerator DelayPlayState(float p1)
	{
		if (p1 > 0f)
		{
			yield return new WaitForSecondsRealtime(p1);
		}
		gameObject.SetActiveSafely(p2: true);
		m_showStateCtrl.SetToUIStateExtra("Open");
	}

	private void OnCatalogueItemClick()
	{
		if (EventOnCatalogueClick != null)
		{
			EventOnCatalogueClick(m_catalogueId);
		}
	}

	private void OnLevelItemClick(bool p1, int p2, int p3, int p4)
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(p1, p2, p3, p4);
		}
	}

	private void OnDialogueGoButtonClick()
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(CatalogueId);
		if (configDataUnrealSeaInfo.DialogSectionId != 0)
		{
			OnLevelItemClick(p1: true, m_catalogueId, configDataUnrealSeaInfo.DialogSectionId, 0);
		}
	}
}
