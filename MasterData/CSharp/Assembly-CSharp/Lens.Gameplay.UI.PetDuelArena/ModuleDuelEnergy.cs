using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.KiboDuelArena;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class ModuleDuelEnergy : UIModule
{
	protected const string IMG_TOTAL_NUM = "img_totalNum";

	protected const string IMG_CURRECT_NUM = "img_currectNum";

	protected const string LIST_ENERGY = "list_energy";

	protected const string GO_LIST_NEW = "go_ListNew";

	protected const string GO_LIST = "go_List";

	protected LImageBinderWrap<string> m_imgTotalNum;

	protected LImageBinderWrap<string> m_imgCurrectNum;

	protected LListBinderModuleWrap<CellDuelEnergy> m_listEnergy;

	protected CanvasGroupBinderWrapFloat m_goListNew;

	protected CanvasGroupBinderWrapFloat m_goList;

	protected const string ENERGY_ANIMATOR = "energyAnimator";

	protected Animator m_energyAnimator;

	private float m_lastCost;

	private int m_maxCost;

	private float costRever;

	private float SpeedStartTime;

	private float speedCostRever;

	private bool isFever;

	private bool isSpeed;

	private TimerComponent m_Timer;

	private TDKiboDuel td;

	private TDKiboDuelPvp tdPvp;

	private Dictionary<int, float> m_costDict;

	private float m_currentFill;

	private CellDuelEnergy m_recoverCell;

	private bool isPause;

	private const string TIMER_COST_RECOVER = "CostRecover";

	private const string TIMER_COST_PREV = "CostPrev";

	private const string TIMER_COST_INIT = "CostInit";

	private const string TIMER_SHOW_INIT = "ShowInit";

	private bool m_mainUIShowPlayed;

	public override void BindComponent()
	{
		base.BindComponent();
		m_energyAnimator = bind.GetComponent<Animator>("energyAnimator");
		m_imgTotalNum = new LImageBinderWrap<string>("img_totalNum", bind);
		m_imgCurrectNum = new LImageBinderWrap<string>("img_currectNum", bind);
		m_listEnergy = new LListBinderModuleWrap<CellDuelEnergy>("list_energy", bind, this);
		m_goListNew = new CanvasGroupBinderWrapFloat("go_ListNew", bind);
		m_goList = new CanvasGroupBinderWrapFloat("go_List", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listEnergy.Dispose();
	}

	public override void Created()
	{
		m_goList.Value = 0f;
		m_goListNew.Value = 1f;
		isFever = false;
		isSpeed = false;
		isPause = false;
		int curChallengeLevelId = StoreManager.GetStore<KiBoDuelStore>().GetCurChallengeLevelId();
		if (!AzurWorld.KiboArenaSystemMgr.isPVE)
		{
			tdPvp = TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetData(curChallengeLevelId);
			List<List<float>> costTime = tdPvp.GetCostTime();
			if (costTime.Count > 0 && costTime.get_Item(0).Count > 1)
			{
				SpeedStartTime = costTime.get_Item(0).get_Item(0);
				speedCostRever = costTime.get_Item(0).get_Item(1);
			}
			m_costDict = tdPvp.GetCost();
		}
		else
		{
			td = TDBaseTable<TDKiboDuelTable, TDKiboDuel, int>.GetData(curChallengeLevelId);
			List<List<float>> costTime2 = td.GetCostTime();
			if (costTime2.Count > 0 && costTime2.get_Item(0).Count > 1)
			{
				SpeedStartTime = td.GetCostTime().get_Item(0).get_Item(0);
				speedCostRever = td.GetCostTime().get_Item(0).get_Item(1);
			}
			m_costDict = td.GetCost();
		}
		GetCostRever();
		m_Timer = AddComponent<TimerComponent>();
		m_listEnergy.SetOnAddAction(OnEnergyListAdd);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiboBattleSpeedChanged, KiboBattleSpeedChanged);
		AzurWorld.KiboDuelArenaMgr.RegisterEvent(EKiboDuelArenaEvent.KiboCostSpeedChanged, KiboCostSpeedChanged);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RefreshKiBoDuelCost, OnRefreshCost);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonTryStart, OnSummonTryStart);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonConfirm, OnSummonDeselect);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SummonCancel, OnSummonDeselect);
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EPauseWorld, OnEventPauseWorld);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.EResumeWorld, OnEventResumeWorld);
		KiboArenaStore store = StoreManager.GetStore<KiboArenaStore>();
		m_maxCost = store.maxCost;
		m_lastCost = store.currentCost;
		InitEnergyDisplay(m_maxCost);
		RefreshEnergyDisplay(m_lastCost, animate: false);
	}

	private void GetCostRever()
	{
		if (isSpeed)
		{
			costRever = speedCostRever;
		}
		else
		{
			m_costDict.TryGetValue(306, out costRever);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (AzurWorld.KiboArenaSystemMgr.mainUIShowDispatched)
		{
			OnMainUIShow(EKiboArenaSystemEvent.MainUIShow, null);
		}
		m_imgCurrectNum.Value = $"UI/Page/PetDuel/tex_petduel_num_0{(int)m_lastCost}.png";
		PlayCostTransition(0f, m_lastCost);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_mainUIShowPlayed = false;
		m_Timer.RemoveTimer("CostRecover");
		m_Timer.RemoveTimer("CostPrev");
		m_Timer.RemoveTimer("CostInit");
		m_recoverCell = null;
		m_currentFill = 0f;
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiboBattleSpeedChanged, KiboBattleSpeedChanged);
		AzurWorld.KiboDuelArenaMgr.UnregisterEvent(EKiboDuelArenaEvent.KiboCostSpeedChanged, KiboCostSpeedChanged);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RefreshKiBoDuelCost, OnRefreshCost);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonTryStart, OnSummonTryStart);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonConfirm, OnSummonDeselect);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SummonCancel, OnSummonDeselect);
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.MainUIShow, OnMainUIShow);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EPauseWorld, OnEventPauseWorld);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.EResumeWorld, OnEventResumeWorld);
	}

	private void OnMainUIShow(EKiboArenaSystemEvent e, VarList v)
	{
		if (m_mainUIShowPlayed)
		{
			return;
		}
		m_mainUIShowPlayed = true;
		m_energyAnimator.SetBool("Show", value: false);
		m_energyAnimator.SetBool("PlayAnim", value: false);
		m_energyAnimator.SetBool("Fever", value: false);
		foreach (CellDuelEnergy item in m_listEnergy.ModuleTable)
		{
			item.SetFilled(filled: false);
		}
		m_Timer.AddTimerOnce("ShowInit", (float f) =>
		{
			m_energyAnimator.SetBool("Show", value: true);
			m_energyAnimator.SetBool("PlayAnim", value: true);
		}, 1.216f);
	}

	private void OnRefreshCost(EKiboDuelEvent e, VarList v)
	{
		float num = v.GetFloat(0);
		int num2 = (int)num;
		int maxCost = StoreManager.GetStore<KiboArenaStore>().maxCost;
		if (maxCost != m_maxCost)
		{
			m_maxCost = maxCost;
			InitEnergyDisplay(m_maxCost);
		}
		if (num != m_lastCost)
		{
			PlayCostTransition(m_lastCost, num);
			m_lastCost = num2;
		}
	}

	private void KiboBattleSpeedChanged(EKiboDuelArenaEvent e, VarList v)
	{
		isFever = v.GetBool(0);
		m_energyAnimator.SetBool("Fever", isFever);
	}

	private void KiboCostSpeedChanged(EKiboDuelArenaEvent e, VarList v)
	{
		isSpeed = v.GetBool(0);
		GetCostRever();
		StartCostRecover((int)m_lastCost);
	}

	private void InitEnergyDisplay(int maxCost)
	{
		m_listEnergy.Count = maxCost;
	}

	private void OnEnergyListAdd(GameObject obj, int index, bool a, CellDuelEnergy cell)
	{
		cell.SetIndex(index);
		cell.SetFilled(filled: false);
	}

	private void RefreshEnergyDisplay(float currentCost, bool animate)
	{
		foreach (KeyValuePair<GameObject, CellDuelEnergy> cell in m_listEnergy.ModuleTable.GetCells())
		{
			bool filled = (float)cell.Value.Index < currentCost;
			cell.Value.SetFilled(filled);
		}
	}

	private void PlayCostTransition(float oldCost, float newCost)
	{
		int curInt = (int)newCost;
		m_currentFill = newCost - (float)curInt;
		if (newCost <= oldCost && m_listEnergy.ModuleTable.Count() > 0)
		{
			m_listEnergy.ModuleTable.GetCellByIndex(0)?.PlayAnimation("Cast");
		}
		int newCostVal = curInt;
		m_Timer.RemoveTimer("CostPrev");
		m_Timer.AddTimerOnce("CostPrev", (float f) =>
		{
			if ((float)curInt != oldCost)
			{
				m_energyAnimator.Play((newCost > oldCost) ? "Next" : "Prev");
			}
		}, 0.25f);
		m_Timer.RemoveTimer("CostInit");
		m_Timer.AddTimerOnce("CostInit", (float f) =>
		{
			m_imgCurrectNum.Value = $"UI/Page/PetDuel/tex_petduel_num_0{curInt}.png";
			int num = m_listEnergy.ModuleTable.Count();
			for (int i = 0; i < num; i++)
			{
				CellDuelEnergy cellByIndex = m_listEnergy.ModuleTable.GetCellByIndex(i);
				cellByIndex.SetSelected(isSelected: false);
				if (i < newCostVal)
				{
					cellByIndex.SetFilled(filled: true);
				}
				else if (i == newCostVal)
				{
					cellByIndex.SetFilled(filled: false);
					cellByIndex.SetFill(m_currentFill);
					cellByIndex.PlayAnimation("Init");
				}
				else
				{
					cellByIndex.SetFilled(filled: false);
					cellByIndex.PlayAnimation("Init");
				}
			}
		}, 0.35f);
		StartCostRecover(curInt);
	}

	private void StartCostRecover(int cellIndex)
	{
		m_Timer.RemoveTimer("CostRecover");
		cellIndex = Mathf.Max(cellIndex, 0);
		if (cellIndex >= m_listEnergy.ModuleTable.Count())
		{
			m_recoverCell = null;
			m_currentFill = 0f;
			return;
		}
		CellDuelEnergy cellByIndex = m_listEnergy.ModuleTable.GetCellByIndex(cellIndex);
		if (m_recoverCell != null && m_recoverCell != cellByIndex)
		{
			m_recoverCell.SetFill(1f);
			cellByIndex.SetFilled(filled: false);
			cellByIndex.SetFill(m_currentFill);
		}
		else if (m_recoverCell == null)
		{
			m_currentFill = 0f;
		}
		m_recoverCell = cellByIndex;
		if (costRever <= 0f)
		{
			m_currentFill = 1f;
			m_recoverCell.SetFill(1f);
			return;
		}
		float rate = 1f / costRever;
		m_Timer.AddTimer("CostRecover", (float deltaTime) =>
		{
			if (!isPause)
			{
				if (m_currentFill >= 1f)
				{
					m_Timer.RemoveTimer("CostRecover");
				}
				else
				{
					m_currentFill += deltaTime * rate;
					if (m_currentFill >= 1f)
					{
						m_currentFill = 1f;
					}
					m_recoverCell?.SetFill(m_currentFill);
				}
			}
		});
	}

	private void OnSummonTryStart(EKiboArenaSystemEvent e, VarList v)
	{
		PlaySelectedAnimation(selected: true);
	}

	private void OnSummonDeselect(EKiboArenaSystemEvent e, VarList v)
	{
		PlaySelectedAnimation(selected: false);
	}

	private void OnEventPauseWorld(EWorldEvent eventId, VarList cVarList)
	{
		isPause = true;
	}

	private void OnEventResumeWorld(EWorldEvent eventId, VarList cVarList)
	{
		isPause = false;
	}

	private void PlaySelectedAnimation(bool selected)
	{
		foreach (KeyValuePair<GameObject, CellDuelEnergy> cell in m_listEnergy.ModuleTable.GetCells())
		{
			cell.Value.SetSelected((cell.Value.Index == 0) & selected);
		}
	}
}
