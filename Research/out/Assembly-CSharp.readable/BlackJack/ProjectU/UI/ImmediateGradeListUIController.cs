using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ImmediateGradeListUIController : UIControllerBase
{
	private List<ToggleStateBtnUIController> m_toggleList = new List<ToggleStateBtnUIController>();

	private List<StaticActor> m_actors = new List<StaticActor>();

	private List<CharacterShowInfo> m_showInfos = new List<CharacterShowInfo>();

	private ActorSign m_actorSign = ActorSign.ActorSign_Fire;

	private GameObjectPool<CharacterListItemUIController> m_pool = new GameObjectPool<CharacterListItemUIController>();

	public CharacterListItemUIController m_curCtrl;

	private StateToggleGroup m_toggleGroup = new StateToggleGroup();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DetailGroup/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./DetailGroup/UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_useButton;

	[AutoBind("./DetailGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	[AutoBind("./DetailGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroItem;

	[AutoBind("./DetailGroup/Left/ScrollView/Viewport/SelectButtonGroup/FireButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_fireButton;

	[AutoBind("./DetailGroup/Left/ScrollView/Viewport/SelectButtonGroup/IceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_iceButton;

	[AutoBind("./DetailGroup/Left/ScrollView/Viewport/SelectButtonGroup/ElectrictyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_electrictyButton;

	[AutoBind("./DetailGroup/Left/ScrollView/Viewport/SelectButtonGroup/LightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_lightButton;

	[AutoBind("./DetailGroup/Left/ScrollView/Viewport/SelectButtonGroup/ShadowButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_shadowButton;

	[AutoBind("./DetailGroup/Left/ScrollView/Viewport/SelectButtonGroup/UnseenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_unseenButton;

	[AutoBind("./DetailGroup/Left/ScrollView/Viewport/SelectButtonGroup/ShenButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_shenButton;

	[AutoBind("./DetailGroup/Left/ScrollView/Viewport/SelectButtonGroup/MoButton", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleStateBtnUIController m_moButton;

	public UIProcess CreateUIState(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowInfo(List<StaticActor> p1, BagItem p2)
	{
		m_actors = p1;
		m_showInfos.Clear();
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ((p2 == null) ? null : ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p2.m_itemId));
		bool flag = configDataShenlinjindanInfo != null && configDataShenlinjindanInfo.GetSpecificActorSign() > 0;
		m_actorSign = (flag ? ((ActorSign)configDataShenlinjindanInfo.GetSpecificActorSign()) : m_actorSign);
		foreach (StaticActor actor in m_actors)
		{
			CharacterShowInfo item = new CharacterShowInfo(actor);
			m_showInfos.Add(item);
		}
		ShowList();
		UpdateActorToggleVisible(flag ? configDataShenlinjindanInfo.GetSpecificActorSign() : 0);
		UpdateSortState();
	}

	public void CleanCache()
	{
		m_actorSign = ActorSign.ActorSign_Fire;
		m_curCtrl = null;
	}

	public void ResetCurCtrl()
	{
		m_curCtrl = null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_toggleGroup.actionOnSelectionChanged = ActionOnModeChanged;
		m_toggleList.Add(m_fireButton);
		m_toggleList.Add(m_iceButton);
		m_toggleList.Add(m_electrictyButton);
		m_toggleList.Add(m_lightButton);
		m_toggleList.Add(m_shadowButton);
		m_toggleList.Add(m_unseenButton);
		m_toggleList.Add(m_shenButton);
		m_toggleList.Add(m_moButton);
		foreach (ToggleStateBtnUIController toggle in m_toggleList)
		{
			toggle._0024CTb();
			m_toggleGroup._0024cTb(toggle);
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath);
		m_pool.Setup(asset, m_content);
	}

	private void UpdateSortState()
	{
		if (m_actorSign == ActorSign.ActorSign_Fire)
		{
			m_toggleGroup._0024ATb(m_fireButton, p2: true, p3: false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Ice)
		{
			m_toggleGroup._0024ATb(m_iceButton, p2: true, p3: false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Electricity)
		{
			m_toggleGroup._0024ATb(m_electrictyButton, p2: true, p3: false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Light)
		{
			m_toggleGroup._0024ATb(m_lightButton, p2: true, p3: false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Shadow)
		{
			m_toggleGroup._0024ATb(m_shadowButton, p2: true, p3: false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Dusk)
		{
			m_toggleGroup._0024ATb(m_unseenButton, p2: true, p3: false);
		}
		else if (m_actorSign == ActorSign.ActorSign_God)
		{
			m_toggleGroup._0024ATb(m_shenButton, p2: true, p3: false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Demon)
		{
			m_toggleGroup._0024ATb(m_moButton, p2: true, p3: false);
		}
	}

	private void UpdateActorToggleVisible(int p1)
	{
		bool flag = p1 > 0 && Enum.IsDefined(typeof(ActorSign), p1);
		ActorSign actorSign = (flag ? ((ActorSign)p1) : ActorSign.ActorSign_None);
		m_fireButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Fire);
		m_iceButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Ice);
		m_electrictyButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Electricity);
		m_lightButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Light);
		m_shadowButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Shadow);
		m_unseenButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Dusk);
		m_shenButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_God);
		m_moButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Demon);
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController p1)
	{
		ActorSign actorSign = ActorSign.ActorSign_Unknow;
		if (p1 == m_fireButton)
		{
			actorSign = ActorSign.ActorSign_Fire;
		}
		else if (p1 == m_iceButton)
		{
			actorSign = ActorSign.ActorSign_Ice;
		}
		else if (p1 == m_electrictyButton)
		{
			actorSign = ActorSign.ActorSign_Electricity;
		}
		else if (p1 == m_lightButton)
		{
			actorSign = ActorSign.ActorSign_Light;
		}
		else if (p1 == m_shadowButton)
		{
			actorSign = ActorSign.ActorSign_Shadow;
		}
		else if (p1 == m_unseenButton)
		{
			actorSign = ActorSign.ActorSign_Dusk;
		}
		else if (p1 == m_shenButton)
		{
			actorSign = ActorSign.ActorSign_God;
		}
		else if (p1 == m_moButton)
		{
			actorSign = ActorSign.ActorSign_Demon;
		}
		if (m_actorSign != actorSign)
		{
			ResetZero();
			m_actorSign = actorSign;
			if (m_curCtrl != null)
			{
				m_curCtrl.SetSelect(p1: false);
			}
			m_curCtrl = null;
			ShowList();
		}
	}

	private void ShowList()
	{
		List<CharacterShowInfo> list = m_showInfos.FindAll((CharacterShowInfo characterShowInfo) => characterShowInfo.m_info._0024XgC() == m_actorSign);
		list.Sort(HeroSortItem);
		m_pool.Deactive();
		int num = 0;
		foreach (CharacterShowInfo item in list)
		{
			CharacterListItemUIController characterListItemUIController = m_pool.Allocate(out var p);
			characterListItemUIController.Initialize(item, num, CharacterListItemUIController.CharacterListItemType.ImmediateGrade);
			characterListItemUIController.SetSelect(p1: false);
			if (p)
			{
				characterListItemUIController.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterListItemUIController.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnHeroClickCb));
			}
			num++;
		}
		if (m_curCtrl != null)
		{
			m_curCtrl.SetSelectIndex(p1: true);
		}
		m_useButton.SetActiveSafely(list.Count > 0);
	}

	private void OnHeroClickCb(CharacterListItemUIController p1)
	{
		if (!p1.Equals(m_curCtrl))
		{
			if (m_curCtrl != null)
			{
				m_curCtrl.SetSelectIndex(p1: false);
			}
			m_curCtrl = p1;
			m_curCtrl.SetSelectIndex(p1: true);
		}
	}

	private void ResetZero()
	{
		m_scrollRect.normalizedPosition = Vector2.one;
	}

	private static int HeroSortItem(CharacterShowInfo p1, CharacterShowInfo p2)
	{
		int num = p2.m_info._0024WgC() - p1.m_info._0024WgC();
		int num2 = p2.m_info._0024xgC() - p1.m_info._0024xgC();
		int num3 = p2.m_info._0024AKC() - p1.m_info._0024AKC();
		int num4 = CharacterUtil.GetProessionSort(p2.m_info._0024Qmd().Career) - CharacterUtil.GetProessionSort(p1.m_info._0024Qmd().Career);
		int num5 = p2.m_info._0024aGC() - p1.m_info._0024aGC();
		int num6 = p1.m_info._0024Qmd().ID - p2.m_info._0024Qmd().ID;
		if (num2 != 0)
		{
			return num2;
		}
		if (num != 0)
		{
			return -num;
		}
		if (num5 != 0)
		{
			return num5;
		}
		if (num3 != 0)
		{
			return num3;
		}
		if (num4 != 0)
		{
			return num4;
		}
		if (num6 != 0)
		{
			return num6;
		}
		return p1.m_info._0024Qmd().ID - p2.m_info._0024Qmd().ID;
	}
}
