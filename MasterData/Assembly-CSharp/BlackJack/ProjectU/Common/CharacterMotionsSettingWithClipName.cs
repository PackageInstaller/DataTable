using System;
using System.Collections.Generic;
using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class CharacterMotionsSettingWithClipName : ScriptableObject
{
	[Header("最后一次受击后延迟开始追击的时间")]
	public float m_chasingAttackAfterHitTime = 18f;

	[Header("最后一次攻击后延迟开始连击的时间")]
	public float m_doubleAttackAfterHitTime = 1f;

	[Header("角色攻击动作列表")]
	public List<CharacterMotion> m_motions = new List<CharacterMotion>();

	[Header("角色场景受击 动作列表")]
	public List<string> m_onHitActs = new List<string>();

	[Space(20f)]
	[Header("角色[被克制受击] 动作列表")]
	public List<string> m_restrainActs = new List<string>();

	[Header("角色[被克制[攻防转换] 动作列表")]
	public List<string> m_restrainStrikeActs = new List<string>();

	[Header("角色[被克制[攻防转换] 实际位移")]
	public float m_restrainActualDistance;

	[Header("角色不克制受击 动作列表")]
	public List<string> m_defenseActs = new List<string>();

	[Header("角色不克制受击[攻防转换] 动作列表")]
	public List<string> m_defenseStrikeActs = new List<string>();

	[Header("角色不克制受击[攻防转换] 实际位移")]
	public float m_defenseActualDistance;

	[Header("角色闪避 动作列表")]
	public List<string> m_dodgeActs = new List<string>();

	[Header("角色闪避[攻防转换] 动作列表")]
	public List<string> m_dodgeStrikeActs = new List<string>();

	[Header("角色闪避[场景演绎] 动作列表")]
	public List<string> m_dodgeSceneActs = new List<string>();

	[Header("角色闪避[攻防转换] 实际位移")]
	public float m_dodgeActualDistance;

	[Header("角色演绎死亡 动作列表")]
	public List<string> m_combatDeadActs = new List<string>();

	[Header("角色场景死亡 动作列表")]
	public List<string> m_sceneDeadActs = new List<string>();

	[Header("角色场景死亡待机 动作列表")]
	public List<string> m_deadIdleActs = new List<string>();

	[Header("角色演绎死亡 实际位移")]
	public float m_deadActualDistance;

	[Header("角色拖拽受击 动作列表")]
	public List<string> m_dragActs = new List<string>();

	[Header("角色空中受击 动作列表")]
	public List<string> m_airActs = new List<string>();

	[Header("角色空中受击循环 动作列表")]
	public List<string> m_airLoopActs = new List<string>();

	[Header("角色空中受击着地 动作列表")]
	public List<string> m_airDownActs = new List<string>();

	[Header("角色空中受击起身 动作列表")]
	public List<string> m_airGetUpActs = new List<string>();

	[Header("角色空中受击[攻防转换] 动作列表")]
	public List<string> m_airStrikeActs = new List<string>();

	[Header("角色空中受击[攻防转换] 实际位移")]
	public float m_airActualDistance;

	[Header("角色空中受击[攻防转换] 实际高度")]
	public float m_airActualHeight;

	[Header("角色其他动作集合")]
	public List<string> m_animationClips;

	public List<string> m_clipsPathList;

	public static string _0024ctb(string _1)
	{
		return _1.Replace(".asset", "config.asset");
	}

	public CharacterMotionsSetting _0024Ctb()
	{
		CharacterMotionsSetting characterMotionsSetting = ScriptableObject.CreateInstance<CharacterMotionsSetting>();
		characterMotionsSetting.m_chasingAttackAfterHitTime = m_chasingAttackAfterHitTime;
		characterMotionsSetting.m_doubleAttackAfterHitTime = m_doubleAttackAfterHitTime;
		characterMotionsSetting.m_motions = new List<CharacterMotion>();
		foreach (CharacterMotion motion in m_motions)
		{
			characterMotionsSetting.m_motions.Add(motion);
		}
		characterMotionsSetting.m_onHitActs = _0024dtb(m_onHitActs);
		characterMotionsSetting.m_restrainActs = _0024dtb(m_restrainActs);
		characterMotionsSetting.m_restrainStrikeActs = _0024dtb(m_restrainStrikeActs);
		characterMotionsSetting.m_restrainActualDistance = m_restrainActualDistance;
		characterMotionsSetting.m_defenseActs = _0024dtb(m_defenseActs);
		characterMotionsSetting.m_defenseStrikeActs = _0024dtb(m_defenseStrikeActs);
		characterMotionsSetting.m_defenseActualDistance = m_defenseActualDistance;
		characterMotionsSetting.m_dodgeActs = _0024dtb(m_dodgeActs);
		characterMotionsSetting.m_dodgeStrikeActs = _0024dtb(m_dodgeStrikeActs);
		characterMotionsSetting.m_dodgeSceneActs = _0024dtb(m_dodgeSceneActs);
		characterMotionsSetting.m_dodgeActualDistance = m_dodgeActualDistance;
		characterMotionsSetting.m_combatDeadActs = _0024dtb(m_combatDeadActs);
		characterMotionsSetting.m_sceneDeadActs = _0024dtb(m_sceneDeadActs);
		characterMotionsSetting.m_deadIdleActs = _0024dtb(m_deadIdleActs);
		characterMotionsSetting.m_deadActualDistance = m_deadActualDistance;
		characterMotionsSetting.m_dragActs = _0024dtb(m_dragActs);
		characterMotionsSetting.m_airActs = _0024dtb(m_airActs);
		characterMotionsSetting.m_airLoopActs = _0024dtb(m_airLoopActs);
		characterMotionsSetting.m_airDownActs = _0024dtb(m_airDownActs);
		characterMotionsSetting.m_airGetUpActs = _0024dtb(m_airGetUpActs);
		characterMotionsSetting.m_airStrikeActs = _0024dtb(m_airStrikeActs);
		characterMotionsSetting.m_airActualDistance = m_airActualDistance;
		characterMotionsSetting.m_airActualHeight = m_airActualHeight;
		characterMotionsSetting.m_animationClips = new List<AnimationClip>();
		foreach (string animationClip in m_animationClips)
		{
			characterMotionsSetting.m_animationClips.Add(Singleton<AnimClipLoader>.Instance.GetEmptyClip(animationClip));
		}
		characterMotionsSetting.m_clipsPathList = new List<string>();
		foreach (string clipsPath in m_clipsPathList)
		{
			characterMotionsSetting.m_clipsPathList.Add(clipsPath);
		}
		return characterMotionsSetting;
	}

	private List<MotionParams> _0024dtb(List<string> _1)
	{
		List<MotionParams> list = new List<MotionParams>();
		foreach (string item2 in _1)
		{
			MotionParams item = new MotionParams
			{
				m_anmationClip = Singleton<AnimClipLoader>.Instance.GetEmptyClip(item2)
			};
			list.Add(item);
		}
		return list;
	}

	private List<string> _0024Dtb(List<MotionParams> _1)
	{
		List<string> list = new List<string>();
		foreach (MotionParams item in _1)
		{
			list.Add(item.m_anmationClip.name);
		}
		return list;
	}

	public CharacterMotionsSettingWithClipName _0024etb(CharacterMotionsSetting _1)
	{
		m_chasingAttackAfterHitTime = _1.m_chasingAttackAfterHitTime;
		m_doubleAttackAfterHitTime = _1.m_doubleAttackAfterHitTime;
		m_motions = new List<CharacterMotion>();
		foreach (CharacterMotion motion in _1.m_motions)
		{
			m_motions.Add(motion);
		}
		m_onHitActs = _0024Dtb(_1.m_onHitActs);
		m_restrainActs = _0024Dtb(_1.m_restrainActs);
		m_restrainStrikeActs = _0024Dtb(_1.m_restrainStrikeActs);
		m_restrainActualDistance = _1.m_restrainActualDistance;
		m_defenseActs = _0024Dtb(_1.m_defenseActs);
		m_defenseStrikeActs = _0024Dtb(_1.m_defenseStrikeActs);
		m_defenseActualDistance = _1.m_defenseActualDistance;
		m_dodgeActs = _0024Dtb(_1.m_dodgeActs);
		m_dodgeStrikeActs = _0024Dtb(_1.m_dodgeStrikeActs);
		m_dodgeSceneActs = _0024Dtb(_1.m_dodgeSceneActs);
		m_dodgeActualDistance = _1.m_dodgeActualDistance;
		m_combatDeadActs = _0024Dtb(_1.m_combatDeadActs);
		m_sceneDeadActs = _0024Dtb(_1.m_sceneDeadActs);
		m_deadIdleActs = _0024Dtb(_1.m_deadIdleActs);
		m_deadActualDistance = _1.m_deadActualDistance;
		m_dragActs = _0024Dtb(_1.m_dragActs);
		m_airActs = _0024Dtb(_1.m_airActs);
		m_airLoopActs = _0024Dtb(_1.m_airLoopActs);
		m_airDownActs = _0024Dtb(_1.m_airDownActs);
		m_airGetUpActs = _0024Dtb(_1.m_airGetUpActs);
		m_airStrikeActs = _0024Dtb(_1.m_airStrikeActs);
		m_airActualDistance = _1.m_airActualDistance;
		m_airActualHeight = _1.m_airActualHeight;
		m_animationClips = new List<string>();
		foreach (AnimationClip animationClip in _1.m_animationClips)
		{
			m_animationClips.Add(animationClip.name);
		}
		return this;
	}
}
