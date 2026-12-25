using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[CreateAssetMenu(menuName = "BattleAsset/BattlePipelineTimeSetting")]
public class BattlePipelineTimeSetting : ScriptableObject
{
	[Header("聚焦人物后等待的时间")]
	public float m_focuPlayerWaitTime;

	[Header("释放技能前UI事件响应时间")]
	public float m_castSkillTime;

	[Header("根据有无相机切入切出 启用Interval时间")]
	public bool m_isEnableCameraInterval = true;

	[Header("技能前的时间")]
	public float m_timeBeforeReleaseSkill;

	[Header("技能后的时间")]
	public float m_timeAfterReleaseSkill;

	[Header("主技能以外的技能的最短时间")]
	public float m_timeOfSubSkillMinType = 1.5f;

	[Header("演义切回场景前等待的时间")]
	public float m_waitTimeBeforeBackScene;

	[Header("演义切回场景前等待的时间(有死亡)")]
	public float m_waitTimeBeforeBackSceneDead;

	[Header("结束前等待的时间")]
	public float m_waitTimeBeforeFinish;

	[Header("获得Buff后等待的时间")]
	public float m_waitTimeAfterAttachBuff = 1f;

	[Header("战后到死亡流程结束的等待时间")]
	public float m_waitTimeSceneDeadOver = 1.2f;

	[Header("战后到死亡特效出现的等待时间")]
	public float m_waitTimeBeforeSceneDeadEffect = 0.8f;

	[Header("战后到死亡角色消失的等待时间")]
	public float m_waitTimeBeforeSceneDeadActorRemove = 1f;

	[Header("闪避SlowMotion的速度")]
	public float m_dodgeSlowMotionSpeed = 0.2f;

	[Header("闪避SlowMotion持续时间")]
	public float m_dodgeSlowMotionTime = 0.3f;

	[Header("眩晕的人被爆气击退的时间")]
	public float m_stunHitterRepelBackTime = 0.5f;

	[Space(10f)]
	[Header("协力宣告[UI]前的间隔时间(单位秒)")]
	public float m_cooperateUIAnnounceInterval;

	[Header("协力宣告[动作]前的间隔时间(单位秒)")]
	public float m_cooperateMotionAnnounceInterval;

	[Header("协力者出现的位置")]
	public Vector3 m_cooperateAttackOccurPosition = Vector3.zero;

	[Header("协防者进入防御时间")]
	public float m_protectInTime = 0.2f;

	[Header("协防者出防御时间")]
	public float m_protectOutTime = 0.2f;

	[Header("被保护者撤退渐隐时间")]
	public float m_protectedBackTime = 0.2f;

	[Header("被保护者归位时间")]
	public float m_protectedForwardTime = 0.2f;

	[Header("连击慢放速度")]
	public float m_attackDoubleSlowMotionSpeed = 0.5f;

	[Header("追击慢放速度")]
	public float m_attackChasingSlowMotionSpeed = 0.5f;

	[Header("击飞默认起始高度")]
	public float m_airOnHitStartHeight = 0.5f;

	[Header("战记特效移动时间")]
	public float m_moveLimitEfxMoveTime = 0.5f;

	[Header("Buff移除护盾效果时间")]
	public float m_buffRemoveSheildTime = 1f;

	private static BattlePipelineTimeSetting _0024IBb;

	private const string _0024jBb = "Assets/GameProject/RuntimeAssets/Setting_ABS/BattlePipelineTimeSetting.asset";

	public static BattlePipelineTimeSetting Instance
	{
		get
		{
			if (_0024IBb == null)
			{
				_0024IBb = ResourceManager.Instance.LoadAssetSync<BattlePipelineTimeSetting>("Assets/GameProject/RuntimeAssets/Setting_ABS/BattlePipelineTimeSetting.asset");
			}
			return _0024IBb;
		}
	}

	protected BattlePipelineTimeSetting()
	{
	}
}
