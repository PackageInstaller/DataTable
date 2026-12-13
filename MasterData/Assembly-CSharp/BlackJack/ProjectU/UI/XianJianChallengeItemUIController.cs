using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XianJianChallengeItemUIController : UIControllerBase
{
	protected ConfigDataBossChallengeInfo m_challengeInfoConf;

	private GameObjectPoolIns m_charPool = new GameObjectPoolIns();

	protected int m_entryId;

	[AutoBind("./ShowState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_showState;

	[AutoBind("./HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroGroup;

	[AutoBind("./HeroGroup/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_heroItem;

	[AutoBind("./Nature", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_natureImg;

	[AutoBind("./Nature/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./RemakeButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_remakeButton;

	[AutoBind("./ScoreGroup/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_scroreText;

	[AutoBind("./LevelSelectButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_levelSelectButton;

	[AutoBind("./BGImages/BGImage/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgShowImage;

	[AutoBind("./BGImages/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bGImage;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_scrollView;

	[AutoBind("./ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	public ConfigDataBossChallengeInfo ChallengeInfoConf => m_challengeInfoConf;

	public BossChallengeNodeInfo ChallengeNodeInfo { get; private set; }

	public event Action<XianJianChallengeItemUIController> EventOnSelect;

	public event Action<XianJianChallengeItemUIController> EventOnReset;

	public void ShowItem(int _1, BossChallengeNodeInfo _1)
	{
		m_entryId = _1;
		ChallengeNodeInfo = _1;
		m_challengeInfoConf = ConfigDataLoader.Instance.GetConfigDataBossChallengeInfo(_1.NodeId);
		if (m_challengeInfoConf == null || ChallengeNodeInfo == null)
		{
			Debug.LogError("in XianJianChallengeItemUIController,error !");
			return;
		}
		ShowInternal();
		if (null != m_showState)
		{
			m_showState.SetToUIStateExtra("Show");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_remakeButton.onClick.AddListener(OnRemarkCb);
		m_levelSelectButton.onClick.AddListener(OnLevelSelectCb);
		m_heroItem.SetActiveSafely(_1: false);
		m_charPool.Setup(m_heroItem, m_heroGroup);
	}

	protected virtual void ShowInternal()
	{
		m_bgShowImage.sprite = AssetUtility.GetSprite(m_challengeInfoConf.BgImageStr);
		ConfigDataActorSignInfo configDataActorSignInfo = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_challengeInfoConf.ActorSignId);
		m_natureImg.sprite = AssetUtility.GetSprite(configDataActorSignInfo.NormalSignIconPath);
		m_nameText.text = ConfigDataUtils._0024MGb(m_challengeInfoConf.NameStrKey);
		m_scroreText.text = ChallengeNodeInfo.NodeScore.ToString();
		m_bGImage.sprite = AssetUtility.GetSprite(m_challengeInfoConf.BgSignImageStr);
		m_text.SetTextSafely(m_challengeInfoConf.Info);
		ShowHeroList();
		m_scrollView.SetActiveSafely(ChallengeNodeInfo.UsedCharIds.Count <= 0);
	}

	private void ShowHeroList()
	{
		m_charPool.Deactive();
		foreach (int usedCharId in ChallengeNodeInfo.UsedCharIds)
		{
			bool  = false;
			GameObject gameObject = m_charPool.Allocate(out );
			XianJianChallengeUtils.ShowInternalChar(usedCharId, gameObject);
		}
	}

	private void OnRemarkCb()
	{
		if (EventOnReset != null)
		{
			EventOnReset(this);
		}
	}

	protected void OnLevelSelectCb()
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(this);
		}
	}
}
