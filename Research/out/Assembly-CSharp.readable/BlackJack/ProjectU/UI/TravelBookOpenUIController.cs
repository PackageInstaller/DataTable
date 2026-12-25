using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TravelBookOpenUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelStateCtrl;

	[AutoBind("./UnderGroup/ProgressGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProgressName;

	[AutoBind("./UnderGroup/ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtProgressValue;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./Book/BG/BG2/ImageBanner", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgBanner;

	[AutoBind("./Book/BG/BG2/TextGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDescTitle1;

	[AutoBind("./Book/BG/BG2/TextGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDescTitle2;

	[AutoBind("./Book/Left/ScrollLeft/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDescContent;

	[AutoBind("./Book/Left", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftStateCtrl;

	[AutoBind("./Book/Treasure", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_btnRewardStateCtrl;

	[AutoBind("./Book/Treasure", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnReward;

	[AutoBind("./Book/Treasure/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgReward;

	[AutoBind("./Book/Treasure/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRedMark;

	[AutoBind("./Book/ScrollRight", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_achievementScrollRect;

	[AutoBind("./Book/ScrollRight/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public VerticalLayoutGroup m_achievementLayout;

	[AutoBind("./Book/ScrollRight/ViewPort/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefabAchievement;

	public List<TravelBookAchievementCard> Cards { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		TravelBookAchievementCard item = GameObjectUtility.AddControllerToGameObject<TravelBookAchievementCard>(m_prefabAchievement);
		Cards = new List<TravelBookAchievementCard> { item };
		m_btnRewardStateCtrl.SetToUIStateExtra("Normal", p2: true);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public TravelBookAchievementCard CreateAchievementCard()
	{
		TravelBookAchievementCard travelBookAchievementCard = GameObjectUtility.AddControllerToGameObject<TravelBookAchievementCard>(GameObjectInstanteUtil.Instantiate(m_prefabAchievement, m_achievementLayout.transform));
		travelBookAchievementCard.Initlize("TravelBookAchievementCard", p2: true);
		Cards.Add(travelBookAchievementCard);
		return travelBookAchievementCard;
	}

	public void SetProgressText(string p1, int p2, int p3)
	{
		m_txtProgressName.text = p1 + "：";
		m_txtProgressValue.text = $"<size=65>{p2}</size>/{p3}";
		if (!m_txtProgressValue.supportRichText)
		{
			m_txtProgressValue.supportRichText = true;
		}
	}

	public void SetDescTitleText(string p1)
	{
		if (p1 == null)
		{
			p1 = string.Empty;
		}
		int length = p1.Length;
		m_txtDescTitle1.text = ((length >= 1) ? p1.get_Chars(0).ToString() : string.Empty);
		m_txtDescTitle2.text = ((length >= 2) ? p1.get_Chars(1).ToString() : string.Empty);
		if (length >= 3)
		{
			Debug.LogWarning($"'{p1}'在界面里最多显示两个字！");
		}
	}

	public void SetDescImage(string p1)
	{
		m_imgBanner.sprite = AssetUtility.GetSprite(p1);
	}

	public void SetInfo(ConfigDataHomeTravelNoteInfo p1, bool p2, bool p3)
	{
		m_leftStateCtrl.SetToUIStateExtra(p2 ? "Normal" : "None");
		SetDescTitleText(p1.GetLocDescTitle());
		m_txtDescContent.SetTextSafely(p1.GetLocDescContent());
		SetDescImage(p1.DescImg);
		List<BagItem> p4 = null;
		CommonLogicUtil.ConvertDropIdToBagItemBase(p1.Reward, out p4);
		if (p4.IsIndexValid(0))
		{
			ConfigDataItemInfo itemConfig = p4.get_Item(0).ItemConfig;
			m_imgReward.sprite = ((itemConfig != null) ? AssetUtility.GetSprite(itemConfig.ItemIcon) : null);
			m_btnRewardStateCtrl.gameObject.SetActiveSafely(p2: true);
			if (p2)
			{
				m_btnRewardStateCtrl.SetToUIStateExtra(p3 ? "Opend" : "Normal");
				m_rewardRedMark.SetActiveSafely(!p3);
			}
			else
			{
				m_btnRewardStateCtrl.SetToUIStateExtra("Cannot");
				m_rewardRedMark.SetActiveSafely(p2: false);
			}
		}
		else
		{
			m_imgReward.sprite = null;
			m_rewardRedMark.SetActiveSafely(p2: false);
			m_btnRewardStateCtrl.gameObject.SetActiveSafely(p2: false);
		}
	}
}
