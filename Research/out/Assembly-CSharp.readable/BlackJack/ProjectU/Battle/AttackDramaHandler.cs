using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Drama;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicBase.Battle.Process;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

public class AttackDramaHandler
{
	private readonly List<long> m_masterSummonLinkEffectIds = new List<long>();

	private List<ActionProcessOnHit> m_hitProcessList = new List<ActionProcessOnHit>();

	private List<ActionProcessHeal> m_healProcessList = new List<ActionProcessHeal>();

	private List<ActionProcess> m_otherProcessList = new List<ActionProcess>();

	private List<ActionProcessPassiveMove> m_moveProcessList = new List<ActionProcessPassiveMove>();

	private List<DramaOnHit> m_damageDramaList = new List<DramaOnHit>();

	private List<DramaOnHit> m_dodgeDramaList = new List<DramaOnHit>();

	private List<DramaSpawnProjectile> m_dramaSpawnProjectileDamageList = new List<DramaSpawnProjectile>();

	private List<DramaSpawnProjectile> m_dramaSpawnProjectileHealList = new List<DramaSpawnProjectile>();

	private List<DramaSpawnProjectile> m_dramaSpawnProjectileOtherList = new List<DramaSpawnProjectile>();

	private List<DramaTeleport> m_dramaTeleportList = new List<DramaTeleport>();

	private List<DramaOnHit> m_healDramaList = new List<DramaOnHit>();

	private List<DramaOnHit> m_otherDramaList = new List<DramaOnHit>();

	private List<DramaPlayEfx> m_dramaPlayEfxList = new List<DramaPlayEfx>();

	private List<DramaPassiveMove> m_dramaPassiveMoveList = new List<DramaPassiveMove>();

	private List<HitBehaviourInfo> m_hitBehaviourInfoList = new List<HitBehaviourInfo>();

	private AttackBaseProcessAdapter m_attackAdapter;

	private ActionProcessAttackBase m_attackProcess;

	private ActionProcessAttackBase m_nextAttackProcess;

	private SkillProcessAdapter m_skillAdapter;

	private SkillProcessAdapter m_skillAdapterForTarget;

	private ConfigDataSkillInfo m_skillInfo;

	private ConfigDataDramaBehavior m_dramaBehavior;

	private DramaSequenceAnimationWrap m_dramaWrap;

	private SceneActorBase m_attacker;

	private SceneActorBase m_leader;

	private bool m_isScenePerformance;

	private List<ActionProcess> m_handledProcessList = new List<ActionProcess>();

	private List<DramaPlayEfx> m_extraAddedDramaPlayEfxList = new List<DramaPlayEfx>();

	private List<int> m_targetActorIdList = new List<int>();

	private Dictionary<int, int> m_hitCursorMap = new Dictionary<int, int>();

	private Dictionary<int, int> m_hitCountMap = new Dictionary<int, int>();

	private bool m_needHandlePositiveMove;

	private bool m_isDramaTimelinePrepared;

	private DramaTimeline m_dramaTimeline;

	private ParallelProcessClip m_dramaEndClip;

	private BattleResourceCollectContext m_resourceCollectContext;

	private BattleResourcePlan m_resourceCollectPlan;

	public List<ActionProcess> handledProcessList => m_handledProcessList;

	public void Init(AttackBaseProcessAdapter p1)
	{
		m_attackAdapter = p1;
		m_attackProcess = p1.attackProcess;
		m_nextAttackProcess = p1.nextAttackProcess;
		m_skillInfo = p1.skillInfo;
		m_dramaWrap = p1.dramaWrap;
		m_dramaBehavior = p1.dramaBehavior;
		m_attacker = p1.attacker;
		m_isScenePerformance = p1.isScenePerformance;
		m_skillAdapter = p1.skillAdapter;
		m_skillAdapterForTarget = p1.skillAdapterForTarget;
		AnalyzeProcessList(p1.processList);
	}

	public void Clear()
	{
		ClearMasterSummonLinkEffects();
		m_hitCursorMap.Clear();
		m_hitCountMap.Clear();
		m_extraAddedDramaPlayEfxList.Clear();
		m_hitProcessList.Clear();
		m_healProcessList.Clear();
		m_otherProcessList.Clear();
		m_moveProcessList.Clear();
		m_damageDramaList.Clear();
		m_dodgeDramaList.Clear();
		m_healDramaList.Clear();
		m_otherDramaList.Clear();
		m_dramaPassiveMoveList.Clear();
		m_dramaSpawnProjectileDamageList.Clear();
		m_dramaSpawnProjectileHealList.Clear();
		m_dramaSpawnProjectileOtherList.Clear();
		m_dramaTeleportList.Clear();
		m_dramaPlayEfxList.Clear();
		m_attackAdapter = null;
		m_attackProcess = null;
		m_nextAttackProcess = null;
		m_skillAdapter = null;
		m_skillAdapterForTarget = null;
		m_skillInfo = null;
		m_dramaWrap = null;
		m_dramaBehavior = null;
		m_attacker = null;
		m_leader = null;
		m_needHandlePositiveMove = false;
		m_isDramaTimelinePrepared = false;
		m_dramaTimeline = null;
		m_dramaEndClip = null;
		m_resourceCollectContext = null;
		m_resourceCollectPlan = null;
		m_handledProcessList.Clear();
		m_targetActorIdList.Clear();
	}

	public void SetLeader(SceneActorBase p1)
	{
		m_leader = p1;
	}

	public ProcessClip GetDramaTimelineProcessClip(out ProcessClip p1)
	{
		PrepareDramaTimeline();
		p1 = m_dramaEndClip;
		if (m_dramaTimeline != null)
		{
			return WaitDramaTimelineProcessClip.Create(m_dramaTimeline, m_attackAdapter.needWaitMainDramaTimelineEnd);
		}
		Debug.LogErrorFormat("<color=red>Important: </color>{0} not exist suit behaviour!, SkillID: {1}", m_attackProcess.Type, m_skillInfo.ID);
		return null;
	}

	public void CollectBattleResources(BattleResourceCollectContext p1, BattleResourcePlan p2)
	{
		if (p1 != null && p2 != null && m_dramaBehavior != null && !(m_dramaWrap == null))
		{
			PrepareDramaTimeline();
			if (m_dramaTimeline != null)
			{
				m_resourceCollectContext = p1;
				m_resourceCollectPlan = p2;
				m_dramaTimeline.Through(OnCollectBattleResources);
				m_resourceCollectContext = null;
				m_resourceCollectPlan = null;
			}
		}
	}

	private void PrepareDramaTimeline()
	{
		if (!m_isDramaTimelinePrepared)
		{
			m_isDramaTimelinePrepared = true;
			CollectHitBehaviour();
			CollectTargetActorIds();
			m_dramaEndClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
			if (!(m_dramaWrap == null))
			{
				m_dramaTimeline = m_dramaWrap.Register(m_attacker);
				AddExtraDrama(m_dramaTimeline);
				m_dramaTimeline.Through(OnDramaTimelineThrough);
				m_dramaEndClip.Add(HandleDramaOnHitList());
				m_dramaEndClip.Add(HandleDramaHealList());
				m_dramaEndClip.Add(HandleDramaOtherList());
				m_dramaEndClip.Add(HandleDramaPassiveMoveList());
				HandleDramaPlayEfx();
				AddHanledProcess(m_attackProcess);
			}
		}
	}

	private void OnCollectBattleResources(DramaBase p1)
	{
		if (p1 is IBattleResourceProvider battleResourceProvider)
		{
			battleResourceProvider.CollectBattleResources(m_resourceCollectContext, m_resourceCollectPlan);
		}
	}

	private void AnalyzeProcessList(List<ActionProcess> p1)
	{
		foreach (ActionProcess item in p1)
		{
			if (item.Type == ProcessType.ProcessType_OnHit)
			{
				m_hitProcessList.Add((ActionProcessOnHit)item);
			}
			else if (item.Type == ProcessType.ProcessType_Heal)
			{
				m_healProcessList.Add((ActionProcessHeal)item);
			}
			else if (item.Type == ProcessType.ProcessType_PassiveMove)
			{
				m_moveProcessList.Add((ActionProcessPassiveMove)item);
			}
			else if (BattleHelper._0024yvb(item.Type))
			{
				m_otherProcessList.Add(item);
			}
		}
	}

