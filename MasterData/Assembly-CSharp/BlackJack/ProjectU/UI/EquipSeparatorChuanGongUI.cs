using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class EquipSeparatorChuanGongUI : UIControllerBase
{
	public GameObjectPool<EquipSeparatorChuanGongHeroUI> m_chuanGongHeroPool = new GameObjectPool<EquipSeparatorChuanGongHeroUI>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chuanGongBGBtn;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_chuanGongExplainBtn;

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroupRoot;

	[AutoBind("./ListScrollView/Viewport/Content/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_iconGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<EquipSeparatorChuanGongHeroUI>(m_iconGroup);
		m_chuanGongHeroPool.Setup(m_iconGroup, m_iconGroupRoot);
		m_iconGroup.SetActiveSafely(p2: false);
	}

	public UIProcess ShowUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI(EquipSeparatorType p1)
	{
		int num = 0;
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)p1);
		if (configDataEquipSeparatorTypeInfo == null)
		{
			Debug.LogError($"config = null equipSeparatorType:{p1}");
			return;
		}
		m_chuanGongHeroPool.Deactive();
		foreach (int characterId in configDataEquipSeparatorTypeInfo.KongFuConfig.CharacterIds)
		{
			bool p2 = false;
			EquipSeparatorChuanGongHeroUI equipSeparatorChuanGongHeroUI = m_chuanGongHeroPool.Allocate(out p2);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(characterId);
			equipSeparatorChuanGongHeroUI.RefreshUI(configDataCharacterInfo);
			num++;
		}
	}
}
