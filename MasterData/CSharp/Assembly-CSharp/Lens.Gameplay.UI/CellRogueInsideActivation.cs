using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellRogueInsideActivation : UIModule
{
	public class Const
	{
		public const string IMG_ICON = "img_icon";

		public const string LIST_EVOLUTION_INFO = "list_EvolutionInfo";

		public const string IMG_DRAGPNLEVEL = "img_dragonLevel";

		public const string TXT_CARPNUM = "txt_carpNum";

		public const string LIST_EVOLUTIONLAYOUT = "list_EvolutionLayout";

		public const string DRAGPN_LEVEL = "dragon_level";
	}

	private int m_Id;

	private bool m_isAcquire = true;

	private LImage img_icon;

	private LImage img_dragonLevel;

	private LTextMeshProUGUI txt_carpNum;

	private LTextMeshProUGUI txt_dragon_level;

	private LList list_Evolution;

	private HorizontalLayoutGroup m_listEvolutionLayout;

	private TableComponent<CellRogueInsideDragonEvolution> m_RogueEvolutionItemLst;

	private RectTransform m_rectEvolution;

	private Dictionary<int, int> m_RogueEvolutionDic;

	private int m_RogueLevelIndex;

	private int dragonCarpNum;

	private string levelStr = "UI/Atlas/DungeonNum/tex_dungeon_dec_numA";

	private readonly (int value, string level)[] dragon_Level = new (int, string)[5]
	{
		(0, "Ⅰ"),
		(1, "ⅠⅠ"),
		(2, "ⅠⅠⅠ"),
		(3, "Ⅳ"),
		(4, "Ⅴ")
	};

	public override void Created()
	{
		img_icon = bind.GetComponent<LImage>("img_icon");
		img_dragonLevel = bind.GetComponent<LImage>("img_dragonLevel");
		txt_carpNum = bind.GetComponent<LTextMeshProUGUI>("txt_carpNum");
		txt_dragon_level = bind.GetComponent<LTextMeshProUGUI>("dragon_level");
		m_listEvolutionLayout = bind.GetComponent<HorizontalLayoutGroup>("list_EvolutionLayout");
		list_Evolution = bind.GetComponent<LList>("list_EvolutionInfo");
		m_rectEvolution = list_Evolution.GetComponent<RectTransform>();
		m_RogueEvolutionItemLst = AddComponent<TableComponent<CellRogueInsideDragonEvolution>>();
		LList lList = list_Evolution;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnRogueEvolution));
	}

	private void Refresh()
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_Id);
		if (data != null)
		{
			int num = 0;
			if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(m_Id))
			{
				num = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(m_Id).m_NowLevel - 1;
			}
			string icon = data.GetIcon(num);
			img_icon.LoadSprite(icon);
			img_dragonLevel.LoadSprite(levelStr + (num + 1));
			txt_carpNum.text = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(data.needCarpType).ToString();
			(int, string)[] array = dragon_Level;
			for (int i = 0; i < array.Length; i++)
			{
				var (num2, text) = array[i];
				if (num2 == num)
				{
					txt_dragon_level.text = text;
					break;
				}
			}
		}
		m_RogueLevelIndex = 0;
		m_RogueEvolutionDic = data.carpTypeNeedLevelUp;
		dragonCarpNum = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(data.needCarpType);
		int totalCount = data.maxLevelNum + 1;
		list_Evolution.totalCount = totalCount;
		list_Evolution.ReloadData();
		LayoutRebuilder.ForceRebuildLayoutImmediate(m_rectEvolution);
	}

	private void OnRogueEvolution(GameObject go, int index, bool isAnim)
	{
		CellRogueInsideDragonEvolution cellRogueInsideDragonEvolution = m_RogueEvolutionItemLst.Spawn(go, index);
		bool flag = m_RogueEvolutionDic.ContainsKey(m_RogueLevelIndex) && index == m_RogueEvolutionDic.get_Item(m_RogueLevelIndex);
		cellRogueInsideDragonEvolution.Refresh(dragonCarpNum, m_RogueEvolutionDic.get_Item(m_RogueLevelIndex), index, flag, m_isAcquire);
		if (flag)
		{
			int key = m_RogueLevelIndex + 1;
			if (m_RogueEvolutionDic.ContainsKey(key))
			{
				m_RogueLevelIndex++;
			}
		}
	}

	public void DragonNeedCarpNum(int currentCarpCount, int requiredCarpCount)
	{
		Dictionary<GameObject, CellRogueInsideDragonEvolution> cells = m_RogueEvolutionItemLst.GetCells();
		if (cells == null)
		{
			return;
		}
		int num = 0;
		foreach (CellRogueInsideDragonEvolution value in cells.Values)
		{
			if (num == currentCarpCount)
			{
				value.CarpClickPlayAnimStar(RogueActivationStatus.Obtain, isSelect: true);
				break;
			}
			num++;
		}
	}

	public void SelectCarpItem(RogueActivationStatus status, bool isSelect = false)
	{
		foreach (KeyValuePair<GameObject, CellRogueInsideDragonEvolution> cell in m_RogueEvolutionItemLst.GetCells())
		{
			cell.Value.CarpClickPlayAnimStar(status, isSelect);
		}
	}

	public void HintElement(int elementType, bool isPlayAnim = true)
	{
		Dictionary<GameObject, CellRogueInsideDragonEvolution> cells = m_RogueEvolutionItemLst.GetCells();
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_Id);
		if (data == null)
		{
			return;
		}
		int num = 0;
		if (m_isAcquire)
		{
			int num2 = 0;
			int num3 = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(elementType) + 1;
			{
				foreach (KeyValuePair<GameObject, CellRogueInsideDragonEvolution> item in cells)
				{
					if (data.needCarpType == elementType)
					{
						if (item.Value.GetIsEvolution())
						{
							if (m_RogueEvolutionDic.ContainsKey(num2))
							{
								item.Value.HintSchedule(num3 >= m_RogueEvolutionDic.get_Item(num2), isPlayAnim);
							}
							num2++;
						}
						else
						{
							item.Value.HintSchedule(num3 >= num, isPlayAnim);
						}
						num++;
					}
					else
					{
						item.Value.ShowHintEvolution();
					}
				}
				return;
			}
		}
		CellRogueInsideDragonEvolution cellRogueInsideDragonEvolution = null;
		foreach (KeyValuePair<GameObject, CellRogueInsideDragonEvolution> item2 in cells)
		{
			if (data.needCarpType == elementType)
			{
				if (item2.Value.IsAlreadyExists())
				{
					cellRogueInsideDragonEvolution?.HintSchedule(isMeet: false, isPlayAnim);
					cellRogueInsideDragonEvolution = item2.Value;
				}
				else if (cellRogueInsideDragonEvolution != null)
				{
					if (num != 1)
					{
						cellRogueInsideDragonEvolution.HintSchedule(isMeet: true, isPlayAnim);
					}
					break;
				}
				num++;
			}
			else
			{
				item2.Value.ShowHintEvolution();
			}
		}
	}

	public void LoopPlayFirstStar()
	{
		foreach (KeyValuePair<GameObject, CellRogueInsideDragonEvolution> cell in m_RogueEvolutionItemLst.GetCells())
		{
			if (m_RogueEvolutionItemLst.IndexOf(cell.Value) == 0)
			{
				if (cell.Value.GetIsEvolution())
				{
					cell.Value.PlayAnimLoopLow(resetUI: true);
				}
			}
			else
			{
				cell.Value.ShowHintEvolution();
			}
		}
	}

	public void SetActivationId(int id, bool isAcquire = true)
	{
		m_Id = id;
		m_isAcquire = isAcquire;
		Refresh();
	}

	public override void OnClose()
	{
		LList lList = list_Evolution;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnRogueEvolution));
	}
}
