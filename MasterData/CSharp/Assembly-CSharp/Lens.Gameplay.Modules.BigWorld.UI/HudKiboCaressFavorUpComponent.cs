using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Lens.Framework.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudKiboCaressFavorUpComponent : HudSubBaseComponent
{
	private HudSysView m_hudSysView;

	[SerializeField]
	private LTextMeshProUGUI m_favorUpNumText;

	private EntityHandle m_entityHandle;

	private ulong m_petGuid;

	private int m_DelayHideTimerId;

	private PetCaressFavorUpToken m_petCaressFavorUpToken;

	public override void Reset2Cache()
	{
		m_hudSysView = null;
		m_entityHandle = null;
		m_petGuid = 0uL;
		AzurWorld.HomeMgr.UnregisterEvent(EHomeEvents.KiboCaressFavorUp, OnKiboCaressFavorUp);
		base.Reset2Cache();
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		AzurWorld.HomeMgr.RegisterEvent(EHomeEvents.KiboCaressFavorUp, OnKiboCaressFavorUp);
		m_hudSysView = view;
		m_petCaressFavorUpToken = view.userToken as PetCaressFavorUpToken;
		if (m_petCaressFavorUpToken != null)
		{
			m_entityHandle = m_petCaressFavorUpToken.owner;
			if (m_entityHandle.entity is PetEntity)
			{
				m_petGuid = m_entityHandle.GetEntity<PetEntity>().data.UUID;
			}
			else if (m_entityHandle.entity is HomePetEntity)
			{
				m_petGuid = m_entityHandle.GetEntity<HomePetEntity>().homePetData.createHomePetData.petGuid;
			}
			if (m_petCaressFavorUpToken.favorUp != 0)
			{
				m_hudSysView.SetVisible(visible: true);
				OnExecute(m_petCaressFavorUpToken.favorUp);
				m_petCaressFavorUpToken.favorUp = 0u;
			}
			else
			{
				m_hudSysView.SetVisible(visible: false);
			}
		}
	}

	private void OnKiboCaressFavorUp(EHomeEvents eHomeEvents, VarList varList)
	{
		if (varList.GetUlong(0) == m_petGuid)
		{
			uint favorExpAdd = varList.GetUint(1);
			OnExecute(favorExpAdd);
		}
	}

	private void OnExecute(uint favorExpAdd)
	{
		m_favorUpNumText.text = favorExpAdd.ToString();
		m_hudSysView.SetVisible(visible: true);
		TimerMgr.instance.Stop(m_DelayHideTimerId);
		m_DelayHideTimerId = TimerMgr.instance.Once((float d) =>
		{
			m_hudSysView.SetVisible(visible: false);
			TimerMgr.instance.Stop(m_DelayHideTimerId);
			m_DelayHideTimerId = 0;
			if (AzurWorld.HomeMgr.isInHome)
			{
				AzurWorld.HomeMgr.HudModule.OnUnRegisterHud(m_hudSysView.Uuid);
			}
		}, 2f);
	}
}
