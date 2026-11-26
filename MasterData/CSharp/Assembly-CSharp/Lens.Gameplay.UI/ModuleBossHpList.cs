using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBossHpList : UIModule
{
	private enum BossHpEnumCount
	{
		moduleOne = 1,
		moduleTwo,
		moduleThree
	}

	private const string GO_CONTENT = "goContent";

	private GameObjectBinderWrapBool m_goContent;

	private const string RECT_ONE = "rectOne";

	private const string RECT_TWO = "rectTwo";

	private const string RECT_THREE = "rectThree";

	private RectTransform m_rectOne;

	private RectTransform m_rectTwo;

	private RectTransform m_rectThree;

	private readonly Dictionary<int, string> m_moduleName2Cfg = new Dictionary<int, string>
	{
		{ 1, "UI/Pages/BattlePage/moduleOne.prefab" },
		{ 2, "UI/Pages/BattlePage/moduleTwo.prefab" },
		{ 3, "UI/Pages/BattlePage/moduleThree.prefab" }
	};

	private Dictionary<int, RectTransform> m_bossHpDic;

	private Dictionary<int, ModuleBossHp> m_bossHpDicType;

	private List<int> m_lastBossList = new List<int>();

	private List<int> m_bossScanBuffer = new List<int>();

	private bool m_hasBossList;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectOne = bind.GetComponent<RectTransform>("rectOne");
		m_rectTwo = bind.GetComponent<RectTransform>("rectTwo");
		m_rectThree = bind.GetComponent<RectTransform>("rectThree");
		m_goContent = new GameObjectBinderWrapBool("goContent", bind);
	}

	public override void Created()
	{
		m_bossHpDic = new Dictionary<int, RectTransform>
		{
			{ 1, m_rectOne },
			{ 2, m_rectTwo },
			{ 3, m_rectThree }
		};
	}

	public override void OnOpen()
	{
		base.OnOpen();
		UnregisterEvents();
		RegisterEvents();
		InitBoss();
	}

	public override void OnClose()
	{
		base.OnClose();
		UnregisterEvents();
		MultiTeamManager.SetShowBossHp(show: false);
		VarList varList = VarList.Get();
		varList.AddBool(value: false);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiBossHpShow, varList);
		m_hasBossList = false;
		m_lastBossList.Clear();
		m_bossScanBuffer.Clear();
		HideAllCacheModule();
		m_goContent.Value = false;
	}

	private void RegisterEvents()
	{
		LuaShitManager.L_BattleManager.DoMgrAddListenerFunc("battleStart", OnEventBattleStart);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("battleMonsterEntityInfoChange", OnEventBattleMonsterEntityInfoChange);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc("showBossHpNodeStatusChange", OnEventShowBossHpNodeStatusChange);
		if (AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			AzurWorld.NestCoopMgr.RegisterEvent(ENestCoopEvent.BossEntityCreated, OnNestBossCreate);
		}
	}

	private void UnregisterEvents()
	{
		LuaShitManager.L_BattleManager.DoMgrRemoveListenerFunc("battleStart", OnEventBattleStart);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("battleMonsterEntityInfoChange", OnEventBattleMonsterEntityInfoChange);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc("showBossHpNodeStatusChange", OnEventShowBossHpNodeStatusChange);
		if (AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			AzurWorld.NestCoopMgr.UnregisterEvent(ENestCoopEvent.BossEntityCreated, OnNestBossCreate);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
		if (m_bossHpDicType != null)
		{
			m_bossHpDicType.Clear();
			m_bossHpDicType = null;
		}
	}

	private void OnEventBattleStart()
	{
		InitBoss();
	}

	private void OnEventBattleMonsterEntityInfoChange()
	{
		InitBoss();
	}

	private void OnEventShowBossHpNodeStatusChange()
	{
		if (LuaShitManager.BattleDataManager.DoFunc<bool>("getShowBossHpNode"))
		{
			m_hasBossList = false;
			InitBoss();
		}
		else
		{
			HideAllCacheModule();
			m_goContent.Value = false;
		}
	}

	private void OnNestBossCreate(ENestCoopEvent et, VarList data)
	{
		InitBoss();
	}

	private void InitBoss()
	{
		if (!LuaShitManager.BattleDataManager.DoFunc<bool>("getShowBossHpNode"))
		{
			HideAllCacheModule();
			m_hasBossList = false;
			m_goContent.Value = false;
			return;
		}
		MultiTeamManager.SetShowBossHp(show: true);
		VarList varList = VarList.Get();
		varList.AddBool(value: true);
		EventAdapter<EMultiTeamEvents>.instance.Dispatch(EMultiTeamEvents.MultiBossHpShow, varList);
		List<int> bossScanBuffer = m_bossScanBuffer;
		bossScanBuffer.Clear();
		if (AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			EntityHandle kiBoBoss = EntityManager.GetKiBoBoss();
			if (kiBoBoss != null)
			{
				bossScanBuffer.Add(kiBoBoss.GetEntity<AliveEntity>().data.entityId);
			}
		}
		else
		{
			foreach (KeyValuePair<int, EntityHandle> item in LuaShitManager.BattleDataManager.DoFunc<Dictionary<int, EntityHandle>>("getMonsterCsEntityDic"))
			{
				int key = item.Key;
				EntityHandle value = item.Value;
				if (value == null)
				{
					continue;
				}
				TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(value.GetEntity<AliveEntity>().data.configId);
				if (data != null && data.enemyType == 1)
				{
					AliveProperty aliveProperty = value.GetEntity<AliveEntity>().data.aliveProperty;
					if (aliveProperty.hp > 0f || aliveProperty.hpIndex > 0)
					{
						bossScanBuffer.Add(key);
					}
				}
			}
		}
		if (m_hasBossList)
		{
			bool flag = true;
			if (m_lastBossList.Count != bossScanBuffer.Count)
			{
				flag = false;
			}
			else
			{
				foreach (int lastBoss in m_lastBossList)
				{
					bool flag2 = false;
					foreach (int item2 in bossScanBuffer)
					{
						if (lastBoss == item2)
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				return;
			}
		}
		m_bossScanBuffer = m_lastBossList;
		m_lastBossList = bossScanBuffer;
		m_hasBossList = true;
		bossScanBuffer.Sort();
		m_goContent.Value = bossScanBuffer.Count != 0;
		if (bossScanBuffer.Count == 0)
		{
			HideAllCacheModule();
			return;
		}
		BossHpEnumCount bossHpEnumCount = ((bossScanBuffer.Count > 3) ? BossHpEnumCount.moduleThree : ((BossHpEnumCount)bossScanBuffer.Count));
		HideAllCacheModule(bossHpEnumCount);
		ModuleBossHp cacheModule = GetCacheModule(bossHpEnumCount);
		cacheModule?.InitBoss(bossScanBuffer);
		cacheModule?.SetVisible(bossScanBuffer.Count);
	}

	private ModuleBossHp GetCacheModule(BossHpEnumCount moduleName)
	{
		if (m_bossHpDicType == null)
		{
			m_bossHpDicType = new Dictionary<int, ModuleBossHp>();
		}
		RectTransform rootByModuleName = GetRootByModuleName(moduleName);
		if (rootByModuleName == null)
		{
			return null;
		}
		if (!m_moduleName2Cfg.ContainsKey((int)moduleName))
		{
			return null;
		}
		if (!m_bossHpDicType.ContainsKey((int)moduleName))
		{
			string address = m_moduleName2Cfg.get_Item((int)moduleName);
			GameObject gameObject = PrefabManager.Instance.Instantiate(address, EAssetOperationModule.UI, rootByModuleName);
			ModuleBossHp moduleBossHp = null;
			switch (moduleName)
			{
			case BossHpEnumCount.moduleOne:
				moduleBossHp = AddModule<ModuleOne, GameObject>(this, gameObject);
				break;
			case BossHpEnumCount.moduleTwo:
				moduleBossHp = AddModule<ModuleTwo, GameObject>(this, gameObject);
				break;
			case BossHpEnumCount.moduleThree:
				moduleBossHp = AddModule<ModuleThree, GameObject>(this, gameObject);
				break;
			}
			gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
			if (this != null && ((IBevSystem)this).status != EUIStatus.None && ((IBevSystem)this).status != EUIStatus.PreOpen && ((IBevSystem)this).status != EUIStatus.Opened)
			{
				UIEntityRegistry.RunBevSystem(moduleBossHp, EUIStatus.Opened);
				UIEntityRegistry.RunBevSystem(moduleBossHp, EUIStatus.Showed);
			}
			m_bossHpDicType.Add((int)moduleName, moduleBossHp);
		}
		return m_bossHpDicType.get_Item((int)moduleName);
	}

	private RectTransform GetRootByModuleName(BossHpEnumCount moduleName)
	{
		if (!m_bossHpDic.ContainsKey((int)moduleName))
		{
			return null;
		}
		return m_bossHpDic.get_Item((int)moduleName);
	}

	private void HideAllCacheModule(BossHpEnumCount? selectedLayout = null)
	{
		if (m_bossHpDicType == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ModuleBossHp> item in m_bossHpDicType)
		{
			if (!selectedLayout.HasValue || item.Key != (int)selectedLayout.Value)
			{
				item.Value?.SetVisible(0);
			}
		}
	}
}
