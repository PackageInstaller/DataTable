using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SelectCardUIShowEffectCtrl : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public Action<bool> ShowOrHideShare;

	public BagItem m_curShow;

	public List<BagItem> m_drawItems = new List<BagItem>();

	public ConfigDataCharacterInfo m_curShowPerformanceChr;

	public ConfigDataCharacterInfo m_curShowChr;

	public bool m_showNext;

	private bool m_isNewURLVideoPlay;

	public float m_showNextTimer;

	private VideoCtrl m_videoCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./Char/0/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/0/Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./Char/CharColor", AutoBindAttribute.InitState.NotInit, false)]
	public Graphic m_imgChrColor;

	[AutoBind("./QualityGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQuality;

	[AutoBind("./QualityGroup/QualityImage/AddImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgQualityAdd;

	[AutoBind("./NameGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_careerImg;

	[AutoBind("./NameGroup/New", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_newSign;

	[AutoBind("./NameGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./NameGroup/PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./SkipButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSkip;

	[AutoBind("./QualityGroup", AutoBindAttribute.InitState.NotInit, false)]
	public SpriteOperation m_spriteOp;

	[AutoBind("./DialogGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dlgGroup;

	[AutoBind("./DialogGroup/BGImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDlg;

	[AutoBind("./ShareGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sharegroup;

	[AutoBind("./ShareGroup/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sharebtn;

	[AutoBind("./ShareGroup/ShareButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_sharebtnState;

	[AutoBind("./Video", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_videoGo;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public event Action EventOnEffectEnd;

	public void ShowDrawReward(List<BagItem> p1)
	{
		m_drawItems.Clear();
		m_drawItems.AddRange(p1);
		m_showNext = true;
	}

	public UIProcess CreateShowUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			p1(obj: true);
			UpdateShowDrawResult();
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> p1) =>
		{
			gameObject.SetActive(value: false);
			p1(obj: true);
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnSkip.onClick.AddListener(EndShow);
		m_sharebtn.onClick.AddListener(OnShare);
		if (m_sharebtnState != null)
		{
			m_sharebtnState.SetToUIStateExtra("baocun");
		}
		m_heroWrap.Init(m_staticHeroWrap);
		m_videoCtrl = GameObjectUtility.AddControllerToGameObject<VideoCtrl>(m_videoGo);
		m_videoCtrl.CanSkip = false;
		m_videoCtrl.AutoFitScreenRatio = true;
	}

	public void EndShow()
	{
		int num = IndexURlCharacterIsNew();
		if (num >= 0)
		{
			ShowNextRewardItem(num);
		}
		else if (EventOnEffectEnd != null)
		{
			EventOnEffectEnd();
		}
	}

	public void OnShare()
	{
		ShareUITask.StartSingleCardTask(OnShareStart, OnShareEnd, null, OnBeforeShare, null, m_curShowChr);
	}

	private void OnShareStart()
	{
		m_sharegroup.SetActive(value: false);
		m_btnSkip.SetActiveSafely(p2: false);
	}

	private void OnShareEnd()
	{
		m_sharegroup.SetActive(value: true);
		m_btnSkip.SetActiveSafely(p2: true);
	}

	private void OnBeforeShare()
	{
		PlayerContext.SendShareReq(15);
	}

	private void PlayNewPerformance(ConfigDataCharacterInfo p1)
	{
		m_dlgGroup.SetActiveSafely(p2: true);
		ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = null;
		if (p1.GetCharacterShowInfo() == null)
		{
			return;
		}
		int gachaPerfermanceId = p1.GetCharacterShowInfo().GachaPerfermanceId;
		ConfigDataPerformanceInfo configDataPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataPerformanceInfo(gachaPerfermanceId);
		if (configDataPerformanceInfo != null && configDataPerformanceInfo.CharacterPerformances_ID.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, configDataPerformanceInfo.CharacterPerformances_ID.Count);
			configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(configDataPerformanceInfo.CharacterPerformances_ID.get_Item(index));
			if (configDataCharacterPerformanceInfo != null)
			{
				m_heroWrap.Play(configDataCharacterPerformanceInfo.Animation, 0.2f);
				AudioPlayUtility.PlaySpeechSound(configDataCharacterPerformanceInfo.Voice);
				m_txtDlg.text = ConfigDataUtils._0024Shb(configDataCharacterPerformanceInfo.WordStrKey);
				Debug.Log("Playperfromance");
			}
		}
	}

	private void ShowRewardItem(BagItem p1)
	{
		m_curShow = p1;
		m_dlgGroup.SetActiveSafely(p2: false);
		m_curShowPerformanceChr = (m_curShowChr = null);
		if (p1.m_type == ItemType.ItemType_Character || p1.m_type == ItemType.ItemType_CharacterFragment)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = null;
			if (p1.m_type == ItemType.ItemType_Character)
			{
				configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.m_itemId);
				m_curShowPerformanceChr = (m_curShowChr = configDataCharacterInfo);
				if (p1.m_itemId == 100112700)
				{
					Singleton<SDKProxy>.Instance.Event(126);
				}
			}
			else if (p1.m_type == ItemType.ItemType_CharacterFragment)
			{
				foreach (KeyValuePair<int, ConfigDataCharacterBaseInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataCharacterBaseInfo())
				{
					ConfigDataCharacterBaseInfo value = item.Value;
					if (value.FragmentItem_ID == p1.m_itemId)
					{
						configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(value.ID);
						break;
					}
				}
			}
			if (configDataCharacterInfo == null)
			{
				m_showNext = true;
				return;
			}
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(configDataCharacterInfo.ID);
			string p2 = "1Star";
			if (configDataCharacterBaseInfo.IsCollection)
			{
				p2 = "3Star_ULP";
			}
			else if (configDataCharacterInfo.Rarity == Rarity.Rarity_SSR)
			{
				p2 = "3Star";
			}
			else if (configDataCharacterInfo.Rarity == Rarity.Rarity_SR)
			{
				p2 = "2Star";
			}
			m_spriteOp.SetSprite((int)(configDataCharacterInfo.Rarity - 1));
			m_showNextTimer = 0f;
			m_commonUIState.SetToUIStateExtra(p2);
			m_txtName.text = ConfigDataUtils._0024Shb(configDataCharacterInfo.NameStrKey);
			ActorSignCareerCtrl.SetInfo(configDataCharacterInfo.ID, m_propertyDummy);
			UIUtility.SetRareImg(m_imgQuality, configDataCharacterInfo.Rarity, configDataCharacterInfo.ID);
			m_imgQualityAdd.sprite = m_imgQuality.sprite;
			bool p3 = p1.m_type == ItemType.ItemType_Character;
			m_newSign.SetActiveSafely(p3);
			m_sharegroup.SetActiveSafely(p3);
			UpdateCharacterVideo(configDataCharacterInfo, p3);
			m_heroWrap.SetActor(configDataCharacterInfo.ID, EFlatActorRootType.None);
			m_heroWrap.SetColor(m_imgChrColor.color);
		}
		else
		{
			m_showNext = true;
		}
	}

	private void UpdateCharacterVideo(ConfigDataCharacterInfo p1, bool p2)
	{
		ConfigDataCharacterShowInfo characterShowInfo = p1.GetCharacterShowInfo();
		if (characterShowInfo == null || characterShowInfo.VideoId == 0)
		{
			return;
		}
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(characterShowInfo.VideoId);
		if (configDataCutInVideo != null)
		{
			if (m_videoGo.activeSelf)
			{
				m_videoCtrl.OnSkip();
			}
			m_videoCtrl.StartPlayVideo(configDataCutInVideo, VideoPlayEnd, p3: false);
			m_videoCtrl.CanSkip = !p2;
			m_videoCtrl.AutoFitScreenRatio = true;
			m_isNewURLVideoPlay = true;
		}
	}

	private void VideoPlayEnd()
	{
		m_isNewURLVideoPlay = false;
	}

	private void Update()
	{
		UpdateShowDrawResult();
	}

	private void UpdateShowDrawResult()
	{
		if (!m_showNext)
		{
			m_heroWrap.SetColor(m_imgChrColor.color);
			if (!m_isNewURLVideoPlay)
			{
				m_showNextTimer += Time.deltaTime;
			}
			if (m_showNextTimer > 100000f)
			{
				m_showNextTimer = 0f;
				m_showNext = true;
			}
			else if (m_showNextTimer > 3.5f && m_curShowPerformanceChr != null)
			{
				PlayNewPerformance(m_curShowPerformanceChr);
				m_curShowPerformanceChr = null;
			}
		}
		else if (m_drawItems.Count == 0)
		{
			EndShow();
		}
		else
		{
			ShowNextRewardItem();
		}
	}

	private void ShowNextRewardItem(int p1 = 0)
	{
		m_showNext = false;
		BagItem p2 = m_drawItems.get_Item(p1);
		int count = m_drawItems.Count;
		for (int i = 0; i <= p1 && i < count; i++)
		{
			m_drawItems.RemoveAt(0);
		}
		m_heroWrap.SetColor(Color.black);
		ShowRewardItem(p2);
	}

	public void OnPointerClick(PointerEventData p1)
	{
		if (!m_isNewURLVideoPlay && m_showNextTimer > 0.5f)
		{
			m_showNextTimer = 0f;
			m_showNext = true;
		}
	}

	private int IndexURlCharacterIsNew()
	{
		return CharacterUtil.IndexURLCollectionInBagItems(m_drawItems);
	}
}
