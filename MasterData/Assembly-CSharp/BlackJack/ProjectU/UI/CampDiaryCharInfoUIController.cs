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
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CampDiaryCharInfoUIController : UIControllerBase
{
	private float m_curPercent;

	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	private List<BagItem> m_showReward = new List<BagItem>();

	[AutoBind("./LevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelUpButton;

	[AutoBind("./LevelUpButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelUpCtrl;

	[AutoBind("./RewardGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./InfoGroup/EvaluateText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_evaluateText;

	[AutoBind("./InfoGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./ExpGroup/ExpText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_expText;

	[AutoBind("./ExpGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBarImage;

	[AutoBind("./ExpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_expUICtrl;

	[AutoBind("./LevelUpButton/GreyText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_greyLevelUpText;

	[AutoBind("./LevelUpButton/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelUpText;

	[AutoBind("./HeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroIcon;

	[AutoBind("", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charInfoGroupObj;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<List<BagItem>> EventOnLevelUp;

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_expUICtrl, "LevelUp", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView()
	{
		int num = m_playerContext.GamePlayer._0024wmD();
		int num2 = m_playerContext.GamePlayer._0024xmD();
		ConfigDataPlayerCampLevelInfo configDataPlayerCampLevelInfo = ConfigDataLoader.Instance.GetConfigDataPlayerCampLevelInfo(num);
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelTip);
		m_levelText.text = string.Format(format, num);
		string playerSmallHeadIconImageName = UIUtility.GetPlayerSmallHeadIconImageName(m_playerContext.GamePlayer._0024YjD());
		m_heroIcon.sprite = AssetUtility.GetSprite(playerSmallHeadIconImageName);
		float num3 = 0f;
		if (configDataPlayerCampLevelInfo != null)
		{
			num3 = (float)num2 / (float)configDataPlayerCampLevelInfo.Exp;
			m_evaluateText.text = ConfigDataUtils._0024Shb(configDataPlayerCampLevelInfo.NameStrKey);
			m_expText.text = num2 + "/" + configDataPlayerCampLevelInfo.Exp;
			m_showReward.Clear();
			CommonLogicUtil.ConvertDropIdToBagItemBase(configDataPlayerCampLevelInfo.Reward, out m_showReward);
			ShowItems(m_showReward);
		}
		else
		{
			m_evaluateText.text = "";
			m_expText.text = "";
			ShowItems(new List<BagItem>());
		}
		int p = 0;
		bool flag = m_playerContext.GamePlayer._0024UmD(out p);
		m_greyLevelUpText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampLevelUp);
		m_levelUpText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampLevelUp);
		float num4 = num3 - m_progressBarImage.fillAmount;
		if (Math.Abs(m_curPercent) < 0.0001f || Math.Abs(num4) < 1E-05f || Math.Abs(num3) < 1E-05f || p == 5405)
		{
			m_progressBarImage.fillAmount = num3;
			if (p == 5405)
			{
				m_progressBarImage.fillAmount = 0f;
			}
		}
		else
		{
			StartCoroutine(UIUtility.AddProgressBar(m_progressBarImage, m_progressBarImage.fillAmount, num3, (!(num4 > 0f)) ? 1 : 0, 0.2f));
		}
		m_curPercent = num3;
		if (flag)
		{
			m_levelUpCtrl.SetToUIStateExtra("Normal");
			m_expUICtrl.SetToUIStateExtra("Notic");
			return;
		}
		m_levelUpCtrl.SetToUIStateExtra("Grey");
		m_expUICtrl.SetToUIStateExtra("Normal");
		if (p == 5405)
		{
			m_greyLevelUpText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampLevelFull);
			m_levelUpText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CampLevelFull);
			m_expText.text = "0/-";
		}
	}

	public void ResetPercent()
	{
		m_curPercent = 0f;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, m_itemGroup);
		m_levelUpButton.onClick.AddListener(OnLevelUpCb);
	}

	private void ShowItems(List<BagItem> p1)
	{
		m_itemPool.Deactive();
		for (int i = 0; i < p1.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out var p2);
			commonItemIconUIController.SetItemInfo(p1.get_Item(i));
			if (p2)
			{
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
	}

	private void OnLevelUpCb()
	{
		if (EventOnLevelUp != null)
		{
			EventOnLevelUp(m_showReward);
		}
	}
}
