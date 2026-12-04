using System.Collections.Generic;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class DynamicPosWindowController : AWindowController
{
	private MonoDynamicPosWindowController monoData;

	private Dictionary<EPaneDirPos, Transform> EPaneDirPosParents = new Dictionary<EPaneDirPos, Transform>();

	protected override void OnOpen()
	{
		RegisterDicParent();
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void RegisterDicParent()
	{
		EPaneDirPosParents.Add(EPaneDirPos.LeftUp, monoData.contentLeftUp);
		EPaneDirPosParents.Add(EPaneDirPos.LeftMid, monoData.contentLeftMid);
		EPaneDirPosParents.Add(EPaneDirPos.LeftDown, monoData.contentLeftDown);
		EPaneDirPosParents.Add(EPaneDirPos.MidUp, monoData.contentMidUp);
		EPaneDirPosParents.Add(EPaneDirPos.ScreenMid, monoData.contentScreenMid);
		EPaneDirPosParents.Add(EPaneDirPos.MidDown, monoData.contentMidDown);
		EPaneDirPosParents.Add(EPaneDirPos.RightUp, monoData.contentRightUp);
		EPaneDirPosParents.Add(EPaneDirPos.RightMid, monoData.contentRightMid);
		EPaneDirPosParents.Add(EPaneDirPos.RightDown, monoData.contentRightDown);
	}

	private void CallBack(int PanelDirPos, string ScreenId)
	{
		foreach (APanelController childPanel in ChildPanels)
		{
			if (childPanel.ScreenId == ScreenId)
			{
				if (EPaneDirPosParents.ContainsKey((EPaneDirPos)PanelDirPos) && EPaneDirPosParents.get_Item((EPaneDirPos)PanelDirPos) != null)
				{
					childPanel.transform.SetParent(EPaneDirPosParents.get_Item((EPaneDirPos)PanelDirPos));
					childPanel.transform.localPosition = default;
				}
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDynamicPosWindowController>();
		}
	}

	protected override void AddListeners()
	{
		Signals.Get<DynamicPosSetSignal>().AddListener(CallBack);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<DynamicPosSetSignal>().RemoveListener(CallBack);
	}
}
