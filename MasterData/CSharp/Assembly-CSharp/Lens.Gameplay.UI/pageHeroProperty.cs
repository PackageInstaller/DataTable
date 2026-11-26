using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

[CSPage("pageHeroProperty")]
public class pageHeroProperty : Page
{
	protected const string NORMAL_SKILL_LIST = "normal_SkillList";

	protected const string ACTIVE_SOUL_EXCLUSIVE_EMPTY = "active_soulExclusiveEmpty";

	protected const string SOUL_EXCLUSIVE_SKILL_LIST = "soulExclusiveSkill_List";

	protected const string ACTIVE_NORMAL_SKILL_LIST_EMPTY = "active_normalSkillListEmpty";

	protected const string ACTIVE_ACC_SET_EMPTY = "active_accSetEmpty";

	protected const string ACTIVE_ACC_SET_CONTENT = "active_accSetContent";

	protected const string ACTIVE_SOUL_EXCLUSIVE_CONTENT = "active_soulExclusiveContent";

	protected const string ACTIVE_NORMAL_SKILL_CONTENT = "active_normalSkillContent";

	protected const string ACC_SET_LIST = "accSet_List";

	protected const string ATT_LIST = "att_list";

	protected const string MODULE_DETAIL_TIPS = "module_detailTips";

	protected LListBinderModuleWrap<CellSoulEssenceSkillItemDoubleLine> m_normalSkillList;

	protected GameObjectBinderWrapBool m_activeSoulExclusiveEmpty;

	protected LListBinderModuleWrap<CellSoulEssenceSkillItemDoubleLine> m_soulExclusiveSkillList;

	protected GameObjectBinderWrapBool m_activeNormalSkillListEmpty;

	protected GameObjectBinderWrapBool m_activeAccSetEmpty;

	protected GameObjectBinderWrapBool m_activeAccSetContent;

	protected GameObjectBinderWrapBool m_activeSoulExclusiveContent;

	protected GameObjectBinderWrapBool m_activeNormalSkillContent;

	protected LListBinderModuleWrap<cellAccSet> m_accSetList;

	protected LListBinderModuleWrap<cellAttGroup> m_attList;

	protected UIBindingBinderWrap<moduleDetailTips> m_moduleDetailTips;

	protected const string VERTICAL_SCROLL_RIGHT = "verticalScrollRight";

	protected const string VERTICAL_SCROLL_LEFT = "verticalScrollLeft";

	protected const string ROOT_ANIM = "rootAnim";

	protected const string TIPS_RECT = "tipsRect";

	protected LScrollView m_verticalScrollRight;

	protected LScrollView m_verticalScrollLeft;

	protected Animation m_rootAnim;

	protected RectTransform m_tipsRect;

	private ulong m_heroGuid;

	private int m_heroConfigId;

	private bool m_bPreview;

	private bool m_bTrial;

	private TDHeroInterim m_interimData;

	private readonly List<cellAccSetOptions> m_accSetData = new List<cellAccSetOptions>();

	private readonly List<CellSoulEssenceSkillItemParams> m_exclusiveSkillData = new List<CellSoulEssenceSkillItemParams>();

	private readonly List<CellSoulEssenceSkillItemParams> m_normalSkillData = new List<CellSoulEssenceSkillItemParams>();

	private readonly Dictionary<int, AccessoryManager.SkillEntry> m_normalSkillEntryBySkillEntryId = new Dictionary<int, AccessoryManager.SkillEntry>();

	private readonly CellAttGroupOptions[] m_attGroupData = new CellAttGroupOptions[3];

	private readonly Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> m_whiteGreenAttrDic = new Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>();

	private const int AttShowTypeBasic = 1;

	private const int AttShowTypeAdvanced = 2;

	private const int AttShowTypeElement = 3;

	private static readonly int[] AttShowTypes = new int[3] { 1, 2, 3 };

	private static readonly string[] AttShowTypesTitle = new string[3]
	{
		TDWordsTable.Get("property_basic_attribute"),
		TDWordsTable.Get("property_advanced_attribute"),
		TDWordsTable.Get("property_element_attribute")
	};

