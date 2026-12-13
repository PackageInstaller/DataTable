using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[CreateAssetMenu(menuName = "BattleAsset/CreateCharacterMotionsSetting")]
public class CharacterMotionsSetting : ScriptableObject
{
	public static bool m_lowMemory;

	public static bool m_clearDeadActor;

	[Header("最后一次受击后延迟开始追击的时间")]
	public float m_chasingAttackAfterHitTime = 18f;

	[Header("最后一次攻击后延迟开始连击的时间")]
	public float m_doubleAttackAfterHitTime = 1f;

	[Header("角色攻击动作列表")]
	public List<CharacterMotion> m_motions = new List<CharacterMotion>();

	[Header("角色场景受击 动作列表")]
	public List<MotionParams> m_onHitActs = new List<MotionParams>();

	[Space(20f)]
	[Header("角色[被克制受击] 动作列表")]
	public List<MotionParams> m_restrainActs = new List<MotionParams>();

	[Header("角色[被克制[攻防转换] 动作列表")]
	public List<MotionParams> m_restrainStrikeActs = new List<MotionParams>();

	[Header("角色[被克制[攻防转换] 实际位移")]
	public float m_restrainActualDistance;

	[Header("角色不克制受击 动作列表")]
	public List<MotionParams> m_defenseActs = new List<MotionParams>();

	[Header("角色不克制受击[攻防转换] 动作列表")]
	public List<MotionParams> m_defenseStrikeActs = new List<MotionParams>();

	[Header("角色不克制受击[攻防转换] 实际位移")]
	public float m_defenseActualDistance;

	[Header("角色闪避 动作列表")]
	public List<MotionParams> m_dodgeActs = new List<MotionParams>();

	[Header("角色闪避[攻防转换] 动作列表")]
	public List<MotionParams> m_dodgeStrikeActs = new List<MotionParams>();

	[Header("角色闪避[场景演绎] 动作列表")]
	public List<MotionParams> m_dodgeSceneActs = new List<MotionParams>();

	[Header("角色闪避[攻防转换] 实际位移")]
	public float m_dodgeActualDistance;

	[Header("角色演绎死亡 动作列表")]
	public List<MotionParams> m_combatDeadActs = new List<MotionParams>();

	[Header("角色场景死亡 动作列表")]
	public List<MotionParams> m_sceneDeadActs = new List<MotionParams>();

	[Header("角色场景死亡待机 动作列表")]
	public List<MotionParams> m_deadIdleActs = new List<MotionParams>();

	[Header("角色演绎死亡 实际位移")]
	public float m_deadActualDistance;

	[Header("角色拖拽受击 动作列表")]
	public List<MotionParams> m_dragActs = new List<MotionParams>();

	[Header("角色空中受击 动作列表")]
	public List<MotionParams> m_airActs = new List<MotionParams>();

	[Header("角色空中受击循环 动作列表")]
	public List<MotionParams> m_airLoopActs = new List<MotionParams>();

	[Header("角色空中受击着地 动作列表")]
	public List<MotionParams> m_airDownActs = new List<MotionParams>();

	[Header("角色空中受击起身 动作列表")]
	public List<MotionParams> m_airGetUpActs = new List<MotionParams>();

	[Header("角色空中受击[攻防转换] 动作列表")]
	public List<MotionParams> m_airStrikeActs = new List<MotionParams>();

	[Header("角色空中受击[攻防转换] 实际位移")]
	public float m_airActualDistance;

	[Header("角色空中受击[攻防转换] 实际高度")]
	public float m_airActualHeight;

	[Header("角色其他动作集合")]
	public List<AnimationClip> m_animationClips;

	public List<string> m_clipsPathList;

	public static bool LowMemory => m_lowMemory;

	public CharacterMotionsSetting _0024Atb(CharacterMotionsSetting _1 = null)
	{
		if (_1 == null)
		{
			_1 = ScriptableObject.CreateInstance<CharacterMotionsSetting>();
		}
		_1.m_chasingAttackAfterHitTime = m_chasingAttackAfterHitTime;
		_1.m_doubleAttackAfterHitTime = m_doubleAttackAfterHitTime;
		_1.m_motions = new List<CharacterMotion>();
		foreach (CharacterMotion motion in m_motions)
		{
			_1.m_motions.Add(motion);
		}
		_1.m_onHitActs = _0024btb(m_onHitActs);
		_1.m_restrainActs = _0024btb(m_restrainActs);
		_1.m_restrainStrikeActs = _0024btb(m_restrainStrikeActs);
		_1.m_restrainActualDistance = m_restrainActualDistance;
		_1.m_defenseActs = _0024btb(m_defenseActs);
		_1.m_defenseStrikeActs = _0024btb(m_defenseStrikeActs);
		_1.m_defenseActualDistance = m_defenseActualDistance;
		_1.m_dodgeActs = _0024btb(m_dodgeActs);
		_1.m_dodgeStrikeActs = _0024btb(m_dodgeStrikeActs);
		_1.m_dodgeSceneActs = _0024btb(m_dodgeSceneActs);
		_1.m_dodgeActualDistance = m_dodgeActualDistance;
		_1.m_combatDeadActs = _0024btb(m_combatDeadActs);
		_1.m_sceneDeadActs = _0024btb(m_sceneDeadActs);
		_1.m_deadIdleActs = _0024btb(m_deadIdleActs);
		_1.m_deadActualDistance = m_deadActualDistance;
		_1.m_dragActs = _0024btb(m_dragActs);
		_1.m_airActs = _0024btb(m_airActs);
		_1.m_airLoopActs = _0024btb(m_airLoopActs);
		_1.m_airDownActs = _0024btb(m_airDownActs);
		_1.m_airGetUpActs = _0024btb(m_airGetUpActs);
		_1.m_airStrikeActs = _0024btb(m_airStrikeActs);
		_1.m_airActualDistance = m_airActualDistance;
		_1.m_airActualHeight = m_airActualHeight;
		_1.m_animationClips = new List<AnimationClip>();
		foreach (AnimationClip animationClip in m_animationClips)
		{
			AnimationClip item = new AnimationClip
			{
				name = animationClip.name
			};
			_1.m_animationClips.Add(item);
		}
		return _1;
	}

	private List<MotionParams> _0024btb(List<MotionParams> _1)
	{
		List<MotionParams> list = new List<MotionParams>();
		foreach (MotionParams item in _1)
		{
			AnimationClip anmationClip = new AnimationClip
			{
				name = item.m_anmationClip.name
			};
			list.Add(new MotionParams
			{
				m_anmationClip = anmationClip
			});
		}
		return list;
	}
}
