using System.Collections.Generic;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine.UI;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("禁止Or恢复玩家操作", 0)]
[Category("世界/通用/战斗")]
[Description("禁止/恢复玩家操作")]
public class ForbidInput : WorldFlowNode
{
	public ValueInput<bool> m_Forbid;

	[Name("恢复后的操作系统", 0)]
	public BBParameter<EInputMapType> m_RecoverMap = EInputMapType.MainInputMap;

	[Name("同时禁用ui输入", 0)]
	public BBParameter<bool> forbidUIInput;

	[Name("仅屏蔽主界面UI", 0)]
	public BBParameter<bool> onlyForbidMainCityUI;

	[Name("启用全局UI遮罩", 0)]
	[Description("同时禁用UI输入且未选择仅屏蔽主界面时生效，会阻止剧情和弹窗点击")]
	public BBParameter<bool> enableGlobalUIMask = false;

	[Name("同时清理预输入暂存", 0)]
	public BBParameter<bool> resetPreInputCache;

	public FlowOutput m_Out;

	private const string UI_MASK_REASON = "Playable";

	private bool m_HasForbid;

	private readonly List<GraphicRaycaster> m_MainCityRaycasters = new List<GraphicRaycaster>(4);

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		AddFlowInput("Restore", OnRestore);
		m_Forbid = AddValueInput<bool>("禁止");
		m_Out = AddFlowOutput("Out");
	}

	private void OnInput(Flow f)
	{
		if (m_Forbid.value)
		{
			InputManager.ForbidInput(fobid: true, InputManager.EForbidInputReason.Playable);
			BBParameter<bool> bBParameter = forbidUIInput;
			if (bBParameter != null && bBParameter.value)
			{
				BBParameter<bool> bBParameter2 = onlyForbidMainCityUI;
				if (bBParameter2 != null && bBParameter2.value)
				{
					ForbidMainCityUI();
				}
				else
				{
					InputManager.SetUIActionEnabled(v: false);
					BBParameter<bool> bBParameter3 = enableGlobalUIMask;
					if (bBParameter3 != null && bBParameter3.value)
					{
						UIManager.SetGloableMaskEnable("Playable", enable: true);
					}
				}
			}
			BBParameter<bool> bBParameter4 = resetPreInputCache;
			if (bBParameter4 != null && bBParameter4.value)
			{
				AzurWorld.playerMgr.myPlayerData.playerEntity?.entity?.Transmit(ETransmitType.ResetPreInputCache, null);
			}
			m_HasForbid = true;
		}
		else
		{
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
			RestoreMainCityUI();
			m_HasForbid = false;
			InputManager.SetInputmap(m_RecoverMap.value, enableUI: true);
			UIManager.SetGloableMaskEnable("Playable", enable: false);
		}
		m_Out.Call(f);
	}

	protected override void OnStart()
	{
		m_HasForbid = false;
	}

	protected override void OnStop()
	{
		RestoreInput();
	}

	private void OnRestore(Flow flow)
	{
		RestoreInput();
	}

	private void RestoreInput()
	{
		if (m_HasForbid)
		{
			InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.Playable);
			BBParameter<bool> bBParameter = forbidUIInput;
			if (bBParameter != null && bBParameter.value)
			{
				BBParameter<bool> bBParameter2 = onlyForbidMainCityUI;
				if (bBParameter2 == null || !bBParameter2.value)
				{
					InputManager.SetUIActionEnabled(v: true);
					BBParameter<bool> bBParameter3 = enableGlobalUIMask;
					if (bBParameter3 != null && bBParameter3.value)
					{
						UIManager.SetGloableMaskEnable("Playable", enable: false);
					}
				}
			}
		}
		RestoreMainCityUI();
		m_HasForbid = false;
	}

	private void ForbidMainCityUI()
	{
		if (m_MainCityRaycasters.Count > 0)
		{
			return;
		}
		Page page = UIManager.GetPage(UIPageName.pageMainCity);
		if (page?.gameObject == null)
		{
			return;
		}
		GraphicRaycaster[] componentsInChildren = page.gameObject.GetComponentsInChildren<GraphicRaycaster>(includeInactive: true);
		foreach (GraphicRaycaster graphicRaycaster in componentsInChildren)
		{
			if (graphicRaycaster.enabled)
			{
				m_MainCityRaycasters.Add(graphicRaycaster);
				graphicRaycaster.enabled = false;
			}
		}
	}

	private void RestoreMainCityUI()
	{
		foreach (GraphicRaycaster mainCityRaycaster in m_MainCityRaycasters)
		{
			if (mainCityRaycaster != null)
			{
				mainCityRaycaster.enabled = true;
			}
		}
		m_MainCityRaycasters.Clear();
	}
}
