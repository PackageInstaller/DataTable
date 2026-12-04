using CSnap.Core;
using CustomGamePlay;
using Entitas;
using RootMotion.Dynamics;

namespace CSnap.Client;

public class ClientRagdollSystem : MonoUpdateSystemBase<Game>
{
	public ClientRagdollSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher.AllOfTags(1001);
	}

	protected override void OnCreate()
	{
		PuppetMaster.IsOpenRagDoll = GameExportDefine.CurrentQuality >= QualityForDevice.High;
		PuppetMaster.WallLayer = UnityLayersUtil.GetLayerMask(PhysicsLayerDefine.GetObstacleFlag());
	}

	public override void MonoUpdate(float deltaTime)
	{
	}
}
