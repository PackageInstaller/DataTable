using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoSoulUIController : UIControllerBase
{
	private FaBaoActor m_faBaoActor;

	private FaBaoSkillIconUIController m_skillIconCtrl;

	private GameObjectPool<FaBaoSlotBigUIController> m_bigPool = new GameObjectPool<FaBaoSlotBigUIController>();

	private GameObjectPool<FaBaoSlotLittleUIController> m_littlePool = new GameObjectPool<FaBaoSlotLittleUIController>();

	private List<GameObject> m_dummyArr = new List<GameObject>();

	private GameObject m_lineGroup;

	[AutoBind("./GroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_groupDummy;

	[AutoBind("./GroupDummy/Group1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_group1;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefab;

	[AutoBind("./Prefab/ItemBig", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemBig;

	[AutoBind("./Prefab/ItemLittle", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemLittle;

	[AutoBind("./LineGroupDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroupDummy;

	[AutoBind("./LineGroupDummy/LineGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_lineGroup1;

	public void ShowView(FaBaoActor _1)
	{
		m_faBaoActor = _1;
		InitGroup();
		m_skillIconCtrl.ShowIcon(m_faBaoActor);
		ShowList();
	}

	public FaBaoSlotBaseUIController GetSlotCtrBySlotId(int _1)
	{
		foreach (FaBaoSlotBigUIController item in m_bigPool.GetList())
		{
			if (item.m_slotId == _1)
			{
				return item;
			}
		}
		foreach (FaBaoSlotLittleUIController item2 in m_littlePool.GetList())
		{
			if (item2.m_slotId == _1)
			{
				return item2;
			}
		}
		return null;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBig.SetActiveSafely(_1: false);
		m_itemLittle.SetActiveSafely(_1: false);
		m_bigPool.Setup(m_itemBig.gameObject, m_group1);
		m_littlePool.Setup(m_itemLittle.gameObject, m_group1);
		m_skillIconCtrl = FaBaoSkillIconUIController.CreateIcon(m_prefab.transform);
		m_skillIconCtrl.EventOnClick = OnFaBaoIcnClick;
	}

	private void InitGroup()
	{
		GameObject gameObject = UIUtility.FindChildGameObject(m_groupDummy, m_faBaoActor._0024AKd().GroupDummy);
		GameObject gameObject2 = m_group1;
		if (gameObject != null)
		{
			gameObject2 = gameObject;
		}
		m_bigPool.Setup(m_itemBig.gameObject, gameObject2);
		m_littlePool.Setup(m_itemLittle.gameObject, gameObject2);
		UIUtility.SetGameObjectChildrenActive(m_groupDummy, 0);
		gameObject2.SetActiveSafely(_1: true);
		m_dummyArr.Clear();
		int childCount = gameObject2.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			m_dummyArr.Add(gameObject2.transform.GetChild(i).gameObject);
		}
		Transform parent = m_dummyArr.get_Item(0).transform;
		m_skillIconCtrl.transform.SetParent(parent);
		m_skillIconCtrl.transform.localPosition = Vector3.zero;
		GameObject gameObject3 = UIUtility.FindChildGameObject(m_lineGroupDummy, m_faBaoActor._0024AKd().LineDummy);
		GameObject gameObject4 = m_lineGroup1;
		if (gameObject != null)
		{
			gameObject4 = gameObject3;
		}
		UIUtility.SetGameObjectChildrenActive(m_lineGroupDummy, 0);
		gameObject4.SetActiveSafely(_1: true);
	}

	private void ShowList()
	{
		m_bigPool.Deactive();
		m_littlePool.Deactive();
		ConfigDataFaBaoInfo configDataFaBaoInfo = m_faBaoActor._0024AKd();
		int num = m_dummyArr.Count - 1;
		for (int i = 0; i < num; i++)
		{
			GameObject gameObject = m_dummyArr.get_Item(i + 1);
			int valueSafely = configDataFaBaoInfo.SoulSlots.GetValueSafely(i, 0);
			if (valueSafely == 0)
			{
				Debug.LogWarning("in ShowList, slot is zero !!!");
				continue;
			}
			ConfigDataFaBaoSoulSlotInfo configDataFaBaoSoulSlotInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoSoulSlotInfo(valueSafely);
			bool  = false;
			FaBaoSlotBaseUIController faBaoSlotBaseUIController = ((configDataFaBaoSoulSlotInfo.SlotType != FaBaoSoulType.FaBaoSoulType_Linbao) ? ((FaBaoSlotBaseUIController)m_littlePool.Allocate(out , gameObject)) : ((FaBaoSlotBaseUIController)m_bigPool.Allocate(out , gameObject)));
			if ()
			{
				faBaoSlotBaseUIController.EventOnClick += CtrlOnEventOnClick;
			}
			faBaoSlotBaseUIController.ShowView(valueSafely, m_faBaoActor);
		}
	}

	private void CtrlOnEventOnClick(FaBaoSlotBaseUIController _1)
	{
		FaBaoSlotTipUITask.StartUITask(_1.m_slotId, m_faBaoActor, _1.gameObject, null);
	}

	private void OnFaBaoIcnClick(ConfigDataFaBaoInfo _1)
	{
		FaBaoActor faBaoActor = GameStaticVar.gamePlayer._0024GnD(_1.ID) as FaBaoActor;
		int num = faBaoActor?._0024VjC() ?? 1;
		ConfigDataFaBaoLevelInfo levelInfo = _1.GetLevelInfo(num);
		if (levelInfo == null)
		{
			Debug.LogError("In fabaoConf,get level error ,fabao id is " + _1.ID + "  level is" + num);
			return;
		}
		_ = levelInfo.SkillGroup;
		FaBaoSkillUITask.StartUITask(levelInfo.SkillId, faBaoActor, null);
	}
}
