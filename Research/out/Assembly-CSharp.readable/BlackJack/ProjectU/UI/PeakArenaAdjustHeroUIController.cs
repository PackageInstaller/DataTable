using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaAdjustHeroUIController : UIControllerBase
{
	public Action<PeakArenaPlayerType, List<long>> EventOnAdjustHeroOk;

	public Action EventOnAdjustHero;

	private int m_msgBoxId;

	private int m_tempSelectTeamHeroId;

	private int m_tempSelectSpareHeroId;

	private List<long> m_newHeros = new List<long>(PeakArenaDefine.TeamHeroNum);

	private List<PeakArenaHeroUIData> m_teamHeros = new List<PeakArenaHeroUIData>(PeakArenaDefine.TeamHeroNum);

	private List<PeakArenaHeroUIData> m_spareHeros = new List<PeakArenaHeroUIData>(PeakArenaDefine.SpareHeroNum);

	private List<PeakArenaHeroUIController> m_spareHeroUIList = new List<PeakArenaHeroUIController>(PeakArenaDefine.SpareHeroNum);

	public List<PeakArenaHeroUIController> m_teamHeroUIList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./SpareHeroList/HeroList", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spareHeroRoot;

	[AutoBind("./SpareHeroList/HeroList/HeroArenaUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroPrefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroPrefab.SetActiveSafely(p2: false);
	}

	public void AutoActionOnAdjustHeroTimeOut()
	{
		Debug.Log("在这里处理队伍调整超时");
		if (!CanAction(p1: false))
		{
			return;
		}
		if (m_msgBoxId != 0)
		{
			MessageBox.Close(m_msgBoxId);
			m_msgBoxId = 0;
		}
		if (EventOnAdjustHeroOk != null)
		{
			PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
			if (currentProcess.myRole == PeakArenaRoleType.Blue)
			{
				EventOnAdjustHeroOk(PeakArenaPlayerType.Blue, null);
			}
			else if (currentProcess.myRole == PeakArenaRoleType.Red)
			{
				EventOnAdjustHeroOk(PeakArenaPlayerType.Red, null);
			}
		}
		Debug.Log("超时自动处理队伍调整");
	}

	public void RefreshView()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		bool flag = !Singleton<PeakArenaManager>.Instance.isPlayback && currentProcess.currentStage == PeakArenaStage.AdjustHero && (currentProcess.myRole == PeakArenaRoleType.Blue || currentProcess.myRole == PeakArenaRoleType.Red);
		gameObject.SetActiveSafely(flag);
		Debug.Log($"[PeakArenaAdjustHeroUIController]RefreshView,isShow={flag}");
		if (flag)
		{
			InitHeroData();
			CreateHeroUI();
			RefreshTeamList();
			RefreshSpareList();
			ShowDialogIfSpareTeamEmpty();
			m_rootStateCtrl.SetToUIStateExtra("Show", p2: false, p3: false);
		}
		else if (m_msgBoxId != 0)
		{
			MessageBox.Close(m_msgBoxId);
			m_msgBoxId = 0;
		}
	}

	public void RefreshOnActionDone(PeakArenaStage p1)
	{
		if (p1 == PeakArenaStage.AdjustHero)
		{
			bool flag = m_tempSelectTeamHeroId > 0;
			bool flag2 = m_tempSelectSpareHeroId > 0;
			m_tempSelectTeamHeroId = -1;
			m_tempSelectSpareHeroId = -1;
			if (flag)
			{
				RefreshTeamList();
			}
			if (flag2)
			{
				RefreshSpareList();
			}
		}
	}

	private void CreateHeroUI()
	{
		int num = PeakArenaDefine.SpareHeroNum - m_spareHeroUIList.Count;
		for (int i = 0; i < num; i++)
		{
			PeakArenaHeroUIController item = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(UnityEngine.Object.Instantiate(m_heroPrefab, m_spareHeroRoot.transform));
			m_spareHeroUIList.Add(item);
		}
	}

	private void RefreshTeamList()
	{
		_ = Singleton<PeakArenaManager>.Instance.currentProcess;
		for (int i = 0; i < m_teamHeroUIList.Count; i++)
		{
			if (i < m_teamHeros.Count)
			{
				PeakArenaHeroUIData peakArenaHeroUIData = m_teamHeros.get_Item(i);
				peakArenaHeroUIData.isUIShowPickSelect = peakArenaHeroUIData.heroData.heroId == m_tempSelectTeamHeroId;
				m_teamHeroUIList.get_Item(i).SetActiveSafely(p2: true);
				m_teamHeroUIList.get_Item(i).EventOnHeroClick = OnTeamHeroClick;
				m_teamHeroUIList.get_Item(i).RefreshHero(peakArenaHeroUIData);
			}
			else
			{
				m_teamHeroUIList.get_Item(i).SetActiveSafely(p2: false);
				m_teamHeroUIList.get_Item(i).EventOnHeroClick = null;
			}
		}
	}

	private void RefreshSpareList()
	{
		_ = Singleton<PeakArenaManager>.Instance.currentProcess;
		int num = m_spareHeros.Count - m_spareHeroUIList.Count;
		for (int i = 0; i < num; i++)
		{
			PeakArenaHeroUIController item = GameObjectUtility.AddControllerToGameObject<PeakArenaHeroUIController>(UnityEngine.Object.Instantiate(m_heroPrefab, m_spareHeroRoot.transform));
			m_spareHeroUIList.Add(item);
		}
		for (int j = 0; j < m_spareHeroUIList.Count; j++)
		{
			if (j < m_spareHeros.Count)
			{
				PeakArenaHeroUIData peakArenaHeroUIData = m_spareHeros.get_Item(j);
				peakArenaHeroUIData.isUIShowPickSelect = peakArenaHeroUIData.heroData.heroId == m_tempSelectSpareHeroId;
				m_spareHeroUIList.get_Item(j).SetActiveSafely(p2: true);
				m_spareHeroUIList.get_Item(j).RefreshSpare(peakArenaHeroUIData);
				m_spareHeroUIList.get_Item(j).EventOnHeroClick = OnSpareHeroClick;
			}
			else
			{
				m_spareHeroUIList.get_Item(j).SetActiveSafely(p2: true);
				m_spareHeroUIList.get_Item(j).EventOnHeroClick = null;
				m_spareHeroUIList.get_Item(j).RefreshSpare(null);
			}
		}
	}

	private void RefreshAssistInfo()
	{
		if (EventOnAdjustHero != null)
		{
			EventOnAdjustHero();
		}
	}

	private void ShowDialogIfSpareTeamEmpty()
	{
		if (CanAction(p1: false) && m_spareHeros.Count == 0)
		{
			m_msgBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_NoNeedAdjustHero), OnDialogEmptySpareTeamOkCallback);
		}
	}

	public void OnOkBtnClick()
	{
		if (!CanAction())
		{
			return;
		}
		m_msgBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_StringTable_ConfirmAdjustHero), () =>
		{
			m_msgBoxId = 0;
			if (Singleton<PeakArenaManager>.HasInstance)
			{
				PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
				PeakArenaPlayerData peakArenaPlayerData = ((currentProcess.myRole == PeakArenaRoleType.Blue) ? currentProcess.m_bluePlayer : currentProcess.m_redPlayer);
				bool flag = false;
				m_newHeros.Clear();
				for (int i = 0; i < m_teamHeros.Count; i++)
				{
					m_newHeros.Add(m_teamHeros.get_Item(i).heroData.heroHashKey);
					if (!flag && !peakArenaPlayerData.presentHeros.Contains(m_teamHeros.get_Item(i).heroData))
					{
						flag = true;
					}
				}
				if (EventOnAdjustHeroOk != null)
				{
					EventOnAdjustHeroOk(peakArenaPlayerData.playerType, flag ? m_newHeros : null);
				}
			}
		}, null);
	}

	private void OnDialogEmptySpareTeamOkCallback()
	{
		m_msgBoxId = 0;
		if (Singleton<PeakArenaManager>.HasInstance && CanAction(p1: false))
		{
			PeakArenaPlayerType arg = ((Singleton<PeakArenaManager>.Instance.currentProcess.myRole != PeakArenaRoleType.Blue) ? PeakArenaPlayerType.Red : PeakArenaPlayerType.Blue);
			if (EventOnAdjustHeroOk != null)
			{
				EventOnAdjustHeroOk(arg, null);
			}
		}
	}

	private void OnTeamHeroClick(int p1)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.LogError("观众不能操作");
		}
		else
		{
			if (currentProcess.isActionDone)
			{
				return;
			}
			if (m_tempSelectSpareHeroId > 0)
			{
				int num = -1;
				int num2 = -1;
				for (int i = 0; i < m_teamHeros.Count; i++)
				{
					if (m_teamHeros.get_Item(i).heroData.heroId == p1)
					{
						num = i;
					}
					if (m_teamHeros.get_Item(i).heroData.heroId == m_tempSelectSpareHeroId && i != num)
					{
						m_tempSelectTeamHeroId = -1;
						RefreshTeamList();
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_WillTeamContainsSameHero);
						return;
					}
				}
				for (int j = 0; j < m_spareHeros.Count; j++)
				{
					if (m_spareHeros.get_Item(j).heroData.heroId == m_tempSelectSpareHeroId)
					{
						num2 = j;
						break;
					}
				}
				if (num >= 0 && num2 >= 0)
				{
					PeakArenaHeroUIData value = m_teamHeros.get_Item(num);
					m_teamHeros.set_Item(num, m_spareHeros.get_Item(num2));
					m_spareHeros.set_Item(num2, value);
					m_tempSelectTeamHeroId = -1;
					m_tempSelectSpareHeroId = -1;
				}
				else
				{
					if (num == -1)
					{
						m_tempSelectTeamHeroId = -1;
					}
					else
					{
						m_tempSelectTeamHeroId = p1;
					}
					if (num2 == -1)
					{
						m_tempSelectSpareHeroId = -1;
					}
				}
				RefreshTeamList();
				RefreshSpareList();
				RefreshAssistInfo();
			}
			else if (m_tempSelectTeamHeroId == p1)
			{
				m_tempSelectTeamHeroId = -1;
				RefreshTeamList();
			}
			else
			{
				m_tempSelectTeamHeroId = p1;
				RefreshTeamList();
			}
		}
	}

	private void OnSpareHeroClick(int p1)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.myRole == PeakArenaRoleType.Audience)
		{
			Debug.LogError("观众不能操作");
		}
		else
		{
			if (currentProcess.isActionDone)
			{
				return;
			}
			if (m_tempSelectTeamHeroId > 0)
			{
				int num = -1;
				int num2 = -1;
				for (int i = 0; i < m_teamHeros.Count; i++)
				{
					if (m_teamHeros.get_Item(i).heroData.heroId == m_tempSelectTeamHeroId)
					{
						num = i;
					}
					if (m_teamHeros.get_Item(i).heroData.heroId == p1 && i != num)
					{
						m_tempSelectSpareHeroId = -1;
						RefreshSpareList();
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_WillTeamContainsSameHero);
						return;
					}
				}
				for (int j = 0; j < m_spareHeros.Count; j++)
				{
					if (m_spareHeros.get_Item(j).heroData.heroId == p1)
					{
						num2 = j;
						break;
					}
				}
				if (num >= 0 && num2 >= 0)
				{
					PeakArenaHeroUIData value = m_spareHeros.get_Item(num2);
					m_spareHeros.set_Item(num2, m_teamHeros.get_Item(num));
					m_teamHeros.set_Item(num, value);
					m_tempSelectTeamHeroId = -1;
					m_tempSelectSpareHeroId = -1;
				}
				else
				{
					if (num2 == -1)
					{
						m_tempSelectSpareHeroId = -1;
					}
					else
					{
						m_tempSelectSpareHeroId = p1;
					}
					if (num == -1)
					{
						m_tempSelectTeamHeroId = -1;
					}
				}
				RefreshTeamList();
				RefreshSpareList();
				RefreshAssistInfo();
			}
			else if (m_tempSelectSpareHeroId == p1)
			{
				m_tempSelectSpareHeroId = -1;
				RefreshSpareList();
			}
			else
			{
				m_tempSelectSpareHeroId = p1;
				RefreshSpareList();
			}
		}
	}

	private void InitHeroData()
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		PeakArenaPlayerData peakArenaPlayerData = ((currentProcess.myRole == PeakArenaRoleType.Blue) ? currentProcess.m_bluePlayer : currentProcess.m_redPlayer);
		m_teamHeros.Clear();
		m_spareHeros.Clear();
		for (int i = 0; i < peakArenaPlayerData.presentHeros.Count; i++)
		{
			PeakArenaHeroUIData peakArenaHeroUIData = new PeakArenaHeroUIData();
			peakArenaHeroUIData.heroData = peakArenaPlayerData.presentHeros.get_Item(i);
			peakArenaHeroUIData.isUIShowBanned = false;
			peakArenaHeroUIData.isUIShowPicked = false;
			peakArenaHeroUIData.isUIShowVocation = true;
			m_teamHeros.Add(peakArenaHeroUIData);
		}
		m_teamHeros.Sort(HeroDataSortor);
		if (peakArenaPlayerData.allHeroDic.Count > peakArenaPlayerData.presentHeros.Count)
		{
			foreach (PeakArenaHeroData value in peakArenaPlayerData.allHeroDic.Values)
			{
				if (!peakArenaPlayerData.presentHeros.Contains(value))
				{
					PeakArenaHeroUIData peakArenaHeroUIData2 = new PeakArenaHeroUIData();
					peakArenaHeroUIData2.heroData = value;
					peakArenaHeroUIData2.isUIShowBanned = false;
					peakArenaHeroUIData2.isUIShowPicked = false;
					peakArenaHeroUIData2.isUIShowVocation = true;
					m_spareHeros.Add(peakArenaHeroUIData2);
				}
			}
		}
		m_spareHeros.Sort(HeroDataSortor);
	}

	private int HeroDataSortor(PeakArenaHeroUIData p1, PeakArenaHeroUIData p2)
	{
		if (p2.heroData == null)
		{
			return -1;
		}
		if (p1.heroData == null)
		{
			return 1;
		}
		return p1.heroData.heroId - p2.heroData.heroId;
	}

	private bool CanAction(bool p1 = true)
	{
		PeakArenaProcessBase currentProcess = Singleton<PeakArenaManager>.Instance.currentProcess;
		if (currentProcess.myRole == PeakArenaRoleType.Audience)
		{
			return false;
		}
		if (currentProcess.isActionDone)
		{
			return false;
		}
		if (currentProcess.currentStage != PeakArenaStage.AdjustHero)
		{
			return false;
		}
		return true;
	}
}
