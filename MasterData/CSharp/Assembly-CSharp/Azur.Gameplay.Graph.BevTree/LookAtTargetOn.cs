using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Name("LookAtTarget-看目标开启", 0)]
[Description("通过ik组件实现")]
public class LookAtTargetOn : CommonOneBaseAction
{
	[Name("目标是否是主控玩家", 0)]
	public bool isMainCtrl;

	[BlackboardOnly]
	[Name("指定其他目标", 0)]
	public BBParameter<Transform> tarTrans;

	[Name("骨骼节点名", 0)]
	[SerializeField]
	[ExposeField]
	public string boneName = "LeftHeadEyeA01";

	private Transform m_tarTrans;

	private LookAtTargetData m_tarData = new LookAtTargetData();

	private LookAtTargetState m_stateData = new LookAtTargetState();

	protected override bool OnPlay()
	{
		if (entity == null)
		{
			return true;
		}
		entity.entity.Transmit(ETransmitType.GetLookAtIKState, m_stateData);
		if (m_stateData.isLookintAt)
		{
			return true;
		}
		if (isMainCtrl)
		{
			m_tarTrans = EntityManager.ControllingEntity.entity.transform.GetRawTransform();
			if (null != m_tarTrans && !string.IsNullOrEmpty(boneName))
			{
				m_tarTrans = m_tarTrans.FindInChildrenTransform(boneName, includeHidden: true);
			}
		}
		else if (tarTrans != null)
		{
			m_tarTrans = tarTrans.GetValue();
		}
		m_tarData.lookAtType = LookAtTargetData.LookAtType.LookTrans;
		m_tarData.tarTrans = m_tarTrans;
		entity.entity.Transmit(ETransmitType.EnableLookAtIK, m_tarData);
		return true;
	}
}
