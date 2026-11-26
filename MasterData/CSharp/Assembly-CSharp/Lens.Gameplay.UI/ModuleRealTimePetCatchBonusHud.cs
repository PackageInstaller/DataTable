using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleRealTimePetCatchBonusHud : UIModule
{
	private enum RateInfoIndex
	{
		Final,
		Card,
		Hp,
		Survey,
		Food,
		Nest,
		Link,
		Guarantee
	}

	public enum EBonusArrowType
	{
		None = 0,
		Up1 = 1,
		Up2 = 2,
		Up3 = 3,
		Down1 = -1,
		Down2 = -2
	}

	private readonly struct BonusItem(RateInfoIndex index, string name, float value, EBonusArrowType arrowType)
	{
		public readonly RateInfoIndex Index = index;

		public readonly string Name = name;

		public readonly float Value = value;

		public readonly EBonusArrowType ArrowType = arrowType;
	}

	private const string BIND_TABLE_VIEW_BONUS = "LTableViewBonus";

	private const string BIND_TABLE_VIEW_DOT = "LTableViewDot";

	private const string BIND_UPPER_LIMIT = "UpperLimit";

	private const string BIND_TXT_UPPER_LIMIT = "txtUpperLimit";

	private const string BIND_TASK_PROGRESS = "TaskProgress";

	private const string BIND_TASK_MAX_TEXT = "maxProgValueText";

	private const string BIND_TASK_CUR_TEXT = "curProgValueText";

	private const string BIND_TASK_FILL = "taskProgressFill";

	private const string BIND_BONUS_BOARD = "BonusBoard";

	private const string BIND_TASK_COMPLETE = "TaskComplete";

	private const string BIND_TASK_MAX_FULL_TEXT = "maxFullLevText";

	private const string BIND_TASK_CUR_FULL_TEXT = "curFullLevText";

	private const string ANIM_PARAM_SHOW = "Show";

	private const string ANIM_PARAM_FRESH = "Fresh";

	private LTableView m_bonusTableView;

	private LTableView m_dotTableView;

	private TableComponent<CellRealTimePetCatchBonus> m_bonusCellTable;

	private readonly List<BonusItem> m_bonusItems = new List<BonusItem>();

	private int m_lastRefreshFrame = -1;

	private uint m_lastRefreshBallId;

	private GameObject m_upperLimit;

	private TextMeshProUGUI m_upperLimitText;

	private string m_lastUpperLimitTextKey;

	private bool m_lastUpperLimitVisible;

	private GameObject m_taskProgress;

	private LTextMeshProUGUI m_taskMaxText;

	private LTextMeshProUGUI m_taskCurText;

	private LImage m_taskProgressFill;

	private int m_lastTaskPetId = -1;

	private int m_lastTaskCur = -1;

	private int m_lastTaskMax = -1;

	private GameObject m_bonusBoard;

	private GameObject m_taskComplete;

	private LTextMeshProUGUI m_taskMaxFullText;

	private LTextMeshProUGUI m_taskCurFullText;

	private bool m_hasTaskProgress;

	private readonly List<GameObject> m_taskProgressParts = new List<GameObject>();

	private Animator m_bonusAnimator;

	private Animator m_upperLimitAnimator;

	private ulong m_lastAimedMonsterGuid;

	private static readonly Dictionary<int, string> TxtKeyMap = new Dictionary<int, string>
	{
		[1] = "ui_starlink_catch_basic_factor",
		[2] = "ui_starlink_hp_factor",
		[3] = "ui_starlink_iconography_factor",
		[4] = "ui_starlink_dishes_factor",
		[6] = "ui_starlink_power_factor",
		[7] = "ui_starlink_guarantee_factor"
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_bonusTableView = bind.GetComponent<LTableView>("LTableViewBonus");
		m_dotTableView = bind.GetComponent<LTableView>("LTableViewDot");
		m_upperLimit = bind.GetComponent<RectTransform>("UpperLimit")?.gameObject;
		m_upperLimitText = bind.GetComponent<TextMeshProUGUI>("txtUpperLimit");
		m_taskProgress = bind.GetComponent<RectTransform>("TaskProgress")?.gameObject;
		m_taskMaxText = bind.GetComponent<LTextMeshProUGUI>("maxProgValueText");
		m_taskCurText = bind.GetComponent<LTextMeshProUGUI>("curProgValueText");
		m_taskProgressFill = bind.GetComponent<LImage>("taskProgressFill");
		m_bonusBoard = bind.GetComponent<RectTransform>("BonusBoard")?.gameObject;
		m_taskComplete = bind.GetComponent<RectTransform>("TaskComplete")?.gameObject;
		m_taskMaxFullText = bind.GetComponent<LTextMeshProUGUI>("maxFullLevText");
		m_taskCurFullText = bind.GetComponent<LTextMeshProUGUI>("curFullLevText");
		if (m_bonusBoard != null)
		{
			m_bonusAnimator = m_bonusBoard.GetComponent<Animator>();
		}
		if (m_upperLimit != null)
		{
			m_upperLimitAnimator = m_upperLimit.GetComponent<Animator>();
		}
		if (m_taskProgress != null && m_taskComplete != null)
		{
			RectTransform rectTransform = m_taskProgress.transform as RectTransform;
			RectTransform rectTransform2 = m_taskComplete.transform as RectTransform;
			rectTransform2?.SetParent(rectTransform, worldPositionStays: false);
			if (rectTransform2 != null)
			{
				rectTransform2.anchorMin = Vector2.zero;
				rectTransform2.anchorMax = Vector2.one;
				rectTransform2.offsetMin = Vector2.zero;
				rectTransform2.offsetMax = Vector2.zero;
				rectTransform2.SetAsLastSibling();
			}
		}
		m_taskProgressParts.Clear();
		if (m_taskProgress != null)
		{
			Transform transform = m_taskProgress.transform;
			for (int i = 0; i < transform.childCount; i++)
			{
				GameObject gameObject = transform.GetChild(i).gameObject;
				if (gameObject != m_taskComplete)
				{
					m_taskProgressParts.Add(gameObject);
				}
			}
		}
		SetTaskCompleteState(complete: false);
		SetUpperLimit(visible: false, string.Empty);
	}

	public override void Created()
	{
		m_bonusCellTable = AddComponent<TableComponent<CellRealTimePetCatchBonus>>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (m_bonusTableView != null)
		{
			m_bonusTableView.cellOnUseDelegate = OnBonusCellUse;
		}
		if (m_dotTableView != null)
		{
			m_dotTableView.cellOnUseDelegate = OnDotCellUse;
		}
	}

	public override void OnClose()
	{
		if (m_bonusTableView != null)
		{
			m_bonusTableView.cellOnUseDelegate = null;
		}
		if (m_dotTableView != null)
		{
			m_dotTableView.cellOnUseDelegate = null;
		}
		m_bonusItems.Clear();
		m_bonusCellTable?.Clear();
		if (m_bonusBoard != null)
		{
			m_bonusBoard.SetActive(value: false);
		}
		if (m_taskComplete != null)
		{
			m_taskComplete.SetActive(value: false);
		}
		SetUpperLimit(visible: false, string.Empty);
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
		m_bonusTableView = null;
		m_dotTableView = null;
		m_bonusCellTable = null;
	}

	public void Refresh(float[] infos)
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		ulong valueOrDefault = (((realTimePetCatchInstance == null || !realTimePetCatchInstance.HasAimedTarget) ? null : realTimePetCatchInstance.AimedMonster?.GetEntity<MonsterEntity>())?.data?.UUID).GetValueOrDefault();
		bool flag = valueOrDefault != m_lastAimedMonsterGuid && m_lastAimedMonsterGuid != 0;
		m_lastAimedMonsterGuid = valueOrDefault;
		RefreshUpperLimit(flag);
		RefreshTaskProgress();
		uint num = realTimePetCatchInstance?.CurrentBallId ?? 0;
		bool flag2 = num != m_lastRefreshBallId;
		if (infos != null && !flag2 && Time.frameCount == m_lastRefreshFrame)
		{
			return;
		}
		m_lastRefreshFrame = Time.frameCount;
		m_lastRefreshBallId = num;
		BuildBonusItems(infos);
		bool flag3 = m_hasTaskProgress || m_bonusItems.Count > 0;
		if (m_bonusBoard != null && m_bonusBoard.activeSelf != flag3)
		{
			m_bonusBoard.SetActive(flag3);
		}
		if (m_bonusAnimator != null)
		{
			m_bonusAnimator.SetBool("Show", flag3);
			if (flag3 & flag)
			{
				m_bonusAnimator.SetTrigger("Fresh");
			}
		}
		if (m_bonusTableView != null)
		{
			int num2 = (m_hasTaskProgress ? 1 : 0);
			int num3 = m_bonusItems.Count + num2;
			if (!flag2 && m_bonusTableView.totalCount == num3 && m_bonusCellTable.Count() == num3 && m_bonusCellTable.TryGetCell(0, out var cell) && cell.Index < 0 == m_hasTaskProgress)
			{
				for (int i = 0; i < m_bonusItems.Count; i++)
				{
					if (m_bonusCellTable.TryGetCell(i + num2, out var cell2))
					{
						BonusItem bonusItem = m_bonusItems.get_Item(i);
						cell2.SetData((int)bonusItem.Index, bonusItem.Name, bonusItem.Value, bonusItem.ArrowType);
					}
				}
				return;
			}
			m_bonusCellTable.Clear();
			m_bonusTableView.totalCount = num3;
			m_bonusTableView.ReloadData();
		}
		if (m_dotTableView != null)
		{
			m_dotTableView.totalCount = m_bonusItems.Count;
			m_dotTableView.ReloadData();
		}
	}

	private void RefreshTaskProgress()
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		MonsterEntity monsterEntity = ((realTimePetCatchInstance == null || !realTimePetCatchInstance.HasAimedTarget) ? null : realTimePetCatchInstance.AimedMonster?.GetEntity<MonsterEntity>());
		PetStore store = StoreManager.GetStore<PetStore>();
		LuaTable l_CatalogStore = LuaShitManager.L_CatalogStore;
		bool flag = false;
		if (monsterEntity != null && store != null && l_CatalogStore != null)
		{
			int basePetId = monsterEntity.data.config.GetBasePetId();
			bool flag2 = l_CatalogStore.DoFunc<int, bool>("isGetPet", basePetId);
			bool flag3 = PetCatchManager.CheckCatchRejectReason(monsterEntity.data) == PetCatchManager.ECatchRejectReason.None && PetCatchManager.CheckStarshineCatchRejectReason(monsterEntity.data, realTimePetCatchInstance?.CurrentBallType ?? 0) == PetCatchManager.EStarshineCatchRejectReason.None;
			flag = flag2 & flag3;
		}
		m_hasTaskProgress = flag;
		if (!flag)
		{
			if (m_taskProgress != null)
			{
				m_taskProgress.SetActive(value: false);
			}
			if (m_taskComplete != null && m_taskComplete.activeSelf)
			{
				m_taskComplete.SetActive(value: false);
			}
			m_lastTaskPetId = -1;
			m_lastTaskCur = -1;
			m_lastTaskMax = -1;
			return;
		}
		int basePetId2 = monsterEntity.data.config.GetBasePetId();
		(int, int) petCatalogInfo = store.GetPetCatalogInfo(basePetId2);
		int item = petCatalogInfo.Item1;
		int item2 = petCatalogInfo.Item2;
		bool taskCompleteState = item2 > 0 && item >= item2;
		SetTaskCompleteState(taskCompleteState);
		if (basePetId2 != m_lastTaskPetId || item != m_lastTaskCur || item2 != m_lastTaskMax)
		{
			if (m_taskCurText != null)
			{
				m_taskCurText.text = item.ToString();
			}
			if (m_taskMaxText != null)
			{
				m_taskMaxText.text = $"/{item2}";
			}
			if (m_taskCurFullText != null)
			{
				m_taskCurFullText.text = item.ToString();
			}
			if (m_taskMaxFullText != null)
			{
				m_taskMaxFullText.text = $"/{item2}";
			}
			if (m_taskProgressFill != null)
			{
				m_taskProgressFill.fillAmount = ((item2 > 0) ? Mathf.Clamp01((float)item / (float)item2) : 0f);
			}
			m_lastTaskPetId = basePetId2;
			m_lastTaskCur = item;
			m_lastTaskMax = item2;
		}
	}

	private void SetTaskCompleteState(bool complete)
	{
		if (m_taskComplete != null && m_taskComplete.activeSelf != complete)
		{
			m_taskComplete.SetActive(complete);
		}
		for (int i = 0; i < m_taskProgressParts.Count; i++)
		{
			GameObject gameObject = m_taskProgressParts.get_Item(i);
			if (gameObject != null && gameObject.activeSelf == complete)
			{
				gameObject.SetActive(!complete);
			}
		}
	}

	private void RefreshUpperLimit(bool monsterChanged)
	{
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		MonsterData monsterData = ((realTimePetCatchInstance == null || !realTimePetCatchInstance.HasAimedTarget) ? null : realTimePetCatchInstance.AimedMonster?.GetEntity<MonsterEntity>()?.data);
		PetCatchManager.ECatchRejectReason reason = ((monsterData != null) ? PetCatchManager.CheckCatchRejectReason(monsterData) : PetCatchManager.ECatchRejectReason.None);
		string text = PetCatchManager.CheckStarshineCatchRejectReason(monsterData, realTimePetCatchInstance?.CurrentBallType ?? 0) switch
		{
			PetCatchManager.EStarshineCatchRejectReason.Color => "ui_starlink_limit_08", 
			PetCatchManager.EStarshineCatchRejectReason.Colorful => "ui_starlink_limit_09", 
			_ => GetUpperLimitTextKey(reason, monsterData), 
		};
		SetUpperLimit(!string.IsNullOrEmpty(text), text, monsterChanged);
	}

	private void SetUpperLimit(bool visible, string textKey, bool monsterChanged = false)
	{
		if (m_upperLimit != null && m_lastUpperLimitVisible != visible)
		{
			m_upperLimit.SetActive(visible);
		}
		if (m_upperLimitAnimator != null)
		{
			m_upperLimitAnimator.SetBool("Show", visible);
			if (visible & monsterChanged)
			{
				m_upperLimitAnimator.SetTrigger("Fresh");
			}
		}
		if ((m_upperLimitText != null) & visible)
		{
			string value = TDWordsTable.GetValue(textKey);
			if (m_lastUpperLimitTextKey != textKey || m_upperLimitText.text != value)
			{
				m_upperLimitText.text = value;
			}
		}
		m_lastUpperLimitVisible = visible;
		m_lastUpperLimitTextKey = textKey;
	}

	private string GetUpperLimitTextKey(PetCatchManager.ECatchRejectReason reason, MonsterData data)
	{
		switch (reason)
		{
		case PetCatchManager.ECatchRejectReason.LevelOverLimit:
			return "ui_starlink_limit_01";
		case PetCatchManager.ECatchRejectReason.HpAboveThreshold:
			return "ui_starlink_limit_02";
		case PetCatchManager.ECatchRejectReason.SkillUncatchable:
			return "ui_starlink_limit_03";
		case PetCatchManager.ECatchRejectReason.FierceOrStory:
			if (data == null || data.CatchType != MonsterData.ECatchType.StoryEnemy)
			{
				return "ui_starlink_limit_04";
			}
			return "ui_starlink_limit_05";
		case PetCatchManager.ECatchRejectReason.MythicalBeastCountLimit:
			return "ui_starlink_limit_06";
		case PetCatchManager.ECatchRejectReason.Summon:
			return "ui_starlink_limit_07";
		default:
			return string.Empty;
		}
	}

	private void BuildBonusItems(float[] infos)
	{
		m_bonusItems.Clear();
		if (infos == null || infos.Length < 8)
		{
			return;
		}
		RealTimePetCatchInstance realTimePetCatchInstance = AzurWorld.PetCatchManagerMgr?.GetRealTimePetCatchInstance();
		MonsterData monsterData = (realTimePetCatchInstance?.AimedMonster.GetEntity<MonsterEntity>())?.data;
		EBonusArrowType arrowType = EBonusArrowType.None;
		EBonusArrowType arrowType2 = EBonusArrowType.None;
		if (monsterData != null)
		{
			int level = monsterData.level;
			float totalHp = monsterData.GetTotalHp();
			float totalMaxHp = monsterData.GetTotalMaxHp();
			float hpPer = ((totalMaxHp > 0f) ? (totalHp / totalMaxHp) : 1f);
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData((int)(realTimePetCatchInstance?.CurrentBallId ?? 0));
			int rarity = ((data != null) ? data.rarity : 0);
			TDPetCatchFactor factor = default;
			bool flag = false;
			foreach (KeyValuePair<int, TDPetCatchFactor> item in TDBaseTable<TDPetCatchFactorTable, TDPetCatchFactor, int>.GetInstance())
			{
				if (item.Value.level == level)
				{
					factor = item.Value;
					flag = true;
					break;
				}
			}
			if (flag)
			{
				arrowType2 = ConvertIntToArrowType(GetHpFactorValue(factor, hpPer));
				arrowType = ConvertIntToArrowType(GetCardFactorValue(factor, rarity));
			}
		}
		AddBonusItem(RateInfoIndex.Card, infos, arrowType);
		AddBonusItem(RateInfoIndex.Hp, infos, arrowType2);
		EBonusArrowType arrowType3 = EBonusArrowType.None;
		if (Mathf.Abs(infos[4]) > 0.001f)
		{
			arrowType3 = EBonusArrowType.Up2;
		}
		AddBonusItem(RateInfoIndex.Food, infos, arrowType3);
		AddBonusItem(RateInfoIndex.Nest, infos, GetDefaultArrowType(infos[5]));
		EBonusArrowType arrowType4 = EBonusArrowType.None;
		if (monsterData != null)
		{
			float linkPowerCoef = GetLinkPowerCoef(monsterData);
			arrowType4 = GetLinkPowerArrowType(linkPowerCoef);
		}
		AddBonusItem(RateInfoIndex.Link, infos, arrowType4);
		AddBonusItem(RateInfoIndex.Guarantee, infos, GetDefaultArrowType(infos[7]));
	}

	private void AddBonusItem(RateInfoIndex index, float[] infos, EBonusArrowType arrowType)
	{
		if (arrowType != EBonusArrowType.None)
		{
			float value = infos[(int)index];
			string value2 = TDWordsTable.GetValue(TxtKeyMap.TryGetValue((int)index, out var value3) ? value3 : string.Empty);
			m_bonusItems.Add(new BonusItem(index, value2, value, arrowType));
		}
	}

	private EBonusArrowType GetDefaultArrowType(float value)
	{
		if (value > 0f)
		{
			if (value >= 30f)
			{
				return EBonusArrowType.Up3;
			}
			if (value >= 10f)
			{
				return EBonusArrowType.Up2;
			}
			return EBonusArrowType.Up1;
		}
		if (value < 0f)
		{
			if (value <= -20f)
			{
				return EBonusArrowType.Down2;
			}
			return EBonusArrowType.Down1;
		}
		return EBonusArrowType.None;
	}

	private int GetHpFactorValue(TDPetCatchFactor factor, float hpPer)
	{
		if (hpPer >= 1f)
		{
			return 0;
		}
		if (hpPer > 0.9f)
		{
			return factor.enemyHpA;
		}
		if (hpPer > 0.8f)
		{
			return factor.enemyHpB;
		}
		if (hpPer > 0.7f)
		{
			return factor.enemyHpC;
		}
		if (hpPer > 0.6f)
		{
			return factor.enemyHpD;
		}
		if (hpPer > 0.5f)
		{
			return factor.enemyHpE;
		}
		if (hpPer > 0.4f)
		{
			return factor.enemyHpF;
		}
		if (hpPer > 0.3f)
		{
			return factor.enemyHpG;
		}
		if (hpPer > 0.2f)
		{
			return factor.enemyHpH;
		}
		if (hpPer > 0.1f)
		{
			return factor.enemyHpI;
		}
		return factor.enemyHpJ;
	}

	private int GetCardFactorValue(TDPetCatchFactor factor, int rarity)
	{
		return rarity switch
		{
			0 => factor.cardA, 
			1 => factor.cardB, 
			2 => factor.cardC, 
			3 => factor.cardD, 
			4 => factor.cardE, 
			_ => factor.cardA, 
		};
	}

	private EBonusArrowType ConvertIntToArrowType(int val)
	{
		return val switch
		{
			1 => EBonusArrowType.Up1, 
			2 => EBonusArrowType.Up2, 
			3 => EBonusArrowType.Up3, 
			-1 => EBonusArrowType.Down1, 
			-2 => EBonusArrowType.Down2, 
			_ => EBonusArrowType.None, 
		};
	}

	private float GetLinkPowerCoef(MonsterData monsterData)
	{
		if (monsterData == null)
		{
			return 1f;
		}
		int level = monsterData.level;
		int currencyId = 22;
		long currencyNum = AzurWorld.playerMgr.myPlayerData.GetCurrencyNum(currencyId);
		int num = level;
		if (currencyNum < num)
		{
			int levelDelta = (int)(num - currencyNum);
			return (float)PetCatchUtility.GetLevelDecreaseParam(monsterData.monsterType, levelDelta) / 10000f;
		}
		int dataByDefaultInt = TDGameTable.GetDataByDefaultInt("PETCATCH_REDUCE_PARAM", 0);
		int dataByDefaultInt2 = TDGameTable.GetDataByDefaultInt("PETCATCH_INCREASE_PARAM", 0);
		float num2 = TDGameTable.GetDataByDefaultInt("PETCATCH_MAX_LEVEL_INFLUENCE_RANGE", 0);
		float a = (float)(currencyNum + dataByDefaultInt) / (float)(num + dataByDefaultInt2);
		float b = num2 / 10000f;
		return Mathf.Min(a, b);
	}

	private EBonusArrowType GetLinkPowerArrowType(float coef)
	{
		float result = 0.8f;
		float result2 = 1.05f;
		float result3 = 1.1f;
		TDGame data = TDGameTable.GetData("STARLINK_CATCHPOWER_FACTOR_PARAM");
		if (data != null && !string.IsNullOrEmpty(data.value))
		{
			string[] array = data.value.Split('|');
			if (array.Length >= 3)
			{
				float.TryParse(array[0], out result);
				float.TryParse(array[1], out result2);
				float.TryParse(array[2], out result3);
			}
		}
		if (coef < 1f)
		{
			if (coef <= result)
			{
				return EBonusArrowType.Down2;
			}
			return EBonusArrowType.Down1;
		}
		if (coef > 1f)
		{
			if (coef <= result2)
			{
				return EBonusArrowType.Up1;
			}
			if (coef <= result3)
			{
				return EBonusArrowType.Up2;
			}
			return EBonusArrowType.Up3;
		}
		return EBonusArrowType.None;
	}

	private void OnBonusCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		cell.gameObject.SetActive(value: true);
		CellRealTimePetCatchBonus cellRealTimePetCatchBonus = m_bonusCellTable.Spawn(cell.gameObject, id);
		if (m_hasTaskProgress && id == 0)
		{
			cellRealTimePetCatchBonus.SetProgressItem(m_taskProgress?.transform as RectTransform);
			if (m_taskProgress != null)
			{
				m_taskProgress.SetActive(value: true);
			}
		}
		else
		{
			int num = id - (m_hasTaskProgress ? 1 : 0);
			cellRealTimePetCatchBonus.SetBonusItem();
			if (num >= 0 && num < m_bonusItems.Count)
			{
				BonusItem bonusItem = m_bonusItems.get_Item(num);
				cellRealTimePetCatchBonus.SetData((int)bonusItem.Index, bonusItem.Name, bonusItem.Value, bonusItem.ArrowType);
			}
			cellRealTimePetCatchBonus.PlayInAnim();
		}
		m_bonusTableView.SetTableComponent(bAdd: true, id, cellRealTimePetCatchBonus);
	}

	private void OnDotCellUse(LTableViewCell cell, bool isStart, bool isReload)
	{
	}
}
