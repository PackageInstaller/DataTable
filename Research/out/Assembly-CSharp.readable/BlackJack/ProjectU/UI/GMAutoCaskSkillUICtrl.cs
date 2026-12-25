using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GMAutoCaskSkillUICtrl : UIControllerBase
{
	private List<GMAutoCaskSkillInfo> m_data;

	public Action<int, bool> EventOnItemSelectAction;

	[AutoBind("./Margin/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Margin/LeftRoot/FabaoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_fabaoButton;

	[AutoBind("./Margin/LeftRoot/HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_heroButton;

	[AutoBind("./Margin/CenterRoot/HeroInfo/CurrencyScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_heroObjectPool;

	[AutoBind("./Margin/CenterRoot/HeroInfo/CurrencyScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_heroScrollRect;

	[AutoBind("./Margin/CenterRoot/HeroInfo/CurrencyScrollView/Viewport/Content/ConfigItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroPrefab;

	[AutoBind("./Margin/RightRoot/SelectAllBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_selectAllBtn;

	[AutoBind("./Margin/RightRoot/UnSelectAllBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_unSelectAllBtn;

	[AutoBind("./Margin/RightRoot/BeginBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_beginBtn;

	[AutoBind("./Margin/RightRoot/PauseBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_pauseBtn;

	[AutoBind("./Margin/RightRoot/PauseBtn/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_pauseBtnText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_heroObjectPool.CreatePools();
		m_heroObjectPool.poolInfo[0].prefab.SetActiveSafely(p2: false);
	}

	public void UpdateView(List<GMAutoCaskSkillInfo> p1, int p2 = 0)
	{
		m_data = p1;
		m_heroScrollRect.totalCount = p1.Count;
		m_heroScrollRect.RefillCells(p2, p2 <= 0);
		m_pauseBtn.SetActiveSafely(!Singleton<BattleAutoCastSkillManager>.Instance.IsStop());
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			m_pauseBtnText.text = "暂停";
		}
		else
		{
			m_pauseBtnText.text = "继续";
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		GMACSHeroItemCtrl gMACSHeroItemCtrl = GameObjectUtility.AddControllerToGameObject<GMACSHeroItemCtrl>(p2);
		gMACSHeroItemCtrl.Init(gMACSHeroItemCtrl);
		gMACSHeroItemCtrl.EventOnUIItemNeedFill = OnUIItemNeedFill;
	}

	private void OnUIItemNeedFill(UIControllerBase p1)
	{
		GMACSHeroItemCtrl gMACSHeroItemCtrl = p1 as GMACSHeroItemCtrl;
		if (gMACSHeroItemCtrl.ItemIndex >= m_data.Count)
		{
			gMACSHeroItemCtrl.SetActiveSafely(p2: false);
			return;
		}
		gMACSHeroItemCtrl.EventOnSelectClick = EventOnItemSelectAction;
		gMACSHeroItemCtrl.SetActiveSafely(p2: true);
		gMACSHeroItemCtrl.UpdateInfo(m_data.get_Item(gMACSHeroItemCtrl.ItemIndex));
	}
}
