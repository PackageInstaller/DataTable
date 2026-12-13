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

	public void Init(AttackBaseProcessAdapter _1)
	{
		m_attackAdapter = _1;
		m_attackProcess = _1.attackProcess;
		m_nextAttackProcess = _1.nextAttackProcess;
		m_skillInfo = _1.skillInfo;
		m_dramaWrap = _1.dramaWrap;
		m_dramaBehavior = _1.dramaBehavior;
		m_attacker = _1.attacker;
		m_isScenePerformance = _1.isScenePerformance;
		m_skillAdapter = _1.skillAdapter;
		m_skillAdapterForTarget = _1.skillAdapterForTarget;
		AnalyzeProcessList(_1.processList);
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

	public void SetLeader(SceneActorBase _1)
	{
		m_leader = _1;
	}

	public ProcessClip GetDramaTimelineProcessClip(out ProcessClip _1)
	{
		PrepareDramaTimeline();
		_1 = m_dramaEndClip;
		if (m_dramaTimeline != null)
		{
			return WaitDramaTimelineProcessClip.Create(m_dramaTimeline, m_attackAdapter.needWaitMainDramaTimelineEnd);
		}
		Debug.LogErrorFormat("<color=red>Important: </color>{0} not exist suit behaviour!, SkillID: {1}", m_attackProcess.Type, m_skillInfo.ID);
		return null;
	}

	public void CollectBattleResources(BattleResourceCollectContext _1, BattleResourcePlan _1)
	{
		if (_1 != null && _1 != null && m_dramaBehavior != null && !(m_dramaWrap == null))
		{
			PrepareDramaTimeline();
			if (m_dramaTimeline != null)
			{
				m_resourceCollectContext = _1;
				m_resourceCollectPlan = _1;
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

	private void OnCollectBattleResources(DramaBase _1)
	{
		if (_1 is IBattleResourceProvider battleResourceProvider)
		{
			battleResourceProvider.CollectBattleResources(m_resourceCollectContext, m_resourceCollectPlan);
		}
	}

	private void AnalyzeProcessList(List<ActionProcess> _1)
	{
		foreach (ActionProcess item in _1)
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
			else if (BattleHelper._0024mUb(item.Type))
			{
				m_otherProcessList.Add(item);
			}
		}
	}

	public void OnDramaTimelineThrough(DramaBase _1)
	{
		if (!(_1 is DramaOnHit dramaOnHit))
		{
			if (!(_1 is DramaSpawnProjectile dramaSpawnProjectile))
			{
				if (!(_1 is DramaPlayEfx item))
				{
					if (!(_1 is DramaPassiveMove item2))
					{
						if (!(_1 is DramaPlayMorphAnimation dramaPlayMorphAnimation))
						{
							if (!(_1 is DramaSkillPullScreen dramaSkillPullScreen))
							{
								if (!(_1 is DramaPlayAnimation dramaPlayAnimation))
								{
									if (!(_1 is DramaPlayUnityTimeline dramaPlayUnityTimeline))
									{
										if (!(_1 is DramaCallFunction dramaCallFunction))
										{
											if (!(_1 is DramaCameraShake dramaCameraShake))
											{
												if (!(_1 is DramaChangeActorState dramaChangeActorState))
												{
													if (!(_1 is DramaCameraFocusGrid dramaCameraFocusGrid))
													{
														if (!(_1 is DramaMoveTimelineObjPos dramaMoveTimelineObjPos))
														{
															if (!(_1 is DramaLookAtNearActor dramaLookAtNearActor))
															{
																if (!(_1 is DramaLookAtTarget dramaLookAtTarget))
																{
																	if (!(_1 is DramaPlayPhantom dramaPlayPhantom))
																	{
																		if (!(_1 is DramaTeleport item3))
																		{
																			if (!(_1 is DramaActorAttachBase dramaActorAttachBase))
																			{
																				if (_1 is DramaHideGameObject dramaHideGameObject)
																				{
																					HandleDramaHideGameObject(dramaHideGameObject);
																				}
																			}
																			else
																			{
																				HandleDramaActorAttachBase(dramaActorAttachBase);
																			}
																		}
																		else
																		{
																			m_dramaTeleportList.Add(item3);
																		}
																	}
																	else
																	{
																		HandleDramaPlayPhantom(dramaPlayPhantom);
																	}
																}
																else
																{
																	HandleDramaLookAtTarget(dramaLookAtTarget);
																}
															}
															else
															{
																HandleDramaLookAtNearActor(dramaLookAtNearActor);
															}
														}
														else
														{
															HandleDramaMoveTimelineObjPos(dramaMoveTimelineObjPos);
														}
													}
													else
													{
														HandleDramaCameraFocusGrid(dramaCameraFocusGrid);
													}
												}
												else
												{
													HandleDramaChangeActorState(dramaChangeActorState);
												}
											}
											else
											{
												HandleDramaCameraShake(dramaCameraShake);
											}
										}
										else
										{
											HandleDramaCallFunction(dramaCallFunction);
										}
									}
									else
									{
										HandleDramaPlayUnityTimeline(dramaPlayUnityTimeline);
									}
								}
								else
								{
									HandleDramaPlayAnimation(dramaPlayAnimation);
								}
							}
							else
							{
								HandleDramaSkillPullScreen(dramaSkillPullScreen);
							}
						}
						else
						{
							HandleDramaPlayMorphAnimation(dramaPlayMorphAnimation);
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
				HandleDramaSpawnProjectile(dramaSpawnProjectile);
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
			bool flag = (damageInfo.m_damageFlag & 1) > 0;
			bool flag2 = (damageInfo.m_damageFlag & 2) > 0;
			list.Clear();
			if (flag2)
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
			if (flag2 && m_isScenePerformance && list.IsNullOrEmpty())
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
					int num = hitProcess.m_owner._0024EbC();
					HandleDramaOnHitDamage(dramaOnHit, hitProcess, i, list.Count, flag2, flag);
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
					int num2 = hitProcess.m_owner._0024EbC();
					dramaOnHit2.m_disableAnim = dramaSpawnProjectile.m_disableAnim;
					dramaOnHit2.m_disableDamage = dramaSpawnProjectile.m_disableDamage;
					dramaOnHit2.m_disableDamageZero = dramaSpawnProjectile.m_disableDamageZero;
					dramaOnHit2.m_disableDamageZeroFriend = dramaSpawnProjectile.m_disableDamageZeroFriend;
					dramaOnHit2.m_disableEffect = hitProcess.m_skipOnHit;
					HandleDramaOnHitDamage(dramaOnHit2, hitProcess, i, list.Count, flag2, flag);
					parallelProcessClip.Add(SetDramaStartCallBack(dramaOnHit2, num2));
					AddHanledProcess(hitProcess);
					dramaSpawnProjectile.SetData(m_attacker.transform, num2, m_dramaBehavior.FlyObjetId.GetValueSafelyByLast(i, 0), dramaOnHit2, hitProcess.m_bufDir);
					if (m_attackAdapter.attackProcess != null && Grid2D._0024afb(m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill, Grid2D.Null))
					{
						dramaSpawnProjectile.m_centerGridForSeveralAoeSkill = m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill;
					}
					list2.Add(hitProcess.m_owner._0024EbC());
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
					int num = healProcess.m_owner._0024EbC();
					DramaOnHit dramaOnHit2 = (DramaOnHit)DramaBase.CreateDrama(DramaBase.E_DramaType.E_OnHit);
					HandleDramaOnHitHeal(dramaOnHit2, healProcess, i, list.Count);
					parallelProcessClip.Add(SetDramaStartCallBack(dramaOnHit2));
					AddHanledProcess(healProcess);
					obj.SetData(m_attacker.transform, num, m_dramaBehavior.FlyObjetId.GetValueSafelyByLast(i, 0), dramaOnHit2);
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
					int num = otherProcess.m_owner._0024EbC();
					obj.SetData(m_attacker.transform, num, m_dramaBehavior.FlyObjetId.GetValueSafelyByLast(j, 0), dramaOnHit2);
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
			if (m_needHandlePositiveMove && m_attackAdapter.skillAdapter != null && m_attackAdapter.skillAdapter.skillHead.m_targetActorIdsPositiveMove.Contains(moveProcess.m_owner._0024EbC()))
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

	private void HandleDramaOnHitDamage(DramaOnHit _1, ActionProcessOnHit _1, int _1, int _1, bool _1, bool _1)
	{
		int num = _1.m_owner._0024EbC();
		HitBehaviourInfo valueSafely = m_hitBehaviourInfoList.GetValueSafely(_1, HitBehaviourInfo.defaultValue);
		HitBehaviourInfo valueSafely2 = m_hitBehaviourInfoList.GetValueSafely(_1 - 1, HitBehaviourInfo.defaultValue);
		OnHitCombatHandler onHitCombatHandler = null;
		SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
		if (sceneActor != null)
		{
			_ = sceneActor.BattleActorInfo.CharacterInfo.ActorSign;
		}
		int num2 = _1.m_damageInfo.m_signRestraint;
		if (_1.m_damageInfo.m_damgeType == DamageInfo.DamageType.Absolute)
		{
			num2 = 0;
		}
		if (_1)
		{
			BloodChangeWrap bloodChangeWrap = GetBloodChangeWrap(num, 0, 0, 0, 0, _1, _1, num2, _1: false, _1: true, _1: true, _1: false, valueSafely.extraHpBarCurIndex);
			OnHitDodgeHandler obj = _1.CreateInstance(DramaOnHitType.Dodge) as OnHitDodgeHandler;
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
			BloodChangeWrap bloodChangeWrap2 = GetBloodChangeWrap(num, -valueSafely.realDamageHp, -valueSafely.realDamageShield, -valueSafely.showDamageHp, -valueSafely.showDamageShield, _1, _1, num2, _1, _1: false, _1: true, _1: false, valueSafely.extraHpBarCurIndex);
			if (m_attackAdapter.attackProcess != null && Grid2D._0024afb(m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill, Grid2D.Null))
			{
				bloodChangeWrap2.TargetGrid = m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill;
			}
			if (m_attackAdapter.overrideAttackEfxId > 0)
			{
				valueSafely.hitEffect = m_attackAdapter.overrideAttackEfxId;
			}
			else if (num2 != 0)
			{
				int num3 = ((_1.m_owner is BattleActorChar battleActorChar) ? battleActorChar._0024QeC() : 0);
				int hitEffect = GetHitEffect(num2, num3);
				if (hitEffect != 0)
				{
					valueSafely.hitEffect = hitEffect;
				}
			}
			OnHitDamageHandler obj2 = _1.CreateInstance(DramaOnHitType.NormalDamage) as OnHitDamageHandler;
			obj2.attackerId = m_attacker.ActorId;
			obj2.targetId = num;
			obj2.restraint = num2;
			obj2.attackSign = m_attackProcess.m_changeedSign ?? m_skillInfo.ActorSign;
			obj2.nextBattleProcessType = ((m_nextAttackProcess != null) ? m_nextAttackProcess.Type : ProcessType.ProcessType_None);
			obj2.needSkipLastHitPerformance = m_nextAttackProcess == null && m_attackAdapter.FindActionProcess(ProcessType.ProcessType_Dead, num) != null;
			obj2.isScenePerformance = m_isScenePerformance;
			obj2.disableDamage = _1.m_disableDamage;
			obj2.disableEffect = _1.m_disableEffect;
			obj2.disableAnim = _1.m_disableAnim;
			obj2.disableDamageZero = _1.m_disableDamageZero;
			obj2.disableDamageZeroFriend = _1.m_disableDamageZeroFriend;
			obj2.disableAllPerformance = _1.m_disableAllPerformance;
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

	private int GetHitEffect(int _1, int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = BattleHelper._0024vub(m_skillInfo, _1);
		if (_1 <= 0)
		{
			return configDataSkillInfo.OnHitDefenseEffect;
		}
		return configDataSkillInfo.OnHitRestrainEffect;
	}

	private void HandleDramaOnHitOther(DramaOnHit _1, ActionProcess _1, int _1)
	{
		OnHitOtherHandler obj = _1.CreateInstance(DramaOnHitType.Other) as OnHitOtherHandler;
		int targetId = _1.m_owner._0024EbC();
		HitBehaviourInfo valueSafely = m_hitBehaviourInfoList.GetValueSafely(_1, HitBehaviourInfo.defaultValue);
		obj.targetId = targetId;
		obj.process = _1;
		obj.overrideSummonEffect = m_dramaBehavior.SummonEffect;
		obj.isScenePerformance = m_isScenePerformance;
		obj.hitEffect = valueSafely.hitEffect;
	}

	private void HandleDramaOnHitHeal(DramaOnHit _1, ActionProcessHeal _1, int _1, int _1)
	{
		OnHitHealHandler obj = _1.CreateInstance(DramaOnHitType.Heal) as OnHitHealHandler;
		int targetId = _1.m_owner._0024EbC();
		HitBehaviourInfo valueSafely = m_hitBehaviourInfoList.GetValueSafely(_1, HitBehaviourInfo.defaultValue);
		int num = ((_1.m_showShieldHeal >= 0) ? _1.m_showShieldHeal : 0);
		BloodChangeWrap bloodChangeWrap = GetBloodChangeWrap(_1.m_owner._0024EbC(), _1.m_heal, _1.m_shieldHeal, _1.m_showHeal, num, _1, _1, 0, _1: false, _1: false, _1: false, _1.m_showShieldHeal != -1, valueSafely.extraHpBarCurIndex);
		obj.targetId = targetId;
		obj.bloodChangeWrap = bloodChangeWrap;
		obj.hitBehaviourInfo = valueSafely;
		obj.isScenePerformance = m_isScenePerformance;
		obj.disableDamage = _1.m_disableDamage;
		obj.disableEffect = _1.m_disableEffect;
		obj.disableAnim = _1.m_disableAnim;
		obj.disableDamageZero = _1.m_disableDamageZero;
		obj.disableDamageZeroFriend = _1.m_disableDamageZeroFriend;
		obj.originAttackerId = GetOriginAttackerId();
	}

	private void HandleDramaPassiveMove(DramaPassiveMove _1, ActionProcessPassiveMove _1)
	{
		PassiveMoveHandler passiveMoveHandler = _1.CreateInstance();
		int actorId = _1.m_owner._0024EbC();
		passiveMoveHandler.actorId = actorId;
		passiveMoveHandler.targetGridPos = _1.m_location;
		passiveMoveHandler.m_hideInMoveProcess = _1.m_hideInMoveProcess;
	}

	private BloodChangeWrap GetBloodChangeWrap(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, bool _1, bool _1, bool _1, bool _1, int _1)
	{
		return new BloodChangeWrap
		{
			ActorId = _1,
			BloodChange = _1,
			ShieldChange = _1,
			ShowBloodChange = _1,
			ShowShieldChange = _1,
			Restraint = _1,
			IsDodge = _1,
			IsCritical = _1,
			IsScenePerformance = (m_isScenePerformance || !m_attackAdapter.needShowAnimation),
			HitIndex = _1,
			HitCount = _1,
			IsDamage = _1,
			ShieldRestoreFlag = _1,
			ExtraHpBarCurIndex = _1,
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
				if (m_skillInfo != null && m_skillAdapter != null && m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_SelectTargetAndDir)
				{
					Grid2D destLocation = m_skillAdapter.destLocation;
					Grid2D grid2D = Grid2D._0024dfb(m_skillAdapter.destLocation2, destLocation);
					Vector3 vector = new Vector3(grid2D.X, 0f, grid2D.Y);
					dramaPlayEfx.Set("dir", vector);
				}
				dramaPlayEfx.Set("mode", 1);
				dramaPlayEfx.Set("addActorContainer", _1: false);
				DramaAttachType  = DramaAttachType.Self;
				dramaPlayEfx.TryGet("attachType", ref );
				dramaPlayEfx.SetOwnerActorId((!(m_attacker == null)) ? m_attacker.ActorId : 0);
				Grid2D _2;
				switch ()
				{
				case DramaAttachType.Self:
					dramaPlayEfx.AddActorId(m_attackProcess.m_owner._0024EbC());
					break;
				case DramaAttachType.Enemy:
					dramaPlayEfx.AddActorIdList(m_targetActorIdList);
					break;
				case DramaAttachType.TargetActor:
					HandleTargetActorOrProtector(dramaPlayEfx, _1: false);
					break;
				case DramaAttachType.TargetPos:
					if (TryGetTarPos(out _2))
					{
						dramaPlayEfx.AddTargetPos(_2);
						dramaPlayEfx.SetOwnerActorId((!(m_attacker == null)) ? m_attacker.ActorId : 0);
					}
					break;
				case DramaAttachType.TargetPos2:
					if (TryGetTarPos(out _2, _1: true))
					{
						dramaPlayEfx.AddTargetPos(_2);
						dramaPlayEfx.SetOwnerActorId((!(m_attacker == null)) ? m_attacker.ActorId : 0);
					}
					else
					{
						dramaPlayEfx.Set("mute", _1: true);
					}
					break;
				case DramaAttachType.TeleportPos:
					if (TryGetTeleportPos(out _2))
					{
						dramaPlayEfx.AddTargetPos(_2);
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
					if (TryGetTarPos(out _2))
					{
						SceneActorBase sceneActorNearGrid = BattleSceneActorManager.Instance.GetSceneActorNearGrid(_2);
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
						dramaPlayEfx.AddActorId(m_hitProcessList.get_Item(k).m_owner._0024EbC());
					}
					for (int l = 0; l < m_healProcessList.Count; l++)
					{
						dramaPlayEfx.AddActorId(m_healProcessList.get_Item(l).m_owner._0024EbC());
					}
					for (int m = 0; m < m_otherProcessList.Count; m++)
					{
						dramaPlayEfx.AddActorId(m_otherProcessList.get_Item(m).m_owner._0024EbC());
					}
					break;
				}
				case DramaAttachType.TargetExchangeActor:
					if (m_attackAdapter != null && m_attackAdapter.FindActionProcess<ActionProcessExchangePosition>() != null)
					{
						BattleActorChar targetActor = m_attackAdapter.FindActionProcess<ActionProcessExchangePosition>().TargetActor;
						if (targetActor != null)
						{
							int num4 = targetActor._0024EbC();
							dramaPlayEfx.AddActorId(num4);
						}
					}
					break;
				case DramaAttachType.TargetActorOrProtector:
					HandleTargetActorOrProtector(dramaPlayEfx, _1: true);
					break;
				case DramaAttachType.SelfPos:
					dramaPlayEfx.AddTargetPos(m_attackProcess.m_owner._0024pbC());
					break;
				}
			}
			else
			{
				dramaPlayEfx.Set("mute", _1: true);
			}
			dramaPlayEfx.ParseData();
		}
		m_extraAddedDramaPlayEfxList.Clear();
	}

	private void HandleTargetActorOrProtector(DramaPlayEfx _1, bool _1)
	{
		Grid2D? grid2D = null;
		Grid2D? grid2D2;
		Grid2D grid2D3;
		if (m_skillAdapter != null)
		{
			grid2D = m_skillAdapter.destLocation;
		}
		else if (m_attackAdapter != null && m_attackAdapter.attackProcess != null)
		{
			grid2D = m_attackAdapter.attackProcess.m_centerGridForSeveralAoeSkill;
			grid2D2 = grid2D;
			grid2D3 = Grid2D.Null;
			if (grid2D2.HasValue && (!grid2D2.HasValue || Grid2D._0024ZEb(grid2D2.GetValueOrDefault(), grid2D3)))
			{
				grid2D = m_attackAdapter.attackProcess.m_centerEfxGridForSeveralAoeSkill;
			}
		}
		if (grid2D.HasValue)
		{
			grid2D2 = grid2D;
			grid2D3 = Grid2D.Null;
			if (!grid2D2.HasValue || (grid2D2.HasValue && !Grid2D._0024ZEb(grid2D2.GetValueOrDefault(), grid2D3)))
			{
				goto IL_0115;
			}
		}
		if (m_skillAdapterForTarget != null)
		{
			if (_1 && m_skillAdapterForTarget.realHitter != null)
			{
				_1.AddActorId(m_skillAdapterForTarget.realHitter.ActorId);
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
		grid2D3 = Grid2D.Null;
		if (!grid2D2.HasValue || (grid2D2.HasValue && Grid2D._0024afb(grid2D2.GetValueOrDefault(), grid2D3)))
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(grid2D.Value, ActorType.Actor);
			if (sceneActor != null)
			{
				_1.AddActorId(sceneActor.ActorId);
			}
			else
			{
				_1.AddTargetPos(grid2D.Value);
			}
			_1.SetOwnerActorId(m_attacker.ActorId);
		}
	}

	private void HandleDramaSpawnProjectile(DramaSpawnProjectile _1)
	{
		if (_1.m_readyMadeOnHitType == DramaOnHitType.Other)
		{
			m_dramaSpawnProjectileOtherList.Add(_1);
		}
		else if (_1.m_readyMadeOnHitType == DramaOnHitType.Heal)
		{
			m_dramaSpawnProjectileHealList.Add(_1);
		}
		else
		{
			m_dramaSpawnProjectileDamageList.Add(_1);
		}
	}

	private void HandleDramaPlayAnimation(DramaPlayAnimation _1)
	{
		if (_1.Tag.StartsWith("enemy"))
		{
			foreach (ActionProcessOnHit hitProcess in m_hitProcessList)
			{
				SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(hitProcess.m_owner._0024EbC());
				bool flag = (hitProcess.m_damageInfo.m_damageFlag & 2) > 0;
				_1.actor = sceneActor;
				_1.path = ConstDefine.m_dummyStateName;
				_1.replaceName = ConstDefine.m_combatPreOnHitAttackClipName;
				bool flag2 = false;
				BattleSceneActor battleSceneActor = sceneActor as BattleSceneActor;
				if (battleSceneActor != null)
				{
					flag2 = battleSceneActor.IsStun;
				}
				_1.isMute = (sceneActor == null) | flag | flag2;
			}
			return;
		}
		_1.actor = m_attacker;
		_1.path = ConstDefine.m_dummyStateName;
		_1.blendIdleTrigger = m_attackAdapter.needBlendTriggerOnEnd && m_dramaBehavior != null && m_dramaBehavior.ReturnToIdle;
		if (m_attackAdapter.isFastPerformance)
		{
			_1.validTime = 0f;
		}
	}

	private void HandleDramaPlayUnityTimeline(DramaPlayUnityTimeline _1)
	{
		if (_1.DramaAttachType == DramaAttachType.Self)
		{
			_1.Set("actorRoot", m_attacker.gameObject);
		}
		else if (m_attackAdapter.skillAdapter != null)
		{
			_1.AttackGrid = m_attackAdapter.skillAdapter.skillHead.m_destLocation;
		}
		else
		{
			_1.AttackGrid = m_attacker.BattleActorInfo.RawLocation;
		}
		_1.ParseData();
	}

	private void HandleDramaSkillPullScreen(DramaSkillPullScreen _1)
	{
		bool flag = true;
		bool flag2 = true;
		if (_1.Tag == "StaticMode")
		{
			flag2 = false;
		}
		else if (_1.Tag == "StaticId")
		{
			flag = false;
		}
		else if (_1.Tag == "StaticModeAndId")
		{
			flag2 = false;
			flag = false;
		}
		if (flag)
		{
			_1.Set(m_attackAdapter.isSkillPullScreen ? "skillId" : "buffId", m_attackAdapter.pullScreenId);
		}
		if (flag2)
		{
			_1.Set("useBig", m_attackAdapter.isSkillPullScreen);
		}
		_1.Set("characterId", m_attacker.CharacterId);
		_1.Set("actorId", m_attacker.ActorId);
		_1.Set("processType", m_attackProcess.Type);
		_1.ParseData();
	}

	private void HandleDramaPlayMorphAnimation(DramaPlayMorphAnimation _1)
	{
		_1.SetActor(m_attacker);
	}

	private void HandleDramaCameraShake(DramaCameraShake _1)
	{
		if (m_hitProcessList.Find((ActionProcessOnHit actionProcessOnHit) => (actionProcessOnHit.m_damageInfo.m_damageFlag & 2) > 0) != null)
		{
			_1.Set("mute", _1: true);
			_1.ParseData();
		}
	}

	private void HandleDramaChangeActorState(DramaChangeActorState _1)
	{
		_1.gridPos = m_skillAdapter.destLocation;
		_1.ParseData();
	}

	private void HandleDramaCameraFocusGrid(DramaCameraFocusGrid _1)
	{
		bool _2 = false;
		switch (_1.targetType)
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
				Grid2D _3 = default;
				GetNearestProcesssActor(m_hitProcessList, rawLocation, ref _3, ref _2);
				GetNearestProcesssActor(m_healProcessList, rawLocation, ref _3, ref _2);
				GetNearestProcesssActor(m_otherProcessList, rawLocation, ref _3, ref _2);
				_1.targetPos = _3;
			}
			break;
		}
		case DramaCameraFocusGrid.TargetType.SkillDestGrid:
			if (m_skillAdapter != null)
			{
				_1.targetPos = m_skillAdapter.destLocation;
				_2 = true;
			}
			break;
		case DramaCameraFocusGrid.TargetType.TeleportPos:
			_2 = TryGetTeleportPos(out _1.targetPos);
			break;
		case DramaCameraFocusGrid.TargetType.NextOnHitTarget:
			_2 = true;
			break;
		case DramaCameraFocusGrid.TargetType.Self:
			if (m_attacker != null && m_attacker.BattleActorInfo != null)
			{
				_1.targetPos = m_attacker.BattleActorInfo.RawLocation;
				_2 = true;
			}
			break;
		}
		if (!_2)
		{
			_1.isMute = true;
		}
	}

	private void HandleDramaMoveTimelineObjPos(DramaMoveTimelineObjPos _1)
	{
		bool flag = false;
		if (m_skillAdapter != null && _1.targetType == DramaMoveTimelineObjPos.TargetType.SkillDestGrid)
		{
			_1.targetPos = m_skillAdapter.destLocation;
			flag = true;
		}
		if (!flag)
		{
			_1.isMute = true;
		}
	}

	private void HandleDramaLookAtNearActor(DramaLookAtNearActor _1)
	{
		if (TryGetTarPos(out var _2))
		{
			_1.actorId = m_attacker.ActorId;
			_1.targetGrid = _2;
			_1.isMute = false;
		}
		else
		{
			_1.isMute = true;
		}
	}

	private void HandleDramaLookAtTarget(DramaLookAtTarget _1)
	{
		Grid2D _2 = Grid2D.Null;
		bool flag = false;
		switch (_1.lookAtType)
		{
		case DramaLookAtType.TargetPos:
			flag = TryGetTarPos(out _2);
			break;
		case DramaLookAtType.TeleportPos:
			flag = TryGetTeleportPos(out _2);
			break;
		case DramaLookAtType.TargetPos2:
			if (m_skillAdapter != null)
			{
				_2 = m_skillAdapter.destLocation2;
				flag = true;
			}
			break;
		}
		if (flag)
		{
			_1.actorId = m_attacker.ActorId;
			_1.targetGrid = _2;
			_1.isMute = false;
		}
		else
		{
			_1.isMute = true;
		}
	}

	private void HandleDramaPlayPhantom(DramaPlayPhantom _1)
	{
		GameObject _2 = null;
		_1.TryGet("root", ref _2);
		if (_2 == null)
		{
			PhantomSpawner componentInChildren = m_attacker.transform.GetComponentInChildren<PhantomSpawner>();
			if (componentInChildren != null)
			{
				_1.Set("root", componentInChildren.gameObject);
				_1.ParseData();
			}
		}
	}

	private void HandleDramaActorAttachBase(DramaActorAttachBase _1)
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
				if (moveProcess.m_owner._0024EbC() == num)
				{
					_1.AddPos(num, moveProcess.m_location);
					break;
				}
			}
		}
	}

	private void HandleDramaHideGameObject(DramaHideGameObject _1)
	{
		GameObject _2 = null;
		_1.TryGet("GameObject", ref _2);
		if (!(_2 != null))
		{
			DramaAttachType _3 = DramaAttachType.Self;
			_1.TryGet("attachType", ref _3);
			if (_3 == DramaAttachType.Self)
			{
				_1.Set("GameObject", (m_attacker != null) ? m_attacker.gameObject : null);
			}
		}
	}

	private void PlayMasterSummonLinkEffects(string _1)
	{
		ClearMasterSummonLinkEffects();
		string[] array = (_1 ?? string.Empty).Split('/');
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
				list.Add(actionProcessSummon.m_actor._0024pbC());
				if (Grid2D._0024ZEb(grid2D, Grid2D.Null))
				{
					grid2D = actionProcessSummon.m_faced ?? actionProcessSummon.m_actor._0024pbC();
				}
			}
		}
		if (list.Count >= 2)
		{
			int num = list.Min((Grid2D grid2D3) => grid2D3.X);
			int num2 = list.Max((Grid2D grid2D3) => grid2D3.X);
			int num3 = list.Min((Grid2D grid2D3) => grid2D3.Y);
			int num4 = list.Max((Grid2D grid2D3) => grid2D3.Y);
			Grid2D grid2D2 = new Grid2D((grid2D.X == num) ? num2 : num, (grid2D.Y == num3) ? num4 : num3);
			if (num == num2 || num3 == num4)
			{
				m_masterSummonLinkEffectIds.Add(PlayLinkEffect(result2, grid2D, grid2D2, grid2D));
				return;
			}
			m_masterSummonLinkEffectIds.Add(PlayLinkEffect(result, grid2D, grid2D2, new Grid2D(grid2D2.X, grid2D.Y)));
			m_masterSummonLinkEffectIds.Add(PlayLinkEffect(result, grid2D, grid2D2, new Grid2D(grid2D.X, grid2D2.Y)));
		}
	}

	private long PlayLinkEffect(int _1, Grid2D _1, Grid2D _1, Grid2D _1)
	{
		ConfigDataBattleMapInfo battleMapInfo = Singleton<BattleSceneManager>.Instance.BattleMapInfo;
		Vector3 physicsPosition = SceneUtility.GetPhysicsPosition(battleMapInfo.GetPosFollowGrid2D(_1));
		Vector3 vector = battleMapInfo.GetPosFollowGrid2D(_1) - physicsPosition;
		Vector3 vector2 = battleMapInfo.GetPosFollowGrid2D(_1) - physicsPosition;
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
			EfxId = _1,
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

	private void HandleDramaCallFunction(DramaCallFunction _1)
	{
		if (_1.Tag == "MasterSummonLink")
		{
			_1.SetAction(delegate
			{
				PlayMasterSummonLinkEffects(_1.Param);
			});
		}
		else if (_1.Tag == "MasterSummonLinkEnd")
		{
			_1.SetAction(delegate
			{
				ClearMasterSummonLinkEffects();
			});
		}
		else if (_1.Tag == "Dead")
		{
			_1.SetAction(delegate
			{
				m_attacker.IsDead = true;
			});
		}
		else if (_1.Tag == "CombatShow")
		{
			_1.SetAction(delegate
			{
				if (m_attacker.SceneActorMaterialHandle != null)
				{
					m_attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.PositiveSwitch2CombatScene;
				}
			});
		}
		else if (_1.Tag == "CombatHide")
		{
			_1.SetAction(delegate
			{
				if (m_attacker.SceneActorMaterialHandle != null)
				{
					m_attacker.SceneActorMaterialHandle.IsSwitch2Combat = SceneActorMaterialHandle.Switch2CombatState.Switch2BattleScene;
				}
			});
		}
		else
		{
			if (!(_1.Tag == "Hide"))
			{
				return;
			}
			_1.SetAction(delegate
			{
				if (m_attacker.SceneActorMaterialHandle != null)
				{
					m_attacker.SceneActorMaterialHandle.Transparent = SceneActorMaterialHandle.TransparentStruct.ImmediatelyHide;
				}
			});
		}
	}

	private void AddRangeToDramaList<T>(List<T> _1, List<DramaBase> _1) where T : DramaBase
	{
		for (int i = 0; i < _1.Count; i++)
		{
			_1.Add(_1.get_Item(i));
		}
	}

	private void GetNearestProcesssActor(IList _1, Grid2D _1, ref Grid2D _1, ref bool _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			int num = (_1.get_Item(i) as ActionProcess).m_owner._0024EbC();
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(num);
			if (!(sceneActor == null) && sceneActor.BattleActorInfo != null)
			{
				Grid2D rawLocation = sceneActor.BattleActorInfo.RawLocation;
				if (!_1)
				{
					_1 = true;
					_1 = rawLocation;
				}
				else if (Grid2D._0024YEb(_1, rawLocation) < Grid2D._0024YEb(_1, _1))
				{
					_1 = rawLocation;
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

	private ActionProcess TransferActionProcessFromOther(ProcessType _1)
	{
		for (int i = 0; i < m_otherProcessList.Count; i++)
		{
			ActionProcess actionProcess = m_otherProcessList.get_Item(i);
			if (actionProcess.Type == _1)
			{
				m_otherProcessList.RemoveAt(i);
				return actionProcess;
			}
		}
		return null;
	}

	private bool TryGetTarPos(out Grid2D _1, bool _1 = false)
	{
		if (!_1 && m_skillInfo != null && m_skillInfo.SkillFuncType == SkillFuncType.SkillFuncType_RushAndReverseAttack && m_attackProcess != null && Grid2D._0024afb(m_attackProcess.m_lookAtTargetGrid, Grid2D.Null))
		{
			_1 = m_attackProcess.m_lookAtTargetGrid;
			return true;
		}
		if (m_skillAdapter != null)
		{
			if (_1)
			{
				_1 = m_skillAdapter.destLocation2;
				return Grid2D._0024afb(_1, Grid2D.Null);
			}
			_1 = m_skillAdapter.destLocation;
			return true;
		}
		if (_1)
		{
			_1 = Grid2D.Null;
			return false;
		}
		if (TryGetTeleportPos(out _1))
		{
			return true;
		}
		if (m_attackProcess != null && Grid2D._0024afb(m_attackProcess.m_lookAtTargetGrid, Grid2D.Null))
		{
			_1 = m_attackProcess.m_lookAtTargetGrid;
			return true;
		}
		if (m_targetActorIdList.Count > 0)
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(m_targetActorIdList.get_Item(0));
			if (sceneActor != null && sceneActor.BattleActorInfo != null)
			{
				_1 = sceneActor.BattleActorInfo.BattleActor._0024pbC();
				return true;
			}
		}
		_1 = Grid2D.Null;
		return false;
	}

	private bool TryGetTeleportPos(out Grid2D _1)
	{
		if (m_attackAdapter != null)
		{
			ActionProcessTeleport actionProcessTeleport = m_attackAdapter.FindActionProcess<ActionProcessTeleport>();
			if (actionProcessTeleport != null)
			{
				_1 = actionProcessTeleport.m_destLocation;
				return true;
			}
		}
		_1 = Grid2D.Null;
		return false;
	}

	private void SeperateDamageList(DamageInfo _1, int _1)
	{
		int showDamage = _1.m_showDamage;
		int num = _1.m_damage;
		int num2 = _1.m_shieldDamage;
		int num3 = showDamage;
		int num4 = 0;
		for (int i = 0; i < _1; i++)
		{
			num4 += m_hitBehaviourInfoList.GetValueSafely(i, HitBehaviourInfo.defaultValue).damageWeight;
		}
		for (int j = 0; j < _1; j++)
		{
			HitBehaviourInfo valueSafely = m_hitBehaviourInfoList.GetValueSafely(j, HitBehaviourInfo.defaultValue);
			bool flag = j == _1 - 1;
			float num5 = (float)valueSafely.damageWeight / (float)num4;
			int num6 = ((!flag) ? Mathf.FloorToInt((float)_1.m_showDamage * num5) : num3);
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
			valueSafely.extraHpBarCurIndex = _1.m_extraHpBarCurIndex;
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

	private bool CheckFirstHit(int _1)
	{
		m_hitCursorMap.TryGetValue(_1, out var value);
		return value == 0;
	}

	private bool CheckLastHit(int _1)
	{
		m_hitCountMap.TryGetValue(_1, out var value);
		m_hitCursorMap.TryGetValue(_1, out var value2);
		return value2 == value - 1;
	}

	private int GetCurrentHit(int _1)
	{
		m_hitCursorMap.TryGetValue(_1, out var value);
		return value;
	}

	private void OnHitDramaHandleStart(int _1)
	{
		m_hitCursorMap.TryGetValue(_1, out var value);
		value++;
		m_hitCursorMap.set_Item(_1, value);
	}

	private void CollectTargetActorIds()
	{
		m_targetActorIdList.AddRange(m_attackProcess._0024kZA());
		CollectTargetActorIds(m_hitProcessList);
		CollectTargetActorIds(m_healProcessList);
		CollectTargetActorIds(m_otherProcessList);
	}

	private void CollectTargetActorIds(IList _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			if (_1.get_Item(i) is ActionProcess { m_owner: not null } actionProcess)
			{
				int item = actionProcess.m_owner._0024EbC();
				if (!m_targetActorIdList.Contains(item))
				{
					m_targetActorIdList.Add(item);
				}
			}
		}
	}

	private void AddExtraDrama(DramaTimeline _1)
	{
		if (m_dramaBehavior == null)
		{
			return;
		}
		DramaSequence dramaSequence = null;
		DramaParallel dramaParallel = null;
		DramaSkillPullScreen dramaSkillPullScreen = _1.FindDrama<DramaSkillPullScreen>();
		if (dramaSkillPullScreen != null)
		{
			dramaSequence = dramaSkillPullScreen.Seq;
			dramaParallel = _1.FindParallelContains(dramaSkillPullScreen);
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

	private void AddDramaEfx(DramaSequence _1, int _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		if (configDataCharacterEffectInfo != null)
		{
			DramaPlayEfx dramaPlayEfx = (DramaPlayEfx)_1.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
			InitDramaEfx(dramaPlayEfx, configDataCharacterEffectInfo);
		}
	}

	private void AddDramaEfx(DramaParallel _1, int _1)
	{
		ConfigDataCharacterEffectInfo configDataCharacterEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterEffectInfo(_1);
		if (configDataCharacterEffectInfo != null)
		{
			DramaPlayEfx dramaPlayEfx = (DramaPlayEfx)_1.CreateDrama(DramaBase.E_DramaType.E_PlayEfx);
			InitDramaEfx(dramaPlayEfx, configDataCharacterEffectInfo);
		}
	}

	private void InitDramaEfx(DramaPlayEfx _1, ConfigDataCharacterEffectInfo _1)
	{
		_1.Set("mode", 1);
		_1.Set("efxId", _1.ID);
		_1.Set("addActorContainer", _1: false);
		if (_1.HoldTime > float.Epsilon)
		{
			_1.Set("duration", _1.HoldTime);
		}
		_1.Set("addActorContainer", _1: false);
		_1.AddActorId(m_attacker.ActorId);
		_1.SetOwnerActorId(m_attacker.ActorId);
		_1.ParseData();
		m_extraAddedDramaPlayEfxList.Add(_1);
	}

	private ProcessClip SetDramaStartCallBack(DramaOnHit _1, int _1)
	{
		ManualEndProcessClip manualEndClip = Singleton<ClassPoolManager>.Instance.Fetch<ManualEndProcessClip>();
		ManualEndProcessClip manualEndProcessClip = manualEndClip;
		manualEndProcessClip.actionOnEnd = (Action<ProcessClip>)Delegate.Combine(manualEndProcessClip.actionOnEnd, (Action<ProcessClip>)delegate
		{
			OnHitDramaHandleStart(_1);
		});
		manualEndClip.diagnosticDrama = _1;
		manualEndClip.diagnosticWaitEvent = "OnHit.Start";
		_1.SetStartCallBack(() =>
		{
			if (!manualEndClip.isStart && manualEndClip.canStart)
			{
				manualEndClip.Start();
			}
			manualEndClip.End();
		});
		return manualEndClip;
	}

	private ProcessClip SetDramaStartCallBack(DramaOnHit _1)
	{
		ManualEndProcessClip manualEndClip = Singleton<ClassPoolManager>.Instance.Fetch<ManualEndProcessClip>();
		manualEndClip.diagnosticDrama = _1;
		manualEndClip.diagnosticWaitEvent = "OnHit.Start";
		_1.SetStartCallBack(() =>
		{
			if (!manualEndClip.isStart && manualEndClip.canStart)
			{
				manualEndClip.Start();
			}
			manualEndClip.End();
		});
		return manualEndClip;
	}

	private ProcessClip SetDramaEndCallBack(DramaPassiveMove _1)
	{
		ManualEndProcessClip manualEndProcessClip = Singleton<ClassPoolManager>.Instance.Fetch<ManualEndProcessClip>();
		manualEndProcessClip.diagnosticDrama = _1;
		manualEndProcessClip.diagnosticWaitEvent = "PassiveMove.Finish";
		_1.SetFinishCallBack(manualEndProcessClip.End);
		return manualEndProcessClip;
	}

	private void AddHanledProcess(ActionProcess _1)
	{
		if (!m_handledProcessList.Contains(_1))
		{
			m_handledProcessList.Add(_1);
		}
	}

	public bool IsProcessHandled(ActionProcess _1)
	{
		return m_handledProcessList.Contains(_1);
	}
}
