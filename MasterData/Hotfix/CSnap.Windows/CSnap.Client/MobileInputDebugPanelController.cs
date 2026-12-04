using System.Text;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class MobileInputDebugPanelController : APanelController
{
	private MonoMobileInputDebugPanelController monoData;

	private InputService_Mobile inputServiceMobile;

	private MobileGameHandle _mobileGameHandle;

	private StringBuilder sb = new StringBuilder();

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld() != null)
			{
				inputServiceMobile = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IInputService>(EServiceType.Input) as InputService_Mobile;
			}
			if (inputServiceMobile != null)
			{
				_mobileGameHandle = inputServiceMobile.GetMobileGameHandle();
			}
			monoData.imgMoveButton.rectTransform.anchoredPosition = new Vector2(0f, 0f);
			InputButtonInfo inputButton = _mobileGameHandle.GetInputButton(PlayerInputType.MoveArea);
			monoData.imgMoveButton.gameObject.SetActive(value: true);
			RectTransform rectTransform = monoData.imgMoveButton.rectTransform;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(monoData.transform as RectTransform, inputButton.Position, CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(monoData.transform as RectTransform, inputButton.Position + inputButton.Size / 2f, CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetUICamera(), out var localPoint2);
			rectTransform.localPosition = localPoint;
			rectTransform.sizeDelta = new Vector2(Mathf.Abs(localPoint2.x - localPoint.x) * 2f, Mathf.Abs(localPoint2.y - localPoint.y) * 2f);
			AddUpdate();
		}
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

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (_mobileGameHandle == null)
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		Entity entity2 = PawnUtil.LocalRoleEntity(world);
		if (entity != null && entity2 != null)
		{
			PlayerMobileInput s_MovementInput = _mobileGameHandle.s_MovementInput;
			PlayerInputComponent component = entity.GetComponent<PlayerInputComponent>();
			if (component != null && s_MovementInput != null)
			{
				Vector2 deltaPosition = s_MovementInput.DeltaPosition;
				deltaPosition.Normalize();
				sb.Clear();
				sb.Append($"Touch: {s_MovementInput.ToString()} MovementV:{_mobileGameHandle.GetMoveVector()}\n");
				sb.Append($"InputAxisMove:{component.InputAxisMove} PlayerGetInputAxis:{MovementUtils.PlayerGetInputAxis(world, entity2)} State:{PawnUtil.GetEntityMoveState(entity2)}");
				monoData.txtPlayerState.SetText(sb.ToString());
				sb.Clear();
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoMobileInputDebugPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
