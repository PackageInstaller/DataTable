using Azur.Gameplay.Core;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuelArena;

public class ModuleKiboArenaSimulatorPoint : UIModule, IUpdateSystem
{
	protected const string TXT_BLUE = "txt_blue";

	protected const string TXT_RED = "txt_red";

	protected const string TXT_TIME = "txt_time";

	protected const string ACTIVE = "active";

	protected LTextMeshProUGUIBinderWrap<string> m_txtBlue;

	protected LTextMeshProUGUIBinderWrap<string> m_txtRed;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected GameObjectBinderWrapBool m_active;

	private const int DUEL_TIME = 300;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtBlue = new LTextMeshProUGUIBinderWrap<string>("txt_blue", bind);
		m_txtRed = new LTextMeshProUGUIBinderWrap<string>("txt_red", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_active = new GameObjectBinderWrapBool("active", bind);
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		if (!Macro.IsKiboRingSimulator)
		{
			m_active.Value = false;
			return;
		}
		m_active.Value = true;
		AzurWorld.KiboArenaSystemMgr.RegisterEvent(EKiboArenaSystemEvent.SimulatorPointChange, OnPointChanged);
	}

	public override void OnClose()
	{
		AzurWorld.KiboArenaSystemMgr.UnregisterEvent(EKiboArenaSystemEvent.SimulatorPointChange, OnPointChanged);
	}

	public void OnUpdate(float deltaTime)
	{
		if (Macro.IsKiboRingSimulator)
		{
			int num = 300 - Mathf.FloorToInt(AzurWorld.KiboDuelSystemMgr.GetDuelTime());
			m_txtTime.Value = num.ToString();
		}
	}

	private void OnPointChanged(EKiboArenaSystemEvent e, VarList v)
	{
		ECampType eCampType = (ECampType)v.GetObject(0);
		float num = v.GetFloat(1);
		switch (eCampType)
		{
		case ECampType.Red:
			m_txtRed.Value = num.ToString();
			break;
		case ECampType.Blue:
			m_txtBlue.Value = num.ToString();
			break;
		}
	}
}
