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

public class YunShanHeroInfoUIController : UIControllerBase
{
	public class HeroUIData
	{
		public int charId;

		public IStaticActor actor;

		public YunShanGuardInfo guard1;

		public YunShanGuardInfo guard2;
	}

	public class HuJiaUIData
	{
		public int huJiaId;

		public int sort;

		public YunShanGuardInfo guardInfo;

		public int instanceId
		{
			get
			{
				if (guardInfo == null)
				{
					return -1;
				}
				return guardInfo.InstanceId;
			}
		}

		public int charId
		{
			get
			{
				if (guardInfo == null)
				{
					return -1;
				}
				return guardInfo.CharId;
			}
		}
	}

	public YunShanHeroStatusUIController m_statusCtrl;

	public YunShanHeroHuJiaUIController m_huJiaCtrl;

	public CommonSkillDescUIControllder m_skillDescCtrl;

	private YunShanHeroInfoUITask.UITab m_uiTab;

	private int m_entryId;

	private int m_currHeroIndex;

	private GameObject m_heroNameObj;

	private List<HeroUIData> m_heroDatas = new List<HeroUIData>(6);

	private List<YunShanHeroInfoListItemUIController> m_heroCtrls = new List<YunShanHeroInfoListItemUIController>(6);

	private List<HuJiaUIData> m_haveHuJiaDatas = new List<HuJiaUIData>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/HeroSpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Root/RightDetailGroup/NameDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_heroNameDummy;

