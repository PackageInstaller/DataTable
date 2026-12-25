using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameResidentRewardUICtrl : UIControllerBase
{
	private GameObjectPool<BotGameResidentRwdItemUICtrl> m_pool;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./LeftGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_backButton;

	[AutoBind("./LeftGroup/ItemRoot/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_itemPrefab;

	[AutoBind("./RawImage", AutoBindAttribute.InitState.NotInit, false)]
	public RawImage m_rawImage;

	[AutoBind("./TextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_killFxName;

	[AutoBind("./LeftGroup/BubbleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_goBtn0;

	[AutoBind("./LeftGroup/BubbleGroup2", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_goBtn1;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool = new GameObjectPool<BotGameResidentRwdItemUICtrl>();
		m_pool.Setup(m_itemPrefab, m_itemPrefab.transform.parent.gameObject);
	}

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataBotGameEntryInfo p1)
	{
		if (p1 == null || p1.ResidentRewardInfo.IsNullOrEmpty())
		{
			return;
		}
		m_pool.Deactive();
		foreach (int item in p1.ResidentRewardInfo)
		{
			m_pool.Allocate(out var _).UpdateInfo(item);
		}
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p1.KillEffectId);
		m_killFxName.SetTextSafely(configDataCharacterKillEffectInfo.Name);
	}
}