	public void OnDramaTimelineThrough(DramaBase p1)
	{
		if (!(p1 is DramaOnHit dramaOnHit))
		{
			if (!(p1 is DramaSpawnProjectile p2))
			{
				if (!(p1 is DramaPlayEfx item))
				{
					if (!(p1 is DramaPassiveMove item2))
					{
						if (!(p1 is DramaPlayMorphAnimation p3))
						{
							if (!(p1 is DramaSkillPullScreen p4))
							{
								if (!(p1 is DramaPlayAnimation p5))
								{
									if (!(p1 is DramaPlayUnityTimeline p6))
									{
										if (!(p1 is DramaCallFunction p7))
										{
											if (!(p1 is DramaCameraShake p8))
											{
												if (!(p1 is DramaChangeActorState p9))
												{
													if (!(p1 is DramaCameraFocusGrid p10))
													{
														if (!(p1 is DramaMoveTimelineObjPos p11))
														{
															if (!(p1 is DramaLookAtNearActor p12))
															{
																if (!(p1 is DramaLookAtTarget p13))
																{
																	if (!(p1 is DramaPlayPhantom p14))
																	{
																		if (!(p1 is DramaTeleport item3))
																		{
																			if (!(p1 is DramaActorAttachBase p15))
																			{
																				if (p1 is DramaHideGameObject p16)
																				{
																					HandleDramaHideGameObject(p16);
																				}
																			}
																			else
																			{
																				HandleDramaActorAttachBase(p15);
																			}
																		}
																		else
																		{
																			m_dramaTeleportList.Add(item3);
																		}
																	}
																	else
																	{
																		HandleDramaPlayPhantom(p14);
																	}
																}
																else
																{
																	HandleDramaLookAtTarget(p13);
																}
															}
															else
															{
																HandleDramaLookAtNearActor(p12);
															}
														}
														else
														{
															HandleDramaMoveTimelineObjPos(p11);
														}
													}
													else
													{
														HandleDramaCameraFocusGrid(p10);
													}
												}
												else
												{
													HandleDramaChangeActorState(p9);
												}
											}
											else
											{
												HandleDramaCameraShake(p8);
											}
										}
										else
										{
											HandleDramaCallFunction(p7);
										}
									}
									else
									{
										HandleDramaPlayUnityTimeline(p6);
									}
								}
								else
								{
									HandleDramaPlayAnimation(p5);
								}
							}
							else
							{
								HandleDramaSkillPullScreen(p4);
							}
						}
						else
						{
							HandleDramaPlayMorphAnimation(p3);
						}
					}
					else
					{
						m_dramaPassiveMoveList.Add(item2);
					}
				}
				else
				{
					m_dramaPlayEfxList.Add(item);
				}
			}
			else
			{
				HandleDramaSpawnProjectile(p2);
			}
		}
		else
		{
			if (dramaOnHit.isDamage)
			{
				m_damageDramaList.Add(dramaOnHit);
			}
			if (dramaOnHit.isDodge)
			{
				m_dodgeDramaList.Add(dramaOnHit);
			}
			if (dramaOnHit.isHeal)
			{
				m_healDramaList.Add(dramaOnHit);
			}
			if (dramaOnHit.isOther)
			{
				m_otherDramaList.Add(dramaOnHit);
			}
		}
	}

	private ProcessClip HandleDramaHitOtherList()
	{
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		foreach (DramaOnHit otherDrama in m_otherDramaList)
		{
			if (otherDrama != null && otherDrama.isOther)
			{
				parallelProcessClip.Add(SetDramaStartCallBack(otherDrama));
			}
		}
		return parallelProcessClip;
	}

	private ProcessClip HandleDramaOnHitList()
	{
		List<DramaBase> list = new List<DramaBase>();
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		List<int> list2 = new List<int>();
		foreach (ActionProcessOnHit hitProcess in m_hitProcessList)
		{
			DamageInfo damageInfo = hitProcess.m_damageInfo;
			bool p = (damageInfo.m_damageFlag & 1) > 0;
			bool flag = (damageInfo.m_damageFlag & 2) > 0;
			list.Clear();
			if (flag)
			{
				AddRangeToDramaList(m_dodgeDramaList, list);
				AddRangeToDramaList(m_dramaSpawnProjectileDamageList, list);
			}
			else
			{
				AddRangeToDramaList(m_damageDramaList, list);
				AddRangeToDramaList(m_dramaSpawnProjectileDamageList, list);
			}
			if (m_healDramaList.Count + list.Count == m_hitBehaviourInfoList.Count)
			{
				AddRangeToDramaList(m_healDramaList, list);
			}
			if (flag && m_isScenePerformance && list.IsNullOrEmpty())
			{
				AddRangeToDramaList(m_damageDramaList, list);
			}
			SeperateDamageList(damageInfo, list.Count);
			list.Sort(DramaBase.SortByStartFrame);
			for (int i = 0; i < list.Count; i++)
			{
				DramaBase dramaBase = list.get_Item(i);
				if (dramaBase is DramaOnHit)
				{
					DramaOnHit dramaOnHit = dramaBase as DramaOnHit;
					int num = hitProcess.m_owner._0024wgC();
					HandleDramaOnHitDamage(dramaOnHit, hitProcess, i, list.Count, flag, p);
					parallelProcessClip.Add(SetDramaStartCallBack(dramaOnHit, num));
					AddHanledProcess(hitProcess);
					if (dramaOnHit.isDamage)
					{
						list2.Add(num);
					}
				}
				else if (dramaBase is DramaSpawnProjectile)
				{
					DramaSpawnProjectile dramaSpawnProjectile = dramaBase as DramaSpawnProjectile;
					DramaOnHit dramaOnHit2 = (DramaOnHit)DramaBase.CreateDrama(DramaBase.E_DramaType.E_OnHit);
					int p2 = hitProcess.m_owner._0024wgC();
					dramaOnHit2.m_disableAnim = dramaSpawnProjectile.m_disableAnim;
					dramaOnHit2.m_disableDamage = dramaSpawnProjectile.m_disableDamage;
					dramaOnHit2.m_disableDamageZero = dramaSpawnProjectile.m_disableDamageZero;
					dramaOnHit2.m_disableDamageZeroFriend = dramaSpawnProjectile.m_disableDamageZeroFriend;
					dramaOnHit2.m_disableEffect = hitProcess.m_skipOnHit;
					HandleDramaOnHitDamage(dramaOnHit2, hitProcess, i, list.Count, flag, p);
					parallelProcessClip.Add(SetDramaStartCallBack(dramaOnHit2, p2));
					AddHanledProcess(hitProcess);
					dramaSpawnProjectile.SetData(m_attacker.transform, p2, m_dramaBehavior.FlyObjetId.GetValueSafelyByLast(i, 0), dramaOnHit2, hitProcess.m_bufDir);
					if (m_attackAdapter.attackProcess != null && Grid2D._0024HFb(m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill, Grid2D.Null))
					{
						dramaSpawnProjectile.m_centerGridForSeveralAoeSkill = m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill;
					}
					list2.Add(hitProcess.m_owner._0024wgC());
				}
			}
		}
		for (int j = 0; j < list2.Count; j++)
		{
			int key = list2.get_Item(j);
			m_hitCountMap.TryGetValue(key, out var value);
			value++;
			m_hitCountMap.set_Item(key, value);
		}
		return parallelProcessClip;
	}

