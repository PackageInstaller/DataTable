using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ULRCollectMainUIController : UIControllerBase
{
	public float m_scaleSpeed = 3f;

	public EasyObjectPool m_hudObjPool;

	public List<ULRCollectMainItemUICtrl> m_titleCtrls = new List<ULRCollectMainItemUICtrl>();

	private ULRCollectMainUITask m_uiTask;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./TextDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textDummy;

	[AutoBind("./TextDummy/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_textGroup;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_resetButton;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel()
	{
		UpdateTitle();
		UpdateTitlePos(0f);
	}

	public void SetBelongTask(ULRCollectMainUITask _1)
	{
		m_uiTask = _1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_hudObjPool = m_textDummy.GetOrAddComponent<EasyObjectPool>();
		m_hudObjPool.poolInfo = new PoolInfo[1]
		{
			new PoolInfo
			{
				fixedSize = false,
				poolSize = 10,
				poolName = "Normal",
				prefab = m_textGroup.gameObject
			}
		};
		m_hudObjPool.CreatePools();
		m_textGroup.SetActiveSafely(_1: false);
	}

	public void ClearTitle()
	{
		for (int i = 0; i < m_titleCtrls.Count; i++)
		{
			m_hudObjPool.ReturnObjectToPool(m_titleCtrls.get_Item(i).gameObject);
			m_titleCtrls.get_Item(i).Clear();
		}
		m_titleCtrls.Clear();
	}

	private void UpdateTitle()
	{
		ClearTitle();
		if (m_uiTask == null)
		{
			Debug.LogError("m_uiTask is null");
			return;
		}
		foreach (ULRCollectActorBase slotActor in m_uiTask.SceneController().SlotActors)
		{
			if (slotActor == null || slotActor.m_slotSetting == null || slotActor.m_slotSetting.m_type == ULRBoxPosIndex.ULRBoxPosIndex_Box)
			{
				continue;
			}
			GameObject objectFromPool = m_hudObjPool.GetObjectFromPool("Normal");
			ULRCollectMainItemUICtrl uLRCollectMainItemUICtrl = objectFromPool.GetComponent<ULRCollectMainItemUICtrl>();
			if (uLRCollectMainItemUICtrl == null)
			{
				uLRCollectMainItemUICtrl = GameObjectUtility.AddControllerToGameObject<ULRCollectMainItemUICtrl>(objectFromPool);
			}
			bool flag = true;
			if (slotActor.m_slotSetting.m_type == ULRBoxPosIndex.ULRBoxPosIndex_HeadPorite)
			{
				flag = ULRCollectUtils.IsFrameUnlock(m_uiTask.m_boxInfo);
			}
			else
			{
				ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(slotActor.m_slotSetting.P1);
				if (configDataULRBoxCardInfo != null)
				{
					flag = GameStaticVar.gamePlayer._0024kkD(configDataULRBoxCardInfo.UnlockConds, out var _);
				}
			}
			uLRCollectMainItemUICtrl.ShowItem(slotActor.m_slotSetting, m_uiTask.m_boxInfo, flag);
			m_titleCtrls.Add(uLRCollectMainItemUICtrl);
		}
	}

	protected void LateUpdate()
	{
		UpdateTitlePos(Time.deltaTime);
	}

	public void UpdateTitlePos(float _1)
	{
		if (m_uiTask == null || m_uiTask.SceneController() == null || m_uiTask.SceneController().CampCamera == null)
		{
			return;
		}
		Camera campCamera = m_uiTask.SceneController().CampCamera;
		foreach (ULRCollectMainItemUICtrl titleCtrl in m_titleCtrls)
		{
			if (!(titleCtrl.m_slot == null))
			{
				titleCtrl.UpdateItemPos(_1, campCamera, titleCtrl.m_slot.HudRoot(), 0f);
			}
		}
	}
}
