using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapRegionTagGroup : UIBaseNode
{
	protected class UIB_UIN_MapRegionTagGroup
	{
		public GameObject location { get; protected set; }

		public GameObject mainQuest { get; protected set; }

		public GameObject sideQuest { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("location", out var value);
			location = value;
			__binding.TryGetVariableValue<GameObject>("mainQuest", out var value2);
			mainQuest = value2;
			__binding.TryGetVariableValue<GameObject>("sideQuest", out var value3);
			sideQuest = value3;
		}
	}

	protected UIB_UIN_MapRegionTagGroup ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapRegionTagGroup();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(bool isPlayerIn, bool hasMainQuest, bool hasSideQuest)
	{
		Show();
		ui.location.SetActive(isPlayerIn);
		ui.mainQuest.SetActive(hasMainQuest);
		ui.sideQuest.SetActive(hasSideQuest);
	}
}
