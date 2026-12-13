using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGamePerformanceTuneActorItemUIController : UIControllerBase
{
	public Action<SimulationGameTuneTitleInfo, int> EventOnActorSlotClick;

	private int m_actorId;

	private int m_slotIndex;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./HeadIconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_actorIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_clickButton;

	public bool isEmpty { get; private set; }

	public SimulationGameTuneTitleInfo TuneInfo { get; private set; }

	public void UpdateItem(SimulationGameTuneTitleInfo _1, int _1)
	{
		TuneInfo = _1;
		m_actorId = _1;
		ConfigDataSimulationGameActorInfo configDataSimulationGameActorInfo = ConfigDataLoader.Instance.GetConfigDataSimulationGameActorInfo(_1);
		isEmpty = configDataSimulationGameActorInfo == null || _1 == 0;
		m_stateCtrl.SetToUIStateExtra(isEmpty ? "Empty" : "Normal");
		if (!isEmpty)
		{
			m_actorIcon.sprite = AssetUtility.GetSprite(UIUtility.GetPlayerSmallHeadIconImageName(configDataSimulationGameActorInfo.CharId));
		}
	}

	public int GetActorId()
	{
		return m_actorId;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_clickButton != null)
		{
			m_clickButton.onClick.AddListener(OnActorSlotClickHandler);
		}
	}

	private void OnActorSlotClickHandler()
	{
		EventOnActorSlotClick?.Invoke(TuneInfo, m_actorId);
	}

	public void SetSlotIndex(int _1)
	{
		m_slotIndex = _1;
	}
}
