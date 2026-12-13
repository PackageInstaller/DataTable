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
		m_btnRewardStateCtrl.SetToUIStateExtra("Normal", true);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public TravelBookAchievementCard CreateAchievementCard()
	{
		TravelBookAchievementCard travelBookAchievementCard = GameObjectUtility.AddControllerToGameObject<TravelBookAchievementCard>(GameObjectInstanteUtil.Instantiate(m_prefabAchievement, m_achievementLayout.transform));
		travelBookAchievementCard.Initlize("TravelBookAchievementCard", _1: true);
		Cards.Add(travelBookAchievementCard);
		return travelBookAchievementCard;
	}

	public void SetProgressText(string _1, int _1, int _1)
	{
		m_txtProgressName.text = _1 + "：";
		m_txtProgressValue.text = $"<size=65>{_1}</size>/{_1}";
		if (!m_txtProgressValue.supportRichText)
		{
			m_txtProgressValue.supportRichText = true;
		}
	}

	public void SetDescTitleText(string _1)
	{
		if (_1 == null)
		{
			_1 = string.Empty;
		}
		int length = _1.Length;
		m_txtDescTitle1.text = ((length >= 1) ? _1.get_Chars(0).ToString() : string.Empty);
		m_txtDescTitle2.text = ((length >= 2) ? _1.get_Chars(1).ToString() : string.Empty);
		if (length >= 3)
		{
			Debug.LogWarning($"'{_1}'在界面里最多显示两个字！");
		}
	}

	public void SetDescImage(string _1)
	{
		m_imgBanner.sprite = AssetUtility.GetSprite(_1);
	}

	public void SetInfo(ConfigDataHomeTravelNoteInfo _1, bool _1, bool _1)
	{
		m_leftStateCtrl.SetToUIStateExtra(_1 ? "Normal" : "None");
		SetDescTitleText(_1.GetLocDescTitle());
		m_txtDescContent.SetTextSafely(_1.GetLocDescContent());
		SetDescImage(_1.DescImg);
		List<BagItem> _2 = null;
		CommonLogicUtil.ConvertDropIdToBagItemBase(_1.Reward, out _2);
		if (_2.IsIndexValid(0))
		{
			ConfigDataItemInfo itemConfig = _2.get_Item(0).ItemConfig;
			m_imgReward.sprite = ((itemConfig != null) ? AssetUtility.GetSprite(itemConfig.ItemIcon) : null);
			m_btnRewardStateCtrl.gameObject.SetActiveSafely(_1: true);
			if (_1)
			{
				m_btnRewardStateCtrl.SetToUIStateExtra(_1 ? "Opend" : "Normal");
				m_rewardRedMark.SetActiveSafely(!_1);
			}
			else
			{
				m_btnRewardStateCtrl.SetToUIStateExtra("Cannot");
				m_rewardRedMark.SetActiveSafely(_1: false);
			}
		}
		else
		{
			m_imgReward.sprite = null;
			m_rewardRedMark.SetActiveSafely(_1: false);
			m_btnRewardStateCtrl.gameObject.SetActiveSafely(_1: false);
		}
	}
}
