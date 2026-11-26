using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.UI.BlackMask;
using UnityEngine;

namespace Lens.Gameplay.Modules.Story.NpcDialog;

public class NpcDialogSceneProcess : NpcDialogProcess
{
	private NpcDialogController m_Controller;

	protected override void OnApply(NpcDialogController controller)
	{
		m_Controller = controller;
		if (NeedSetPlayerPosAndRot())
		{
			IsApplyComplete = false;
			StartFadeInPageMask();
		}
		else
		{
			IsApplyComplete = true;
		}
	}

	private void StartFadeInPageMask()
	{
		if (UIManager.IsPageShowed("pageMask"))
		{
			SetPlayerPosAndRot();
			return;
		}
		float floatVal = TDGameTable.GetData("NPC_DIALOG_BLACKMASK_FADE_TIME").floatVal;
		BlackMaskRequest request = BlackMaskHelper.CreateNpcDialog(floatVal, floatVal, floatVal, isCompleteClose: true, isNewStory: false, isDDialog: true, isChangeColor: false, isPageMaskElapse: true, m_Controller.isContinuous, (bool success) =>
		{
			OnPageMaskFadeInCallback((!success) ? (-1) : 0);
		}, (bool success) =>
		{
			OnPageMaskCloseCallback((!success) ? (-1) : 0);
		});
		BlackMaskManager.Instance.Play(request);
	}

	private void StartFadeOutPageMask()
	{
		BlackMaskManager.Instance.Close(EBlackMaskSource.NpcDialogScene, "NpcDialog FadeOut");
	}

	private void OnPageMaskFadeInCallback(int reason)
	{
		SetPlayerPosAndRot();
	}

	private void OnPageMaskCloseCallback(int reason)
	{
		IsApplyComplete = true;
	}

	private bool NeedSetPlayerPosAndRot()
	{
		NpcDialogItemData firstItem = m_Controller.data.GetFirstItem();
		if (firstItem.playerPosition != null && firstItem.playerRotation != null && firstItem.playerPosition.Count >= 3)
		{
			return firstItem.playerRotation.Count >= 3;
		}
		return false;
	}

	private void SetPlayerPosAndRot()
	{
		if (NeedSetPlayerPosAndRot())
		{
			NpcDialogItemData firstItem = m_Controller.data.GetFirstItem();
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			Vector3 position = controllingEntity.entity.transform.position;
			Vector3 vector = firstItem.playerPosition.ToVec3();
			Quaternion qua = Quaternion.Euler(firstItem.playerRotation.ToVec3());
			controllingEntity.entity.transform.SetPositionAndRotation(vector, qua);
			NewCameraTacticsBase tactics = CameraManager.GetTactics();
			if (tactics?.cineMachineCamera != null)
			{
				Transform transform = tactics.cineMachineCamera.transform;
				tactics.cineMachineCamera.ForceCameraPosition(transform.position + vector - position, transform.rotation);
				tactics.pov.m_HorizontalAxis.Value = -110f;
			}
		}
	}

	protected override void OnApplyUpdate(NpcDialogController controller, float deltaTime)
	{
	}

	protected override void OnRevert(NpcDialogController controller)
	{
		IsRevertComplete = true;
	}
}
