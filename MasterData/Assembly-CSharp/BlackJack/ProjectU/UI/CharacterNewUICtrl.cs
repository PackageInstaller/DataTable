using System;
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

public sealed class CharacterNewUICtrl : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public Action<bool> ShowOrHideShare;

	public float m_fShowTimer;

	public ConfigDataCharacterInfo m_curShowChr;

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

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public event Action EventOnEffectEnd;

	public UIProcess CreateShowUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			action(obj: true);
			UpdateShowDrawResult();
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnSkip.onClick.AddListener(EndShow);
		m_sharebtn.onClick.AddListener(OnShare);
		if (m_sharebtnState != null)
		{
			m_sharebtnState.SetToUIStateExtra("fenxiang");
		}
		m_heroWrap.Init(m_staticHeroWrap);
	}

	public void EndShow()
	{
		if (EventOnEffectEnd != null)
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
		m_btnSkip.SetActiveSafely(_1: false);
	}

	private void OnShareEnd()
	{
		m_sharegroup.SetActive(value: true);
		m_btnSkip.SetActiveSafely(_1: true);
	}

	private void OnBeforeShare()
	{
		PlayerContext.SendShareReq(15);
	}

	public void PlayNewPerformance(ConfigDataCharacterInfo _1)
	{
		m_dlgGroup.SetActiveSafely(_1: true);
		ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = null;
		if (_1.GetCharacterShowInfo() == null)
		{
			return;
		}
		int gachaPerfermanceId = _1.GetCharacterShowInfo().GachaPerfermanceId;
		ConfigDataPerformanceInfo configDataPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataPerformanceInfo(gachaPerfermanceId);
		if (configDataPerformanceInfo != null && configDataPerformanceInfo.CharacterPerformances_ID.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, configDataPerformanceInfo.CharacterPerformances_ID.Count);
			configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(configDataPerformanceInfo.CharacterPerformances_ID.get_Item(index));
			if (configDataCharacterPerformanceInfo != null)
			{
				m_heroWrap.Play(configDataCharacterPerformanceInfo.Animation, 0.2f);
				AudioPlayUtility.PlaySpeechSound(configDataCharacterPerformanceInfo.Voice);
				m_txtDlg.text = ConfigDataUtils._0024kGb(configDataCharacterPerformanceInfo.WordStrKey);
				Debug.Log("Playperfromance");
			}
		}
	}

	public void ShowChr(int _1)
	{
		m_curShowChr = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (m_curShowChr == null)
		{
			return;
		}
		m_dlgGroup.SetActiveSafely(_1: false);
		string text = "1Star";
		if (m_curShowChr.Rarity == Rarity.Rarity_SSR)
		{
			text = "3Star";
			if (CharacterUtil.IsURLCollectionChr(_1))
			{
				text = "3Star_ULP";
			}
		}
		else if (m_curShowChr.Rarity == Rarity.Rarity_SR)
		{
			text = "2Star";
		}
		m_spriteOp.SetSprite((int)(m_curShowChr.Rarity - 1));
		m_commonUIState.SetToUIStateExtra(text);
		m_txtName.text = ConfigDataUtils._0024kGb(m_curShowChr.NameStrKey);
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		UIUtility.SetRareImg(m_imgQuality, m_curShowChr.Rarity, _1);
		m_imgQualityAdd.sprite = m_imgQuality.sprite;
		m_newSign.SetActiveSafely(_1: true);
		m_sharegroup.SetActiveSafely(_1: true);
		m_heroWrap.SetActor(m_curShowChr.ID, EFlatActorRootType.None);
		m_heroWrap.SetColor(m_imgChrColor.color);
		m_fShowTimer = 0f;
	}

	private void Update()
	{
		UpdateShowDrawResult();
	}

	private void UpdateShowDrawResult()
	{
		if (m_curShowChr != null && !(m_fShowTimer < 0f))
		{
			m_heroWrap.SetColor(m_imgChrColor.color);
			m_fShowTimer += Time.deltaTime;
			if (m_fShowTimer > 3.5f && m_curShowChr != null)
			{
				PlayNewPerformance(m_curShowChr);
				m_fShowTimer = -1f;
			}
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (m_fShowTimer > 0.5f || m_fShowTimer < 0f)
		{
			EndShow();
		}
	}
}
