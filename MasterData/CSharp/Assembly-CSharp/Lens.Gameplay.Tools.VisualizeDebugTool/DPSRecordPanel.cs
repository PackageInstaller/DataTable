using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class DPSRecordPanel : MonoBehaviour, IPanelProvider
{
	public class TestData
	{
		public float xValue { get; set; }

		public float yValue { get; set; }

		public TestData(float x, float y)
		{
			xValue = x;
			yValue = y;
		}
	}

	public enum ERefreshType
	{
		zeroTwo,
		zeroFive,
		one,
		two,
		five
	}

	public enum EDmgCalType
	{
		AllHero,
		AllPet,
		HeroAndPet,
		PlayerOther,
		AllPlayer,
		EnemyOther,
		AllEnemy
	}

	public DPSEntityButton prefabOrigin;

	public LInputField dmgLimit;

	public Text[] mark;

	public List<DPSEntityButton> buttons;

	public Transform scrollContent;

	public LDropDown refreshInterval;

	public LineChart LineChart;

	private float m_interval = 0.2f;

	private int m_currentCalId;

	private ERefreshType m_refreshType = ERefreshType.two;

	private Dictionary<int, float> refreshIntervalDic = new Dictionary<int, float>
	{
		{ 0, 0.2f },
		{ 1, 0.5f },
		{ 2, 1f },
		{ 3, 2f },
		{ 4, 5f }
	};

	private Dictionary<int, List<TestData>> m_dmgDataDic = new Dictionary<int, List<TestData>>();

	public Text totalDmg;

	public Text avgDmg;

	public Text totalDmg1Mins;

	public Text avgDmg1Mins;

	public int maxDamage = 500;

	private List<int> entityIds = new List<int>();

	public void OnDropDownChange()
	{
		m_refreshType = (ERefreshType)refreshInterval.value;
	}

	public void OnDmgLimitChange()
	{
		if (!string.IsNullOrEmpty(dmgLimit.text))
		{
			int result = 0;
			if (int.TryParse(dmgLimit.text, out result))
			{
				maxDamage = result;
				LineChart.LineChartBasis.maxDamage = maxDamage;
				mark[3].text = maxDamage.ToString();
				mark[2].text = Mathf.RoundToInt((float)maxDamage * 0.75f).ToString();
				mark[1].text = Mathf.RoundToInt((float)maxDamage * 0.5f).ToString();
				mark[0].text = Mathf.RoundToInt((float)maxDamage * 0.25f).ToString();
			}
		}
	}

	private void Init()
	{
		if (m_dmgDataDic.Count != 5)
		{
			m_dmgDataDic.set_Item(0, new List<TestData>());
			m_dmgDataDic.set_Item(1, new List<TestData>());
			m_dmgDataDic.set_Item(2, new List<TestData>());
			m_dmgDataDic.set_Item(3, new List<TestData>());
			m_dmgDataDic.set_Item(4, new List<TestData>());
			for (float num = 1f; num <= 60f; num += 0.2f)
			{
				m_dmgDataDic.get_Item(0).Add(new TestData(num / 60f, 0f));
			}
			for (float num2 = 1f; num2 <= 60f; num2 += 0.5f)
			{
				m_dmgDataDic.get_Item(1).Add(new TestData(num2 / 60f, 0f));
			}
			for (int i = 1; i <= 60; i++)
			{
				m_dmgDataDic.get_Item(2).Add(new TestData((float)i / 60f, 0f));
			}
			for (int j = 1; j <= 60; j += 2)
			{
				m_dmgDataDic.get_Item(3).Add(new TestData((float)j / 60f, 0f));
			}
			for (int k = 1; k <= 60; k += 5)
			{
				m_dmgDataDic.get_Item(4).Add(new TestData((float)k / 60f, 0f));
			}
		}
	}

	private void Start()
	{
		Init();
	}

	public void OnPlaneOpen()
	{
		m_interval = 0f;
		DPSRecordManager.StartRecord();
		LineChart.ClearLine();
		LineChart.Inject(new List<TestData>());
		EntityManager.entityBirthHandler.Add(OnEntityBirth);
		EntityManager.entityOnRemoveHandler.Add(OnEntityRemove);
		refreshInterval.value = 3;
		RefreshButton();
		m_currentCalId = 0;
		RefreshSelectState();
		if (!int.TryParse(dmgLimit.text, out var result))
		{
			result = 500;
		}
		maxDamage = result;
		LineChart.LineChartBasis.maxDamage = maxDamage;
		mark[3].text = maxDamage.ToString();
		mark[2].text = Mathf.RoundToInt((float)maxDamage * 0.75f).ToString();
		mark[1].text = Mathf.RoundToInt((float)maxDamage * 0.5f).ToString();
		mark[0].text = Mathf.RoundToInt((float)maxDamage * 0.25f).ToString();
		totalDmg1Mins.text = 0.ToString();
		avgDmg1Mins.text = 0.ToString();
		totalDmg.text = 0.ToString();
		avgDmg.text = 0.ToString();
	}

	private string GetDesc(int i)
	{
		return i switch
		{
			0 => "所有英雄", 
			1 => "所有宠物", 
			2 => "英雄和宠物", 
			4 => "所有玩家", 
			6 => "所有敌人", 
			5 => "敌人其他", 
			3 => "友军其他", 
			_ => "默认", 
		};
	}

	private void RefreshButton()
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		int num = 0;
		foreach (DPSEntityButton button in buttons)
		{
			button.gameObject.SetActive(value: false);
		}
		for (int i = 0; i < 7; i++)
		{
			if (num >= buttons.Count)
			{
				buttons.Add(Object.Instantiate(prefabOrigin, scrollContent));
			}
			buttons.get_Item(num).id = i;
			buttons.get_Item(num).text.text = GetDesc(i);
			buttons.get_Item(num).gameObject.SetActive(value: true);
			int id = i;
			buttons.get_Item(num).button.onClick.AddListener(() =>
			{
				m_currentCalId = id;
				RefreshSelectState();
			});
			num++;
		}
		for (int num2 = 0; num2 < allEntities.Count; num2++)
		{
			Entity entity = allEntities.get_Item(num2).entity;
			if (entity.data.entityType == EEntityType.Monster || entity.data.entityType == EEntityType.Hero || entity.data.entityType == EEntityType.Pet)
			{
				if (num >= buttons.Count)
				{
					buttons.Add(Object.Instantiate(prefabOrigin, scrollContent));
				}
				buttons.get_Item(num).id = entity.data.entityId;
				string text = entity.data.entityId + " - " + entity.data.configName;
				if (entity.data.entityType == EEntityType.Monster)
				{
					text = "怪-" + entity.data.entityId + "-" + entity.data.configName;
				}
				else if (entity.data.entityType == EEntityType.Pet)
				{
					text = "宠-" + entity.data.entityId + "-" + entity.data.configName;
				}
				buttons.get_Item(num).text.text = text;
				buttons.get_Item(num).gameObject.SetActive(value: true);
				buttons.get_Item(num).button.onClick.RemoveAllListeners();
				buttons.get_Item(num).button.onClick.AddListener(() =>
				{
					m_currentCalId = entity.data.entityId;
					RefreshSelectState();
				});
				num++;
			}
		}
	}

	public void RefreshSelectState()
	{
		foreach (DPSEntityButton button in buttons)
		{
			button.image.color = ((button.id == m_currentCalId) ? Color.gray : Color.white);
		}
	}

	public void OnEntityRemove(EntityHandle handle)
	{
		int entityId = handle.entity.data.entityId;
		for (int i = 0; i < buttons.Count; i++)
		{
			if (buttons.get_Item(i).id == entityId)
			{
				Object.Destroy(buttons.get_Item(i).gameObject);
				buttons.RemoveAt(i);
				break;
			}
		}
	}

	public void OnEntityBirth(EntityHandle handle)
	{
		Entity entity = handle.entity;
		buttons.Add(Object.Instantiate(prefabOrigin, scrollContent));
		DPSEntityButton dPSEntityButton = buttons.get_Item(buttons.Count - 1);
		dPSEntityButton.id = entity.data.entityId;
		dPSEntityButton.text.text = entity.data.entityId + " - " + entity.data.configName;
		dPSEntityButton.gameObject.SetActive(value: true);
		dPSEntityButton.button.onClick.RemoveAllListeners();
		dPSEntityButton.button.onClick.AddListener(() =>
		{
			if (entity == null || entity.data == null)
			{
				Debug.LogError("Dps entity is null");
			}
			else
			{
				m_currentCalId = entity.data.entityId;
				RefreshSelectState();
			}
		});
	}

	public void OnPlaneClose()
	{
		EntityManager.entityBirthHandler.Remove(OnEntityBirth);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemove);
		LineChart?.ClearLine();
		for (int i = 0; i < buttons.Count; i++)
		{
			Object.Destroy(buttons.get_Item(i).gameObject);
		}
		buttons.Clear();
		DPSRecordManager.StopRecord();
	}

	private void Update()
	{
	}

	public void OnUpdate()
	{
		m_interval += Time.deltaTime;
		if (m_interval > GetInterval())
		{
			m_interval = 0f;
			UpdateDPS();
		}
	}

	private void UpdateDPS()
	{
		Mathf.RoundToInt(TimeManager.globalTime);
		float num = float.MinValue;
		float num2 = 0f;
		List<TestData> list = m_dmgDataDic.get_Item((int)m_refreshType);
		float unscaledTime = Time.unscaledTime;
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(list.Count - 1 - i).yValue = CalDmg(unscaledTime - (float)(i + 1) * refreshIntervalDic.get_Item((int)m_refreshType), unscaledTime - (float)i * refreshIntervalDic.get_Item((int)m_refreshType), m_currentCalId);
			num2 += list.get_Item(list.Count - 1 - i).yValue;
			if (list.get_Item(list.Count - 1 - i).yValue > num)
			{
				num = list.get_Item(list.Count - 1 - i).yValue;
			}
		}
		totalDmg1Mins.text = Mathf.RoundToInt(num2).ToString();
		avgDmg1Mins.text = Mathf.RoundToInt(num2 / 60f).ToString();
		int num3 = Mathf.RoundToInt(CalDmg(-1));
		totalDmg.text = num3.ToString();
		avgDmg.text = Mathf.RoundToInt(CalAvgDmg()).ToString();
		LineChart.Replace(0, list);
	}

	public void ResetCurrentDPS()
	{
		DPSRecordManager.ClearRecord();
	}

	public void ExportDpsExcel()
	{
	}

	public List<int> GetEntityIds(int type)
	{
		entityIds.Clear();
		switch (type)
		{
		case 0:
			foreach (EntityHandle allHero in EntityManager.GetAllHeroes())
			{
				entityIds.Add(allHero.entity.data.entityId);
			}
			break;
		case 1:
			foreach (EntityHandle allPet in EntityManager.GetAllPets())
			{
				if (allPet.entity.data.campType == ECampType.Player)
				{
					entityIds.Add(allPet.entity.data.entityId);
				}
			}
			break;
		case 4:
			foreach (EntityHandle allHero2 in EntityManager.GetAllHeroes())
			{
				entityIds.Add(allHero2.entity.data.entityId);
			}
			foreach (EntityHandle allPet2 in EntityManager.GetAllPets())
			{
				if (allPet2.entity.data.campType == ECampType.Player)
				{
					entityIds.Add(allPet2.entity.data.entityId);
				}
			}
			entityIds.Add(-114514);
			break;
		case 2:
			foreach (EntityHandle allHero3 in EntityManager.GetAllHeroes())
			{
				entityIds.Add(allHero3.entity.data.entityId);
			}
			foreach (EntityHandle allPet3 in EntityManager.GetAllPets())
			{
				if (allPet3.entity.data.campType == ECampType.Player)
				{
					entityIds.Add(allPet3.entity.data.entityId);
				}
			}
			break;
		case 6:
			foreach (EntityHandle allMonster in EntityManager.GetAllMonsters())
			{
				entityIds.Add(allMonster.entity.data.entityId);
			}
			entityIds.Add(-1919810);
			break;
		case 3:
			entityIds.Add(-114514);
			break;
		case 5:
			entityIds.Add(-1919810);
			break;
		default:
			entityIds.Add(type);
			break;
		}
		return entityIds;
	}

	public float CalDmg(int time)
	{
		float num = 0f;
		foreach (int entityId in GetEntityIds(m_currentCalId))
		{
			num += DPSRecordManager.CalDmgByTime(entityId, time);
		}
		return num;
	}

	public float CalDmg(float s, float e, int type)
	{
		return GetEntityIds(type).Sum((int entity) => DPSRecordManager.CalDmgInRange(entity, s, e));
	}

	public float CalAvgDmg()
	{
		float num = 0f;
		foreach (int entityId in GetEntityIds(m_currentCalId))
		{
			num += DPSRecordManager.CalAvgDmg(entityId);
		}
		return num;
	}

	public float GetInterval()
	{
		return refreshIntervalDic.get_Item((int)m_refreshType);
	}

	private void ExportToExcel()
	{
		Path.GetFullPath(Path.Combine(Application.dataPath, "../../Config/battle/dpsRecord.csv"));
		foreach (DPSEntityButton button in buttons)
		{
			_ = button;
		}
	}

	public void ResetDPS()
	{
	}

	public void ChangeRefreshInterval()
	{
	}

	public void SetTitle(string title)
	{
	}

	public void SetText(string msg)
	{
	}
}