	private ProcessClip HandleDramaHealList()
	{
		List<DramaBase> list = new List<DramaBase>();
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		foreach (ActionProcessHeal healProcess in m_healProcessList)
		{
			list.Clear();
			AddRangeToDramaList(m_healDramaList, list);
			AddRangeToDramaList(m_dramaSpawnProjectileHealList, list);
			list.Sort(DramaBase.SortByStartFrame);
			for (int i = 0; i < list.Count; i++)
			{
				DramaBase dramaBase = list.get_Item(i);
				if (dramaBase is DramaOnHit)
				{
					DramaOnHit dramaOnHit = dramaBase as DramaOnHit;
					HandleDramaOnHitHeal(dramaOnHit, healProcess, i, list.Count);
					parallelProcessClip.Add(SetDramaStartCallBack(dramaOnHit));
					AddHanledProcess(healProcess);
				}
				else if (dramaBase is DramaSpawnProjectile)
				{
					DramaSpawnProjectile obj = dramaBase as DramaSpawnProjectile;
					int p = healProcess.m_owner._0024wgC();
					DramaOnHit dramaOnHit2 = (DramaOnHit)DramaBase.CreateDrama(DramaBase.E_DramaType.E_OnHit);
					HandleDramaOnHitHeal(dramaOnHit2, healProcess, i, list.Count);
					parallelProcessClip.Add(SetDramaStartCallBack(dramaOnHit2));
					AddHanledProcess(healProcess);
					obj.SetData(m_attacker.transform, p, m_dramaBehavior.FlyObjetId.GetValueSafelyByLast(i, 0), dramaOnHit2);
				}
			}
		}
		return parallelProcessClip;
	}

	private ProcessClip HandleDramaOtherList()
	{
		for (int i = 0; i < m_dramaTeleportList.Count; i++)
		{
			DramaTeleport dramaTeleport = m_dramaTeleportList.get_Item(i);
			if (TransferActionProcessFromOther(ProcessType.ProcessType_Teleport) is ActionProcessTeleport actionProcessTeleport)
			{
				dramaTeleport.isMute = false;
				dramaTeleport.targetPos = actionProcessTeleport.m_destLocation;
				dramaTeleport.actorId = m_attacker.ActorId;
				AddHanledProcess(actionProcessTeleport);
			}
			else
			{
				dramaTeleport.isMute = true;
			}
		}
		List<DramaBase> list = new List<DramaBase>();
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		foreach (ActionProcess otherProcess in m_otherProcessList)
		{
			list.Clear();
			AddRangeToDramaList(m_otherDramaList, list);
			AddRangeToDramaList(m_dramaSpawnProjectileOtherList, list);
			list.Sort(DramaBase.SortByStartFrame);
			for (int j = 0; j < list.Count; j++)
			{
				DramaBase dramaBase = list.get_Item(j);
				if (dramaBase is DramaOnHit)
				{
					DramaOnHit dramaOnHit = dramaBase as DramaOnHit;
					HandleDramaOnHitOther(dramaOnHit, otherProcess, j);
					parallelProcessClip.Add(SetDramaStartCallBack(dramaOnHit));
					AddHanledProcess(otherProcess);
				}
				else if (dramaBase is DramaSpawnProjectile)
				{
					DramaSpawnProjectile obj = dramaBase as DramaSpawnProjectile;
					DramaOnHit dramaOnHit2 = (DramaOnHit)DramaBase.CreateDrama(DramaBase.E_DramaType.E_OnHit);
					HandleDramaOnHitOther(dramaOnHit2, otherProcess, j);
					parallelProcessClip.Add(SetDramaStartCallBack(dramaOnHit2));
					AddHanledProcess(otherProcess);
					obj.SetData(p2: otherProcess.m_owner._0024wgC(), p1: m_attacker.transform, p3: m_dramaBehavior.FlyObjetId.GetValueSafelyByLast(j, 0), p4: dramaOnHit2);
				}
			}
		}
		if (m_otherProcessList.Count == 0)
		{
			parallelProcessClip.Add(HandleDramaHitOtherList());
		}
		return parallelProcessClip;
	}

	private ProcessClip HandleDramaPassiveMoveList()
	{
		ParallelProcessClip parallelProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ParallelProcessClip>();
		foreach (ActionProcessPassiveMove moveProcess in m_moveProcessList)
		{
			if (m_needHandlePositiveMove && m_attackAdapter.skillAdapter != null && m_attackAdapter.skillAdapter.skillHead.m_targetActorIdsPositiveMove.Contains(moveProcess.m_owner._0024wgC()))
			{
				AddHanledProcess(moveProcess);
				continue;
			}
			for (int i = 0; i < m_dramaPassiveMoveList.Count; i++)
			{
				DramaPassiveMove dramaPassiveMove = m_dramaPassiveMoveList.get_Item(i);
				HandleDramaPassiveMove(dramaPassiveMove, moveProcess);
				parallelProcessClip.Add(SetDramaEndCallBack(dramaPassiveMove));
				AddHanledProcess(moveProcess);
			}
		}
		return parallelProcessClip;
	}

	private void HandleDramaOnHitDamage(DramaOnHit p1, ActionProcessOnHit p2, int p3, int p4, bool p5, bool p6)
	{
		int num = p2.m_owner._0024wgC();
		HitBehaviourInfo valueSafely = m_hitBehaviourInfoList.GetValueSafely(p3, HitBehaviourInfo.defaultValue);
		HitBehaviourInfo valueSafely2 = m_hitBehaviourInfoList.GetValueSafely(p3 - 1, HitBehaviourInfo.defaultValue);
		OnHitCombatHandler onHitCombatHandler = null;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
		if (sceneActor != null)
		{
			_ = sceneActor.BattleActorInfo.CharacterInfo.ActorSign;
		}
		int num2 = p2.m_damageInfo.m_signRestraint;
		if (p2.m_damageInfo.m_damgeType == DamageInfo.DamageType.Absolute)
		{
			num2 = 0;
		}
		if (p5)
		{
			BloodChangeWrap bloodChangeWrap = GetBloodChangeWrap(num, 0, 0, 0, 0, p3, p4, num2, p9: false, p10: true, p11: true, p12: false, valueSafely.extraHpBarCurIndex);
			OnHitDodgeHandler obj = p1.CreateInstance(DramaOnHitType.Dodge) as OnHitDodgeHandler;
			obj.targetId = num;
			obj.restraint = num2;
			obj.isSwitchCamp = m_attackAdapter.IsSwitchActorCamp();
			obj.isScenePerformance = m_isScenePerformance;
			obj.bloodChangeWrap = bloodChangeWrap;
			obj.hitBehaviourInfo = valueSafely;
			obj.originAttackerId = GetOriginAttackerId();
			obj.nextBattleProcessType = ((m_nextAttackProcess != null) ? m_nextAttackProcess.Type : ProcessType.ProcessType_None);
			onHitCombatHandler = obj;
		}
		else
		{
			BloodChangeWrap bloodChangeWrap2 = GetBloodChangeWrap(num, -valueSafely.realDamageHp, -valueSafely.realDamageShield, -valueSafely.showDamageHp, -valueSafely.showDamageShield, p3, p4, num2, p6, p10: false, p11: true, p12: false, valueSafely.extraHpBarCurIndex);
			if (m_attackAdapter.attackProcess != null && Grid2D._0024HFb(m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill, Grid2D.Null))
			{
				bloodChangeWrap2.TargetGrid = m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill;
			}
			if (m_attackAdapter.overrideAttackEfxId > 0)
			{
				valueSafely.hitEffect = m_attackAdapter.overrideAttackEfxId;
			}
			else if (num2 != 0)
			{
				int p7 = ((p2.m_owner is BattleActorChar battleActorChar) ? battleActorChar._0024IJC() : 0);
				int hitEffect = GetHitEffect(num2, p7);
				if (hitEffect != 0)
				{
					valueSafely.hitEffect = hitEffect;
				}
			}
			OnHitDamageHandler obj2 = p1.CreateInstance(DramaOnHitType.NormalDamage) as OnHitDamageHandler;
			obj2.attackerId = m_attacker.ActorId;
			obj2.targetId = num;
			obj2.restraint = num2;
			obj2.attackSign = m_attackProcess.m_changeedSign ?? m_skillInfo.ActorSign;
			obj2.nextBattleProcessType = ((m_nextAttackProcess != null) ? m_nextAttackProcess.Type : ProcessType.ProcessType_None);
			obj2.needSkipLastHitPerformance = m_nextAttackProcess == null && m_attackAdapter.FindActionProcess(ProcessType.ProcessType_Dead, num) != null;
			obj2.isScenePerformance = m_isScenePerformance;
			obj2.disableDamage = p1.m_disableDamage;
			obj2.disableEffect = p1.m_disableEffect;
			obj2.disableAnim = p1.m_disableAnim;
			obj2.disableDamageZero = p1.m_disableDamageZero;
			obj2.disableDamageZeroFriend = p1.m_disableDamageZeroFriend;
			obj2.disableAllPerformance = p1.m_disableAllPerformance;
			obj2.originAttackerId = GetOriginAttackerId();
			obj2.bloodChangeWrap = bloodChangeWrap2;
			obj2.hitBehaviourInfo = valueSafely;
			obj2.preHitBehaviourInfo = valueSafely2;
			obj2.isSwitchCamp = m_attackAdapter.IsSwitchActorCamp();
			obj2.needStopTimelineLastHit = !m_attackAdapter.needFullAnim;
			obj2.needEndImmediately = m_attackAdapter.isFastPerformance;
			onHitCombatHandler = obj2;
		}
		if (onHitCombatHandler != null)
		{
			onHitCombatHandler.funcOnCheckFirstHit = CheckFirstHit;
			onHitCombatHandler.funcOnCheckLastHit = CheckLastHit;
			onHitCombatHandler.funcOnGetCurrentHit = GetCurrentHit;
		}
	}