	private int m_curTipsIntroId;

	private static readonly Vector2 TipsAnchorOffset = new Vector2(40f, 50f);

	public override void BindComponent()
	{
		base.BindComponent();
		m_verticalScrollRight = bind.GetComponent<LScrollView>("verticalScrollRight");
		m_verticalScrollLeft = bind.GetComponent<LScrollView>("verticalScrollLeft");
		m_rootAnim = bind.GetComponent<Animation>("rootAnim");
		m_tipsRect = bind.GetComponent<RectTransform>("tipsRect");
		m_normalSkillList = new LListBinderModuleWrap<CellSoulEssenceSkillItemDoubleLine>("normal_SkillList", bind, this);
		m_activeSoulExclusiveEmpty = new GameObjectBinderWrapBool("active_soulExclusiveEmpty", bind);
		m_soulExclusiveSkillList = new LListBinderModuleWrap<CellSoulEssenceSkillItemDoubleLine>("soulExclusiveSkill_List", bind, this);
		m_activeNormalSkillListEmpty = new GameObjectBinderWrapBool("active_normalSkillListEmpty", bind);
		m_activeAccSetEmpty = new GameObjectBinderWrapBool("active_accSetEmpty", bind);
		m_activeAccSetContent = new GameObjectBinderWrapBool("active_accSetContent", bind);
		m_activeSoulExclusiveContent = new GameObjectBinderWrapBool("active_soulExclusiveContent", bind);
		m_activeNormalSkillContent = new GameObjectBinderWrapBool("active_normalSkillContent", bind);
		m_accSetList = new LListBinderModuleWrap<cellAccSet>("accSet_List", bind, this);
		m_attList = new LListBinderModuleWrap<cellAttGroup>("att_list", bind, this);
		m_moduleDetailTips = new UIBindingBinderWrap<moduleDetailTips>("module_detailTips", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_normalSkillList.Dispose();
		m_soulExclusiveSkillList.Dispose();
		m_accSetList.Dispose();
		m_attList.Dispose();
		m_moduleDetailTips.Dispose();
	}

	public override void Created()
	{
		m_accSetList.SetOnAddAction(OnAccSetCellAdd);
		InitAttGroupData();
		m_attList.SetOnAddAction(OnAttGroupCellAdd);
		m_soulExclusiveSkillList.SetOnAddAction(OnExclusiveSkillCellAdd);
		m_normalSkillList.SetOnAddAction(OnNormalSkillCellAdd);
		ExternalManager.AddEvent(EExternalEventType.HeroSelChange, OnSelHeroChange);
	}

	public override void OnPreOpen()
	{
		if (options is pageHeroPropertyOptions pageHeroPropertyOptions2)
		{
			m_heroConfigId = pageHeroPropertyOptions2.heroConfigId;
			m_heroGuid = pageHeroPropertyOptions2.heroGuid;
			m_bPreview = pageHeroPropertyOptions2.isPreview;
			m_bTrial = pageHeroPropertyOptions2.bTrail;
		}
		if (options is LuaUIOptions luaUIOptions)
		{
			m_heroConfigId = luaUIOptions.Get<int>("heroConfigId");
			m_heroGuid = luaUIOptions.Get<ulong>("heroGuid");
			m_bPreview = luaUIOptions.Get<bool>("isPreview");
			m_bTrial = luaUIOptions.Get<bool>("bTrail") || luaUIOptions.Get<bool>("showCurrentProperty");
		}
		ResolvePreviewState();
		RefreshGamepadBottomCutsGroup();
		RefreshView();
		AzurWorld.heroMgr.RegisterEvent(EHeroEvent.ESyncHeroAttrData, OnHeroAttributesChanged);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroWearSoulessenceChange, OnHeroWearEquipmentChanged);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.HeroWearAccessoryChange, OnHeroWearEquipmentChanged);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.SoulEssenceChange, OnHeroBagEquipmentChanged);
		EventAdapter<EBagEvent>.instance.RegisterEvent(EBagEvent.AccessoryPartChange, OnHeroBagEquipmentChanged);
		if (m_verticalScrollRight != null)
		{
			m_verticalScrollRight.onBeginDragEvent += OnScrollBeginDrag;
		}
		if (m_verticalScrollLeft != null)
		{
			m_verticalScrollLeft.onBeginDragEvent += OnScrollBeginDrag;
		}
	}

	public override void OnClose()
	{
		m_heroGuid = 0uL;
		m_heroConfigId = 0;
		m_accSetData.Clear();
		base.OnClose();
		ExternalManager.RemoveEvent(EExternalEventType.HeroSelChange, OnSelHeroChange);
		AzurWorld.heroMgr.UnregisterEvent(EHeroEvent.ESyncHeroAttrData, OnHeroAttributesChanged);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroWearSoulessenceChange, OnHeroWearEquipmentChanged);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.HeroWearAccessoryChange, OnHeroWearEquipmentChanged);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.SoulEssenceChange, OnHeroBagEquipmentChanged);
		EventAdapter<EBagEvent>.instance.UnregisterEvent(EBagEvent.AccessoryPartChange, OnHeroBagEquipmentChanged);
		if (m_verticalScrollRight != null)
		{
			m_verticalScrollRight.onBeginDragEvent -= OnScrollBeginDrag;
		}
		if (m_verticalScrollLeft != null)
		{
			m_verticalScrollLeft.onBeginDragEvent -= OnScrollBeginDrag;
		}
	}

	private void RefreshView()
	{
		HideAttDetailTips();
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(m_heroGuid);
		if (m_bTrial)
		{
			ulong uuid = hero?.guid ?? m_heroGuid;
			m_interimData = GetInterimDataById(DataUtil.GetUuid2ConfigId(uuid));
		}
		else
		{
			m_interimData = default;
		}
		RefreshAccessorySet(hero);
		RefreshAtt(hero);
		RefreshSoulExclusive(hero);
		RefreshNormalAtt(hero);
	}

	private ulong GetPreviewHeroKey()
	{
		if (m_heroGuid == 0L)
		{
			return (ulong)m_heroConfigId;
		}
		return m_heroGuid;
	}

	private static TDHeroInterim GetInterimDataById(int interimId)
	{
		if (interimId <= 0)
		{
			return default;
		}
		TDHeroInterim data = TDBaseTable<TDHeroInterimTable, TDHeroInterim, int>.GetData(interimId);
		if (data.id == 0)
		{
			return default;
		}
		return data;
	}

	private bool IsCurrentHero(Azur.Gameplay.PlayerModule.HeroData hero)
	{
		if (hero == null)
		{
			return false;
		}
		if (hero.guid == m_heroGuid)
		{
			return true;
		}
		if (m_heroGuid <= int.MaxValue)
		{
			return hero.configId == (int)m_heroGuid;
		}
		return false;
	}

	private void ResolvePreviewState()
	{
		if (m_bTrial)
		{
			m_bPreview = false;
		}
		if (m_bPreview && m_heroConfigId <= 0)
		{
			HeroPreviewData previewHeroData = AzurWorld.heroMgr.GetPreviewHeroData(GetPreviewHeroKey());
			if (previewHeroData != null && previewHeroData.configId > 0)
			{
				m_heroConfigId = previewHeroData.configId;
			}
		}
		else if (!m_bPreview && m_heroConfigId <= 0)
		{
			Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(m_heroGuid);
			if (hero != null)
			{
				m_heroConfigId = hero.configId;
			}
		}
	}

	private void RefreshGamepadBottomCutsGroup()
	{
		if (!(inputActionBinding == null))
		{
			ScriptablePageMode scriptablePageMode = UIManager.GetGroup(EUIGroup.Stack)?.preTop;
			bool flag = scriptablePageMode != null && scriptablePageMode.name == "pageHero";
			inputActionBinding.SetBottomCutsGroupInitName(flag ? "Group_Left_Offset" : "Group_Left");
			inputActionBinding.SetBottomCutsGroupInitName(flag ? "Group_Right_Offset" : "Group_Right", "Right");
			inputActionBinding.SetBottomCutsGroupInitName(flag ? "Group_Right2_Offset" : "Group_Right2", "Right2");
		}
	}

	private void InitAttGroupData()
	{
		for (int i = 0; i < m_attGroupData.Length; i++)
		{
			m_attGroupData[i] = new CellAttGroupOptions
			{
				attData = new List<CellAttItemParams>(),
				onClickDetail = OnClickAttDetail
			};
		}
	}

	private void RefreshAtt(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		for (int i = 0; i < AttShowTypes.Length; i++)
		{
			m_attGroupData[i].title = AttShowTypesTitle[i];
			m_attGroupData[i].attData.Clear();
		}
		Dictionary<int, float> previewAtts = null;
		AliveProperty aliveProperty = null;
		if (m_bPreview)
		{
			previewAtts = GetPreviewConfigAtts();
		}
		else if (m_bTrial && heroData != null)
		{
			aliveProperty = (EntityManager.GetAliveEntityByUUID(heroData.guid)?.GetEntity<AliveEntity>())?.data?.aliveProperty;
		}
		if (!m_bPreview && (!m_bTrial || aliveProperty == null))
		{
			m_whiteGreenAttrDic.Clear();
			if (heroData?.attrModuleInfo != null)
			{
				GameUtil.PackHeroWhiteGreenDisplayAttrs(heroData.attrModuleInfo, m_whiteGreenAttrDic, isBattle: true);
			}
		}
		for (int j = 0; j < AttShowTypes.Length; j++)
		{
			List<int> attIdListByShowType = TDBattleInfoTable.getAttIdListByShowType(AttShowTypes[j]);
			List<CellAttItemParams> attData = m_attGroupData[j].attData;
			for (int k = 0; k < attIdListByShowType.Count; k++)
			{
				int num = attIdListByShowType.get_Item(k);
				if (TryGetAttItemNumbers(num, previewAtts, aliveProperty, out var baseNumber, out var extraNumber))
				{
					TDBattleInfo data = TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(num, showErrorTips: false);
					if (data.rowOffset != 0)
					{
						attData.Add(new CellAttItemParams
						{
							id = num,
							name = data.name.value,
							baseNumber = baseNumber,
							extraNumber = extraNumber,
							elemType = data.elementType,
							showNumber = true,
							showBg = true,
							locked = false,
							alphaCanvas = 1f,
							bSkill = false
						});
					}
				}
			}
		}
		m_attList.Count = AttShowTypes.Length;
	}

	private bool TryGetAttItemNumbers(int battleInfoId, Dictionary<int, float> previewAtts, AliveProperty aliveProperty, out string baseNumber, out string extraNumber)
	{
		if (m_bPreview)
		{
			return TryBuildPreviewAttItemNumbers(previewAtts, battleInfoId, out baseNumber, out extraNumber);
		}
		if (m_bTrial && aliveProperty != null)
		{
			return TryBuildTrialAttItemNumbers(aliveProperty, battleInfoId, out baseNumber, out extraNumber);
		}
		return TryBuildHeroAttItemNumbers(battleInfoId, out baseNumber, out extraNumber);
	}

	private Dictionary<int, float> GetPreviewConfigAtts()
	{
		if (m_heroConfigId <= 0)
		{
			return new Dictionary<int, float>();
		}
		int previewHeroLevel = GetPreviewHeroLevel();
		return Singleton<AttributeManager>.Instance.GetHeroConfigAtt(m_heroConfigId, previewHeroLevel) ?? new Dictionary<int, float>();
	}

	private int GetPreviewHeroLevel()
	{
		HeroPreviewData previewHeroData = AzurWorld.heroMgr.GetPreviewHeroData(GetPreviewHeroKey());
		if (previewHeroData == null || previewHeroData.lv <= 0)
		{
			return 1;
		}
		return previewHeroData.lv;
	}

	private static bool TryBuildPreviewAttItemNumbers(Dictionary<int, float> previewAtts, int battleInfoId, out string baseNumber, out string extraNumber)
	{
		baseNumber = string.Empty;
		extraNumber = string.Empty;
		if (TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoId, showErrorTips: false).rowOffset == 0)
		{
			return false;
		}
		float value = 0f;
		previewAtts?.TryGetValue(battleInfoId, out value);
		baseNumber = TDBattleInfoTable.getShowTxt(battleInfoId, TDBattleInfoTable.GetValue(battleInfoId, value));
		return true;
	}

	private static bool TryBuildTrialAttItemNumbers(AliveProperty aliveProperty, int battleInfoId, out string baseNumber, out string extraNumber)
	{
		baseNumber = string.Empty;
		extraNumber = string.Empty;
		if (TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoId, showErrorTips: false).rowOffset == 0)
		{
			return false;
		}
		float battlePropertyCurrentValue = aliveProperty.GetBattlePropertyCurrentValue(battleInfoId);
		if (battlePropertyCurrentValue == 0f && aliveProperty.GetBattlePropertyData(battleInfoId).id == 0)
		{
			return false;
		}
		baseNumber = TDBattleInfoTable.getShowTxt(battleInfoId, TDBattleInfoTable.GetValue(battleInfoId, battlePropertyCurrentValue));
		return true;
	}

	private bool TryBuildHeroAttItemNumbers(int battleInfoId, out string baseNumber, out string extraNumber)
	{
		return GameUtil.TryBuildHeroAttItemNumbers(m_whiteGreenAttrDic, battleInfoId, out baseNumber, out extraNumber);
	}

	private void OnAttGroupCellAdd(GameObject go, int index, bool isReload, cellAttGroup cell)
	{
		if (index >= 0 && index < m_attGroupData.Length)
		{
			cell.Refresh(m_attGroupData[index]);
		}
	}

	private void RefreshAccessorySet(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		m_accSetData.Clear();
		if (m_bPreview)
		{
			m_accSetList.Count = 0;
			m_activeAccSetEmpty.Value = true;
			m_activeAccSetContent.Value = false;
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> accessoryConfigIds = GetAccessoryConfigIds(heroData);
		if (accessoryConfigIds != null)
		{
			foreach (int item2 in accessoryConfigIds)
			{
				if (item2 > 0)
				{
					TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(item2);
					if (data.setId != 0)
					{
						dictionary.TryGetValue(data.setId, out var value);
						dictionary.set_Item(data.setId, value + 1);
					}
				}
			}
		}
		List<int> list = new List<int>(dictionary.Keys);
		list.Sort();
		foreach (int item3 in list)
		{
			int num = dictionary.get_Item(item3);
			TDAccessorySet data2 = TDBaseTable<TDAccessorySetTable, TDAccessorySet, int>.GetData(item3);
			List<(int, int)> list2 = new List<(int, int)>();
			foreach (List<int> item4 in data2.skill)
			{
				if (item4 != null && item4.Count >= 2)
				{
					int num2 = item4.get_Item(0);
					int item = item4.get_Item(1);
					if (num >= num2)
					{
						list2.Add((num2, item));
					}
				}
			}
			list2.Sort(((int suitIndex, int skillId) a, (int suitIndex, int skillId) b) => a.suitIndex.CompareTo(b.suitIndex));
			foreach (var item5 in list2)
			{
				string setName = $"{data2.name.value}({item5.Item1}/{item5.Item1})";
				string iDBySkillAndLevel = TDSkillLevelTable.GetIDBySkillAndLevel(item5.Item2, 1);
				m_accSetData.Add(new cellAccSetOptions
				{
					SetName = setName,
					SkillDesc = TDSkillLevelTable.GetSkillDescribe(iDBySkillAndLevel)
				});
			}
		}
		m_accSetList.Count = m_accSetData.Count;
		bool flag = m_accSetData.Count > 0;
		m_activeAccSetEmpty.Value = !flag;
		m_activeAccSetContent.Value = flag;
	}

	private void OnAccSetCellAdd(GameObject go, int index, bool isReload, cellAccSet cell)
	{
		if (index >= 0 && index < m_accSetData.Count)
		{
			cell.Refresh(m_accSetData.get_Item(index));
		}
	}

	private void RefreshSoulExclusive(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		m_exclusiveSkillData.Clear();
		if (m_bPreview)
		{
			m_soulExclusiveSkillList.Count = 0;
			m_activeSoulExclusiveEmpty.Value = true;
			m_activeSoulExclusiveContent.Value = false;
			return;
		}
		GetSoulEssenceInfo(heroData, out var configId, out var grade);
		if (configId != 0)
		{
			AccessoryManager.SkillEntry exclusiveSkill = AzurWorld.SoulEssenceMgr.getExclusiveSkill(configId, grade);
			if (exclusiveSkill != null)
			{
				m_exclusiveSkillData.Add(new CellSoulEssenceSkillItemParams
				{
					name = exclusiveSkill.skillName.ToString(),
					skillLv = exclusiveSkill.skillLv,
					id = exclusiveSkill.id,
					skillEntryId = exclusiveSkill.skillEntryId,
					locked = false,
					bExclusive = true,
					Profession = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(configId).validProfession,
					heroGuid = m_heroGuid,
					skillDesc = exclusiveSkill.skillDesc
				});
			}
		}
		m_soulExclusiveSkillList.Count = m_exclusiveSkillData.Count;
		m_activeSoulExclusiveEmpty.Value = m_exclusiveSkillData.Count == 0;
		m_activeSoulExclusiveContent.Value = m_exclusiveSkillData.Count > 0;
	}

	private void RefreshNormalAtt(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		m_normalSkillData.Clear();
		m_normalSkillEntryBySkillEntryId.Clear();
		if (m_bPreview)
		{
			m_normalSkillList.Count = 0;
			m_activeNormalSkillListEmpty.Value = true;
			m_activeNormalSkillContent.Value = false;
			return;
		}
		CollectNormalSkillEntries(heroData);
		List<AccessoryManager.SkillEntry> list = new List<AccessoryManager.SkillEntry>(m_normalSkillEntryBySkillEntryId.Values);
		list.Sort((AccessoryManager.SkillEntry a, AccessoryManager.SkillEntry b) =>
		{
			int num = b.skillLv.CompareTo(a.skillLv);
			return (num != 0) ? num : a.id.CompareTo(b.id);
		});
		foreach (AccessoryManager.SkillEntry item in list)
		{
			RefreshMergedNormalSkillDesc(item);
			m_normalSkillData.Add(new CellSoulEssenceSkillItemParams
			{
				name = (item.skillName ?? string.Empty),
				skillLv = item.skillLv,
				id = item.id,
				skillEntryId = item.skillEntryId,
				locked = false,
				bExclusive = false,
				Profession = -1,
				heroGuid = m_heroGuid
			});
		}
		m_normalSkillList.Count = m_normalSkillData.Count;
		bool flag = m_normalSkillData.Count > 0;
		m_activeNormalSkillListEmpty.Value = !flag;
		m_activeNormalSkillContent.Value = flag;
	}

	private List<int> GetAccessoryConfigIds(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		if (m_bTrial)
		{
			if (m_interimData.id == 0)
			{
				return null;
			}
			return m_interimData.GetAccessoryConfigIds();
		}
		return GetOwnedAccessoryConfigIds(heroData);
	}

	private static List<int> GetOwnedAccessoryConfigIds(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		if (heroData == null || heroData.accessoryGuidList == null)
		{
			return null;
		}
		List<int> list = new List<int>(heroData.accessoryGuidList.Count);
		foreach (int accessoryGuid in heroData.accessoryGuidList)
		{
			if (accessoryGuid > 0)
			{
				AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(accessoryGuid);
				if (accessory != null)
				{
					list.Add(accessory.accessoryId);
				}
			}
		}
		return list;
	}

	private void GetSoulEssenceInfo(Azur.Gameplay.PlayerModule.HeroData heroData, out int configId, out int grade)
	{
		configId = 0;
		grade = 0;
		if (m_bTrial)
		{
			TDHeroInterim.SpiritronData spiritronData = ((m_interimData.id != 0) ? m_interimData.GetSpiritron() : default(TDHeroInterim.SpiritronData));
			if (spiritronData.IsValid())
			{
				configId = spiritronData.configId;
				grade = spiritronData.SkillGrade;
			}
		}
		else if (heroData != null && heroData.soulEssenceGuid != 0)
		{
			SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(heroData.soulEssenceGuid);
			if (soulessenceItem != null)
			{
				configId = soulessenceItem.soulEssenceId;
				grade = soulessenceItem.star - 1;
			}
		}
	}

	private void CollectNormalSkillEntries(Azur.Gameplay.PlayerModule.HeroData heroData)
	{
		if (m_bTrial && m_interimData.id != 0)
		{
			TDHeroInterim.SpiritronData spiritron = m_interimData.GetSpiritron();
			if (spiritron.IsValid())
			{
				foreach (AccessoryManager.SkillEntry item in AzurWorld.SoulEssenceMgr.getSkillEntry(spiritron.configId, spiritron.SkillGrade))
				{
					MergeNormalSkillEntry(item);
				}
			}
			List<TDHeroInterim.AccessorySetData> accessorySet = m_interimData.GetAccessorySet();
			if (accessorySet == null)
			{
				return;
			}
			{
				foreach (TDHeroInterim.AccessorySetData item2 in accessorySet)
				{
					if (!item2.IsValid())
					{
						continue;
					}
					foreach (AccessoryManager.SkillEntry item3 in AzurWorld.AccessoryMgr.GetSubAttByIdAndGrade(item2.configId, item2.grade))
					{
						MergeNormalSkillEntry(item3);
					}
				}
				return;
			}
		}
		if (heroData == null)
		{
			return;
		}
		if (heroData.soulEssenceGuid != 0)
		{
			SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem(heroData.soulEssenceGuid);
			if (soulessenceItem != null)
			{
				foreach (AccessoryManager.SkillEntry item4 in AzurWorld.SoulEssenceMgr.getSkillEntry(soulessenceItem.soulEssenceId, soulessenceItem.star - 1))
				{
					MergeNormalSkillEntry(item4);
				}
			}
		}
		if (heroData.accessoryGuidList == null || heroData.accessoryGuidList.Count <= 0)
		{
			return;
		}
		foreach (AccessoryManager.SkillEntry item5 in AzurWorld.AccessoryMgr.getHeroSubSkillEntry(heroData.guid, 0, ignoreLock: true))
		{
			MergeNormalSkillEntry(item5);
		}
	}

	private void MergeNormalSkillEntry(AccessoryManager.SkillEntry source)
	{
		if (source != null && source.skillEntryId != 0 && !source.bLock)
		{
			if (!m_normalSkillEntryBySkillEntryId.TryGetValue(source.skillEntryId, out var value))
			{
				value = new AccessoryManager.SkillEntry
				{
					id = source.id,
					skillEntryId = source.skillEntryId,
					skillLv = 0,
					skillName = source.skillName,
					skillDesc = source.skillDesc,
					bLock = false
				};
				m_normalSkillEntryBySkillEntryId.set_Item(source.skillEntryId, value);
			}
			value.skillLv += source.skillLv;
			int maxSkillLv = TDSkillEntryTable.GetMaxSkillLv(value.skillEntryId);
			if (maxSkillLv > 0 && value.skillLv > maxSkillLv)
			{
				value.skillLv = maxSkillLv;
			}
		}
	}

	private static void RefreshMergedNormalSkillDesc(AccessoryManager.SkillEntry entry)
	{
		if (entry.skillLv > 0)
		{
			int maxSkillLv = TDSkillEntryTable.GetMaxSkillLv(entry.skillEntryId);
			if (maxSkillLv > 0 && entry.skillLv > maxSkillLv)
			{
				entry.skillLv = maxSkillLv;
			}
			TDSkillEntry tplBySkillEntryIdAndLv = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(entry.skillEntryId, entry.skillLv);
			if (tplBySkillEntryIdAndLv.id != 0)
			{
				entry.id = tplBySkillEntryIdAndLv.id;
				entry.skillName = tplBySkillEntryIdAndLv.skillName.value;
				entry.skillDesc = TDSkillEntryTable.GetSkillDescribe(tplBySkillEntryIdAndLv);
			}
		}
	}

	private void OnNormalSkillCellAdd(GameObject go, int index, bool isReload, CellSoulEssenceSkillItemDoubleLine cell)
	{
		cell.Refresh(m_normalSkillData.get_Item(index));
	}

	private void OnExclusiveSkillCellAdd(GameObject go, int index, bool isReload, CellSoulEssenceSkillItemDoubleLine cell)
	{
		cell.Refresh(m_exclusiveSkillData.get_Item(index));
	}

	private void OnSelHeroChange(BaseEventArgs obj)
	{
		HeroSelChangeEventArgs e = obj as HeroSelChangeEventArgs;
		if (e.heroGuid != m_heroGuid)
		{
			m_heroGuid = e.heroGuid;
			m_bTrial = e.showCurrentProperty;
			m_heroConfigId = 0;
			ResolvePreviewState();
			m_rootAnim.Play("anim_heroes_info_refresh");
			RefreshView();
		}
	}

	private void OnHeroAttributesChanged(EHeroEvent id, VarList args)
	{
		Azur.Gameplay.PlayerModule.HeroData heroData = args.GetObject(0) as Azur.Gameplay.PlayerModule.HeroData;
		if (IsCurrentHero(heroData))
		{
			RefreshAtt(heroData);
		}
	}

	private void OnHeroBagEquipmentChanged(EBagEvent id, VarList args)
	{
		RefreshView();
	}

	private void OnHeroWearEquipmentChanged(EWorldEvent id, VarList args)
	{
		ulong heroGuid = args.GetUlong(0);
		Azur.Gameplay.PlayerModule.HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (IsCurrentHero(hero))
		{
			RefreshView();
		}
	}

	private void OnClickAttDetail(int introId, RectTransform anchor)
	{
		if (introId > 0 && !(anchor == null))
		{
			if (m_curTipsIntroId == introId)
			{
				HideAttDetailTips();
				return;
			}
			m_curTipsIntroId = introId;
			m_moduleDetailTips.Value.InitModule(introId);
			MoveTipsRectToAnchor(anchor);
			m_moduleDetailTips.Value.EnableShow(bShow: true);
		}
	}

	private void HideAttDetailTips()
	{
		m_curTipsIntroId = 0;
		m_moduleDetailTips.Value.EnableShow(bShow: false);
	}

	private void OnScrollBeginDrag(PointerEventData _)
	{
		if (m_curTipsIntroId != 0)
		{
			HideAttDetailTips();
		}
	}

	private void MoveTipsRectToAnchor(RectTransform anchor)
	{
		if (m_tipsRect == null || anchor == null)
		{
			return;
		}
		RectTransform rectTransform = m_tipsRect.parent as RectTransform;
		if (!(rectTransform == null))
		{
			m_tipsRect.pivot = new Vector2(0f, 1f);
			Vector3 worldPoint = anchor.TransformPoint(anchor.rect.center);
			Canvas componentInParent = m_tipsRect.GetComponentInParent<Canvas>();
			Camera cam = ((componentInParent != null) ? componentInParent.worldCamera : null);
			Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, worldPoint);
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, cam, out var localPoint))
			{
				m_tipsRect.anchoredPosition = localPoint + TipsAnchorOffset;
			}
		}
	}
}
