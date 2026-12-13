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
		m_heroPrefab.SetActiveSafely(_1: false);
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

	public UIProcess GetUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_rootStateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void RefreshView(int _1, int _1, YunShanHeroInfoUITask.UITab _1)
	{
		m_entryId = _1;
		m_uiTab = YunShanHeroInfoUITask.UITab.BasicInfo;
		m_currHeroIndex = 0;
		UpdateData(_1);
		SetSelectTab(_1, _1: false);
		SetSelectHero(_1);
		RefreshHeroList();
		RefreshHeroSpine();
		RefreshTabs();
		RefreshTabPanel(_1: true);
	}

	public void RefreshRight()
	{
		RefreshTabs();
		RefreshTabPanel(_1: false);
	}

	public void ShowSkillDesc(int _1, SkillTypeEnum _1)
	{
		if (_1 > 0)
		{
			if (m_skillDescCtrl == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), transform);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			}
			if (m_skillDescCtrl != null)
			{
				m_skillDescCtrl.ShowSkillDesc(_1, _1);
			}
		}
	}

	public void ShowBufDesc(int _1)
	{
		if (_1 > 0)
		{
			if (m_skillDescCtrl == null)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillDescResPath), transform);
				m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<CommonSkillDescUIControllder>(gameObject);
			}
			if (m_skillDescCtrl != null)
			{
				m_skillDescCtrl.ShowSingleBufDesc(_1);
			}
		}
	}

	private void RefreshHeroList(bool _1 = true)
	{
		bool flag = IsHuJiaUnlock();
		int num = currCharId;
		int i;
		for (i = 0; i < m_heroDatas.Count; i++)
		{
			YunShanHeroInfoListItemUIController orCreateHeroCtrl = GetOrCreateHeroCtrl(i);
			orCreateHeroCtrl.SetActiveSafely(_1: true);
			orCreateHeroCtrl.RefreshView(i, m_entryId, m_heroDatas.get_Item(i), flag);
			orCreateHeroCtrl.SetSelect(num == m_heroDatas.get_Item(i).charId);
		}
		for (; i < m_heroCtrls.Count; i++)
		{
			m_heroCtrls.get_Item(i).SetActiveSafely(_1: false);
		}
		if (m_heroListView.enabled & _1)
		{
			m_heroListView.verticalNormalizedPosition = 1f;
		}
	}

	private YunShanHeroInfoListItemUIController GetOrCreateHeroCtrl(int _1)
	{
		if (_1 < m_heroCtrls.Count)
		{
			return m_heroCtrls.get_Item(_1);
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
		m_heroWrap.SetActor(heroUIData.actor._0024NIC(), EFlatActorRootType.ActorDetail, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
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
		m_statusTabBtnStateCtrl.SetToUIStateExtra((m_uiTab == YunShanHeroInfoUITask.UITab.BasicInfo) ? "Activate" : "Inactive", false, false);
		if (IsHuJiaUnlock())
		{
			m_huJiaTabBtnStateCtrl.SetToUIStateExtra((m_uiTab == YunShanHeroInfoUITask.UITab.HuJia) ? "Activate" : "Inactive", false, false);
		}
		else
		{
			m_huJiaTabBtnStateCtrl.SetToUIStateExtra("lock", false, false);
		}
		m_huJiaTabBtnRedPointObj.SetActiveSafely(YunShanUIUtility.IsGuardShowRedPoint(m_entryId));
	}

	private void RefreshTabPanel(bool _1)
	{
		IStaticActor staticActor = currHeroData?.actor;
		switch (m_uiTab)
		{
		case YunShanHeroInfoUITask.UITab.BasicInfo:
			m_rightRootStateCtrl.SetToUIStateExtra("Detail1", false, false);
			m_statusCtrl.RefreshView(m_entryId, staticActor);
			break;
		case YunShanHeroInfoUITask.UITab.HuJia:
			m_rightRootStateCtrl.SetToUIStateExtra("Detail2", false, false);
			m_huJiaCtrl.RefreshView(m_entryId, staticActor, m_haveHuJiaDatas, _1);
			break;
		}
	}

	private void OnStatusTabClick(UIControllerBase _1)
	{
		if (m_uiTab != YunShanHeroInfoUITask.UITab.BasicInfo && SetSelectTab(YunShanHeroInfoUITask.UITab.BasicInfo, _1: true))
		{
			RefreshTabs();
			RefreshTabPanel(_1: true);
		}
	}

	private void OnHuJiaTabClick(UIControllerBase _1)
	{
		if (YunShanHeroInfoUITask.UITab.HuJia != m_uiTab && SetSelectTab(YunShanHeroInfoUITask.UITab.HuJia, _1: true))
		{
			RefreshTabs();
			RefreshTabPanel(_1: true);
		}
	}

	private void OnEventCharChangeSkillClick(IStaticActor _1)
	{
		if (EventOnSkillChangeClick != null)
		{
			EventOnSkillChangeClick(_1);
		}
	}

	private void OnHeroItemClick(YunShanHeroInfoListItemUIController _1)
	{
		if (_1.itemIndex != m_currHeroIndex)
		{
			m_currHeroIndex = _1.itemIndex;
			RefreshHeroList(_1: false);
			RefreshHeroSpine();
			RefreshTabPanel(_1: true);
		}
	}

	private void OnEventEquipHuJia(int _1, ushort _1, int _1)
	{
		if (!CanEquipHuJia(_1, _1, _1, _1: true))
		{
			return;
		}
		HuJiaUIData huJiaUIData = m_haveHuJiaDatas.Find((HuJiaUIData huJiaUIData2) => huJiaUIData2.instanceId == _1);
		if (huJiaUIData == null || huJiaUIData.guardInfo == null)
		{
			return;
		}
		if (huJiaUIData.charId > 0)
		{
			MessageBox.Show(StringTableId.StringTableId_YunShanHuJiaChangeConfirm, () =>
			{
				ReqEquipHuJia(_1, _1, _1);
			}, null);
		}
		else
		{
			ReqEquipHuJia(_1, _1, _1);
		}
	}

	private void ReqEquipHuJia(int _1, ushort _1, int _1)
	{
		new YunShanEquipGuardReqNetTask(m_entryId, _1, _1, _1).Send((YunShanEquipGuardReqNetTask yunShanEquipGuardReqNetTask) =>
		{
			if (yunShanEquipGuardReqNetTask.Result == 0)
			{
				UpdateData(m_entryId);
				RefreshHeroList(_1: false);
				RefreshTabs();
				RefreshTabPanel(_1: false);
				Singleton<EventManager>.Instance._0024VNb(EventID.YunShan_HeroEscortChanged, _1);
			}
		});
	}

	private void OnEventUnequipHuJia(int _1, ushort _1)
	{
		if (!CanUnequipHuJia(_1, _1, _1: true))
		{
			return;
		}
		new YunShanUnequipGuardReqNetTask(m_entryId, _1, _1).Send((YunShanUnequipGuardReqNetTask yunShanUnequipGuardReqNetTask) =>
		{
			if (yunShanUnequipGuardReqNetTask.Result == 0)
			{
				UpdateData(m_entryId);
				RefreshHeroList(_1: false);
				RefreshTabs();
				RefreshTabPanel(_1: false);
				Singleton<EventManager>.Instance._0024VNb(EventID.YunShan_HeroEscortChanged, _1);
			}
		});
	}

	private void UpdateData(int _1)
	{
		m_heroDatas.Clear();
		foreach (IStaticActor item in GameStaticVar.gamePlayer._0024PFe(_1))
		{
			if (item != null)
			{
				HeroUIData heroUIData = new HeroUIData();
				heroUIData.actor = item;
				heroUIData.charId = item._0024MIC();
				m_heroDatas.Add(heroUIData);
				YunShanUIUtility.GetGuardInfo(_1, heroUIData.charId, out heroUIData.guard1, out heroUIData.guard2);
			}
		}
		m_haveHuJiaDatas.Clear();
		foreach (YunShanGuardInfo item2 in GameStaticVar.gamePlayer._0024NeD(_1))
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

	private bool IsHuJiaUnlock(bool _1 = false)
	{
		return YunShanUIUtility.IsGuardUnlock(m_entryId, _1);
	}

	private bool SetSelectTab(YunShanHeroInfoUITask.UITab _1, bool _1)
	{
		if (_1 == YunShanHeroInfoUITask.UITab.HuJia && !IsHuJiaUnlock(_1))
		{
			m_uiTab = YunShanHeroInfoUITask.UITab.BasicInfo;
			return false;
		}
		m_uiTab = _1;
		return true;
	}

	private void SetSelectHero(int _1)
	{
		for (int i = 0; i < m_heroDatas.Count; i++)
		{
			if (_1 == m_heroDatas.get_Item(i).charId)
			{
				m_currHeroIndex = i;
				break;
			}
		}
	}

	private bool CanEquipHuJia(int _1, ushort _1, int _1, bool _1)
	{
		if (!YunShanBigMapUIUtil.IsYunShanOpen(_1))
		{
			return false;
		}
		if (!YunShanUIUtility.IsGuardUnlock(m_entryId, _1))
		{
			return false;
		}
		return true;
	}

	private bool CanUnequipHuJia(int _1, ushort _1, bool _1)
	{
		if (!YunShanBigMapUIUtil.IsYunShanOpen(_1))
		{
			return false;
		}
		return true;
	}
}