	[AutoBind("./Root/HeroGroup/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_heroListView;

	[AutoBind("./Root/HeroGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroListViewContent;

	[AutoBind("./Root/HeroGroup/ScrollView/Viewport/Content/Hero1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroPrefab;

	[AutoBind("./Root/RightDetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightRootStateCtrl;

	[AutoBind("./Root/RightDetailGroup/StateButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_statusTabBtn;

	[AutoBind("./Root/RightDetailGroup/StateButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_statusTabBtnStateCtrl;

	[AutoBind("./Root/RightDetailGroup/EscortButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_huJiaTabBtn;

	[AutoBind("./Root/RightDetailGroup/EscortButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_huJiaTabBtnStateCtrl;

	[AutoBind("./Root/RightDetailGroup/EscortButton/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_huJiaTabBtnRedPointObj;

	[AutoBind("./Root/RightDetailGroup/Detail1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_statusRoot;

	[AutoBind("./Root/RightDetailGroup/Detail2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_huJiaRoot;

	public YunShanHeroInfoUITask.UITab currUITab => m_uiTab;

	public int currCharId
	{
		get
		{
			if (m_currHeroIndex >= 0 && m_currHeroIndex < m_heroDatas.Count)
			{
				return m_heroDatas.get_Item(m_currHeroIndex).charId;
			}
			return 0;
		}
	}

	public HeroUIData currHeroData
	{
		get
		{
			if (m_currHeroIndex >= 0 && m_currHeroIndex < m_heroDatas.Count)
			{
				return m_heroDatas.get_Item(m_currHeroIndex);
			}
			return null;
		}
	}

	public event Action<IStaticActor> EventOnSkillChangeClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroPrefab.SetActiveSafely(p2: false);
		SetButtonClickListener("m_statusTabBtn", OnStatusTabClick);
		SetButtonClickListener("m_huJiaTabBtn", OnHuJiaTabClick);
		m_statusCtrl = GameObjectUtility.AddControllerToGameObject<YunShanHeroStatusUIController>(m_statusRoot);
		m_huJiaCtrl = GameObjectUtility.AddControllerToGameObject<YunShanHeroHuJiaUIController>(m_huJiaRoot);
		m_statusCtrl.EventOnSkillChangeClick += OnEventCharChangeSkillClick;
		m_statusCtrl.EventOnBufLinkCb += ShowBufDesc;
		m_statusCtrl.EventOnShowSkillDesc += ShowSkillDesc;
		m_huJiaCtrl.EventOnEquipHuJia += OnEventEquipHuJia;
		m_huJiaCtrl.EventOnUnequipHuJia += OnEventUnequipHuJia;
		m_heroWrap.Init(null);
	}

	public override void Clear()
	{
		base.Clear();
		Dispose();
		if ((bool)m_statusCtrl)
		{
			m_statusCtrl.Clear();
		}
		if ((bool)m_huJiaCtrl)
		{
			m_huJiaCtrl.Clear();
		}
		for (int i = 0; i < m_heroCtrls.Count; i++)
		{
			m_heroCtrls.get_Item(i).Clear();
		}
		m_heroCtrls.Clear();
		EventOnSkillChangeClick = null;
	}

	public void Dispose()
	{
		m_heroWrap.ClearCachedRes();
		for (int i = 0; i < m_heroCtrls.Count; i++)
		{
			m_heroCtrls.get_Item(i).Dispose();
		}
		m_heroDatas.Clear();
		m_haveHuJiaDatas.Clear();
		if ((bool)m_statusCtrl)
		{
			m_statusCtrl.Dispose();
		}
		if ((bool)m_huJiaCtrl)
		{
			m_huJiaCtrl.Dispose();
		}
	}

	public UIProcess GetUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int p1, int p2, YunShanHeroInfoUITask.UITab p3)
	{
		m_entryId = p1;
		m_uiTab = YunShanHeroInfoUITask.UITab.BasicInfo;
		m_currHeroIndex = 0;
		UpdateData(p1);
		SetSelectTab(p3, p2: false);
		SetSelectHero(p2);
		RefreshHeroList();
		RefreshHeroSpine();
		RefreshTabs();
		RefreshTabPanel(p1: true);
	}

	public void RefreshRight()
	{
		RefreshTabs();
		RefreshTabPanel(p1: false);
	}

	public void ShowSkillDesc(int p1, SkillTypeEnum p2)
	{
		if (p1 > 0)
		{
			if (m_skillDescCtrl == null)
			{
				GameObject p3 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), transform);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(p3);
			}
			if (m_skillDescCtrl != null)
			{
				m_skillDescCtrl.ShowSkillDesc(p1, p2);
			}
		}
	}

	public void ShowBufDesc(int p1)
	{
		if (p1 > 0)
		{
			if (m_skillDescCtrl == null)
			{
				GameObject p2 = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), transform);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(p2);
			}
			if (m_skillDescCtrl != null)
			{
				m_skillDescCtrl.ShowSingleBufDesc(p1);
			}
		}
	}

	private void RefreshHeroList(bool p1 = true)
	{
		bool p2 = IsHuJiaUnlock();
		int num = currCharId;
		int i;
		for (i = 0; i < m_heroDatas.Count; i++)
		{
			YunShanHeroInfoListItemUIController orCreateHeroCtrl = GetOrCreateHeroCtrl(i);
			orCreateHeroCtrl.SetActiveSafely(p2: true);
			orCreateHeroCtrl.RefreshView(i, m_entryId, m_heroDatas.get_Item(i), p2);
			orCreateHeroCtrl.SetSelect(num == m_heroDatas.get_Item(i).charId);
		}
		for (; i < m_heroCtrls.Count; i++)
		{
			m_heroCtrls.get_Item(i).SetActiveSafely(p2: false);
		}
		if (m_heroListView.enabled & p1)
		{
			m_heroListView.verticalNormalizedPosition = 1f;
		}
	}

	private YunShanHeroInfoListItemUIController GetOrCreateHeroCtrl(int p1)
	{
		if (p1 < m_heroCtrls.Count)
		{
			return m_heroCtrls.get_Item(p1);
		}
		YunShanHeroInfoListItemUIController yunShanHeroInfoListItemUIController = GameObjectUtility.AddControllerToGameObject<YunShanHeroInfoListItemUIController>(GameObjectInstanteUtil.Instantiate(m_heroPrefab, m_heroListViewContent.transform));
		yunShanHeroInfoListItemUIController.EventOnItemClick += OnHeroItemClick;
		m_heroCtrls.Add(yunShanHeroInfoListItemUIController);
		return yunShanHeroInfoListItemUIController;
	}

	private void RefreshHeroSpine()
	{
		HeroUIData heroUIData = currHeroData;
		if (heroUIData == null || heroUIData.actor == null)
		{
			return;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(heroUIData.charId);
		if (configDataCharacterInfo == null)
		{
			return;
		}
		m_heroWrap.SetActor(heroUIData.actor._0024JJC(), EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		m_heroWrap.SetNormalColor();
		if (m_heroNameObj != null)
		{
			m_heroNameObj.SetActive(value: false);
			UnityEngine.Object.Destroy(m_heroNameObj);
			m_heroNameObj = null;
		}
		string characterNameImgPath = configDataCharacterInfo.GetCharacterNameImgPath();
		if (!string.IsNullOrEmpty(characterNameImgPath))
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(characterNameImgPath);
			if ((bool)asset)
			{
				m_heroNameObj = GameObjectInstanteUtil.Instantiate(asset, m_heroNameDummy);
			}
		}
	}

	private void RefreshTabs()
	{
		m_statusTabBtnStateCtrl.SetToUIStateExtra((m_uiTab == YunShanHeroInfoUITask.UITab.BasicInfo) ? "Activate" : "Inactive", p2: false, p3: false);
		if (IsHuJiaUnlock())
		{
			m_huJiaTabBtnStateCtrl.SetToUIStateExtra((m_uiTab == YunShanHeroInfoUITask.UITab.HuJia) ? "Activate" : "Inactive", p2: false, p3: false);
		}
		else
		{
			m_huJiaTabBtnStateCtrl.SetToUIStateExtra("lock", p2: false, p3: false);
		}
		m_huJiaTabBtnRedPointObj.SetActiveSafely(YunShanUIUtility.IsGuardShowRedPoint(m_entryId));
	}

	private void RefreshTabPanel(bool p1)
	{
		IStaticActor p2 = currHeroData?.actor;
		switch (m_uiTab)
		{
		case YunShanHeroInfoUITask.UITab.BasicInfo:
			m_rightRootStateCtrl.SetToUIStateExtra("Detail1", p2: false, p3: false);
			m_statusCtrl.RefreshView(m_entryId, p2);
			break;
		case YunShanHeroInfoUITask.UITab.HuJia:
			m_rightRootStateCtrl.SetToUIStateExtra("Detail2", p2: false, p3: false);
			m_huJiaCtrl.RefreshView(m_entryId, p2, m_haveHuJiaDatas, p1);
			break;
		}
	}

	private void OnStatusTabClick(UIControllerBase p1)
	{
		if (m_uiTab != YunShanHeroInfoUITask.UITab.BasicInfo && SetSelectTab(YunShanHeroInfoUITask.UITab.BasicInfo, p2: true))
		{
			RefreshTabs();
			RefreshTabPanel(p1: true);
		}
	}

	private void OnHuJiaTabClick(UIControllerBase p1)
	{
		if (YunShanHeroInfoUITask.UITab.HuJia != m_uiTab && SetSelectTab(YunShanHeroInfoUITask.UITab.HuJia, p2: true))
		{
			RefreshTabs();
			RefreshTabPanel(p1: true);
		}
	}

	private void OnEventCharChangeSkillClick(IStaticActor p1)
	{
		if (EventOnSkillChangeClick != null)
		{
			EventOnSkillChangeClick(p1);
		}
	}

	private void OnHeroItemClick(YunShanHeroInfoListItemUIController p1)
	{
		if (p1.itemIndex != m_currHeroIndex)
		{
			m_currHeroIndex = p1.itemIndex;
			RefreshHeroList(p1: false);
			RefreshHeroSpine();
			RefreshTabPanel(p1: true);
		}
	}

	private void OnEventEquipHuJia(int p1, ushort p2, int p3)
	{
		if (!CanEquipHuJia(p1, p2, p3, p4: true))
		{
			return;
		}
		HuJiaUIData huJiaUIData = m_haveHuJiaDatas.Find((HuJiaUIData huJiaUIData2) => huJiaUIData2.instanceId == p3);
		if (huJiaUIData == null || huJiaUIData.guardInfo == null)
		{
			return;
		}
		if (huJiaUIData.charId > 0)
		{
			MessageBox.Show(StringTableId.StringTableId_YunShanHuJiaChangeConfirm, () =>
			{
				ReqEquipHuJia(p1, p2, p3);
			}, null);
		}
		else
		{
			ReqEquipHuJia(p1, p2, p3);
		}
	}

	private void ReqEquipHuJia(int p1, ushort p2, int p3)
	{
		new YunShanEquipGuardReqNetTask(m_entryId, p1, p2, p3).Send((YunShanEquipGuardReqNetTask yunShanEquipGuardReqNetTask) =>
		{
			if (yunShanEquipGuardReqNetTask.Result == 0)
			{
				UpdateData(m_entryId);
				RefreshHeroList(p1: false);
				RefreshTabs();
				RefreshTabPanel(p1: false);
				Singleton<EventManager>.Instance._0024BOb(EventID.YunShan_HeroEscortChanged, p1);
			}
		});
	}

	private void OnEventUnequipHuJia(int p1, ushort p2)
	{
		if (!CanUnequipHuJia(p1, p2, p3: true))
		{
			return;
		}
		new YunShanUnequipGuardReqNetTask(m_entryId, p1, p2).Send((YunShanUnequipGuardReqNetTask yunShanUnequipGuardReqNetTask) =>
		{
			if (yunShanUnequipGuardReqNetTask.Result == 0)
			{
				UpdateData(m_entryId);
				RefreshHeroList(p1: false);
				RefreshTabs();
				RefreshTabPanel(p1: false);
				Singleton<EventManager>.Instance._0024BOb(EventID.YunShan_HeroEscortChanged, p1);
			}
		});
	}

	private void UpdateData(int p1)
	{
		m_heroDatas.Clear();
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024ahe(p1))
		{
			if (item != null)
			{
				HeroUIData heroUIData = new HeroUIData();
				heroUIData.actor = item;
				heroUIData.charId = item._0024IJC();
				m_heroDatas.Add(heroUIData);
				YunShanUIUtility.GetGuardInfo(p1, heroUIData.charId, out heroUIData.guard1, out heroUIData.guard2);
			}
		}
		m_haveHuJiaDatas.Clear();
		foreach (YunShanGuardInfo item2 in GameStaticVar.gamePlayer._0024PfD(p1))
		{
			if (item2 != null)
			{
				HuJiaUIData huJiaUIData = new HuJiaUIData();
				m_haveHuJiaDatas.Add(huJiaUIData);
				huJiaUIData.huJiaId = item2.ItemId;
				huJiaUIData.guardInfo = item2;
				huJiaUIData.sort = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2.ItemId)?.RewardSortIndex ?? 0;
			}
		}
	}

	private bool IsHuJiaUnlock(bool p1 = false)
	{
		return YunShanUIUtility.IsGuardUnlock(m_entryId, p1);
	}

	private bool SetSelectTab(YunShanHeroInfoUITask.UITab p1, bool p2)
	{
		if (p1 == YunShanHeroInfoUITask.UITab.HuJia && !IsHuJiaUnlock(p2))
		{
			m_uiTab = YunShanHeroInfoUITask.UITab.BasicInfo;
			return false;
		}
		m_uiTab = p1;
		return true;
	}

	private void SetSelectHero(int p1)
	{
		for (int i = 0; i < m_heroDatas.Count; i++)
		{
			if (p1 == m_heroDatas.get_Item(i).charId)
			{
				m_currHeroIndex = i;
				break;
			}
		}
	}

	private bool CanEquipHuJia(int p1, ushort p2, int p3, bool p4)
	{
		if (!YunShanBigMapUIUtil.IsYunShanOpen(p4))
		{
			return false;
		}
		if (!YunShanUIUtility.IsGuardUnlock(m_entryId, p4))
		{
			return false;
		}
		return true;
	}

	private bool CanUnequipHuJia(int p1, ushort p2, bool p3)
	{
		if (!YunShanBigMapUIUtil.IsYunShanOpen(p3))
		{
			return false;
		}
		return true;
	}
}
