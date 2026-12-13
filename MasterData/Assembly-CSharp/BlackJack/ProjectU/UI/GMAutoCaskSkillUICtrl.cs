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
		m_heroObjectPool.poolInfo[0].prefab.SetActiveSafely(_1: false);
	}

	public void UpdateView(List<GMAutoCaskSkillInfo> _1, int _1 = 0)
	{
		m_data = _1;
		m_heroScrollRect.totalCount = _1.Count;
		m_heroScrollRect.RefillCells(_1, _1 <= 0);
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

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		GMACSHeroItemCtrl gMACSHeroItemCtrl = GameObjectUtility.AddControllerToGameObject<GMACSHeroItemCtrl>(_1);
		gMACSHeroItemCtrl.Init(gMACSHeroItemCtrl);
		gMACSHeroItemCtrl.EventOnUIItemNeedFill = OnUIItemNeedFill;
	}

	private void OnUIItemNeedFill(UIControllerBase _1)
	{
		GMACSHeroItemCtrl gMACSHeroItemCtrl = _1 as GMACSHeroItemCtrl;
		if (gMACSHeroItemCtrl.ItemIndex >= m_data.Count)
		{
			gMACSHeroItemCtrl.SetActiveSafely(_1: false);
			return;
		}
		gMACSHeroItemCtrl.EventOnSelectClick = EventOnItemSelectAction;
		gMACSHeroItemCtrl.SetActiveSafely(_1: true);
		gMACSHeroItemCtrl.UpdateInfo(m_data.get_Item(gMACSHeroItemCtrl.ItemIndex));
	}
}
