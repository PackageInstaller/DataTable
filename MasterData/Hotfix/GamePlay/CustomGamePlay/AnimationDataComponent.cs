using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AnimationDataComponent : BaseComponent
{
	[DontSerialize]
	private AnimationDataComponent_velocity_OnRepNotify _OnRep_velocity;

	public bool openRagDoll;

	public bool isVisible = true;

	public IVisibleProxy.VisibleState mVisibleState;

	public EAnimURO mEAnimURO;

	public int distanceLOD;

	public float CoverageRatio;

	public float lastUpdateTime;

	public float timeSinceLastUpdate;

	public float timeSinceLastUpdateJob;

	public DeathAnimInfo CurDeathAnimInfo;

	public float3 currentAdditiveRotation;

	public AnimationDataComponent_velocity_OnRepNotify OnRep_velocity
	{
		get
		{
			if (_OnRep_velocity == null)
			{
				_OnRep_velocity = new AnimationDataComponent_velocity_OnRepNotify();
			}
			return _OnRep_velocity;
		}
	}

	public bool Has_OnRep_velocity => _OnRep_velocity != null;

	protected override void OnPartialReset()
	{
		_OnRep_velocity?.Reset();
	}

	public override void OnReset()
	{
		mVisibleState = IVisibleProxy.VisibleState.UnKnow;
		mEAnimURO = EAnimURO.LOD6_UNKNOWN;
		lastUpdateTime = 0f;
		openRagDoll = false;
		isVisible = true;
		distanceLOD = 0;
		timeSinceLastUpdate = 0f;
		timeSinceLastUpdateJob = 0f;
		CurDeathAnimInfo.Reset();
		currentAdditiveRotation = float3.zero;
	}
}
