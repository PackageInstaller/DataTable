using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Modules.BigWorld;

public class MouseLockInputAction : PlayerInputAction
{
	private static readonly HashSet<MouseLockInputAction> s_setInputLocks = new HashSet<MouseLockInputAction>();

	private MouseControlToken m_mouseControlToken;

	private InputManager.KeyCallback m_registeredKeyCallback;

	private int m_iRegistrationVersion;

	private bool m_bInputLockRequested;

	internal static bool bHasInputLock => s_setInputLocks.Count != 0;

	protected bool bInputLockRequested => m_bInputLockRequested;

	protected virtual MouseControlSource eMouseControlSource => MouseControlSource.AltHold;

	public override void RegisterInput(InputTypeParama inputTypeParama, EntityHandle playerEntity, InputShareData shareData)
	{
		base.RegisterInput(inputTypeParama, playerEntity, shareData);
		InputManager.RemoveKeyListener(inputTypeParama.inputKeyType, OnInputKey);
		int iRegistrationVersion = ++m_iRegistrationVersion;
		m_registeredKeyCallback = (bool bIsPress) =>
		{
			if (iRegistrationVersion == m_iRegistrationVersion && m_playerEntity != null && m_playerEntity.IsValid())
			{
				OnInputKey(bIsPress);
			}
		};
		InputManager.AddKeyListener(inputTypeParama.inputKeyType, m_registeredKeyCallback);
	}

	public override void UnRegisterInput()
	{
		m_iRegistrationVersion++;
		if (m_registeredKeyCallback != null)
		{
			InputManager.RemoveKeyListener(m_inputTypeParama.inputKeyType, m_registeredKeyCallback);
		}
		m_registeredKeyCallback = null;
		SetMouseLock(bFreeMouse: false, bTransmitInput: false, bUpdateCamera: false);
		base.UnRegisterInput();
	}

	public override void OnReset()
	{
		m_iRegistrationVersion++;
		SetMouseLock(bFreeMouse: false, bTransmitInput: false, bUpdateCamera: false);
		m_registeredKeyCallback = null;
		base.OnReset();
	}

	public override void OnFocused(bool bHasFocus)
	{
		if (!bHasFocus)
		{
			SetMouseLock(bFreeMouse: false, bTransmitInput: false);
		}
	}

	protected override void OnInputKey(bool bIsPress)
	{
		if (!bIsPress)
		{
			SetMouseLock(bFreeMouse: false);
		}
		else if (!IsCameraActionBlocked())
		{
			if ((KiboDuelAPI.IsInKiBoDuel() || AzurWorld.KiboDuelSystemMgr.isNestCoop) && KiboDuelAPI.IsEnableBirdView())
			{
				SetMouseLock(bFreeMouse: false);
			}
			else
			{
				SetMouseLock(bFreeMouse: true);
			}
		}
	}

	private bool IsCameraActionBlocked()
	{
		Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage == null || topPage.config.control.controlMove)
		{
			return UIManager.uiListenerMiddleware.CheckCameraLockByGuide();
		}
		return true;
	}

	protected void SetMouseLock(bool bFreeMouse, bool bTransmitInput = true, bool bUpdateCamera = true)
	{
		if (m_bInputLockRequested == bFreeMouse)
		{
			return;
		}
		m_bInputLockRequested = bFreeMouse;
		if (bFreeMouse)
		{
			s_setInputLocks.Add(this);
			InputManager.ReleaseTemporaryGMMouse();
		}
		else
		{
			s_setInputLocks.Remove(this);
			InputManager.ReleaseMouseControl(m_mouseControlToken);
			m_mouseControlToken = null;
		}
		UIManager.uiListenerMiddleware?.SyncPlayerInputLock();
		if (bUpdateCamera && (eMouseControlSource == MouseControlSource.AltToggle || !IsCameraActionBlocked()) && (!KiboDuelAPI.IsInKiBoDuel() || !KiboDuelAPI.IsEnableBirdView()))
		{
			m_mouseControlToken = InputManager.SetCameraFollowMouse(!bFreeMouse, eMouseControlSource, this);
		}
		PlayerData playerData = m_playerEntity?.GetEntity<PlayerEntity>()?.data;
		if (playerData != null)
		{
			if (bTransmitInput && !AzurWorld.KiboArenaSystemMgr.isInAutoBattle && !playerData.isAFK)
			{
				m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			}
			playerData.SetPlayerMoveAxis(Vector2.zero);
		}
	}
}
