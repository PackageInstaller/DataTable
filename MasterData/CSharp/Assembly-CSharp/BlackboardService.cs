using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Pool;

public class BlackboardService : BaseService, IServiceUpdate, IService
{
	public enum EBlackboardValueType
	{
		Int,
		Float,
		Bool,
		Vector3,
		Entity
	}

	public abstract class VariableWrapper
	{
		public ulong uuid;

		public int treeId;
	}

	public class VariableWrapper<T> : VariableWrapper, IClass
	{
		public readonly Action<T> onValueChanged;

		public Variable<T> variable;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public VariableWrapper()
		{
			onValueChanged = OnValueChanged;
		}

		public void OnReset()
		{
			uuid = 0uL;
			treeId = 0;
			variable = null;
		}

		public void OnValueChanged(T value)
		{
			ServiceProxy.Instance.Get<BlackboardService>().ProcessValueChanged(this, value);
		}
	}

	private Dictionary<ulong, List<VariableWrapper>> m_variableListeners = new Dictionary<ulong, List<VariableWrapper>>();

	private Dictionary<ulong, List<VariableWrapper>> m_variableChanges = new Dictionary<ulong, List<VariableWrapper>>();

	private Dictionary<ulong, List<BlackboardValue>> m_syncedBlackboardValues = new Dictionary<ulong, List<BlackboardValue>>();

	private List<ulong> m_btRunning;

	private uint updateCount;

	public float updateFrequency => 0.333f;

	public override void InitService()
	{
		base.InitService();
	}

