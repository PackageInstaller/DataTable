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

	public UIProcess CreateUIState(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowInfo(List<StaticActor> _1, BagItem _1)
	{
		m_actors = _1;
		m_showInfos.Clear();
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ((_1 == null) ? null : ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(_1.m_itemId));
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
			toggle._0024QSb();
			m_toggleGroup._0024qSb(toggle);
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_characterItemResPath);
		m_pool.Setup(asset, m_content);
	}

	private void UpdateSortState()
	{
		if (m_actorSign == ActorSign.ActorSign_Fire)
		{
			m_toggleGroup._0024OSb(m_fireButton, true, false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Ice)
		{
			m_toggleGroup._0024OSb(m_iceButton, true, false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Electricity)
		{
			m_toggleGroup._0024OSb(m_electrictyButton, true, false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Light)
		{
			m_toggleGroup._0024OSb(m_lightButton, true, false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Shadow)
		{
			m_toggleGroup._0024OSb(m_shadowButton, true, false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Dusk)
		{
			m_toggleGroup._0024OSb(m_unseenButton, true, false);
		}
		else if (m_actorSign == ActorSign.ActorSign_God)
		{
			m_toggleGroup._0024OSb(m_shenButton, true, false);
		}
		else if (m_actorSign == ActorSign.ActorSign_Demon)
		{
			m_toggleGroup._0024OSb(m_moButton, true, false);
		}
	}

	private void UpdateActorToggleVisible(int _1)
	{
		bool flag = _1 > 0 && Enum.IsDefined(typeof(ActorSign), _1);
		ActorSign actorSign = (flag ? ((ActorSign)_1) : ActorSign.ActorSign_None);
		m_fireButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Fire);
		m_iceButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Ice);
		m_electrictyButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Electricity);
		m_lightButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Light);
		m_shadowButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Shadow);
		m_unseenButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Dusk);
		m_shenButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_God);
		m_moButton.SetActiveSafely(!flag || actorSign == ActorSign.ActorSign_Demon);
	}

	private void ActionOnModeChanged(ToggleStateBtnUIController _1)
	{
		ActorSign actorSign = ActorSign.ActorSign_Unknow;
		if (_1 == m_fireButton)
		{
			actorSign = ActorSign.ActorSign_Fire;
		}
		else if (_1 == m_iceButton)
		{
			actorSign = ActorSign.ActorSign_Ice;
		}
		else if (_1 == m_electrictyButton)
		{
			actorSign = ActorSign.ActorSign_Electricity;
		}
		else if (_1 == m_lightButton)
		{
			actorSign = ActorSign.ActorSign_Light;
		}
		else if (_1 == m_shadowButton)
		{
			actorSign = ActorSign.ActorSign_Shadow;
		}
		else if (_1 == m_unseenButton)
		{
			actorSign = ActorSign.ActorSign_Dusk;
		}
		else if (_1 == m_shenButton)
		{
			actorSign = ActorSign.ActorSign_God;
		}
		else if (_1 == m_moButton)
		{
			actorSign = ActorSign.ActorSign_Demon;
		}
		if (m_actorSign != actorSign)
		{
			ResetZero();
			m_actorSign = actorSign;
			if (m_curCtrl != null)
			{
				m_curCtrl.SetSelect(_1: false);
			}
			m_curCtrl = null;
			ShowList();
		}
	}

	private void ShowList()
	{
		List<CharacterShowInfo> list = m_showInfos.FindAll((CharacterShowInfo characterShowInfo) => characterShowInfo.m_info._0024gbC() == m_actorSign);
		list.Sort(HeroSortItem);
		m_pool.Deactive();
		int num = 0;
		foreach (CharacterShowInfo item in list)
		{
			CharacterListItemUIController characterListItemUIController = m_pool.Allocate(out var );
			characterListItemUIController.Initialize(item, num, CharacterListItemUIController.CharacterListItemType.ImmediateGrade);
			characterListItemUIController.SetSelect(_1: false);
			if ()
			{
				characterListItemUIController.EventOnHeroItemClick = (Action<CharacterListItemUIController>)Delegate.Combine(characterListItemUIController.EventOnHeroItemClick, new Action<CharacterListItemUIController>(OnHeroClickCb));
			}
			num++;
		}
		if (m_curCtrl != null)
		{
			m_curCtrl.SetSelectIndex(_1: true);
		}
		m_useButton.SetActiveSafely(list.Count > 0);
	}

	private void OnHeroClickCb(CharacterListItemUIController _1)
	{
		if (!_1.Equals(m_curCtrl))
		{
			if (m_curCtrl != null)
			{
				m_curCtrl.SetSelectIndex(_1: false);
			}
			m_curCtrl = _1;
			m_curCtrl.SetSelectIndex(_1: true);
		}
	}

	private void ResetZero()
	{
		m_scrollRect.normalizedPosition = Vector2.one;
	}

	private static int HeroSortItem(CharacterShowInfo _1, CharacterShowInfo _1)
	{
		int num = _1.m_info._0024fbC() - _1.m_info._0024fbC();
		int num2 = _1.m_info._0024FbC() - _1.m_info._0024FbC();
		int num3 = _1.m_info._0024GfC() - _1.m_info._0024GfC();
		int num4 = CharacterUtil.GetProessionSort(_1.m_info._0024mGd().Career) - CharacterUtil.GetProessionSort(_1.m_info._0024mGd().Career);
		int num5 = _1.m_info._0024IbC() - _1.m_info._0024IbC();
		int num6 = _1.m_info._0024mGd().ID - _1.m_info._0024mGd().ID;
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
		return _1.m_info._0024mGd().ID - _1.m_info._0024mGd().ID;
	}
}
