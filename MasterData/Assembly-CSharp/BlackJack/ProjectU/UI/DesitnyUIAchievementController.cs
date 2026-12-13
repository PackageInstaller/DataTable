using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DesitnyUIAchievementController : UIControllerBase
{
	private class FootPrintGrpInfo : UIControllerBase
	{
		public bool bLock;

		[AutoBind("./LockImage/textlevel", AutoBindAttribute.InitState.NotInit, false)]
		public Text levelTxt;

		[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
		public RedPointComponent rd;

		[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
		public CommonUIStateController stateCtrl;

		public void UpdateState(bool _1, int _1)
		{
			if (bLock)
			{
				levelTxt.text = _1.ToString();
				stateCtrl.SetToUIStateExtra("Lock");
			}
			else
			{
				stateCtrl.SetToUIStateExtra(_1 ? "Select" : "Unselet");
			}
		}
	}

	public List<BagItem> showitems = new List<BagItem>();

	public int ChrID;

	public RedPointComponent btntoastrobtnrdpt;

	private DestinyUIAchievementTask m_belongTask;

	private const int m_maxGrp = 4;

	private FootPrintGrpInfo[] m_GrpInfos = new FootPrintGrpInfo[4];

	private ConfigDataCharacterFootprintAchievementInfo Configdt;

	private int m_ShowGroupIdx;

	private List<Transform> m_RwdItemDummyLst = new List<Transform>();

	private List<CommonItemIconUIController> m_RwdItemCtrlLst = new List<CommonItemIconUIController>();

	public List<DesitnyUIAchievementItemCtrl> m_ShowItems = new List<DesitnyUIAchievementItemCtrl>();

	public Action<ConfigDataCharacterAchievementInfo> OnGoto;

	public Action<ItemType, int> OnItemApproach;

	public const string m_strItemPoolName = "item";

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeButton;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_ExplainButton;

	[AutoBind("./AstrologyButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_toastroButton;

	[AutoBind("./SwitchButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_charSwitchButton;

	[AutoBind("./AstrologyButton/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valuetxt;

	public EasyObjectPool m_itemPool;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActor m_staticHeroWrap;

	[AutoBind("./Margin/ListPanel/ScrollView/Viewport/Content/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemprefab;

	[AutoBind("./Margin/ListPanel/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_listAchiveColumn1;

	[AutoBind("./Margin/ListPanel/TitleGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titletxt;

	[AutoBind("./Margin/ListPanel/TargetGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_totalrwdtxt;

	[AutoBind("./Margin/ListPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiListState;

	[AutoBind("./Margin/ToggleGroup/ExerciseToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle1;

	[AutoBind("./Margin/ToggleGroup/LegendToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle2;

	[AutoBind("./Margin/ToggleGroup/ReputationToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle3;

	[AutoBind("./Margin/ToggleGroup/FinalToggle", AutoBindAttribute.InitState.NotInit, false)]
	public ToggleEx m_toggle4;

	[AutoBind("./Margin/ListPanel/GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnGetAll;

	[AutoBind("./MainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainButton;

	[AutoBind("./TransformButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_transformObj;

	[AutoBind("./TransformButton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_transformButton;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetToggleValueChangedListener("m_toggle1", OnToggle1);
		SetToggleValueChangedListener("m_toggle2", OnToggle2);
		SetToggleValueChangedListener("m_toggle3", OnToggle3);
		SetToggleValueChangedListener("m_toggle4", OnToggle4);
		if (m_itemPool == null)
		{
			m_itemPool = base.gameObject.GetComponent<EasyObjectPool>();
			if (m_itemPool == null)
			{
				m_itemPool = base.gameObject.AddComponent<EasyObjectPool>();
				m_itemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 32,
						poolName = "item",
						prefab = m_itemprefab
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
		}
		m_heroWrap.Init(m_staticHeroWrap);
		InitialRedPoint();
		m_GrpInfos[0] = GameObjectUtility.AddControllerToGameObject<FootPrintGrpInfo>(m_toggle1.gameObject);
		m_GrpInfos[1] = GameObjectUtility.AddControllerToGameObject<FootPrintGrpInfo>(m_toggle2.gameObject);
		m_GrpInfos[2] = GameObjectUtility.AddControllerToGameObject<FootPrintGrpInfo>(m_toggle3.gameObject);
		m_GrpInfos[3] = GameObjectUtility.AddControllerToGameObject<FootPrintGrpInfo>(m_toggle4.gameObject);
		for (int i = 0; i < m_GrpInfos.Length; i++)
		{
			m_GrpInfos[i].rd._0024Dpb(0, i);
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		for (int j = 0; j < m_RwdItemDummyLst.Count; j++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(m_RwdItemDummyLst.get_Item(j), worldPositionStays: false);
			m_RwdItemCtrlLst.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject));
		}
		m_btnGetAll.AddClickListener(OnGetRewardAll);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public void SetBelongTask(DestinyUIAchievementTask _1)
	{
		m_belongTask = _1;
	}

	public void OnInitialize()
	{
	}

	public UIProcess CreateShowUIProcess()
	{
		if (m_commonUIState != null)
		{
			UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_commonUIState, "Show", false, true);
			return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
		}
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: true);
			action(obj: true);
		});
	}

	public UIProcess CreateHideUIProcess()
	{
		return UIProcessFactory.CreateExecutorProcess(UIProcess.ProcessExecMode.Serial, (Action<bool> action) =>
		{
			gameObject.SetActive(value: false);
			action(obj: true);
		});
	}

	private void ClearItem()
	{
		for (int num = m_listAchiveColumn1.content.transform.childCount - 1; num >= 0; num--)
		{
			m_itemPool.ReturnObjectToPool(m_listAchiveColumn1.content.transform.GetChild(num).gameObject);
		}
		for (int num2 = m_listAchiveColumn1.content.transform.childCount - 1; num2 >= 0; num2--)
		{
			if (m_listAchiveColumn1.content.transform.GetChild(num2).gameObject.activeSelf)
			{
				m_listAchiveColumn1.content.transform.GetChild(num2).gameObject.SetActive(value: false);
			}
		}
		m_ShowItems.Clear();
	}

	public void OnShow()
	{
		DestinyUIUtility.UpdateAchieveRedPointState(ChrID);
		DestinyUIUtility.UpdateStarUpRedPointState(ChrID);
		SetShowGroup();
		UpdateView();
	}

	public void ShowCharacterAchievement(int _1)
	{
		ChrID = _1;
		Configdt = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(ChrID);
		IStaticActor staticActor = PlayerContext.GamePlayer._0024ahD(ChrID);
		if (staticActor != null && staticActor._0024ReC() > 0)
		{
			m_heroWrap.SetActor(staticActor._0024ReC(), EFlatActorRootType.Desitiny, EFlatActorResourceType.CharacterShow);
		}
		else
		{
			m_heroWrap.SetActor(_1, EFlatActorRootType.Desitiny);
		}
		DestinyUIUtility.UpdateAchieveRedPointState(ChrID);
		DestinyUIUtility.UpdateStarUpRedPointState(ChrID);
		for (int i = 0; i < 4; i++)
		{
			m_GrpInfos[i].rd._0024cpb();
		}
		SetShowGroup();
		UpdateView();
	}

	private void SetShowGroup()
	{
		int num = -1;
		for (int i = 0; i < 4 && Configdt.AchievementGroups.Count > i; i++)
		{
			int num2 = Configdt.AchievementGroups.get_Item(i);
			ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(num2);
			if (configDataFootprintAchievementGroupInfo == null || configDataFootprintAchievementGroupInfo.Achievements.Count == 0)
			{
				m_GrpInfos[i].SetActiveSafely(_1: false);
				if (m_ShowGroupIdx == i)
				{
					m_ShowGroupIdx = -1;
				}
				continue;
			}
			m_GrpInfos[i].bLock = PlayerContext.GamePlayer._0024yGD(ChrID).Level < configDataFootprintAchievementGroupInfo.CharacterLevel;
			m_GrpInfos[i].SetActiveSafely(_1: true);
			if (num < 0)
			{
				num = i;
			}
		}
		if (m_ShowGroupIdx < 0)
		{
			m_ShowGroupIdx = num;
		}
		for (int j = 0; j < 4 && Configdt.AchievementGroups.Count > j; j++)
		{
			if (m_GrpInfos[j].gameObject.activeSelf)
			{
				int num3 = Configdt.AchievementGroups.get_Item(j);
				ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo2 = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(num3);
				m_GrpInfos[j].UpdateState(m_ShowGroupIdx == j, configDataFootprintAchievementGroupInfo2.CharacterLevel);
			}
		}
	}

	private void SetToggleState(ToggleEx _1, bool _1, bool _1)
	{
		_1.isOn = _1;
		if (_1)
		{
			CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
			if (component != null)
			{
				component.SetToUIStateExtra(_1 ? "Select" : "Unselet");
			}
		}
	}

	private void UpdateView()
	{
		ClearItem();
		IStaticActor staticActor = PlayerContext.GamePlayer._0024ahD(ChrID);
		if (staticActor == null)
		{
			return;
		}
		m_valuetxt.text = staticActor._0024jgd().ToString();
		ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(ChrID);
		if (configDataCharacterFootprintAchievementInfo == null || configDataCharacterFootprintAchievementInfo.AchievementGroups.Count < m_ShowGroupIdx)
		{
			return;
		}
		if (m_GrpInfos[m_ShowGroupIdx].bLock)
		{
			m_uiListState.SetToUIStateExtra("Lock");
			return;
		}
		m_uiListState.SetToUIStateExtra("Normal");
		int num = configDataCharacterFootprintAchievementInfo.AchievementGroups.get_Item(m_ShowGroupIdx);
		int num2 = 0;
		int num3 = 0;
		ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(num);
		foreach (int acv in configDataFootprintAchievementGroupInfo.Achievements)
		{
			ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024Hgd(acv);
			if (iLBStaticActorProcessingAchievement != null)
			{
				DesitnyUIAchievementItemCtrl desitnyUIAchievementItemCtrl = GameObjectUtility.AddControllerToGameObject<DesitnyUIAchievementItemCtrl>(m_itemPool.GetObjectFromPool("item"));
				desitnyUIAchievementItemCtrl.ShowData(ChrID, iLBStaticActorProcessingAchievement);
				if (iLBStaticActorProcessingAchievement._0024Cgd())
				{
					num2++;
				}
				else if (iLBStaticActorProcessingAchievement._0024cgd())
				{
					num3++;
				}
				desitnyUIAchievementItemCtrl.PickReward = () =>
				{
					DestinyCharacterGetAchieveRwdNetTask destinyCharacterGetAchieveRwdNetTask = new DestinyCharacterGetAchieveRwdNetTask(ChrID, acv);
					destinyCharacterGetAchieveRwdNetTask.EventOnGetAchieveRwdAck = OnGetRewardAck;
					destinyCharacterGetAchieveRwdNetTask.Start();
				};
				desitnyUIAchievementItemCtrl.EventUseTickFinish = () =>
				{
					OnUseTickFinish(ChrID, acv);
				};
				desitnyUIAchievementItemCtrl.EventOnTickItemTip = OnTickItemTip;
				desitnyUIAchievementItemCtrl.OnGoto = OnGoto;
				desitnyUIAchievementItemCtrl.m_iIdx = m_ShowItems.Count;
				m_ShowItems.Add(desitnyUIAchievementItemCtrl);
			}
		}
		m_ShowItems.Sort((DesitnyUIAchievementItemCtrl desitnyUIAchievementItemCtrl2, DesitnyUIAchievementItemCtrl desitnyUIAchievementItemCtrl3) =>
		{
			int num5 = desitnyUIAchievementItemCtrl2.m_iIdx - desitnyUIAchievementItemCtrl3.m_iIdx;
			if (desitnyUIAchievementItemCtrl2.m_data._0024Cgd() && desitnyUIAchievementItemCtrl3.m_data._0024Cgd())
			{
				return num5;
			}
			if (desitnyUIAchievementItemCtrl2.m_data._0024Cgd())
			{
				return 1;
			}
			if (desitnyUIAchievementItemCtrl3.m_data._0024Cgd())
			{
				return -1;
			}
			if (desitnyUIAchievementItemCtrl2.m_data._0024cgd() && desitnyUIAchievementItemCtrl3.m_data._0024cgd())
			{
				return num5;
			}
			if (desitnyUIAchievementItemCtrl2.m_data._0024cgd())
			{
				return -1;
			}
			return desitnyUIAchievementItemCtrl3.m_data._0024cgd() ? 1 : num5;
		});
		for (int num4 = 0; num4 < m_ShowItems.Count; num4++)
		{
			m_ShowItems.get_Item(num4).gameObject.SetParent(m_listAchiveColumn1.content.gameObject);
		}
		m_totalrwdtxt.text = $"{num2.ToString()}/{Enumerable.Count(configDataFootprintAchievementGroupInfo.Achievements)}";
		m_btnGetAll.SetActiveSafely(num3 > 0);
		m_titletxt.text = "";
		m_listAchiveColumn1.verticalNormalizedPosition = 1f;
		btntoastrobtnrdpt._0024cpb();
		UpdateTransferBtn();
	}

	private void InitialRedPoint()
	{
		if (m_toastroButton != null)
		{
			btntoastrobtnrdpt = m_toastroButton.gameObject.GetComponent<RedPointComponent>();
		}
	}

	private void UpdateTransferBtn()
	{
		bool flag = PlayerContext.GamePlayer._0024ahD(ChrID)._0024Vgd(out var _);
		m_transformObj.SetActiveSafely(flag);
	}

	private void OnToggle1(UIControllerBase _1, bool _1)
	{
		if (!m_GrpInfos[0].bLock && _1)
		{
			m_ShowGroupIdx = 0;
			SetShowGroup();
			UpdateView();
		}
	}

	private void OnToggle2(UIControllerBase _1, bool _1)
	{
		if (!m_GrpInfos[1].bLock && _1)
		{
			m_ShowGroupIdx = 1;
			SetShowGroup();
			UpdateView();
		}
	}

	private void OnToggle3(UIControllerBase _1, bool _1)
	{
		if (!m_GrpInfos[2].bLock && _1)
		{
			m_ShowGroupIdx = 2;
			SetShowGroup();
			UpdateView();
		}
	}

	private void OnToggle4(UIControllerBase _1, bool _1)
	{
		if (!m_GrpInfos[3].bLock && _1)
		{
			m_ShowGroupIdx = 3;
			SetShowGroup();
			UpdateView();
		}
	}

	private void OnTickItemTip()
	{
		if (OnItemApproach != null)
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_StarArchTicketId);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
			OnItemApproach(configDataItemInfo.ItemType, configDataItemInfo.ID);
		}
	}

	private void OnUseTickFinish(int _1, int _1)
	{
		Action action = () =>
		{
			DestinyCharacterAchievementUseTicketNetTask destinyCharacterAchievementUseTicketNetTask = new DestinyCharacterAchievementUseTicketNetTask(_1, _1);
			destinyCharacterAchievementUseTicketNetTask.EventOnGetAchieveRwdAck = OnGetRewardAck;
			destinyCharacterAchievementUseTicketNetTask.Start();
		};
		if (!DestinyUIUtility.IsSkipTicketTip())
		{
			ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
			MessageBox.Show(string.Format(StringTableId.StringTableId_DestinyAchievementSkip1.GetString(), configDataCharacterAchievementInfo.SkipTicketNum), () =>
			{
				action();
			}, null, (bool flag) =>
			{
				if (flag)
				{
					DestinyUIUtility.SaveTicketTipLocalData();
				}
			}, StringTableId.StringTableId_DestinyAchievementSkip2.GetString());
		}
		else
		{
			action();
		}
	}

	public void OnGetRewardAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			return;
		}
		DestinyUIUtility.UpdateAchieveRedPointState(_1);
		PlayerContext.GamePlayer._0024KUd(GameFunctionType.GameFunctionType_CharacterStarUp, ChrID);
		DestinyUIUtility.UpdateStarUpRedPointState(_1);
		Debug.Log("OnGetRewardAck:" + _1);
		if (_1 != ChrID)
		{
			return;
		}
		UpdateView();
		IStaticActor staticActor = PlayerContext.GamePlayer._0024ahD(ChrID);
		if (staticActor == null)
		{
			return;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024Hgd(_1);
		if (iLBStaticActorProcessingAchievement != null && _1 != null)
		{
			showitems.Clear();
			showitems.AddRange(_1);
			int num = 405000033;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
			if (iLBStaticActorProcessingAchievement._0024agd().Footprint > 0)
			{
				showitems.Add(new BagItem(configDataItemInfo.ItemType, num, iLBStaticActorProcessingAchievement._0024agd().Footprint));
			}
			ShowRewardUITask.StartUITask(showitems, _1: false, OnShowRewardEnd);
		}
	}

	private void OnGetRewardAll()
	{
		DestinyCharacterGetAllAchieveRwdNetTask destinyCharacterGetAllAchieveRwdNetTask = new DestinyCharacterGetAllAchieveRwdNetTask(ChrID);
		destinyCharacterGetAllAchieveRwdNetTask.EventOnGetAchieveAllRwdAck = (Action<int, int, List<int>, List<BagItem>>)Delegate.Combine(destinyCharacterGetAllAchieveRwdNetTask.EventOnGetAchieveAllRwdAck, new Action<int, int, List<int>, List<BagItem>>(OnGetAllReward));
		destinyCharacterGetAllAchieveRwdNetTask.Start();
	}

	public void OnGetAllReward(int _1, int _1, List<int> _1, List<BagItem> _1)
	{
		if (_1 != 0)
		{
			return;
		}
		DestinyUIUtility.UpdateAchieveRedPointState(_1);
		PlayerContext.GamePlayer._0024KUd(GameFunctionType.GameFunctionType_CharacterStarUp, ChrID);
		DestinyUIUtility.UpdateStarUpRedPointState(_1);
		Debug.Log("OnGetRewardAllAck:" + _1);
		if (_1 != ChrID)
		{
			return;
		}
		UpdateView();
		IStaticActor staticActor = PlayerContext.GamePlayer._0024ahD(ChrID);
		if (staticActor == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < _1.Count; i++)
		{
			ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024Hgd(_1.get_Item(i));
			if (iLBStaticActorProcessingAchievement != null)
			{
				num += iLBStaticActorProcessingAchievement._0024agd().Footprint;
			}
		}
		if (_1 != null)
		{
			showitems.Clear();
			showitems.AddRange(_1);
			int num2 = 405000033;
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num2);
			if (num > 0)
			{
				showitems.Add(new BagItem(configDataItemInfo.ItemType, num2, num));
			}
			ShowRewardUITask.StartUITask(showitems, _1: false, OnShowRewardEnd);
		}
	}

	private void OnShowRewardEnd()
	{
		if (!PlayerContext.GamePlayer._0024ahD(ChrID)._0024Vgd(out var _))
		{
			Debug.LogWarning("can not recycleReward~~ ");
		}
		else
		{
			m_belongTask.ShowRecycleReward();
		}
	}
}