	private int GetHitEffect(int p1, int p2)
	{
		ConfigDataSkillInfo configDataSkillInfo = BattleHelper._0024hvb(m_skillInfo, p2);
		if (p1 <= 0)
		{
			return configDataSkillInfo.OnHitDefenseEffect;
		}
		return configDataSkillInfo.OnHitRestrainEffect;
	}

	private void HandleDramaOnHitOther(DramaOnHit p1, ActionProcess p2, int p3)
	{
		OnHitOtherHandler obj = p1.CreateInstance(DramaOnHitType.Other) as OnHitOtherHandler;
		int targetId = p2.m_owner._0024wgC();
		HitBehaviourInfo valueSafely = m_hitBehaviourInfoList.GetValueSafely(p3, HitBehaviourInfo.defaultValue);
		obj.targetId = targetId;
		obj.process = p2;
		obj.overrideSummonEffect = m_dramaBehavior.SummonEffect;
		obj.isScenePerformance = m_isScenePerformance;
		obj.hitEffect = valueSafely.hitEffect;
	}

	private void HandleDramaOnHitHeal(DramaOnHit p1, ActionProcessHeal p2, int p3, int p4)
	{
		OnHitHealHandler obj = p1.CreateInstance(DramaOnHitType.Heal) as OnHitHealHandler;
		int targetId = p2.m_owner._0024wgC();
		HitBehaviourInfo valueSafely = m_hitBehaviourInfoList.GetValueSafely(p3, HitBehaviourInfo.defaultValue);
		BloodChangeWrap bloodChangeWrap = GetBloodChangeWrap(p5: (p2.m_showShieldHeal >= 0) ? p2.m_showShieldHeal : 0, p1: p2.m_owner._0024wgC(), p2: p2.m_heal, p3: p2.m_shieldHeal, p4: p2.m_showHeal, p6: p3, p7: p4, p8: 0, p9: false, p10: false, p11: false, p12: p2.m_showShieldHeal != -1, p13: valueSafely.extraHpBarCurIndex);
		obj.targetId = targetId;
		obj.bloodChangeWrap = bloodChangeWrap;
		obj.hitBehaviourInfo = valueSafely;
		obj.isScenePerformance = m_isScenePerformance;
		obj.disableDamage = p1.m_disableDamage;
		obj.disableEffect = p1.m_disableEffect;
		obj.disableAnim = p1.m_disableAnim;
		obj.disableDamageZero = p1.m_disableDamageZero;
		obj.disableDamageZeroFriend = p1.m_disableDamageZeroFriend;
		obj.originAttackerId = GetOriginAttackerId();
	}

	private void HandleDramaPassiveMove(DramaPassiveMove p1, ActionProcessPassiveMove p2)
	{
		PassiveMoveHandler passiveMoveHandler = p1.CreateInstance();
		int actorId = p2.m_owner._0024wgC();
		passiveMoveHandler.actorId = actorId;
		passiveMoveHandler.targetGridPos = p2.m_location;
		passiveMoveHandler.m_hideInMoveProcess = p2.m_hideInMoveProcess;
	}

	private BloodChangeWrap GetBloodChangeWrap(int p1, int p2, int p3, int p4, int p5, int p6, int p7, int p8, bool p9, bool p10, bool p11, bool p12, int p13)
	{
		return new BloodChangeWrap
		{
			ActorId = p1,
			BloodChange = p2,
			ShieldChange = p3,
			ShowBloodChange = p4,
			ShowShieldChange = p5,
			Restraint = p8,
			IsDodge = p10,
			IsCritical = p9,
			IsScenePerformance = (m_isScenePerformance || !m_attackAdapter.needShowAnimation),
			HitIndex = p6,
			HitCount = p7,
			IsDamage = p11,
			ShieldRestoreFlag = p12,
			ExtraHpBarCurIndex = p13,
			TargetGrid = Grid2D.Null
		};
	}

	private void HandleDramaPlayEfx()
	{
		int count = m_dramaBehavior.CastEffect.Count;
		int num = 0;
		for (int i = 0; i < m_dramaPlayEfxList.Count; i++)
		{
			if (!m_extraAddedDramaPlayEfxList.Contains(m_dramaPlayEfxList.get_Item(i)))
			{
				num++;
			}
		}
		int num2 = Mathf.Min(num, count);
		m_dramaPlayEfxList.Sort(DramaBase.SortByStartFrame);
		int num3 = 0;
		for (int j = 0; j < m_dramaPlayEfxList.Count; j++)
		{
			DramaPlayEfx dramaPlayEfx = m_dramaPlayEfxList.get_Item(j);
			dramaPlayEfx.isScenePerformance = m_isScenePerformance;
			if (m_extraAddedDramaPlayEfxList.Contains(dramaPlayEfx))
			{
				continue;
			}
			bool isSpecific = dramaPlayEfx.isSpecific;
			if ((num3 < num2) | isSpecific)
			{
				if (!isSpecific)
				{
					ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(m_dramaBehavior.CastEffect.GetValueSafely(num3, 0));
					if (configDataCharacterEffectInfo == null)
					{
						continue;
					}
					dramaPlayEfx.Set("efxId", configDataCharacterEffectInfo.ID);
					if (configDataCharacterEffectInfo.HoldTime > float.Epsilon)
					{
						dramaPlayEfx.Set("duration", configDataCharacterEffectInfo.HoldTime);
					}
					num3++;
				}
				if (m_skillInfo != null && m_skillAdapter != null && (m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_SelectTargetAndDir || m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_SelectTargetAndDirWithOtherCharacter))
				{
					Grid2D destLocation = m_skillAdapter.destLocation;
					Grid2D grid2D = Grid2D._0024KFb(m_skillAdapter.destLocation2, destLocation);
					Vector3 p = new Vector3(grid2D.X, 0f, grid2D.Y);
					dramaPlayEfx.Set("dir", p);
				}
				dramaPlayEfx.Set("mode", 1);
				dramaPlayEfx.Set("addActorContainer", p2: false);
				DramaAttachType p2 = DramaAttachType.Self;
				dramaPlayEfx.TryGet("attachType", ref p2);
				dramaPlayEfx.SetOwnerActorId((!(m_attacker == null)) ? m_attacker.ActorId : 0);
				Grid2D p4;
				switch (p2)
				{
				case DramaAttachType.Self:
					dramaPlayEfx.AddActorId(m_attackProcess.m_owner._0024wgC());
					break;
				case DramaAttachType.Enemy:
					dramaPlayEfx.AddActorIdList(m_targetActorIdList);
					break;
				case DramaAttachType.TargetActor:
					HandleTargetActorOrProtector(dramaPlayEfx, p2: false);
					break;
				case DramaAttachType.TargetPos:
					if (TryGetTarPos(out p4))
					{
						dramaPlayEfx.AddTargetPos(p4);
						dramaPlayEfx.SetOwnerActorId((!(m_attacker == null)) ? m_attacker.ActorId : 0);
					}
					break;
				case DramaAttachType.TargetPos2:
					if (TryGetTarPos(out p4, p2: true))
					{
						dramaPlayEfx.AddTargetPos(p4);
						dramaPlayEfx.SetOwnerActorId((!(m_attacker == null)) ? m_attacker.ActorId : 0);
					}
					else
					{
						dramaPlayEfx.Set("mute", p2: true);
					}
					break;
				case DramaAttachType.TeleportPos:
					if (TryGetTeleportPos(out p4))
					{
						dramaPlayEfx.AddTargetPos(p4);
						dramaPlayEfx.SetOwnerActorId((!(m_attacker == null)) ? m_attacker.ActorId : 0);
					}
					break;
				case DramaAttachType.Cooperater:
					if (m_leader != null)
					{
						dramaPlayEfx.AddActorId(m_leader.ActorId);
					}
					break;
				case DramaAttachType.NearActor:
					if (TryGetTarPos(out p4))
					{
						SceneActorBase sceneActorNearGrid = BattleSceneActorManager.Instance.GetSceneActorNearGrid(p4);
						if (sceneActorNearGrid != null)
						{
							dramaPlayEfx.AddActorId(sceneActorNearGrid.ActorId);
						}
					}
					break;
				case DramaAttachType.AttachActor:
					if (m_skillAdapter != null && m_skillAdapter.skillHead != null)
					{
						dramaPlayEfx.AddActorIdList(m_skillAdapter.skillHead.m_targetActorIdsPositiveMove);
					}
					break;
				case DramaAttachType.OnHitActor:
				{
					for (int k = 0; k < m_hitProcessList.Count; k++)
					{
						dramaPlayEfx.AddActorId(m_hitProcessList.get_Item(k).m_owner._0024wgC());
					}
					for (int l = 0; l < m_healProcessList.Count; l++)
					{
						dramaPlayEfx.AddActorId(m_healProcessList.get_Item(l).m_owner._0024wgC());
					}
					for (int m = 0; m < m_otherProcessList.Count; m++)
					{
						dramaPlayEfx.AddActorId(m_otherProcessList.get_Item(m).m_owner._0024wgC());
					}
					break;
				}
				case DramaAttachType.TargetExchangeActor:
					if (m_attackAdapter != null && m_attackAdapter.FindActionProcess<ActionProcessExchangePosition>() != null)
					{
						BattleActorChar targetActor = m_attackAdapter.FindActionProcess<ActionProcessExchangePosition>().TargetActor;
						if (targetActor != null)
						{
							int p3 = targetActor._0024wgC();
							dramaPlayEfx.AddActorId(p3);
						}
					}
					break;
				case DramaAttachType.TargetActorOrProtector:
					HandleTargetActorOrProtector(dramaPlayEfx, p2: true);
					break;
				case DramaAttachType.SelfPos:
					dramaPlayEfx.AddTargetPos(m_attackProcess.m_owner._0024GGC());
					break;
				}
			}
			else
			{
				dramaPlayEfx.Set("mute", p2: true);
			}
			dramaPlayEfx.ParseData();
		}
		m_extraAddedDramaPlayEfxList.Clear();
	}

