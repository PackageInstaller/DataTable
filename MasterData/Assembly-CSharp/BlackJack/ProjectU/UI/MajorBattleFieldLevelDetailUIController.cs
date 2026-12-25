using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldLevelDetailUIController : UIControllerBase
{
	private readonly GameObjectPool<MajorBattleFieldSituationUIController> m_effectPool = new GameObjectPool<MajorBattleFieldSituationUIController>();

	private readonly GameObjectPool<MajorBattleFieldDetailEnemyUIController> m_enemyPool = new GameObjectPool<MajorBattleFieldDetailEnemyUIController>();

	[AutoBind("./Root/Detail/DiKuaiDescGroup/InfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_gridText;

	[AutoBind("./Root/Detail/DiKuaiDescGroup/IconGroup/TypeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_gridType;

	[AutoBind("./Root/Detail/DiKuaiDescGroup/IconGroup/TypeState/Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gridIcon;

	[AutoBind("./Root/Detail/SituationGroup/ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectTemplate;

	[AutoBind("./Root/Detail/SituationGroup/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_effectRoot;

	[AutoBind("./Root/Detail/SituationGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_situationState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_background;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_close;

	[AutoBind("./Root/Detail/JinJunButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_march;

	[AutoBind("./Root/Detail/ZaiYiButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancel;

	[AutoBind("./Root/Detail/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./Root/Detail/EnemyGroup/HeroGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemyTemplate;

	[AutoBind("./Root/Detail/EnemyGroup/HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_enemyRoot;

	public UIProcess CreateShowPanelState(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void Refresh(int p1, List<int> p2, int p3, bool p4)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ((p1 == 0) ? null : ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1));
		ConfigDataMajorBattleFieldMapGridInfo configDataMajorBattleFieldMapGridInfo = ((p3 == 0) ? null : ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldMapGridInfo(p3));
		string text = ((configDataMajorBattleFieldMapGridInfo == null || string.IsNullOrEmpty(configDataMajorBattleFieldMapGridInfo.NameStrKey)) ? string.Empty : ConfigDataUtils._0024Shb(configDataMajorBattleFieldMapGridInfo.NameStrKey));
		Text title = m_title;
		string p5;
		if (string.IsNullOrEmpty(text))
		{
			p5 = ((configDataBattleSceneInfo == null) ? string.Empty : ConfigDataUtils._0024Shb(configDataBattleSceneInfo.SceneNameStrKey));
		}
		else
		{
			p5 = text;
		}
		title.SetTextSafely(p5);
		m_march.gameObject.SetActiveSafely(!p4);
		m_cancel.gameObject.SetActiveSafely(!p4);
		m_march.interactable = !p4 && configDataBattleSceneInfo != null;
		string contentText = ((configDataMajorBattleFieldMapGridInfo == null || string.IsNullOrEmpty(configDataMajorBattleFieldMapGridInfo.DescStrKey)) ? string.Empty : ConfigDataUtils._0024Shb(configDataMajorBattleFieldMapGridInfo.DescStrKey));
		m_gridText.SetContentText(contentText);
		ConfigDataMajorBattleFieldGridIconInfo configDataMajorBattleFieldGridIconInfo = ((configDataMajorBattleFieldMapGridInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridIconInfo((int)configDataMajorBattleFieldMapGridInfo.Kind));
		m_gridIcon.SetSpriteSafely(configDataMajorBattleFieldGridIconInfo?.Icon);
		m_gridType.SetToUIStateExtra((configDataMajorBattleFieldGridIconInfo != null && !string.IsNullOrEmpty(configDataMajorBattleFieldGridIconInfo.Icon)) ? "Icon" : "Plain");
		int num = 0;
		if (configDataMajorBattleFieldMapGridInfo != null)
		{
			foreach (int effectId in configDataMajorBattleFieldMapGridInfo.EffectIds)
			{
				ConfigDataMajorBattleFieldGridEffectInfo configDataMajorBattleFieldGridEffectInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldGridEffectInfo(effectId);
				if (configDataMajorBattleFieldGridEffectInfo != null && configDataMajorBattleFieldGridEffectInfo.Visible)
				{
					m_effectPool.Refresh(num++, out var _).Refresh(configDataMajorBattleFieldGridEffectInfo);
				}
			}
		}
		m_effectPool.DeactiveFrom(num);
		m_situationState.SetToUIStateExtra((num == 0) ? "Empty" : "Content", p2: true);
		for (int i = 0; i < p2.Count; i++)
		{
			m_enemyPool.Refresh(i, out var _).Refresh(p2.get_Item(i));
		}
		m_enemyPool.DeactiveFrom(p2.Count);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_gridText.SetContentAutoData(new LinkClickAutoShowData(p1: false));
		m_effectPool.Setup(m_effectTemplate, m_effectRoot);
		m_effectTemplate.SetActiveSafely(p2: false);
		m_enemyPool.Setup(m_enemyTemplate, m_enemyRoot);
		m_enemyTemplate.SetActiveSafely(p2: false);
	}
}
