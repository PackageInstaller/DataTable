using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("奇波战场外生态密度设置")]
[Name("场外生态密度调节", 0)]
public class KiboDuelDensitySetter : ActionTask
{
	[Name("场景密度因子", 0)]
	public BBParameter<float> sceneFactor = 0f;

	private EntityHandle fieldEntity;

	private int originalAOIVisibleRange;

	private int originalAOIEnemyInvisibleDist;

	protected override string info => $"设置奇波对战场外生态密度，当前AOI可视距离：{originalAOIVisibleRange};当前怪物不可见距离：{originalAOIEnemyInvisibleDist}";

	protected override void OnExecute()
	{
		fieldEntity = entity;
		KiBoFieldEntity kiBoFieldEntity = fieldEntity.GetEntity<KiBoFieldEntity>();
		originalAOIVisibleRange = AzurWorld.AOI.RangeGetter.GetAOIVisibleRange();
		originalAOIEnemyInvisibleDist = AzurWorld.AOI.RangeGetter.GetEnemyInvisibleDist();
		kiBoFieldEntity.data.AOIVisibleRange = originalAOIVisibleRange;
		kiBoFieldEntity.data.AOIEnemyInvisibleDist = originalAOIEnemyInvisibleDist;
		AzurWorld.AOI.SetDefaultVisibleRange((int)(sceneFactor.value * (float)originalAOIVisibleRange));
		if (sceneFactor.value < 1f)
		{
			AzurWorld.AOI.SetAllDisable(disable: true, EAOIDisableType.ExceptIgnore, EAOIDisableReason.KiboDuel);
		}
		AzurWorld.RVOMgr.StopRVOSimulator();
		EndAction();
	}
}
