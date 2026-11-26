using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class PuzzleGuaranteeData : CommonActionDataBase
{
	[Tooltip("与副本蓝图中【解谜保底节点】的Tag一致，用于关联区域与保底实例")]
	public string guaranteeTag = "";

	[Tooltip("启动累计：玩家进入开始Trigger，开始累计卡关数据；结束清除：进入结束Trigger，清除累计并标记已通过；解除暂停：进入解除区域，暂停计时（再进入开始Trigger恢复，不重置）")]
	public EPuzzleGuaranteeControlMode controlMode;

	private bool m_IsDirty;

	protected override void OnSaveAsset()
	{
		m_IsDirty = false;
	}

	protected override bool OnGetEditorDirty()
	{
		return m_IsDirty;
	}
}
