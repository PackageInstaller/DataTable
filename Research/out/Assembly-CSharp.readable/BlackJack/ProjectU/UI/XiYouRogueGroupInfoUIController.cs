using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueGroupInfoUIController : UIControllerBase
{
	private XiYouRogueRefinerInfoCommonController m_refinerCommonCtrl;

	private EasyObjectPool m_relicPool;

	private List<Turple<XiyouRelicInfo, byte, byte>> m_relicList = new List<Turple<XiyouRelicInfo, byte, byte>>();

	private List<XiyouRelicInfo> m_relicRawList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/HeadGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImg;

	[AutoBind("./Detail/HeadGroup/NameText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTxt;

	[AutoBind("./Detail/HeadGroup/DetailScorllView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_skillDesc;

	[AutoBind("./Detail/HeadGroup/RefinerSkillItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_skillDummy;

	[AutoBind("./Detail/PreviewPopup/Symbol/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_symbolBar;

	[AutoBind("./Detail/PreviewPopup/Power/BarGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_costBar;

	[AutoBind("./Detail/RewardGroup/RewardScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopHorizontalScrollRect m_relicScroll;

	[AutoBind("./Detail/CardGroup/ValueGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardNum;

	[AutoBind("./Detail/CardGroup/CardSrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_cardScroll;

	[AutoBind("./Detail/CardGroup/CardSrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_cardPool;

	[AutoBind("./Detail/CardGroup/CardSrollView/Prefab", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_prefab;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_refinerCommonCtrl = GameObjectUtility.AddControllerToGameObject<XiYouRogueRefinerInfoCommonController>(gameObject);
		m_refinerCommonCtrl.InitRefinerTransforms(m_skillDummy, m_skillDesc, m_heroImg, m_symbolBar, m_costBar, m_cardScroll, p7: true);
		m_refinerCommonCtrl.EventOnCardClick = m_refinerCommonCtrl.OnCardDetailButtonClick;
		m_relicPool = m_relicScroll.GetComponent<EasyObjectPool>();
		if (null == m_relicPool)
		{
			m_relicPool = m_relicScroll.gameObject.AddComponent<EasyObjectPool>();
			GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
			m_relicPool.poolInfo = new PoolInfo[1]
			{
				new PoolInfo
				{
					poolName = "item",
					prefab = asset
				}
			};
			m_relicScroll.prefabPool = m_relicPool;
			m_relicScroll.prefabPoolName = "item";
		}
		m_relicPool.CreatePools();
		m_relicPool.EventOnPoolObjectCreated += OnRelicItemCreate;
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close", p3: false, p4: true));
	}

	public void UpdatePanelInfo(bool p1, SouShenCardGroupInfo p2, List<XiyouRelicInfo> p3)
	{
		m_refinerCommonCtrl.UpdatePanelInfo(p1, p2);
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = ((p2 == null) ? null : ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerInfo(p2._0024Wmb()));
		m_nameTxt.text = ((configDataSouShenMonsterRefinerInfo != null) ? configDataSouShenMonsterRefinerInfo.Name : "?");
		m_cardNum.text = ((p2 != null) ? p2._0024Omb().ToString() : "0");
		m_relicRawList = p3;
		if (p1)
		{
			m_relicList.Clear();
			int num = p3?.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				XiyouRelicInfo xiyouRelicInfo = p3.get_Item(i);
				bool flag = true;
				for (int j = 0; j < m_relicList.Count; j++)
				{
					if (m_relicList.get_Item(j).Elem1.m_id == xiyouRelicInfo.m_id)
					{
						m_relicList.get_Item(j).Elem2++;
						flag = false;
						break;
					}
				}
				if (flag)
				{
					m_relicList.Add(new Turple<XiyouRelicInfo, byte, byte>(xiyouRelicInfo, 1, 0));
				}
			}
		}
		_ = m_relicScroll.normalizedPosition;
		int value = ((!p1) ? m_relicScroll.StartItemIndex : 0);
		value = Mathf.Clamp(value, 0, Mathf.Max(m_relicList.Count - 1, 0));
		m_relicScroll.totalCount = m_relicList.Count;
		m_relicScroll.RefillCells(value, p1);
	}

	private void OnRelicItemCreate(string p1, GameObject p2)
	{
		XiYouRogueGroupRelicItemController xiYouRogueGroupRelicItemController = GameObjectUtility.AddControllerToGameObject<XiYouRogueGroupRelicItemController>(p2);
		xiYouRogueGroupRelicItemController.Init(xiYouRogueGroupRelicItemController);
		xiYouRogueGroupRelicItemController.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(xiYouRogueGroupRelicItemController.EventOnUIItemNeedFill, new Action<UIControllerBase>(OnRelicItemFill));
	}

	private void OnRelicItemFill(UIControllerBase p1)
	{
		XiYouRogueGroupRelicItemController xiYouRogueGroupRelicItemController = p1 as XiYouRogueGroupRelicItemController;
		Turple<XiyouRelicInfo, byte, byte> turple = m_relicList.get_Item(xiYouRogueGroupRelicItemController.ItemIndex);
		xiYouRogueGroupRelicItemController.UpdateView(turple.Elem1, turple.Elem2, m_relicRawList);
	}
}
