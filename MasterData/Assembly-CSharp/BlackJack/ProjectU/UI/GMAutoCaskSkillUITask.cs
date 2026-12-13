using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GMAutoCaskSkillUITask : UITask
{
	private enum Type
	{
		fabao,
		hero
	}

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GMAutoCaskSkillUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GmPrefab_ABS/GmAutoCastSkillUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GMAutoCaskSkillUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GMAutoCaskSkillUICtrl"),
			m_ctrlName = "GMAutoCaskSkillUICtrl"
		}
	};

	private GMAutoCaskSkillUICtrl m_mainCtrl;

	private Type m_type;

	private List<GMAutoCaskSkillInfo> m_heroData = new List<GMAutoCaskSkillInfo>();

	private List<GMAutoCaskSkillInfo> m_fabaoData = new List<GMAutoCaskSkillInfo>();

	private int m_selectIndex;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GMAutoCaskSkillUITask StartTask(UIIntent _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(GMAutoCaskSkillUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as GMAutoCaskSkillUITask;
	}

	public GMAutoCaskSkillUITask(string _1)
		: base(typeof(GMAutoCaskSkillUITask).Name)
	{
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as GMAutoCaskSkillUICtrl;
		m_mainCtrl.SetButtonClickListener("m_backButton", OnBackClick);
		m_mainCtrl.SetButtonClickListener("m_heroButton", OnHeroClick);
		m_mainCtrl.SetButtonClickListener("m_fabaoButton", OnFabaoClick);
		m_mainCtrl.SetButtonClickListener("m_selectAllBtn", OnSelectAllClick);
		m_mainCtrl.SetButtonClickListener("m_unSelectAllBtn", OnUnSelectAllClick);
		m_mainCtrl.SetButtonClickListener("m_pauseBtn", OnPauseClick);
		m_mainCtrl.SetButtonClickListener("m_beginBtn", OnBeginClick);
		m_mainCtrl.EventOnItemSelectAction = OnItemSelectClick;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 255);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void ClearAllContextAndRes()
	{
		m_mainCtrl.EventOnItemSelectAction = null;
		base.ClearAllContextAndRes();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isTaskResume)
		{
			return m_currPipeLineCtx.m_isInitPipeLine;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_heroData.Clear();
		m_fabaoData.Clear();
		GMAutoCaskSkillInfo item = default;
		foreach (IStaticActor item3 in GameStaticVar.gamePlayer._0024AhD())
		{
			if (item3._0024QeC() != 199999999)
			{
				item.id = item3._0024QeC();
				item.name = item3._0024mGd().Name;
				item.state = false;
				m_heroData.Add(item);
			}
		}
		GMAutoCaskSkillInfo item2 = default;
		foreach (IFaBaoActor item4 in GameStaticVar.gamePlayer._0024gnD())
		{
			item2.id = item4._0024vjC();
			item2.name = item4._0024AKd().Name;
			item2.state = false;
			m_fabaoData.Add(item2);
		}
	}

	protected override void UpdateView()
	{
		if (m_type == Type.fabao)
		{
			m_mainCtrl.UpdateView(m_fabaoData, m_selectIndex);
		}
		else
		{
			m_mainCtrl.UpdateView(m_heroData, m_selectIndex);
		}
		m_selectIndex = 0;
	}

	private void OnItemSelectClick(int _1, bool _1)
	{
		if (m_type == Type.hero)
		{
			ChangeDataInList(m_heroData, _1, !_1);
		}
		else
		{
			ChangeDataInList(m_fabaoData, _1, !_1);
		}
	}

	private void ChangeDataInList(List<GMAutoCaskSkillInfo> _1, int _1, bool _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i).id == _1)
			{
				GMAutoCaskSkillInfo value = _1.get_Item(i);
				value.state = _1;
				_1.set_Item(i, value);
				m_selectIndex = i;
				break;
			}
		}
	}

	private void OnBackClick(UIControllerBase _1)
	{
		Pause();
	}

	private void OnHeroClick(UIControllerBase _1)
	{
		if (m_type != Type.hero)
		{
			m_type = Type.hero;
			StartUpdatePipeLine();
		}
	}

	private void OnFabaoClick(UIControllerBase _1)
	{
		if (m_type != Type.fabao)
		{
			m_type = Type.fabao;
			StartUpdatePipeLine();
		}
	}

	private void OnSelectAllClick(UIControllerBase _1)
	{
		if (m_type == Type.hero)
		{
			ChangeAllState(m_heroData, _1: true);
		}
		else
		{
			ChangeAllState(m_fabaoData, _1: true);
		}
		StartUpdatePipeLine();
	}

	private void OnUnSelectAllClick(UIControllerBase _1)
	{
		if (m_type == Type.hero)
		{
			ChangeAllState(m_heroData, _1: false);
		}
		else
		{
			ChangeAllState(m_fabaoData, _1: false);
		}
		StartUpdatePipeLine();
	}

	private void ChangeAllState(List<GMAutoCaskSkillInfo> _1, bool _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			GMAutoCaskSkillInfo value = _1.get_Item(i);
			value.state = _1;
			_1.set_Item(i, value);
		}
	}

	private void OnPauseClick(UIControllerBase _1)
	{
		bool flag = BattleAutoCastSkillManager.IsInAutoPlaying();
		Singleton<BattleAutoCastSkillManager>.Instance.ChangeState(flag);
		Stop();
	}

	private void OnBeginClick(UIControllerBase _1)
	{
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (GMAutoCaskSkillInfo heroDatum in m_heroData)
		{
			if (heroDatum.state)
			{
				list.Add(gamePlayer._0024ahD(heroDatum.id));
			}
		}
		List<IFaBaoActor> list2 = new List<IFaBaoActor>();
		foreach (GMAutoCaskSkillInfo fabaoDatum in m_fabaoData)
		{
			if (fabaoDatum.state)
			{
				list2.Add(gamePlayer._0024GnD(fabaoDatum.id));
			}
		}
		if (!list.IsNullOrEmpty() || !list2.IsNullOrEmpty())
		{
			Singleton<BattleAutoCastSkillManager>.Instance.Begin(list, list2);
		}
		Stop();
	}
}
