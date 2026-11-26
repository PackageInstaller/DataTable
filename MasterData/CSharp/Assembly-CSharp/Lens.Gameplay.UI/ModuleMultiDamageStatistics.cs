using System;
using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.TeamMatch.Material;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMultiDamageStatistics : UIModule
{
	private class DamageData : UIOptions
	{
		public ulong PlayerId;

		public Dictionary<int, float> DamageMap = new Dictionary<int, float>();

		public override void OnReset()
		{
			base.OnReset();
			PlayerId = 0uL;
			DamageMap.Clear();
		}

		public float GetDamage(EDamageType type)
		{
			if (!DamageMap.TryGetValue((int)type, out var value))
			{
				return 0f;
			}
			return value;
		}

		public void SetDamage(EDamageType type, float value)
		{
			DamageMap.set_Item((int)type, value);
		}
	}

	private class SmallHero
	{
		public LImage HeroIcon;

		public GameObject Bg;
	}

	public enum EDamageStatisticsType
	{
		Multi,
		NormalEntrust,
		WeekEntrust,
		Dummy,
		Kibo
	}

	private enum EDamageType
	{
		Total,
		Boss,
		Dummy
	}

	private GameObject m_GoRoot;

	private GameObject m_GoStatistics;

	private GameObject m_GoHideStatistics;

	private GameObject m_GoTabList;

	private LButton m_BtnFold;

	private LButton m_BtnFold_Reverse;

	private LButton m_BtnExpend;

	private LButton m_BtnTest;

	private LButton m_BtnToggleDamageA;

	private LButton m_BtnToggleDamageB;

	private GameObject m_GoToggleChoiceA;

	private Animation m_aniChoiceA;

	private GameObject m_GoToggleChoiceB;

	private Animation m_aniChoiceB;

	private LText m_TxtTipA;

	private LText m_TxtTipB;

	private LText m_TxtChoiceTipA;

	private LText m_TxtChoiceTipB;

	private GameObject m_GoCellSmall_01;

	private GameObject m_GoCellSmall_02;

	private GameObject m_GoCellSmall_03;

	private LImage m_ImgHeroIcon_01;

	private LImage m_ImgHeroIcon_02;

	private LImage m_ImgHeroIcon_03;

	private Animation m_animHideStatistics;

	private GameObject m_keyBg;

	private const string RECT_TOGGLE_DAMAGE = "rect_toggleDamage";

	private const string RECT_BTN_FOLD = "rect_btnFold";

	private RectTransform m_rectToggleDamage;

	private RectTransform m_rectBtnFold;

	private readonly List<string> m_StatisticsNameList = new List<string> { "CellMultiInjury_01", "CellMultiInjury_02", "CellMultiInjury_03" };

	private const int SHRINK_WIDTH = 128;

	private List<SmallHero> m_SmallHeroList = new List<SmallHero>();

	private readonly Dictionary<int, Color> m_PlayerColorDictionary = new Dictionary<int, Color>
	{
		{
			0,
			Color.blue
		},
		{
			1,
			Color.red
		},
		{
			2,
			Color.green
		}
	};

	private EDamageStatisticsType m_dsType;

	private Dictionary<int, Dictionary<ulong, float>> m_DamageDictMap = new Dictionary<int, Dictionary<ulong, float>>();

	private Dictionary<int, float> m_MaxDamageMap = new Dictionary<int, float>();

	private List<CellMultiInjury> m_StatisticsList = new List<CellMultiInjury>();

	private Dictionary<(ulong PlayerId, int Type, int HeroId), LuaTable> m_HeadLoadData = new Dictionary<(ulong, int, int), LuaTable>();

	private List<DamageData> m_DamageDataList = new List<DamageData>();

	private List<ulong> m_lastPlayerIdList = new List<ulong>();

	private EDamageType[] m_ToggleDamageTypes = new EDamageType[1];

	private int m_CurrentDamageTypeIndex;

	private float m_TimeUpdate;

	private bool m_IsShowStatistics = true;

	private float m_toggleTimeStamp;

	private ITeamMatchBattleAdapter m_adpater;

	private Dictionary<ulong, bool> m_tempExistPlayer = new Dictionary<ulong, bool>();

	private Texture2D m_Texture;

	private Dictionary<int, string> s_DamageTypeName = new Dictionary<int, string>();

	private EDamageType CurrentDamageType => m_ToggleDamageTypes[m_CurrentDamageTypeIndex];

	public override void Created()
	{
		InitFactoryData();
		InitStaticUI();
		InitModule();
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiDungeonTeamAttributeChange, UpdateDamageInDungeon);
		EventAdapter<EMultiTeamEvents>.instance?.Listen(EMultiTeamEvents.MultiTeamMemberUpdate, UpdateTeam);
		AzurWorld.formationMgr.RegisterEvent(EFormationEvent.ESyncFormationServerData, OnEventSyncFormationServerData);
		GameFlow.flowEvent?.Listen(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		InputManager.AddKeyListener(EInputKeyType.EMainTab, OnMainTabInput);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L3, OnKeyEventL3);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_L3_Long, OnKeyEventTouch);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_rectBtnFold, "GamepadUI_L3", 8, m_rectBtnFold, new Vector3(0f, -10f), 1f, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)m_rectToggleDamage, "GamepadUI_L3_Long", 4, m_rectToggleDamage, new Vector3(10f, 0f), 0.9f, LuaCallMode.Self);
		EventAdapter<TeamMatchEvents>.instance?.Listen(TeamMatchEvents.AttributeChangeView, OnOnAttributeChangeView);
		EventAdapter<TeamMatchEvents>.instance?.Listen(TeamMatchEvents.SwitchTeamMatchAdapter, OnSwitchTeamMatchAdapter);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerUnitCreateEvent, OnPlayerUnitCreate);
		m_BtnFold_Reverse?.onClick.AddListener(OnClickTab);
		m_BtnFold?.onClick.AddListener(OnClickTab);
		m_BtnToggleDamageA?.onClick.AddListener(() =>
		{
			OnClickToggleDamage(0);
		});
		m_BtnToggleDamageB?.onClick.AddListener(() =>
		{
			OnClickToggleDamage(1);
		});
		m_BtnTest?.onClick.AddListener(OnClickTest);
		m_adpater = AzurWorld.MultipleDungeonMgr.CurBattleAdapter;
		m_toggleTimeStamp = 0f;
	}

	public override void Destroy()
	{
		ClearHeadCache();
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiDungeonTeamAttributeChange, UpdateDamageInDungeon);
		EventAdapter<EMultiTeamEvents>.instance?.Cancel(EMultiTeamEvents.MultiTeamMemberUpdate, UpdateTeam);
		AzurWorld.formationMgr.UnregisterEvent(EFormationEvent.ESyncFormationServerData, OnEventSyncFormationServerData);
		GameFlow.flowEvent?.Cancel(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		InputManager.RemoveKeyListener(EInputKeyType.EMainTab, OnMainTabInput);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L3, OnKeyEventL3);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_L3_Long, OnKeyEventTouch);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)m_rectBtnFold, LuaCallMode.Self);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)m_rectToggleDamage, LuaCallMode.Self);
		EventAdapter<TeamMatchEvents>.instance?.Cancel(TeamMatchEvents.AttributeChangeView, OnOnAttributeChangeView);
		EventAdapter<TeamMatchEvents>.instance?.Cancel(TeamMatchEvents.SwitchTeamMatchAdapter, OnSwitchTeamMatchAdapter);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerUnitCreateEvent, OnPlayerUnitCreate);
		m_BtnFold?.onClick.RemoveAllListeners();
		m_BtnFold_Reverse?.onClick.RemoveAllListeners();
		m_BtnToggleDamageA?.onClick.RemoveAllListeners();
		m_BtnToggleDamageB?.onClick.RemoveAllListeners();
		m_BtnTest?.onClick.RemoveAllListeners();
		m_GoRoot = null;
		m_toggleTimeStamp = 0f;
		ClearModule();
		base.Destroy();
	}

	public override void OnPreOpen()
	{
	}

	public override void OnClose()
	{
		ClearHeadCache();
		base.OnClose();
	}

	public void LoadPlayerHead(ulong playerId, int type, int heroId, Action<Texture2D> callback)
	{
		(ulong playerId, int type, int heroId) key = (playerId: playerId, type: type, heroId: heroId);
		if (m_HeadLoadData.TryGetValue(key, out var value))
		{
			LoadHeadData(value, callback);
			return;
		}
		StoreManager.GetStore<MultiTeamStore>().GetPlayerIconData(playerId, type, null, heroId, (LuaTable headData) =>
		{
			if (m_HeadLoadData == null)
			{
				headData?.Dispose();
			}
			else if (headData != null)
			{
				if (m_HeadLoadData.TryGetValue(key, out var value2))
				{
					value2.Dispose();
				}
				m_HeadLoadData.set_Item(key, headData);
				LoadHeadData(headData, callback);
			}
		});
	}

	private void LoadHeadData(LuaTable data, Action<Texture2D> callback)
	{
		using LuaTable t = data.Get<LuaTable>("playerBaseInfo");
		LuaShitManager.PhotoManager.DoAction<string, Action<Texture2D>, string, string, LuaTable>("loadHeadTex", data.Get<string>("url"), callback, null, null, t);
	}

	private void ClearHeadCache()
	{
		foreach (LuaTable value in m_HeadLoadData.Values)
		{
			value.Dispose();
		}
		m_HeadLoadData.Clear();
	}

	public override void OnOpen()
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			m_GoRoot.SetActive(value: true);
			InitPanelType();
			InitData();
			if (MultiPlatformMgr.platform == EPlatform.Standalone)
			{
				m_keyBg?.SetActive(value: true);
			}
			else
			{
				m_keyBg?.SetActive(value: false);
			}
		}
		else
		{
			m_GoRoot.SetActive(value: false);
		}
		if ((bool)inputActionBinding)
		{
			inputActionBinding.RefreshActiveControlObjects();
		}
	}

	private void InitStaticUI()
	{
		m_GoRoot = bind.GetComponent<RectTransform>("root")?.gameObject;
		m_GoStatistics = bind.GetComponent<RectTransform>("statistics")?.gameObject;
		m_GoHideStatistics = bind.GetComponent<RectTransform>("hideStatistics")?.gameObject;
		m_BtnFold = bind.GetComponent<LButton>("btn_fold");
		m_BtnFold_Reverse = bind.GetComponent<LButton>("btn_fold_rev");
		m_BtnExpend = bind.GetComponent<LButton>("btn_expend");
		m_BtnTest = bind.GetComponent<LButton>("btn_test");
		m_BtnToggleDamageA = bind.GetComponent<LButton>("btn_toggleA");
		m_BtnToggleDamageB = bind.GetComponent<LButton>("btn_toggleB");
		m_GoToggleChoiceA = bind.GetComponent<RectTransform>("choiceA")?.gameObject;
		m_GoToggleChoiceA?.TryGetComponent<Animation>(out m_aniChoiceA);
		m_GoToggleChoiceB = bind.GetComponent<RectTransform>("choiceB")?.gameObject;
		m_GoToggleChoiceB?.TryGetComponent<Animation>(out m_aniChoiceB);
		m_TxtTipA = bind.GetComponent<LText>("txt_tipA");
		m_TxtTipB = bind.GetComponent<LText>("txt_tipB");
		m_TxtChoiceTipA = bind.GetComponent<LText>("txt_choiceTipA");
		m_TxtChoiceTipB = bind.GetComponent<LText>("txt_choiceTipB");
		m_GoCellSmall_01 = bind.GetComponent<RectTransform>("cellsmall_01")?.gameObject;
		m_GoCellSmall_02 = bind.GetComponent<RectTransform>("cellsmall_02")?.gameObject;
		m_GoCellSmall_03 = bind.GetComponent<RectTransform>("cellsmall_03")?.gameObject;
		m_ImgHeroIcon_01 = bind.GetComponent<LImage>("heroIcon_01");
		m_ImgHeroIcon_02 = bind.GetComponent<LImage>("heroIcon_02");
		m_ImgHeroIcon_03 = bind.GetComponent<LImage>("heroIcon_03");
		m_animHideStatistics = bind.GetComponent<Animation>("anim_hideStatistics");
		m_keyBg = bind.GetComponent<RectTransform>("keyBg")?.gameObject;
		m_rectBtnFold = bind.GetComponent<RectTransform>("rect_btnFold");
		m_rectToggleDamage = bind.GetComponent<RectTransform>("rect_toggleDamage");
		m_GoTabList = bind.GetComponent<RectTransform>("go_tabList")?.gameObject;
	}

	private void InitModule()
	{
		m_StatisticsList.Clear();
		foreach (string statisticsName in m_StatisticsNameList)
		{
			CellMultiInjury cellMultiInjury = UIEntityRegistry.CreateAndAddEntity<CellMultiInjury, GameObject>(bind.GetComponent<RectTransform>(statisticsName)?.gameObject, this);
			if (cellMultiInjury != null)
			{
				m_StatisticsList.Add(cellMultiInjury);
			}
		}
		m_SmallHeroList.Add(new SmallHero
		{
			Bg = m_GoCellSmall_01,
			HeroIcon = m_ImgHeroIcon_01
		});
		m_SmallHeroList.Add(new SmallHero
		{
			Bg = m_GoCellSmall_02,
			HeroIcon = m_ImgHeroIcon_02
		});
		m_SmallHeroList.Add(new SmallHero
		{
			Bg = m_GoCellSmall_03,
			HeroIcon = m_ImgHeroIcon_03
		});
	}

	private void ClearModule()
	{
		foreach (CellMultiInjury statistics in m_StatisticsList)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(statistics);
			statistics?.Destroy();
		}
		m_StatisticsList.Clear();
		m_DamageDataList.Clear();
		m_DamageDictMap.Clear();
		m_MaxDamageMap.Clear();
	}

	private void OnMainTabInput(bool isPress)
	{
		GameObject goRoot = m_GoRoot;
		if ((object)goRoot != null && goRoot.activeSelf && isPress)
		{
			m_IsShowStatistics = !m_IsShowStatistics;
			RefreshStatistics(m_IsShowStatistics);
			UpdateStaistics();
		}
	}

	private void OnClickTab()
	{
		GameObject goRoot = m_GoRoot;
		if ((object)goRoot != null && goRoot.activeSelf)
		{
			m_IsShowStatistics = !m_IsShowStatistics;
			RefreshStatistics(m_IsShowStatistics);
			UpdateStaistics();
		}
	}

	private void OnClickTest()
	{
		UIManager.Open("PageMultiBattleStat");
	}

	private void OnClickToggleDamage(int index)
	{
		if (index >= 0 && index < m_ToggleDamageTypes.Length && m_CurrentDamageTypeIndex != index)
		{
			float time = Time.time;
			if (Mathf.Abs(time - m_toggleTimeStamp) > 0.2f)
			{
				m_toggleTimeStamp = time;
				m_CurrentDamageTypeIndex = index;
				GameAudioManager.PlaySound("Play_SFX_System_UI_CrisisHunt_DamageStats_Tab_Click");
				RefreshToggleState(isPlayHideStatistics: true);
				UpdateStaistics();
			}
		}
	}

	private void SetToggleDamageTypes(params EDamageType[] types)
	{
		m_ToggleDamageTypes = types;
		m_CurrentDamageTypeIndex = 0;
		bool active = types.Length >= 2;
		if (m_BtnToggleDamageA != null)
		{
			m_BtnToggleDamageA.gameObject.SetActive(active);
		}
		if (m_BtnToggleDamageB != null)
		{
			m_BtnToggleDamageB.gameObject.SetActive(active);
		}
		InitToggleText();
		RefreshToggleState(isPlayHideStatistics: true);
	}

	private void InitToggleText()
	{
		if (m_ToggleDamageTypes.Length >= 2)
		{
			if (m_TxtTipA != null && s_DamageTypeName.TryGetValue((int)m_ToggleDamageTypes[0], out var value))
			{
				m_TxtTipA.text = value;
			}
			if (m_TxtTipB != null && s_DamageTypeName.TryGetValue((int)m_ToggleDamageTypes[1], out var value2))
			{
				m_TxtTipB.text = value2;
			}
			if (m_TxtChoiceTipA != null && s_DamageTypeName.TryGetValue((int)m_ToggleDamageTypes[0], out var value3))
			{
				m_TxtChoiceTipA.text = value3;
			}
			if (m_TxtChoiceTipB != null && s_DamageTypeName.TryGetValue((int)m_ToggleDamageTypes[1], out var value4))
			{
				m_TxtChoiceTipB.text = value4;
			}
		}
	}

	private void RefreshToggleState(bool isPlayHideStatistics)
	{
		if (m_GoToggleChoiceA != null)
		{
			m_GoToggleChoiceA.SetActive(m_CurrentDamageTypeIndex == 0);
			if (m_CurrentDamageTypeIndex == 0)
			{
				m_aniChoiceA.Play("anim_multidamagestatistics_changebtn");
			}
		}
		if (m_GoToggleChoiceB != null)
		{
			m_GoToggleChoiceB.SetActive(m_CurrentDamageTypeIndex == 1);
			if (m_CurrentDamageTypeIndex == 1)
			{
				m_aniChoiceB.Play("anim_multidamagestatistics_changebtn");
			}
		}
		if (isPlayHideStatistics)
		{
			m_animHideStatistics.Play("anim_multidamagestatistics_changelist");
		}
	}

	private void UpdateTeam(EMultiTeamEvents id, VarList varList)
	{
		m_tempExistPlayer.Clear();
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			m_adpater.GetDataList(value);
			if (value != null && value.Count > 0)
			{
				foreach (MultTeamNumData item in value)
				{
					bool flag = false;
					foreach (DamageData damageData2 in m_DamageDataList)
					{
						if (damageData2.PlayerId == (ulong)item.PlayerId)
						{
							flag = true;
							m_tempExistPlayer.set_Item(damageData2.PlayerId, true);
							break;
						}
					}
					if (!flag)
					{
						DamageData damageData = ClassManager.Get<DamageData>();
						damageData.OnReset();
						damageData.PlayerId = (ulong)item.PlayerId;
						m_DamageDataList.Add(damageData);
						m_tempExistPlayer.set_Item(damageData.PlayerId, true);
					}
				}
			}
			else
			{
				ulong num = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
				bool flag2 = false;
				foreach (DamageData damageData3 in m_DamageDataList)
				{
					if (damageData3.PlayerId == num)
					{
						flag2 = true;
						m_tempExistPlayer.set_Item(damageData3.PlayerId, true);
						break;
					}
				}
				if (!flag2)
				{
					m_DamageDataList.Add(new DamageData
					{
						PlayerId = num
					});
					m_tempExistPlayer.set_Item(num, true);
				}
			}
			for (int num2 = m_DamageDataList.Count - 1; num2 >= 0; num2--)
			{
				if (!m_tempExistPlayer.ContainsKey(m_DamageDataList.get_Item(num2).PlayerId))
				{
					m_DamageDataList.RemoveAt(num2);
				}
			}
			for (int i = 0; i < m_DamageDataList.Count; i++)
			{
				if (i < m_StatisticsList.Count)
				{
					int playerId = m_StatisticsList.get_Item(i).GetPlayerId();
					MultTeamNumData teamDataInPlayerId = m_adpater.GetTeamDataInPlayerId(playerId);
					if (teamDataInPlayerId != null)
					{
						int clothingId = (teamDataInPlayerId.TryGetHeroById(teamDataInPlayerId.MainHeroPos, out var data) ? data.ClothingId : teamDataInPlayerId.MainHeroPos);
						m_StatisticsList.get_Item(i).SetHeadById(teamDataInPlayerId.MainHeroPos, clothingId);
					}
				}
			}
			UpdateDamageData();
			UpdateSmallDamage();
		}
	}

	private void OnEventSyncFormationServerData(EFormationEvent id, VarList args)
	{
		RefreshHead();
	}

	private void RefreshHead()
	{
		for (int i = 0; i < m_DamageDataList.Count && i < m_StatisticsList.Count; i++)
		{
			RefreshPlayerInfo(i);
		}
	}

	private void RefreshPlayerInfo(int index)
	{
		CellMultiInjury cellMultiInjury = m_StatisticsList.get_Item(index);
		uint playerId = (uint)cellMultiInjury.GetPlayerId();
		MultTeamNumData teamDataInPlayerId = m_adpater.GetTeamDataInPlayerId(playerId);
		if (teamDataInPlayerId != null && teamDataInPlayerId.MainHeroPos != 0)
		{
			cellMultiInjury.SetName(teamDataInPlayerId.PlayerName);
			int clothingId = (teamDataInPlayerId.TryGetHeroById(teamDataInPlayerId.MainHeroPos, out var data) ? data.ClothingId : teamDataInPlayerId.MainHeroPos);
			cellMultiInjury.SetHeadById(teamDataInPlayerId.MainHeroPos, clothingId);
			return;
		}
		TryGetOtherPlayerInfo(playerId, out var playerName, out var heroConfigId);
		cellMultiInjury.SetName(playerName);
		if (heroConfigId != 0)
		{
			int clothingId2 = heroConfigId;
			if (playerId == AzurWorld.playerMgr.myPlayerId)
			{
				uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
				ulong mainControl = AzurWorld.formationMgr.GetFormation(curFormationType).mainControl;
				clothingId2 = AzurWorld.heroMgr.GetUsingClothingId(mainControl, heroConfigId);
			}
			else if (AzurWorld.playerMgr.GetPlayerData(playerId) is OtherPlayerData { mainControlFormationHero: var mainControlFormationHero })
			{
				clothingId2 = mainControlFormationHero?.createData?.clothingId ?? heroConfigId;
			}
			cellMultiInjury.SetHeadById(heroConfigId, clothingId2);
		}
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.MultiDungeon)
		{
			InitPanelType();
			InitData();
		}
	}

	private void OnSwitchTeamMatchAdapter(TeamMatchEvents id, VarList varList)
	{
		m_adpater = AzurWorld.MultipleDungeonMgr.CurBattleAdapter;
		InitPanelType();
		InitData();
		UpdateDamageData();
		UpdateSmallDamage();
	}

	private void OnPlayerUnitCreate(EPlayerEvent id, VarList args)
	{
		args.GetUint(0);
		InitData();
	}

	private void OnOnAttributeChangeView(TeamMatchEvents id, VarList varList)
	{
		if (m_adpater.GetMatchType() == MatchType.TeamMatch)
		{
			UpdateView(varList);
		}
	}

	private void UpdateDamageInDungeon(EMultiTeamEvents id, VarList varList)
	{
		if (m_adpater.GetMatchType() == MatchType.None)
		{
			UpdateView(varList);
		}
	}

	private void UpdateView(VarList varList)
	{
		long num = varList.GetLong(0);
		float value = varList.GetFloat(3);
		bool flag = false;
		for (int i = 0; i < m_DamageDataList.Count; i++)
		{
			if (m_DamageDataList.get_Item(i).PlayerId == (ulong)num)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			DamageData damageData = ClassManager.Get<DamageData>();
			damageData.OnReset();
			damageData.PlayerId = (ulong)num;
			m_DamageDataList.Add(damageData);
		}
		SetDamageValue(EDamageType.Total, (ulong)num, value);
		UpdateDiffView(varList);
		foreach (DamageData damageData2 in m_DamageDataList)
		{
			EDamageType[] toggleDamageTypes = m_ToggleDamageTypes;
			foreach (EDamageType type in toggleDamageTypes)
			{
				damageData2.SetDamage(type, GetDamageValue(type, damageData2.PlayerId));
			}
		}
		EDamageType curType = CurrentDamageType;
		m_DamageDataList.Sort((DamageData a, DamageData b) => b.GetDamage(curType).CompareTo(a.GetDamage(curType)));
		UpdateStaistics();
	}

	private float GetDamageValue(EDamageType type, ulong uid)
	{
		if (m_DamageDictMap.TryGetValue((int)type, out var value) && value.TryGetValue(uid, out var value2))
		{
			return value2;
		}
		return 0f;
	}

	private void SetDamageValue(EDamageType type, ulong uid, float value)
	{
		if (!m_DamageDictMap.ContainsKey((int)type))
		{
			m_DamageDictMap.set_Item((int)type, new Dictionary<ulong, float>());
		}
		m_DamageDictMap.get_Item((int)type).set_Item(uid, value);
		if (!m_MaxDamageMap.ContainsKey((int)type) || value > m_MaxDamageMap.get_Item((int)type))
		{
			m_MaxDamageMap.set_Item((int)type, value);
		}
	}

	private void InitData()
	{
		m_DamageDataList.Clear();
		List<MultTeamNumData> value;
		using (AzurCollectionPool<List<MultTeamNumData>, MultTeamNumData>.Get(out value))
		{
			m_adpater.GetDataList(value);
			m_adpater.GetMatchType();
			_ = value?.Count;
			if (value != null && value.Count > 0)
			{
				foreach (MultTeamNumData item in value)
				{
					DamageData damageData = ClassManager.Get<DamageData>();
					damageData.OnReset();
					damageData.PlayerId = (ulong)item.PlayerId;
					m_DamageDataList.Add(damageData);
				}
			}
			else
			{
				List<long> value2;
				using (AzurCollectionPool<List<long>, long>.Get(out value2))
				{
					if (PlayerUnitHelper.GetPlayerTeamHero(ref value2) && value2.Count > 0)
					{
						for (int i = 0; i < value2.Count; i++)
						{
							DamageData damageData2 = ClassManager.Get<DamageData>();
							damageData2.OnReset();
							damageData2.PlayerId = (ulong)value2.get_Item(i);
							m_DamageDataList.Add(damageData2);
						}
					}
					else
					{
						ulong num = LuaShitManager.L_PlayerStore.DoFunc<ulong>("getPlayerId");
						DamageData damageData3 = ClassManager.Get<DamageData>();
						damageData3.OnReset();
						damageData3.PlayerId = num;
						m_DamageDataList.Add(damageData3);
						if (m_DamageDictMap.TryGetValue(0, out var value3))
						{
							foreach (KeyValuePair<ulong, float> item2 in value3)
							{
								if (item2.Key != num)
								{
									DamageData damageData4 = ClassManager.Get<DamageData>();
									damageData4.OnReset();
									damageData4.PlayerId = item2.Key;
									m_DamageDataList.Add(damageData4);
								}
							}
						}
					}
				}
			}
			foreach (DamageData damageData5 in m_DamageDataList)
			{
				EDamageType[] toggleDamageTypes = m_ToggleDamageTypes;
				foreach (EDamageType type in toggleDamageTypes)
				{
					damageData5.SetDamage(type, GetDamageValue(type, damageData5.PlayerId));
				}
			}
			EDamageType curType = CurrentDamageType;
			m_DamageDataList.Sort((DamageData a, DamageData b) => b.GetDamage(curType).CompareTo(a.GetDamage(curType)));
			UpdateStaistics(forceRefreshHead: true);
		}
	}

	private void UpdateStaistics(bool forceRefreshHead = false)
	{
		UpdateDamageData(forceRefreshHead);
	}

	private void UpdateDamageData(bool forceRefreshHead = false)
	{
		EDamageType currentDamageType = CurrentDamageType;
		float num = (m_MaxDamageMap.TryGetValue((int)currentDamageType, out var value) ? value : 0f);
		for (int i = 0; i < m_DamageDataList.Count; i++)
		{
			if (i < m_StatisticsList.Count)
			{
				float damage = m_DamageDataList.get_Item(i).GetDamage(currentDamageType);
				if (forceRefreshHead || (uint)m_StatisticsList.get_Item(i).GetPlayerId() != m_DamageDataList.get_Item(i).PlayerId)
				{
					m_StatisticsList.get_Item(i).Init((int)m_DamageDataList.get_Item(i).PlayerId);
					RefreshPlayerInfo(i);
					float value2 = ((num == 0f) ? 0f : (damage / (num * 1.2f)));
					m_StatisticsList.get_Item(i).SetSlider(GetCurSliderValue(m_StatisticsList.get_Item(i), value2));
					m_StatisticsList.get_Item(i).SetNumber((int)damage);
				}
				else
				{
					float value3 = ((num == 0f) ? 0f : (damage / (num * 1.2f)));
					m_StatisticsList.get_Item(i).SetSlider(GetCurSliderValue(m_StatisticsList.get_Item(i), value3));
					m_StatisticsList.get_Item(i).SetNumber((int)damage);
				}
				m_StatisticsList.get_Item(i).RefreshTeamPos();
			}
		}
		for (int j = 0; j < m_DamageDataList.Count; j++)
		{
			m_StatisticsList.get_Item(j).SetActive(active: true);
		}
		for (int k = m_DamageDataList.Count; k < m_StatisticsList.Count; k++)
		{
			m_StatisticsList.get_Item(k).SetActive(active: false);
		}
	}

	private float GetCurSliderValue(CellMultiInjury comp, float value)
	{
		if (!m_IsShowStatistics)
		{
			value *= 128f / comp.GetSliderWidth();
		}
		return value;
	}

	private void UpdateSmallDamage()
	{
	}

	private void loadSprite(int playerId, int id, int clothingId, int index)
	{
		int num = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID"));
		int num2 = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE"));
		if (id == num || id == num2)
		{
			int real_index = index;
			StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon((ulong)playerId, 2, (Texture2D texture) =>
			{
				if (m_Texture != null)
				{
					PhotoManager.ReleaseTexture(m_Texture);
				}
				Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
				m_SmallHeroList.get_Item(real_index).HeroIcon.SetSprite(sprite);
				m_Texture = texture;
			}, id);
		}
		else
		{
			clothingId = ((clothingId != 0) ? clothingId : id);
			string iconById = GetIconById(clothingId);
			m_SmallHeroList.get_Item(index).HeroIcon?.LoadSprite(iconById);
		}
	}

	private void RefreshStatistics(bool isShow)
	{
		m_IsShowStatistics = isShow;
		if (isShow)
		{
			m_animHideStatistics.Play("anim_petduel_stat_open1");
			GameAudioManager.PlaySound("Play_SFX_System_UI_CrisisHunt_DamageStats_Filter_Open");
		}
		else
		{
			m_animHideStatistics.Play("anim_petduel_stat_open_init1");
			GameAudioManager.PlaySound("Play_SFX_System_UI_CrisisHunt_DamageStats_Filter_Close");
		}
		SetPlayerNameShow(isShow);
		m_GoTabList?.SetActive(isShow);
		if (isShow)
		{
			RefreshToggleState(isPlayHideStatistics: false);
		}
	}

	private void SetPlayerNameShow(bool isShow)
	{
		for (int i = 0; i < m_DamageDataList.Count; i++)
		{
			if (i >= m_StatisticsList.Count)
			{
				continue;
			}
			MultTeamNumData teamDataInPlayerId = m_adpater.GetTeamDataInPlayerId((int)m_DamageDataList.get_Item(i).PlayerId);
			if (teamDataInPlayerId != null)
			{
				if (isShow)
				{
					m_StatisticsList.get_Item(i).SetName(teamDataInPlayerId.PlayerName);
				}
				else
				{
					m_StatisticsList.get_Item(i).SetName("");
				}
			}
			else if (isShow)
			{
				TryGetOtherPlayerInfo((uint)m_DamageDataList.get_Item(i).PlayerId, out var playerName, out var _);
				m_StatisticsList.get_Item(i).SetName(playerName);
			}
		}
	}

	private void TryGetOtherPlayerInfo(uint playerId, out string playerName, out int heroConfigId)
	{
		heroConfigId = 0;
		if (playerId == AzurWorld.playerMgr.myPlayerId)
		{
			playerName = AzurWorld.playerMgr.myPlayerData.baseInfoData.playerName;
			uint curFormationType = AzurWorld.formationMgr.GetCurFormationType();
			ulong mainControl = AzurWorld.formationMgr.GetFormation(curFormationType).mainControl;
			HeroData hero = AzurWorld.heroMgr.GetHero(mainControl);
			if (hero != null)
			{
				heroConfigId = hero.configId;
			}
		}
		else if (AzurWorld.playerMgr.GetPlayerData(playerId) is OtherPlayerData otherPlayerData)
		{
			playerName = otherPlayerData.playerName;
			if (otherPlayerData.mainControlFormationHero != null)
			{
				heroConfigId = otherPlayerData.mainControlFormationHero.createData?.heroConfigId ?? 0;
			}
		}
		else
		{
			playerName = playerId.ToString();
		}
	}

	private string GetIconById(int clothingId)
	{
		string result = string.Empty;
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
		if (data.avatarTexture.Length > 2)
		{
			result = data.avatarTexture[2];
		}
		return result;
	}

	private void OnKeyEventL3(bool isPress)
	{
		OnClickTab();
	}

	private void OnKeyEventTouch(bool isPress)
	{
		int currentDamageTypeIndex = m_CurrentDamageTypeIndex;
		currentDamageTypeIndex = (currentDamageTypeIndex + 1) % 2;
		OnClickToggleDamage(currentDamageTypeIndex);
	}

	private void InitFactoryData()
	{
		s_DamageTypeName.set_Item(0, TDWordsTable.Get("MultiTeam_ModuleMultiDamageStatistics_1001"));
		s_DamageTypeName.set_Item(1, TDWordsTable.Get("MultiTeam_ModuleMultiDamageStatistics_1002"));
		s_DamageTypeName.set_Item(2, TDWordsTable.Get("MultiTeam_ModuleMultiDamageStatistics_1003"));
	}

	private void InitPanelType()
	{
		int num = 0;
		int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
		if (dungeonID > 0)
		{
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(dungeonID);
			if (data != null)
			{
				num = data.dungeonType;
			}
		}
		switch (num)
		{
		case 1:
			m_dsType = EDamageStatisticsType.Multi;
			SetToggleDamageTypes(EDamageType.Total, EDamageType.Boss);
			break;
		case 101:
			m_dsType = EDamageStatisticsType.NormalEntrust;
			SetToggleDamageTypes(new EDamageType[1]);
			break;
		case 500:
			m_dsType = EDamageStatisticsType.WeekEntrust;
			SetToggleDamageTypes(new EDamageType[1]);
			break;
		case 400:
		case 401:
			m_dsType = EDamageStatisticsType.Kibo;
			SetToggleDamageTypes(new EDamageType[1]);
			break;
		}
	}

	private void UpdateDiffView(VarList varList)
	{
		long uid = varList.GetLong(0);
		if (m_dsType == EDamageStatisticsType.Multi)
		{
			int num = varList.GetInt(6);
			SetDamageValue(EDamageType.Boss, (ulong)uid, num);
		}
	}
}