	public void AddListener(EntityHandle entityHandle, BehaviourTree tree, int treeId = 0)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null || tree == null || tree.blackboard == null)
		{
			return;
		}
		using (new ProfilerScopeName("BlackboardService::AddListener"))
		{
			if (tree.blackboard.variables.Count > 0)
			{
				if (!m_variableListeners.TryGetValue(entity.data.UUID, out var value))
				{
					value = CollectionPool<List<VariableWrapper>, VariableWrapper>.Get();
					m_variableListeners.Add(entity.data.UUID, value);
				}
				foreach (KeyValuePair<string, Variable> variable6 in tree.blackboard.variables)
				{
					Variable value2 = variable6.Value;
					VariableWrapper variableWrapper = null;
					if (!(value2 is Variable<int> variable))
					{
						if (!(value2 is Variable<float> variable2))
						{
							if (!(value2 is Variable<bool> variable3))
							{
								if (!(value2 is Variable<Vector3> variable4))
								{
									if (value2 is Variable<EntityWrap> variable5)
									{
										VariableWrapper<EntityWrap> variableWrapper2 = ClassManager.Get<VariableWrapper<EntityWrap>>();
										variableWrapper2.variable = variable5;
										variable5.onTypedValueChanged += variableWrapper2.onValueChanged;
										variableWrapper = variableWrapper2;
									}
								}
								else
								{
									VariableWrapper<Vector3> variableWrapper3 = ClassManager.Get<VariableWrapper<Vector3>>();
									variableWrapper3.variable = variable4;
									variable4.onTypedValueChanged += variableWrapper3.onValueChanged;
									variableWrapper = variableWrapper3;
								}
							}
							else
							{
								VariableWrapper<bool> variableWrapper4 = ClassManager.Get<VariableWrapper<bool>>();
								variableWrapper4.variable = variable3;
								variable3.onTypedValueChanged += variableWrapper4.onValueChanged;
								variableWrapper = variableWrapper4;
							}
						}
						else
						{
							VariableWrapper<float> variableWrapper5 = ClassManager.Get<VariableWrapper<float>>();
							variableWrapper5.variable = variable2;
							variable2.onTypedValueChanged += variableWrapper5.onValueChanged;
							variableWrapper = variableWrapper5;
						}
					}
					else
					{
						VariableWrapper<int> variableWrapper6 = ClassManager.Get<VariableWrapper<int>>();
						variableWrapper6.variable = variable;
						variable.onTypedValueChanged += variableWrapper6.onValueChanged;
						variableWrapper = variableWrapper6;
					}
					if (variableWrapper != null)
					{
						variableWrapper.uuid = entity.data.UUID;
						variableWrapper.treeId = treeId;
						value.Add(variableWrapper);
					}
				}
			}
			foreach (Node node in tree.GetGraphSource().nodes)
			{
				if (node is SubTree subTree)
				{
					AddListener(entityHandle, subTree.subGraph, node.ID);
					break;
				}
			}
		}
	}

	public void RemoveListener(EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		using (new ProfilerScopeName("BlackboardService::RemoveListener"))
		{
			if (m_variableListeners.TryGetValue(entity.data.UUID, out var value))
			{
				foreach (VariableWrapper item in value)
				{
					if (!(item is VariableWrapper<int> variableWrapper))
					{
						if (!(item is VariableWrapper<float> variableWrapper2))
						{
							if (!(item is VariableWrapper<bool> variableWrapper3))
							{
								if (!(item is VariableWrapper<Vector3> variableWrapper4))
								{
									if (item is VariableWrapper<EntityWrap> variableWrapper5)
									{
										variableWrapper5.variable.onTypedValueChanged -= variableWrapper5.onValueChanged;
										ClassManager.Free(variableWrapper5);
									}
									else
									{
										MJLog.LogError("BlackboardService::RemoveListener not implement: {0}", item.GetType().Name, ELogModule.ServiceProxy);
									}
								}
								else
								{
									variableWrapper4.variable.onTypedValueChanged -= variableWrapper4.onValueChanged;
									ClassManager.Free(variableWrapper4);
								}
							}
							else
							{
								variableWrapper3.variable.onTypedValueChanged -= variableWrapper3.onValueChanged;
								ClassManager.Free(variableWrapper3);
							}
						}
						else
						{
							variableWrapper2.variable.onTypedValueChanged -= variableWrapper2.onValueChanged;
							ClassManager.Free(variableWrapper2);
						}
					}
					else
					{
						variableWrapper.variable.onTypedValueChanged -= variableWrapper.onValueChanged;
						ClassManager.Free(variableWrapper);
					}
				}
				value.Clear();
				CollectionPool<List<VariableWrapper>, VariableWrapper>.Release(value);
				m_variableListeners.Remove(entity.data.UUID);
			}
			if (m_variableChanges.TryGetValue(entity.data.UUID, out var value2))
			{
				value2.Clear();
				CollectionPool<List<VariableWrapper>, VariableWrapper>.Release(value2);
				m_variableChanges.Remove(entity.data.UUID);
			}
		}
	}

	public void AddSyncedBlackboardValues(ulong uuid, List<BlackboardValue> values)
	{
		if (values != null && values.Count != 0)
		{
			if (m_syncedBlackboardValues.TryGetValue(uuid, out var value))
			{
				value.Clear();
			}
			else
			{
				value = CollectionPool<List<BlackboardValue>, BlackboardValue>.Get();
				m_syncedBlackboardValues.Add(uuid, value);
			}
			value.AddRange(values);
		}
	}

	public void SyncBlackboard(EntityHandle entityHandle, BehaviourTree tree)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (m_syncedBlackboardValues.TryGetValue(entity.data.UUID, out var value))
		{
			using (new ProfilerScopeName("BlackboardService::SyncBlackboard"))
			{
				DoSyncBlackboard(value, tree);
				value.Clear();
				CollectionPool<List<BlackboardValue>, BlackboardValue>.Release(value);
				m_syncedBlackboardValues.Remove(entity.data.UUID);
			}
		}
	}

	private void DoSyncBlackboard(List<BlackboardValue> values, BehaviourTree tree, int treeId = 0)
	{
		if (tree == null || values == null)
		{
			return;
		}
		if (tree.blackboard != null)
		{
			for (int num = values.Count - 1; num >= 0; num--)
			{
				BlackboardValue blackboardValue = values.get_Item(num);
				if (blackboardValue.treeId == treeId)
				{
					SetVariableValue(tree.blackboard, blackboardValue);
					values.RemoveAt(num);
				}
			}
		}
		if (values.Count > 0)
		{
			foreach (Node node in tree.GetGraphSource().nodes)
			{
				if (node is SubTree subTree)
				{
					DoSyncBlackboard(values, subTree.subGraph, node.ID);
					break;
				}
			}
		}
		if (values.Count > 0)
		{
			MJLog.LogError("BlackboardService::SyncBlackboard not all values are processed: {0}", values.Count, ELogModule.ServiceProxy);
		}
	}

	private void SetVariableValue(IBlackboard blackboard, BlackboardValue value)
	{
		if (blackboard.variables.TryGetValue(value.name, out var value2))
		{
			if (!(value2 is Variable<int> variable))
			{
				if (!(value2 is Variable<float> variable2))
				{
					if (!(value2 is Variable<bool> variable3))
					{
						if (!(value2 is Variable<Vector3> variable4))
						{
							if (value2 is Variable<EntityWrap> variable5)
							{
								AliveEntity aliveEntityByUUID = BaseService.GetAliveEntityByUUID(value.entityValue);
								if (aliveEntityByUUID != null)
								{
									variable5.value = new EntityWrap
									{
										entity = aliveEntityByUUID.BindHandle
									};
								}
							}
							else
							{
								MJLog.LogError("BlackboardService::SetVariableValue not implement: {0}", value2.GetType().Name, ELogModule.ServiceProxy);
							}
						}
						else
						{
							variable4.value = value.vector3Value.ToClientPos();
						}
					}
					else
					{
						variable3.value = value.boolValue;
					}
				}
				else
				{
					variable2.value = Converter.ToFloat(value.intValue);
				}
			}
			else
			{
				variable.value = value.intValue;
			}
		}
		else
		{
			MJLog.LogError("BlackboardService::SetVariableValue variable not found: {0}", value.name, ELogModule.ServiceProxy);
		}
	}

	public void ProcessValueChanged<T>(VariableWrapper<T> variableWrapper, T value)
	{
		if (!m_variableChanges.TryGetValue(variableWrapper.uuid, out var value2))
		{
			value2 = CollectionPool<List<VariableWrapper>, VariableWrapper>.Get();
			m_variableChanges.Add(variableWrapper.uuid, value2);
		}
		if (!value2.Contains(variableWrapper))
		{
			value2.Add(variableWrapper);
		}
	}

	public void TrySetBTRunning(EntityHandle handle)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		if (entity != null)
		{
			if (m_btRunning == null)
			{
				m_btRunning = new List<ulong>();
			}
			if (!m_btRunning.Contains(entity.data.UUID))
			{
				m_btRunning.Add(entity.data.UUID);
			}
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (AzurWorld.Instance.IsMulitPlayerOnlineMode && m_variableChanges.Count > 0)
		{
			using (new ProfilerScopeName("BlackboardService.CSProtoBlackboardUpdate"))
			{
				CSBlackboardUpdate cSBlackboardUpdate = ProtoFactory.Get<CSBlackboardUpdate>();
				foreach (KeyValuePair<ulong, List<VariableWrapper>> variableChange in m_variableChanges)
				{
					List<VariableWrapper> value = variableChange.Value;
					if (value.Count == 0)
					{
						continue;
					}
					BlackboardUpdate blackboardUpdate = ProtoFactory.Get<BlackboardUpdate>();
					blackboardUpdate.uuid = variableChange.Key;
					foreach (VariableWrapper item in value)
					{
						BlackboardValue blackboardValue = ProtoFactory.Get<BlackboardValue>();
						blackboardUpdate.values.Add(blackboardValue);
						blackboardValue.treeId = item.treeId;
						if (!(item is VariableWrapper<int> variableWrapper))
						{
							if (!(item is VariableWrapper<float> variableWrapper2))
							{
								if (!(item is VariableWrapper<bool> variableWrapper3))
								{
									if (!(item is VariableWrapper<Vector3> variableWrapper4))
									{
										if (item is VariableWrapper<EntityWrap> variableWrapper5)
										{
											blackboardValue.name = variableWrapper5.variable.name;
											blackboardValue.type = 4;
											EntityHandle entity = variableWrapper5.variable.value.entity;
											if (entity != null && entity.entity is AliveEntity aliveEntity)
											{
												blackboardValue.entityValue = aliveEntity.data.UUID;
											}
										}
										else
										{
											MJLog.LogError("BlackboardService::Update not implement: {0}", item.GetType().Name, ELogModule.ServiceProxy);
										}
									}
									else
									{
										blackboardValue.name = variableWrapper4.variable.name;
										blackboardValue.type = 3;
										blackboardValue.vector3Value = variableWrapper4.variable.value.ToServerPos();
									}
								}
								else
								{
									blackboardValue.name = variableWrapper3.variable.name;
									blackboardValue.type = 2;
									blackboardValue.SetBoolValue(variableWrapper3.variable.value);
								}
							}
							else
							{
								blackboardValue.name = variableWrapper2.variable.name;
								blackboardValue.type = 1;
								blackboardValue.SetIntValue(Converter.ToInt(variableWrapper2.variable.value));
							}
						}
						else
						{
							blackboardValue.name = variableWrapper.variable.name;
							blackboardValue.type = 0;
							blackboardValue.SetIntValue(variableWrapper.variable.value);
						}
					}
					value.Clear();
					CollectionPool<List<VariableWrapper>, VariableWrapper>.Release(value);
					cSBlackboardUpdate.infos.Add(blackboardUpdate);
				}
				m_variableChanges.Clear();
				NetManager.SendMessage(CSProtoIDType.CSProtoBlackboardUpdate, cSBlackboardUpdate, null, isMask: false);
			}
		}
		if (updateCount++ % 2 == 1 && m_btRunning != null && m_btRunning.Count > 0)
		{
			using (new ProfilerScopeName("BlackboardService.CSProtoKiboDuelBTTreeRunning"))
			{
				CSKiboDuelBTTreeRunning cSKiboDuelBTTreeRunning = ProtoFactory.Get<CSKiboDuelBTTreeRunning>();
				cSKiboDuelBTTreeRunning.guids = m_btRunning.ToArray();
				NetManager.SendMessage(CSProtoIDType.CSProtoKiboDuelBTTreeRunning, cSKiboDuelBTTreeRunning, null, isMask: false);
				m_btRunning.Clear();
			}
		}
	}

	public void ClearPauseData()
	{
	}

	public override void Dispose()
	{
		base.Dispose();
		m_variableListeners.Clear();
		m_variableChanges.Clear();
		m_syncedBlackboardValues.Clear();
	}
}