	private void HandleTargetActorOrProtector(DramaPlayEfx p1, bool p2)
	{
		Grid2D? grid2D = null;
		Grid2D? grid2D2;
		Grid2D p3;
		if (m_skillAdapter != null)
		{
			grid2D = m_skillAdapter.destLocation;
		}
		else if (m_attackAdapter != null && m_attackAdapter.attackProcess != null)
		{
			grid2D = m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill;
			grid2D2 = grid2D;
			p3 = Grid2D.Null;
			if (grid2D2.HasValue && (!grid2D2.HasValue || Grid2D._0024hFb(grid2D2.GetValueOrDefault(), p3)))
			{
				grid2D = m_attackAdapter.attackProcess.m_centerEfxGridForSeveralAoeSkill;
			}
		}
		if (grid2D.HasValue)
		{
			grid2D2 = grid2D;
			p3 = Grid2D.Null;
			if (!grid2D2.HasValue || (grid2D2.HasValue && !Grid2D._0024hFb(grid2D2.GetValueOrDefault(), p3)))
			{
				goto IL_0115;
			}
		}
		if (m_skillAdapterForTarget != null)
		{
			if (p2 && m_skillAdapterForTarget.realHitter != null)
			{
				p1.AddActorId(m_skillAdapterForTarget.realHitter.ActorId);
				return;
			}
			grid2D = m_skillAdapterForTarget.destLocation;
		}
		goto IL_0115;
		IL_0115:
		if (!grid2D.HasValue)
		{
			return;
		}
		grid2D2 = grid2D;
		p3 = Grid2D.Null;
		if (!grid2D2.HasValue || (grid2D2.HasValue && Grid2D._0024HFb(grid2D2.GetValueOrDefault(), p3)))
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(grid2D.Value, ActorType.Actor);
			if (sceneActor != null)
			{
				p1.AddActorId(sceneActor.ActorId);
			}
			else
			{
				p1.AddTargetPos(grid2D.Value);
			}
			p1.SetOwnerActorId(m_attacker.ActorId);
		}
	}

	private void HandleDramaSpawnProjectile(DramaSpawnProjectile p1)
	{
		if (p1.m_readyMadeOnHitType == DramaOnHitType.Other)
		{
			m_dramaSpawnProjectileOtherList.Add(p1);
		}
		else if (p1.m_readyMadeOnHitType == DramaOnHitType.Heal)
		{
			m_dramaSpawnProjectileHealList.Add(p1);
		}
		else
		{
			m_dramaSpawnProjectileDamageList.Add(p1);
		}
	}

	private void HandleDramaPlayAnimation(DramaPlayAnimation p1)
	{
		if (p1.Tag.StartsWith("enemy"))
		{
			foreach (ActionProcessOnHit hitProcess in m_hitProcessList)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(hitProcess.m_owner._0024wgC());
				bool flag = (hitProcess.m_damageInfo.m_damageFlag & 2) > 0;
				p1.actor = sceneActor;
				p1.path = ConstDefine.m_dummyStateName;
				p1.replaceName = ConstDefine.m_combatPreOnHitAttackClipName;
				bool flag2 = false;
				BattleSceneActor battleSceneActor = sceneActor as BattleSceneActor;
				if (battleSceneActor != null)
				{
					flag2 = battleSceneActor.IsStun;
				}
				p1.isMute = (sceneActor == null) | flag | flag2;
			}
			return;
		}
		p1.actor = m_attacker;
		p1.path = ConstDefine.m_dummyStateName;
		p1.blendIdleTrigger = m_attackAdapter.needBlendTriggerOnEnd && m_dramaBehavior != null && m_dramaBehavior.ReturnToIdle;
		if (m_attackAdapter.isFastPerformance)
		{
			p1.validTime = 0f;
		}
	}

	private void HandleDramaPlayUnityTimeline(DramaPlayUnityTimeline p1)
	{
		if (p1.DramaAttachType == DramaAttachType.Self)
		{
			p1.Set("actorRoot", m_attacker.gameObject);
		}
		else if (m_attackAdapter.skillAdapter != null)
		{
			p1.AttackGrid = m_attackAdapter.skillAdapter.skillHead.m_destLocation;
		}
		else
		{
			p1.AttackGrid = m_attacker.BattleActorInfo.RawLocation;
		}
		p1.ParseData();
	}

	private void HandleDramaSkillPullScreen(DramaSkillPullScreen p1)
	{
		bool flag = true;
		bool flag2 = true;
		if (p1.Tag == "StaticMode")
		{
			flag2 = false;
		}
		else if (p1.Tag == "StaticId")
		{
			flag = false;
		}
		else if (p1.Tag == "StaticModeAndId")
		{
			flag2 = false;
			flag = false;
		}
		if (flag)
		{
			p1.Set(m_attackAdapter.isSkillPullScreen ? "skillId" : "buffId", m_attackAdapter.pullScreenId);
		}
		if (flag2)
		{
			p1.Set("useBig", m_attackAdapter.isSkillPullScreen);
		}
		p1.Set("characterId", m_attacker.CharacterId);
		p1.Set("actorId", m_attacker.ActorId);
		p1.Set("processType", m_attackProcess.Type);
		p1.ParseData();
	}

	private void HandleDramaPlayMorphAnimation(DramaPlayMorphAnimation p1)
	{
		p1.SetActor(m_attacker);
	}

	private void HandleDramaCameraShake(DramaCameraShake p1)
	{
		if (m_hitProcessList.Find((ActionProcessOnHit actionProcessOnHit) => (actionProcessOnHit.m_damageInfo.m_damageFlag & 2) > 0) != null)
		{
			p1.Set("mute", p2: true);
			p1.ParseData();
		}
	}

	private void HandleDramaChangeActorState(DramaChangeActorState p1)
	{
		p1.gridPos = m_skillAdapter.destLocation;
		p1.ParseData();
	}

	private void HandleDramaCameraFocusGrid(DramaCameraFocusGrid p1)
	{
		bool p2 = false;
		switch (p1.targetType)
		{
		case DramaCameraFocusGrid.TargetType.NearestTarget:
		{
			SceneActorBase sceneActorBase = null;
			if (m_skillAdapter != null && m_skillAdapter.attacker != null && m_skillAdapter.attacker.BattleActorInfo != null)
			{
				sceneActorBase = m_skillAdapter.attacker;
			}
			else if (m_attacker != null)
			{
				sceneActorBase = m_attacker;
			}
			if (sceneActorBase != null)
			{
				Grid2D rawLocation = sceneActorBase.BattleActorInfo.RawLocation;
				Grid2D p3 = default;
				GetNearestProcesssActor(m_hitProcessList, rawLocation, ref p3, ref p2);
				GetNearestProcesssActor(m_healProcessList, rawLocation, ref p3, ref p2);
				GetNearestProcesssActor(m_otherProcessList, rawLocation, ref p3, ref p2);
				p1.targetPos = p3;
			}
			break;
		}
		case DramaCameraFocusGrid.TargetType.SkillDestGrid:
			if (m_skillAdapter != null)
			{
				p1.targetPos = m_skillAdapter.destLocation;
				p2 = true;
			}
			break;
		case DramaCameraFocusGrid.TargetType.TeleportPos:
			p2 = TryGetTeleportPos(out p1.targetPos);
			break;
		case DramaCameraFocusGrid.TargetType.NextOnHitTarget:
			p2 = true;
			break;
		case DramaCameraFocusGrid.TargetType.Self:
			if (m_attacker != null && m_attacker.BattleActorInfo != null)
			{
				p1.targetPos = m_attacker.BattleActorInfo.RawLocation;
				p2 = true;
			}
			break;
		}
		if (!p2)
		{
			p1.isMute = true;
		}
	}

	private void HandleDramaMoveTimelineObjPos(DramaMoveTimelineObjPos p1)
	{
		bool flag = false;
		if (m_skillAdapter != null && p1.targetType == DramaMoveTimelineObjPos.TargetType.SkillDestGrid)
		{
			p1.targetPos = m_skillAdapter.destLocation;
			flag = true;
		}
		if (!flag)
		{
			p1.isMute = true;
		}
	}

	private void HandleDramaLookAtNearActor(DramaLookAtNearActor p1)
	{
		if (TryGetTarPos(out var p2))
		{
			p1.actorId = m_attacker.ActorId;
			p1.targetGrid = p2;
			p1.isMute = false;
		}
		else
		{
			p1.isMute = true;
		}
	}

	private void HandleDramaLookAtTarget(DramaLookAtTarget p1)
	{
		Grid2D p2 = Grid2D.Null;
		bool flag = false;
		switch (p1.lookAtType)
		{
		case DramaLookAtType.TargetPos:
			flag = TryGetTarPos(out p2);
			break;
		case DramaLookAtType.TeleportPos:
			flag = TryGetTeleportPos(out p2);
			break;
		case DramaLookAtType.TargetPos2:
			if (m_skillAdapter != null)
			{
				p2 = m_skillAdapter.destLocation2;
				flag = true;
			}
			break;
		}
		if (flag)
		{
			p1.actorId = m_attacker.ActorId;
			p1.targetGrid = p2;
			p1.isMute = false;
		}
		else
		{
			p1.isMute = true;
		}
	}

	private void HandleDramaPlayPhantom(DramaPlayPhantom p1)
	{
		GameObject p2 = null;
		p1.TryGet("root", ref p2);
		if (p2 == null)
		{
			PhantomSpawner componentInChildren = m_attacker.transform.GetComponentInChildren<PhantomSpawner>();
			if (componentInChildren != null)
			{
				p1.Set("root", componentInChildren.gameObject);
				p1.ParseData();
			}
		}
	}

	private void HandleDramaActorAttachBase(DramaActorAttachBase p1)
	{
		m_needHandlePositiveMove = true;
		if (m_attackAdapter == null || m_attackAdapter.skillHeadProcess == null)
		{
			return;
		}
		for (int i = 0; i < m_attackAdapter.skillHeadProcess.m_targetActorIdsPositiveMove.Count; i++)
		{
			int num = m_attackAdapter.skillHeadProcess.m_targetActorIdsPositiveMove.get_Item(i);
			foreach (ActionProcessPassiveMove moveProcess in m_moveProcessList)
			{
				if (moveProcess.m_owner._0024wgC() == num)
				{
					p1.AddPos(num, moveProcess.m_location);
					break;
				}
			}
		}
	}

	private void HandleDramaHideGameObject(DramaHideGameObject p1)
	{
		GameObject p2 = null;
		p1.TryGet("GameObject", ref p2);
		if (!(p2 != null))
		{
			DramaAttachType p3 = DramaAttachType.Self;
			p1.TryGet("attachType", ref p3);
			if (p3 == DramaAttachType.Self)
			{
				p1.Set("GameObject", (m_attacker != null) ? m_attacker.gameObject : null);
			}
		}
	}

	private void PlayMasterSummonLinkEffects(string p1)
	{
		ClearMasterSummonLinkEffects();
		string[] array = (p1 ?? string.Empty).Split('/');
		if (array.Length != 2 || !int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2) || result <= 0 || result2 <= 0)
		{
			return;
		}
		List<Grid2D> list = new List<Grid2D>();
		Grid2D grid2D = Grid2D.Null;
		foreach (ActionProcess otherProcess in m_otherProcessList)
		{
			if (otherProcess is ActionProcessSummon actionProcessSummon && actionProcessSummon.m_actor is BattleActorGroundBuf)
			{
				list.Add(actionProcessSummon.m_actor._0024GGC());
				if (Grid2D._0024hFb(grid2D, Grid2D.Null))
				{
					grid2D = actionProcessSummon.m_faced ?? actionProcessSummon.m_actor._0024GGC();
				}
			}
		}
		if (list.Count >= 2)
		{
			int num = list.Min((Grid2D grid2D2) => grid2D2.X);
			int num2 = list.Max((Grid2D grid2D2) => grid2D2.X);
			int num3 = list.Min((Grid2D grid2D2) => grid2D2.Y);
			int num4 = list.Max((Grid2D grid2D2) => grid2D2.Y);
			Grid2D p2 = new Grid2D((grid2D.X == num) ? num2 : num, (grid2D.Y == num3) ? num4 : num3);
			if (num == num2 || num3 == num4)
			{
				m_masterSummonLinkEffectIds.Add(PlayLinkEffect(result2, grid2D, p2, grid2D));
				return;
			}
			m_masterSummonLinkEffectIds.Add(PlayLinkEffect(result, grid2D, p2, new Grid2D(p2.X, grid2D.Y)));
			m_masterSummonLinkEffectIds.Add(PlayLinkEffect(result, grid2D, p2, new Grid2D(grid2D.X, p2.Y)));
		}
	}

	private long PlayLinkEffect(int p1, Grid2D p2, Grid2D p3, Grid2D p4)
	{
		ConfigDataBattleMapInfo battleMapInfo = Singleton<BattleSceneManager>.Instance.BattleMapInfo;
		Vector3 physicsPosition = SceneUtility.GetPhysicsPosition(battleMapInfo.GetPosFollowGrid2D(p4));
		Vector3 vector = battleMapInfo.GetPosFollowGrid2D(p2) - physicsPosition;
		Vector3 vector2 = battleMapInfo.GetPosFollowGrid2D(p3) - physicsPosition;
		vector.y = 0f;
		vector2.y = 0f;
		Vector3 vector3 = vector;
		Vector3 vector4 = vector2;
		if (vector.sqrMagnitude == 0f || Vector3.Cross(vector, vector2).y < 0f)
		{
			vector3 = vector2;
			vector4 = vector;
		}
		if (vector3.sqrMagnitude == 0f)
		{
			return 0L;
		}
		long num = Singleton<BattleSceneEffectManager>.Instance.PlayEfx(new EfxOptions
		{
			EfxId = p1,
			Offset = physicsPosition,
			MapType = MapType.E_MAIN,
			Parent = Singleton<BattleSceneManager>.Instance.SceneEffectRoot.transform,
			EffectInstanceId = 0
		});
		Transform effect = Singleton<BattleSceneEffectManager>.Instance.GetEffect(num);
		if (effect == null)
		{
			return num;
		}
		effect.localRotation = Quaternion.LookRotation(-vector3);
		Transform transform = effect.Find("P1");
		Transform transform2 = effect.Find("P2");
		Vector3 localPosition = transform.localPosition;
		Vector3 localPosition2 = transform2.localPosition;
		localPosition.z = 0f - vector3.magnitude;
		localPosition2.x = 0f - vector4.magnitude;
		transform.localPosition = localPosition;
		transform2.localPosition = localPosition2;
		return num;
	}

	private void ClearMasterSummonLinkEffects()
	{
		foreach (long masterSummonLinkEffectId in m_masterSummonLinkEffectIds)
		{
			if (masterSummonLinkEffectId > 0)
			{
				Singleton<BattleSceneEffectManager>.Instance.RemoveEffect(masterSummonLinkEffectId);
			}
		}
		m_masterSummonLinkEffectIds.Clear();
	}

	private void HandleDramaCallFunction(DramaCallFunction p1)
	{
		if (p1.Tag == "MasterSummonLink")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				PlayMasterSummonLinkEffects(p1.Param);
			});
		}
		else if (p1.Tag == "MasterSummonLinkEnd")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				ClearMasterSummonLinkEffects();
			});
		}
		else if (p1.Tag == "Dead")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				m_attacker.IsDead = true;
			});
		}
		else if (p1.Tag == "CombatShow")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				if (m_attacker.SceneActorMaterialHandle != null)
				{
					m_attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.PositiveSwitch2CombatScene;
				}
			});
		}
		else if (p1.Tag == "CombatHide")
		{
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				if (m_attacker.SceneActorMaterialHandle != null)
				{
					m_attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene;
				}
			});
		}
		else
		{
			if (!(p1.Tag == "Hide"))
			{
				return;
			}
			p1.SetAction((Dictionary<string, object> dictionary) =>
			{
				if (m_attacker.SceneActorMaterialHandle != null)
				{
					m_attacker.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
				}
			});
		}
	}

	private void AddRangeToDramaList<T>(List<T> p1, List<DramaBase> p2) where T : DramaBase
	{
		for (int i = 0; i < p1.Count; i++)
		{
			p2.Add(p1.get_Item(i));
		}
	}

	private void GetNearestProcesssActor(IList p1, Grid2D p2, ref Grid2D p3, ref bool p4)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			int p5 = (p1.get_Item(i) as ActionProcess).m_owner._0024wgC();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(p5);
			if (!(sceneActor == null) && sceneActor.BattleActorInfo != null)
			{
				Grid2D rawLocation = sceneActor.BattleActorInfo.RawLocation;
				if (!p4)
				{
					p4 = true;
					p3 = rawLocation;
				}
				else if (Grid2D._0024gFb(p2, rawLocation) < Grid2D._0024gFb(p2, p3))
				{
					p3 = rawLocation;
				}
			}
		}
	}

	private int GetOriginAttackerId()
	{
		if (m_attackAdapter is CastSkillProcessAdapter { originCastSkillAdapter: not null } castSkillProcessAdapter && castSkillProcessAdapter.originCastSkillAdapter.attacker != null)
		{
			return castSkillProcessAdapter.originCastSkillAdapter.attacker.ActorId;
		}
		if (m_attacker != null)
		{
			return m_attacker.ActorId;
		}
		return 0;
	}

	private ActionProcess TransferActionProcessFromOther(ProcessType p1)
	{
		for (int i = 0; i < m_otherProcessList.Count; i++)
		{
			ActionProcess actionProcess = m_otherProcessList.get_Item(i);
			if (actionProcess.Type == p1)
			{
				m_otherProcessList.RemoveAt(i);
				return actionProcess;
			}
		}
		return null;
	}

	private bool TryGetTarPos(out Grid2D p1, bool p2 = false)
	{
		if (!p2 && m_skillInfo != null && m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_RushAndReverseAttack && m_attackProcess != null && Grid2D._0024HFb(m_attackProcess.m_lookAtTargetGrid, Grid2D.Null))
		{
			p1 = m_attackProcess.m_lookAtTargetGrid;
			return true;
		}
		if (m_skillAdapter != null)
		{
			if (p2)
			{
				p1 = m_skillAdapter.destLocation2;
				return Grid2D._0024HFb(p1, Grid2D.Null);
			}
			p1 = m_skillAdapter.destLocation;
			return true;
		}
		if (p2)
		{
			p1 = Grid2D.Null;
			return false;
		}
		if (TryGetTeleportPos(out p1))
		{
			return true;
		}
		if (m_attackProcess != null && Grid2D._0024HFb(m_attackProcess.m_lookAtTargetGrid, Grid2D.Null))
		{
			p1 = m_attackProcess.m_lookAtTargetGrid;
			return true;
		}
		if (m_targetActorIdList.Count > 0)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_targetActorIdList.get_Item(0));
			if (sceneActor != null && sceneActor.BattleActorInfo != null)
			{
				p1 = sceneActor.BattleActorInfo.BattleActor._0024GGC();
				return true;
			}
		}
		p1 = Grid2D.Null;
		return false;
	}

	private bool TryGetTeleportPos(out Grid2D p1)
	{
		if (m_attackAdapter != null)
		{
			ActionProcessTeleport actionProcessTeleport = m_attackAdapter.FindActionProcess<ActionProcessTeleport>();
			if (actionProcessTeleport != null)
			{
				p1 = actionProcessTeleport.m_destLocation;
				return true;
			}
		}
		p1 = Grid2D.Null;
		return false;
	}

	private void SeperateDamageList(DamageInfo p1, int p2)
	{
		int showDamage = p1.m_showDamage;
		int num = p1.m_damage;
		int num2 = p1.m_shieldDamage;
		int num3 = showDamage;
		int num4 = 0;
		for (int i = 0; i < p2; i++)
		{
			num4 += m_hitBehaviourInfoList.GetValueSafely(i, HitBehaviourInfo.defaultValue).damageWeight;
		}
		for (int j = 0; j < p2; j++)
		{
			HitBehaviourInfo valueSafely = m_hitBehaviourInfoList.GetValueSafely(j, HitBehaviourInfo.defaultValue);
			bool flag = j == p2 - 1;
			float num5 = (float)valueSafely.damageWeight / (float)num4;
			int num6 = ((!flag) ? Mathf.FloorToInt((float)p1.m_showDamage * num5) : num3);
			num3 -= num6;
			int num7;
			int num8;
			if (num6 <= num2)
			{
				num7 = num6;
				num8 = 0;
				num2 -= num6;
			}
			else
			{
				num7 = num2;
				num8 = num6 - num2;
				num2 = 0;
			}
			int realDamageHp = Mathf.Max(0, Mathf.Min(num, num8));
			int realDamageShield = num7;
			num -= num8;
			valueSafely.realDamageHp = realDamageHp;
			valueSafely.realDamageShield = realDamageShield;
			valueSafely.showDamageHp = num8;
			valueSafely.showDamageShield = num7;
			valueSafely.extraHpBarCurIndex = p1.m_extraHpBarCurIndex;
			if (j < m_hitBehaviourInfoList.Count)
			{
				m_hitBehaviourInfoList.set_Item(j, valueSafely);
			}
		}
	}

	private void CollectHitBehaviour()
	{
		m_hitBehaviourInfoList.Clear();
		ConfigDataSkillSoundInfo configDataSkillSoundInfo = ConfigDataLoader.Instance.GetConfigDataSkillSoundInfo(m_dramaBehavior.SkillSound);
		List<MotionInterruptUnit> units = m_attackAdapter.characterMotion.m_units;
		int num = Mathf.Max(units.Count, m_dramaBehavior.BloodDamageShow.Count);
		for (int i = 0; i < num; i++)
		{
			HitBehaviourInfo item = default;
			item.motionUnit = units.GetValueSafely(i, MotionInterruptUnit.empty);
			item.damageWeight = ((item.motionUnit.m_damagePercentage > 0) ? item.motionUnit.m_damagePercentage : m_dramaBehavior.BloodDamageShow.GetValueSafely(i, 0));
			item.hitEffect = ((item.motionUnit.m_hitEffect != 0) ? item.motionUnit.m_hitEffect : m_dramaBehavior.OnHitEffect.GetValueSafely(i, 0));
			if (configDataSkillSoundInfo != null)
			{
				item.weaponType = ((item.motionUnit.m_attackWeapon != WeaponType.WeaponType_None) ? item.motionUnit.m_attackWeapon : configDataSkillSoundInfo.AttackWeapon.GetValueSafely(i, WeaponType.WeaponType_None));
				item.attackAngleType = ((item.motionUnit.m_attackAngle != AttackAngleType.AttackAngleType_None) ? item.motionUnit.m_attackAngle : configDataSkillSoundInfo.AttackAngle.GetValueSafely(i, AttackAngleType.AttackAngleType_None));
				item.attackStrengthType = ((item.motionUnit.m_attackStrength != AttackStrengthType.AttackStrengthType_None) ? item.motionUnit.m_attackStrength : configDataSkillSoundInfo.AttackStrength.GetValueSafely(i, AttackStrengthType.AttackStrengthType_None));
			}
			m_hitBehaviourInfoList.Add(item);
		}
	}

	private bool CheckFirstHit(int p1)
	{
		m_hitCursorMap.TryGetValue(p1, out var value);
		return value == 0;
	}

	private bool CheckLastHit(int p1)
	{
		m_hitCountMap.TryGetValue(p1, out var value);
		m_hitCursorMap.TryGetValue(p1, out var value2);
		return value2 == value - 1;
	}

	private int GetCurrentHit(int p1)
	{
		m_hitCursorMap.TryGetValue(p1, out var value);
		return value;
	}

	private void OnHitDramaHandleStart(int p1)
	{
		m_hitCursorMap.TryGetValue(p1, out var value);
		value++;
		m_hitCursorMap.set_Item(p1, value);
	}

	private void CollectTargetActorIds()
	{
		m_targetActorIdList.AddRange(m_attackProcess._0024qab());
		CollectTargetActorIds(m_hitProcessList);
		CollectTargetActorIds(m_healProcessList);
		CollectTargetActorIds(m_otherProcessList);
	}

	private void CollectTargetActorIds(IList p1)
	{
		for (int i = 0; i < p1.Count; i++)
		{
			if (p1.get_Item(i) is ActionProcess { m_owner: not null } actionProcess)
			{
				int item = actionProcess.m_owner._0024wgC();
				if (!m_targetActorIdList.Contains(item))
				{
					m_targetActorIdList.Add(item);
				}
			}
		}
	}

	private void AddExtraDrama(DramaTimeline p1)
	{
		if (m_dramaBehavior == null)
		{
			return;
		}
		DramaSequence dramaSequence = null;
		DramaParallel dramaParallel = null;
		DramaSkillPullScreen dramaSkillPullScreen = p1.FindDrama<DramaSkillPullScreen>();
		if (dramaSkillPullScreen != null)
		{
			dramaSequence = dramaSkillPullScreen.Seq;
			dramaParallel = p1.FindParallelContains(dramaSkillPullScreen);
		}
		if (m_dramaBehavior.ShowFlash)
		{
			if (dramaParallel != null)
			{
				AddDramaEfx(dramaParallel, CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_CastSkillAnnounceEfxID));
			}
			else if (dramaSequence != null)
			{
				AddDramaEfx(dramaSequence, CommonUtility.GetConstValue(ConfigableConstId.ConfigableConstId_CastSkillAnnounceEfxID));
			}
		}
		if (m_dramaBehavior.StartEffect > 0)
		{
			if (dramaParallel != null)
			{
				AddDramaEfx(dramaParallel, m_dramaBehavior.StartEffect);
			}
			else if (dramaSequence != null)
			{
				AddDramaEfx(dramaSequence, m_dramaBehavior.StartEffect);
			}
		}
	}

	private void AddDramaEfx(DramaSequence p1, int p2)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p2);
		if (configDataCharacterEffectInfo != null)
		{
			DramaPlayEfx p3 = (DramaPlayEfx)p1.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
			InitDramaEfx(p3, configDataCharacterEffectInfo);
		}
	}

	private void AddDramaEfx(DramaParallel p1, int p2)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(p2);
		if (configDataCharacterEffectInfo != null)
		{
			DramaPlayEfx p3 = (DramaPlayEfx)p1.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
			InitDramaEfx(p3, configDataCharacterEffectInfo);
		}
	}

	private void InitDramaEfx(DramaPlayEfx p1, ConfigDataCharacterEffectInfo p2)
	{
		p1.Set("mode", 1);
		p1.Set("efxId", p2.ID);
		p1.Set("addActorContainer", p2: false);
		if (p2.HoldTime > float.Epsilon)
		{
			p1.Set("duration", p2.HoldTime);
		}
		p1.Set("addActorContainer", p2: false);
		p1.AddActorId(m_attacker.ActorId);
		p1.SetOwnerActorId(m_attacker.ActorId);
		p1.ParseData();
		m_extraAddedDramaPlayEfxList.Add(p1);
	}

	private ProcessClip SetDramaStartCallBack(DramaOnHit p1, int p2)
	{
		ManualEndProcessClip manualEndClip = Singleton<ClassPoolManager>.Instance.Fetch<ManualEndProcessClip>();
		ManualEndProcessClip manualEndProcessClip = manualEndClip;
		manualEndProcessClip.actionOnEnd = (Action<ProcessClip>)Delegate.Combine(manualEndProcessClip.actionOnEnd, (Action<ProcessClip>)((ProcessClip processClip) =>
		{
			OnHitDramaHandleStart(p2);
		}));
		manualEndClip.diagnosticDrama = p1;
		manualEndClip.diagnosticWaitEvent = "OnHit.Start";
		p1.SetStartCallBack(() =>
		{
			if (!manualEndClip.isStart && manualEndClip.canStart)
			{
				manualEndClip.Start();
			}
			manualEndClip.End();
		});
		return manualEndClip;
	}

	private ProcessClip SetDramaStartCallBack(DramaOnHit p1)
	{
		ManualEndProcessClip manualEndClip = Singleton<ClassPoolManager>.Instance.Fetch<ManualEndProcessClip>();
		manualEndClip.diagnosticDrama = p1;
		manualEndClip.diagnosticWaitEvent = "OnHit.Start";
		p1.SetStartCallBack(() =>
		{
			if (!manualEndClip.isStart && manualEndClip.canStart)
			{
				manualEndClip.Start();
			}
			manualEndClip.End();
		});
		return manualEndClip;
	}

	private ProcessClip SetDramaEndCallBack(DramaPassiveMove p1)
	{
		ManualEndProcessClip manualEndProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ManualEndProcessClip>();
		manualEndProcessClip.diagnosticDrama = p1;
		manualEndProcessClip.diagnosticWaitEvent = "PassiveMove.Finish";
		p1.SetFinishCallBack(manualEndProcessClip.End);
		return manualEndProcessClip;
	}

	private void AddHanledProcess(ActionProcess p1)
	{
		if (!m_handledProcessList.Contains(p1))
		{
			m_handledProcessList.Add(p1);
		}
	}

	public bool IsProcessHandled(ActionProcess p1)
	{
		return m_handledProcessList.Contains(p1);
	}
}
