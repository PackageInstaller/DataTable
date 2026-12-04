using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class BattleCommandView_PermitCast : BaseBattleCommandView<BattleCommand_PermitCast>
{
	protected override EBattleUpdateType commandType => EBattleUpdateType.PermitCast;

	private int skillID => command.skillID;

	protected override async UniTask OnPlayUpdate(UnitView unit)
	{
		if (unit == null)
		{
			return;
		}
		ctrl.orderCtrl.ShowInput(isShow: false);
		await base.OnPlayUpdate(unit);
		SkillViewComponent rSkillViewComp = unit.GetComponent<SkillViewComponent>(ETComponentType.SkillViewComponent);
		if (skillID == 0)
		{
			rSkillViewComp.ResetSkillCastList();
		}
		else
		{
			int num = TableCenter.skill.Get(skillID).SkillSlot - 1;
			for (int i = 0; i < rSkillViewComp.slotSkills.Length; i++)
			{
				rSkillViewComp.slotSkills[i] = ((i == num) ? rSkillViewComp.skillMap.get_Item(skillID) : null);
			}
		}
		UnitViewComponent rViewComp = unit.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
		await rViewComp.InControl();
		cancel.Token.ThrowIfCancellationRequested();
		List<UnitView> previewUnits = ctrl.data.units;
		try
		{
			foreach (UnitView item in previewUnits)
			{
				item.GetComponent<LockPreviewComponent>(ETComponentType.LockPreviewComponent)?.Open();
			}
			BattleRenderQueueController rQueueCtrl = ctrl.queueCtrl;
			ctrl.orderCtrl.RefreshSkill(rSkillViewComp);
			ctrl.cameraCtrl.CameraOnSelectCharacter(rViewComp);
			cancel.Token.ThrowIfCancellationRequested();
			ctrl.orderCtrl.ShowInput(isShow: true);
			IBaseBattleCommandView rCmd;
			while (!rQueueCtrl.TryPeek(out rCmd))
			{
				await UniTask.Yield();
				cancel.Token.ThrowIfCancellationRequested();
			}
		}
		finally
		{
			foreach (UnitView item2 in previewUnits)
			{
				item2.GetComponent<LockPreviewComponent>(ETComponentType.LockPreviewComponent)?.Close();
			}
		}
		rViewComp.OutControl();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
