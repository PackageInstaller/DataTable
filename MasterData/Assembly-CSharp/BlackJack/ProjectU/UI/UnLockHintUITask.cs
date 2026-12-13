using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class UnLockHintUITask(string _1) : UITask(typeof(UnLockHintUITask).Name)
{
	private UnLockHintUIController m_hintController;

	private const string RiftChapterId = "RiftChapterId";

	private const string RiftSectionId = "RiftSectionId";

	private const string WayPointEventId = "WayPointEventId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnLockHintUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/UnLockUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnLockHintUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnLockHintUIController"),
			m_ctrlName = "UnLockHintUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UnLockHintUITask StartByWayPoint(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(UnLockHintUITask).Name);
		uIIntentCustom.SetParam("WayPointEventId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as UnLockHintUITask;
	}

	public static UnLockHintUITask StartByRiftChapter(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(UnLockHintUITask).Name);
		uIIntentCustom.SetParam("RiftChapterId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as UnLockHintUITask;
	}

	public static UnLockHintUITask StartByRiftSection(int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(UnLockHintUITask).Name);
		uIIntentCustom.SetParam("RiftSectionId", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as UnLockHintUITask;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_hintController = m_uiCtrlArray[0] as UnLockHintUIController;
		m_hintController.SetButtonClickListener("BlackBGButton", delegate
		{
			CloseTask();
		});
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		UIIntentCustom obj = m_currIntent as UIIntentCustom;
		int structParam = obj.GetStructParam<int>("WayPointEventId");
		int structParam2 = obj.GetStructParam<int>("RiftChapterId");
		int structParam3 = obj.GetStructParam<int>("RiftSectionId");
		List<UnLockHintInfo> list = null;
		if (structParam > 0)
		{
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(structParam);
			if (configDataWayPointEventInfo == null)
			{
				Debug.LogError("错误的配置 wayPointEventId=" + structParam);
			}
			else
			{
				list = ConditionDescribe.GetUnlockList(configDataWayPointEventInfo.UnlockCondition);
			}
		}
		if (structParam3 > 0)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(structParam3);
			if (configDataRiftSectionInfo == null)
			{
				Debug.LogError("错误的配置 sectionId=" + structParam3);
			}
			else
			{
				list = ConditionDescribe.GetUnlockList(configDataRiftSectionInfo.UnlockConditions);
			}
		}
		if (structParam2 > 0)
		{
			ConfigDataRiftChapterInfo configDataRiftChapterInfo = ConfigDataLoader.Instance.GetConfigDataRiftChapterInfo(structParam2);
			if (configDataRiftChapterInfo == null)
			{
				Debug.LogError("错误的配置 riftChapterId=" + structParam2);
			}
			else
			{
				list = ConditionDescribe.GetUnlockList(configDataRiftChapterInfo.UnlockConditions);
			}
		}
		m_hintController.UpdatView(list);
	}

	private void CloseTask()
	{
		PlayUIProcess(m_hintController.CreateUIProcess(), _1: true, delegate
		{
			Stop();
		});
	}
}
