#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Main.Client;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class SettingBaseLayoutPanelController : APanelController
{
	private MonoSettingBaseLayoutPanelController monoData;

	private List<BaseSettingPanelController> BaseSettingPanelControllers;

	private GameObject selectGo;

	private Transform childPanel;

	protected override void OnOpen()
	{
		base.OnOpen();
		int currentState = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
		childPanel = transform.Find("Panel");
		BaseSettingPanelControllers = CollectionPool<List<BaseSettingPanelController>, BaseSettingPanelController>.Get();
		foreach (SettingCustomizeConfig data in PbConfigManager.GetTables().TbSettingCustomizeConfig.DataList)
		{
			if (!ModelSetting.GetCurrentChooseDefaultConfig(data.UIControlType).IsInvisible && !data.CanInvisible)
			{
				GameObject gameObject = ((currentState < 5 || currentState == 7) ? AssetFacade4Lobby.InstantiateGameObject("SettingBaseLayoutItem", childPanel) : AssetFacade4Battle.InstantiateGameObject("SettingBaseLayoutItem", childPanel));
				BaseSettingPanelController component = gameObject.GetComponent<BaseSettingPanelController>();
				component.SetData(data.UIControlType, data.CustomizeImage, data.CanSelected);
				BaseSettingPanelControllers.Add(component);
			}
		}
		SortPanel();
		if (selectGo == null)
		{
			if (currentState >= 5 && currentState != 7)
			{
				selectGo = AssetFacade4Battle.InstantiateGameObject("SettingOperationSelectView", transform);
			}
			else
			{
				selectGo = AssetFacade4Lobby.InstantiateGameObject("SettingOperationSelectView", transform);
			}
			if (selectGo == null)
			{
				CSnapLogInstance.Error("SettingOperationSelect create error, please check prefab or assetbundle");
			}
		}
		Signals.Get<OperationSettingSelectSignal>().AddListener(SetSelectComponent);
		Signals.Get<OperationSettingResetSignal>().AddListener(SetFirePanelSelectComponent);
	}

	protected override void OnClose()
	{
		Signals.Get<OperationSettingSelectSignal>().RemoveListener(SetSelectComponent);
		Signals.Get<OperationSettingResetSignal>().RemoveListener(SetFirePanelSelectComponent);
		base.OnClose();
		if (selectGo != null)
		{
			UIUtils.SetActive(selectGo, flag: false);
			selectGo.transform.SetParent(transform);
			int currentState = Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState();
			if (currentState >= 5 && currentState != 7)
			{
				AssetFacade4Battle.DestroyGameObject(selectGo);
			}
			else
			{
				AssetFacade4Lobby.DestroyGameObject(selectGo);
			}
		}
		for (int num = BaseSettingPanelControllers.Count - 1; num >= 0; num--)
		{
			BaseSettingPanelControllers.get_Item(num).BeClose();
			Object.Destroy(BaseSettingPanelControllers.get_Item(num).gameObject);
		}
		CollectionPool<List<BaseSettingPanelController>, BaseSettingPanelController>.Release(BaseSettingPanelControllers);
	}

	private void SortPanel()
	{
		List<int> list = new List<int>();
		foreach (BaseSettingPanelController baseSettingPanelController in BaseSettingPanelControllers)
		{
			SettingCustomizeConfig settingCustomizeConfig = PbConfigManager.GetTables().TbSettingCustomizeConfig.Get(baseSettingPanelController.name);
			if (settingCustomizeConfig == null)
			{
				continue;
			}
			int siblingIndex = 0;
			if (list.Count == 0)
			{
				list.Add(settingCustomizeConfig.Layer);
			}
			else
			{
				list.Sort();
				for (int i = 0; i < list.Count; i++)
				{
					if (settingCustomizeConfig.Layer < list.get_Item(i))
					{
						siblingIndex = i;
						list.Insert(i, settingCustomizeConfig.Layer);
						break;
					}
					if (i == list.Count - 1)
					{
						siblingIndex = list.Count;
						list.Add(settingCustomizeConfig.Layer);
						break;
					}
				}
			}
			baseSettingPanelController.transform.SetSiblingIndex(siblingIndex);
		}
	}

	private void SetFirePanelSelectComponent(int currentChoosePlan)
	{
		if (BaseSettingPanelControllers != null && BaseSettingPanelControllers.Count > 0)
		{
			foreach (BaseSettingPanelController baseSettingPanelController in BaseSettingPanelControllers)
			{
				baseSettingPanelController.ResetSetting(currentChoosePlan);
			}
		}
		SetSelectComponent("FirePanelController");
	}

	private void SetSelectComponent(string screenId)
	{
		if (selectGo == null)
		{
			CSnapLogInstance.Error("SettingOperationSelect is null, please time sequence");
			return;
		}
		foreach (BaseSettingPanelController baseSettingPanelController in BaseSettingPanelControllers)
		{
			if (baseSettingPanelController.ScreenId == screenId)
			{
				baseSettingPanelController.SetSelectComponent(selectGo.transform);
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSettingBaseLayoutPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
