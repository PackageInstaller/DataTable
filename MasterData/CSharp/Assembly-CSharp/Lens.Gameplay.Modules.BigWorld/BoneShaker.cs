using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BoneShaker : MonoBehaviour
{
	private struct NodeTreeData
	{
		public IKSolver.Node node;

		public Transform transform;

		public Dictionary<FullBodyBipedEffector, int> effectorDistances;

		public int maxDepth;
	}

	private struct NodeInfo
	{
		public IKSolver.Node node;

		public Transform transform;

		public int depth;

		public int distanceFromEffector;

		public float normalizedDepth;

		public Vector3 preSolvePosition;

		public Quaternion preSolveRotation;
	}

	public FABRIK m_fabrIk;

	public FullBodyBipedIK IK;

	public triggerColliders triggerColliders;

	public Transform[] ikTargets;

	[HideInInspector]
	public FBBIKHeadEffector headEffector;

	[Header("运行时参数")]
	[SerializeField]
	private bool shaking;

	[SerializeField]
	private float ratio = 1f;

	[SerializeField]
	private AnimationCurve curve;

	[SerializeField]
	private int index;

	[Header("子骨骼衰减")]
	[SerializeField]
	[Tooltip("是否启用子骨骼衰减，开启后子骨骼的震动会根据层级深度和衰减曲线进行衰减")]
	private bool enableChildAttenuation = true;

	[SerializeField]
	[Tooltip("衰减曲线：横轴(0-1)表示层级深度相对位置(0=根部，1=最深层)，纵轴(0-1)表示衰减系数(0=完全衰减，1=不衰减)")]
	private AnimationCurve attenuationCurve;

	[SerializeField]
	[Tooltip("传递最大深度：用于归一化计算，当前节点距离生效节点的深度差除以该值得到归一化深度")]
	private int maxTransmissionDepth = 4;

	[Header("自定义骨骼关系链")]
	[SerializeField]
	[Tooltip("自定义骨骼关系链配置列表，可以自定义某个effector为其根节点，并指定骨骼节点关系链")]
	public List<CustomBoneChain> customBoneChains = new List<CustomBoneChain>();

	private float m_time;

	private float m_lastTime;

	private Vector3 dir = Vector3.left;

	private float movedDis;

	private bool includeBody;

	private bool isBiped;

	private Vector3 m_position;

	private float m_shakeTime;

	private float m_shakeRange;

	private Vector3 m_frameOffset;

	private EBodyPart m_bodyPart;

	private bool isIniiated;

	private string errorMessage;

	private Vector3 m_globalShakeOffset = Vector3.zero;

	private Transform m_globalNodeCache;

	private List<FullBodyBipedEffector> m_affectedEffectors = new List<FullBodyBipedEffector>();

	private List<NodeInfo> m_affectedNodes = new List<NodeInfo>();

	private List<NodeTreeData> m_allNodeTreeData = new List<NodeTreeData>();

	private bool m_treeDataInitialized;

	private void Start()
	{
		enableChildAttenuation = true;
		maxTransmissionDepth = 4;
		curve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.25f, 1f), new Keyframe(0.75f, -0.5f), new Keyframe(1f, 0f));
		attenuationCurve = new AnimationCurve(new Keyframe(0f, 1f, -2f, -2f), new Keyframe(1f, 0.2f));
		isBiped = IK != null;
		isIniiated = false;
		if (!isBiped)
		{
			if (m_fabrIk != null)
			{
				if (m_fabrIk.GetIKSolver().IsValid())
				{
					isIniiated = true;
				}
				m_position = transform.InverseTransformPoint(m_fabrIk.solver.bones[^1].transform.position);
			}
		}
		else if (!IK.ReferencesError(ref errorMessage))
		{
			isIniiated = true;
		}
		if (!ModelManager.EnableIk)
		{
			if ((bool)m_fabrIk)
			{
				m_fabrIk.enabled = false;
			}
			if ((bool)IK)
			{
				IK.enabled = false;
			}
			if ((bool)headEffector)
			{
				headEffector.enabled = false;
			}
		}
	}

	private void OnDestroy()
	{
		UnsubscribeFromIKSolver();
	}

	private void OnDisable()
	{
		UnsubscribeFromIKSolver();
		ResetGlobalShakeOffset();
	}

	private void Update()
	{
		if (!shaking)
		{
			return;
		}
		m_time += TimeManager.globalDeltaTime;
		if (m_time >= m_shakeTime)
		{
			shaking = false;
			if (ModelManager.EnableIk)
			{
				(isBiped ? ((IKSolver)IK.solver) : ((IKSolver)m_fabrIk.solver)).IKPositionWeight = 0f;
			}
			if (enableChildAttenuation)
			{
				UnsubscribeFromIKSolver();
				m_affectedNodes.Clear();
				m_affectedEffectors.Clear();
			}
			ResetGlobalShakeOffset();
		}
		float num = curve.Evaluate(m_time / m_shakeTime) * m_shakeRange;
		Vector3 frameOffset = dir * (num - movedDis);
		m_frameOffset = frameOffset;
		float num2 = (curve.Evaluate(m_time / m_shakeTime) - curve.Evaluate(m_lastTime / m_shakeTime)) * m_shakeRange;
		movedDis += num2;
		m_lastTime = m_time;
	}

	private void LateUpdate()
	{
		if (shaking && m_bodyPart == EBodyPart.Global)
		{
			curve.Evaluate(m_time / m_shakeTime);
			_ = m_shakeRange;
			Transform globalNode = GetGlobalNode();
			if (globalNode != null)
			{
				globalNode.localPosition = m_globalShakeOffset;
			}
		}
	}

	public void StartShake(Vector3 _dir, Collider _collider, float _ratio)
	{
		if (!isIniiated)
		{
			return;
		}
		if (shaking)
		{
			if (enableChildAttenuation)
			{
				UnsubscribeFromIKSolver();
			}
			ResetGlobalShakeOffset();
		}
		dir = _dir;
		shaking = true;
		m_time = 0f;
		m_lastTime = 0f;
		movedDis = 0f;
		m_frameOffset = Vector3.zero;
		includeBody = false;
		ratio = ((_ratio == 0f) ? 1f : _ratio);
		for (int i = 0; i < triggerColliders.colliders.Count; i++)
		{
			if (triggerColliders.colliders.get_Item(i) == _collider)
			{
				index = i;
				break;
			}
		}
		m_shakeTime = triggerColliders.shakeTimes.get_Item(index);
		m_shakeRange = triggerColliders.shakeRanges.get_Item(index);
		ResetIK();
		if (isBiped)
		{
			SetEffector(triggerColliders.bodyParts.get_Item(index), triggerColliders.weights.get_Item(index));
		}
		else
		{
			SubscribeToIKSolver();
		}
	}

	public void StartShakeByType(Vector3 _dir, EBodyPart bodyPart, float shakeTime, float shakeRange)
	{
		if (!isIniiated)
		{
			return;
		}
		if (shaking)
		{
			if (enableChildAttenuation)
			{
				UnsubscribeFromIKSolver();
			}
			ResetGlobalShakeOffset();
		}
		dir = _dir;
		shaking = true;
		m_time = 0f;
		m_lastTime = 0f;
		movedDis = 0f;
		m_frameOffset = Vector3.zero;
		includeBody = false;
		ratio = 1f;
		m_shakeTime = shakeTime;
		m_shakeRange = shakeRange;
		ResetIK();
		if (isBiped)
		{
			SetEffector(bodyPart, 1f);
		}
		else
		{
			SubscribeToIKSolver();
		}
	}

	public void StopShake(int bodyPartMask)
	{
		if (shaking && ((1 << (int)triggerColliders.bodyParts.get_Item(index)) & bodyPartMask) != 0)
		{
			shaking = false;
			ResetIK();
			ResetGlobalShakeOffset();
		}
	}

	private void ResetGlobalShakeOffset()
	{
		if (!(m_globalShakeOffset == Vector3.zero))
		{
			m_globalShakeOffset = Vector3.zero;
		}
	}

	private Transform GetGlobalNode()
	{
		if (m_globalNodeCache == null)
		{
			m_globalNodeCache = transform.Find("Global");
		}
		return m_globalNodeCache;
	}

	private Transform GetIKBoneTransform(int targetIndex)
	{
		if (!isBiped)
		{
			if (targetIndex != 0 || !(m_fabrIk != null))
			{
				return null;
			}
			return m_fabrIk.solver.bones[^1].transform;
		}
		if (targetIndex < ikTargets.Length - 1)
		{
			if (targetIndex >= IK.solver.effectors.Length)
			{
				return null;
			}
			return IK.solver.effectors[targetIndex].bone;
		}
		return IK.solver.headMapping.bone;
	}

	private void ResetIK()
	{
		if (!isBiped)
		{
			ikTargets[0].position = m_fabrIk.solver.bones[^1].transform.position;
			if (ModelManager.EnableIk && (bool)m_fabrIk)
			{
				m_fabrIk.solver.IKPositionWeight = ratio;
			}
		}
		else
		{
			if (!ModelManager.EnableIk)
			{
				return;
			}
			IK.solver.IKPositionWeight = 1f;
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.Body, 0f, 0f);
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftHand, 0f, 0f);
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightHand, 0f, 0f);
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftFoot, 0f, 0f);
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightFoot, 0f, 0f);
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftThigh, 0f, 0f);
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightThigh, 0f, 0f);
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftShoulder, 0f, 0f);
			IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightShoulder, 0f, 0f);
			headEffector.roll = 0f;
			for (int i = 0; i < ikTargets.Length; i++)
			{
				if (i < ikTargets.Length - 1)
				{
					if (IK.solver.effectors[i].bone != null)
					{
						ikTargets[i].position = IK.solver.effectors[i].bone.position;
					}
				}
				else
				{
					ikTargets[i].position = IK.solver.headMapping.bone.position;
				}
			}
		}
	}

	private void SetEffector(EBodyPart bodyPart, float weight)
	{
		if (ModelManager.EnableIk)
		{
			m_bodyPart = bodyPart;
			m_affectedEffectors.Clear();
			switch (bodyPart)
			{
			case EBodyPart.Body:
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.Body, weight * ratio, 0f);
				m_affectedEffectors.Add(FullBodyBipedEffector.Body);
				break;
			case EBodyPart.Head:
				headEffector.roll = weight * ratio;
				break;
			case EBodyPart.LeftArm:
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftHand, weight * ratio, 0f);
				m_affectedEffectors.Add(FullBodyBipedEffector.LeftHand);
				break;
			case EBodyPart.RightArm:
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightHand, weight * ratio, 0f);
				m_affectedEffectors.Add(FullBodyBipedEffector.RightHand);
				break;
			case EBodyPart.LeftFoot:
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftFoot, weight * ratio, 0f);
				m_affectedEffectors.Add(FullBodyBipedEffector.LeftFoot);
				break;
			case EBodyPart.RightFoot:
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightFoot, weight * ratio, 0f);
				m_affectedEffectors.Add(FullBodyBipedEffector.RightFoot);
				break;
			case EBodyPart.LowerBody:
				includeBody = true;
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.Body, weight * ratio * 0.1f, 0f);
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftThigh, weight * ratio, 0f);
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightThigh, weight * ratio, 0f);
				m_affectedEffectors.Add(FullBodyBipedEffector.Body);
				m_affectedEffectors.Add(FullBodyBipedEffector.LeftThigh);
				m_affectedEffectors.Add(FullBodyBipedEffector.RightThigh);
				break;
			case EBodyPart.UpperBody:
				includeBody = true;
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.Body, weight * ratio * 0.1f, 0f);
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftShoulder, weight * ratio, 0f);
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightShoulder, weight * ratio, 0f);
				m_affectedEffectors.Add(FullBodyBipedEffector.Body);
				m_affectedEffectors.Add(FullBodyBipedEffector.LeftShoulder);
				m_affectedEffectors.Add(FullBodyBipedEffector.RightShoulder);
				break;
			case EBodyPart.FlyBody:
				includeBody = true;
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.Body, weight * ratio * 0.1f, 0f);
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.LeftFoot, weight * ratio, 0f);
				IK.solver.SetEffectorWeights(FullBodyBipedEffector.RightFoot, weight * ratio, 0f);
				m_affectedEffectors.Add(FullBodyBipedEffector.Body);
				m_affectedEffectors.Add(FullBodyBipedEffector.LeftFoot);
				m_affectedEffectors.Add(FullBodyBipedEffector.RightFoot);
				break;
			}
			if (enableChildAttenuation && isBiped && m_affectedEffectors.Count > 0)
			{
				CollectAffectedNodes();
				SubscribeToIKSolver();
			}
		}
	}

	private void InitializeNodeTree()
	{
		if (m_treeDataInitialized || !isBiped || IK == null || IK.solver == null)
		{
			return;
		}
		m_allNodeTreeData.Clear();
		IKSolverFullBodyBiped solver = IK.solver;
		HashSet<IKSolver.Node> visitedNodes = new HashSet<IKSolver.Node>();
		FullBodyBipedEffector[] array = (FullBodyBipedEffector[])Enum.GetValues(typeof(FullBodyBipedEffector));
		foreach (FullBodyBipedEffector fullBodyBipedEffector in array)
		{
			FBIKChain chain = solver.GetChain(fullBodyBipedEffector);
			if (chain != null)
			{
				CollectBranchTreeDataRecursive(solver, chain, fullBodyBipedEffector, 0, 0, visitedNodes);
			}
		}
		CollectCustomChainTreeData();
		m_treeDataInitialized = true;
	}

	private void CollectBranchTreeDataRecursive(IKSolverFullBodyBiped solver, FBIKChain chain, FullBodyBipedEffector branchEffector, int currentChainDepth, int distanceFromEffector, HashSet<IKSolver.Node> visitedNodes)
	{
		if (chain == null)
		{
			return;
		}
		for (int i = 0; i < chain.nodes.Length; i++)
		{
			IKSolver.Node node = chain.nodes[i];
			if (node == null)
			{
				continue;
			}
			int num = currentChainDepth + i;
			int num2 = distanceFromEffector + i;
			int num3 = -1;
			for (int j = 0; j < m_allNodeTreeData.Count; j++)
			{
				if (m_allNodeTreeData.get_Item(j).node == node)
				{
					num3 = j;
					break;
				}
			}
			if (num3 == -1)
			{
				NodeTreeData item = new NodeTreeData
				{
					node = node,
					transform = node.transform,
					effectorDistances = new Dictionary<FullBodyBipedEffector, int>(),
					maxDepth = num
				};
				num3 = m_allNodeTreeData.Count;
				m_allNodeTreeData.Add(item);
				visitedNodes.Add(node);
			}
			NodeTreeData value = m_allNodeTreeData.get_Item(num3);
			if (!value.effectorDistances.ContainsKey(branchEffector) || num2 < value.effectorDistances.get_Item(branchEffector))
			{
				value.effectorDistances.set_Item(branchEffector, num2);
			}
			if (num > value.maxDepth)
			{
				value.maxDepth = num;
			}
			m_allNodeTreeData.set_Item(num3, value);
		}
		int currentChainDepth2 = currentChainDepth + chain.nodes.Length;
		int distanceFromEffector2 = distanceFromEffector + chain.nodes.Length;
		if (chain.children == null)
		{
			return;
		}
		int[] children = chain.children;
		foreach (int num4 in children)
		{
			if (num4 >= 0 && num4 < solver.chain.Length)
			{
				CollectBranchTreeDataRecursive(solver, solver.chain[num4], branchEffector, currentChainDepth2, distanceFromEffector2, visitedNodes);
			}
		}
	}

	private void CollectCustomChainTreeData()
	{
		if (customBoneChains == null || customBoneChains.Count == 0)
		{
			return;
		}
		foreach (CustomBoneChain customBoneChain in customBoneChains)
		{
			if (customBoneChain == null || customBoneChain.boneTransforms == null || customBoneChain.boneTransforms.Count == 0)
			{
				continue;
			}
			for (int i = 0; i < customBoneChain.boneTransforms.Count; i++)
			{
				Transform transform = customBoneChain.boneTransforms.get_Item(i);
				if (transform == null)
				{
					continue;
				}
				int num = i;
				int num2 = -1;
				for (int j = 0; j < m_allNodeTreeData.Count; j++)
				{
					if (m_allNodeTreeData.get_Item(j).transform == transform && m_allNodeTreeData.get_Item(j).node == null)
					{
						num2 = j;
						break;
					}
				}
				if (num2 == -1)
				{
					NodeTreeData item = new NodeTreeData
					{
						node = null,
						transform = transform,
						effectorDistances = new Dictionary<FullBodyBipedEffector, int>(),
						maxDepth = i
					};
					num2 = m_allNodeTreeData.Count;
					m_allNodeTreeData.Add(item);
				}
				NodeTreeData value = m_allNodeTreeData.get_Item(num2);
				if (!value.effectorDistances.ContainsKey(customBoneChain.rootEffector) || num < value.effectorDistances.get_Item(customBoneChain.rootEffector))
				{
					value.effectorDistances.set_Item(customBoneChain.rootEffector, num);
				}
				if (i > value.maxDepth)
				{
					value.maxDepth = i;
				}
				m_allNodeTreeData.set_Item(num2, value);
			}
		}
	}

	private void CollectAffectedNodes()
	{
		m_affectedNodes.Clear();
		if (!m_treeDataInitialized)
		{
			InitializeNodeTree();
		}
		if (m_allNodeTreeData.Count == 0)
		{
			return;
		}
		foreach (NodeTreeData allNodeTreeDatum in m_allNodeTreeData)
		{
			bool flag = false;
			int num = int.MaxValue;
			foreach (FullBodyBipedEffector affectedEffector in m_affectedEffectors)
			{
				if (allNodeTreeDatum.effectorDistances.TryGetValue(affectedEffector, out var value))
				{
					flag = true;
					if (value < num)
					{
						num = value;
					}
				}
			}
			if (flag)
			{
				float normalizedDepth = 0f;
				if (maxTransmissionDepth > 0)
				{
					normalizedDepth = Mathf.Clamp01((float)num / (float)maxTransmissionDepth);
				}
				m_affectedNodes.Add(new NodeInfo
				{
					node = allNodeTreeDatum.node,
					transform = ((allNodeTreeDatum.transform != null) ? allNodeTreeDatum.transform : allNodeTreeDatum.node?.transform),
					depth = allNodeTreeDatum.maxDepth,
					distanceFromEffector = num,
					normalizedDepth = normalizedDepth,
					preSolvePosition = Vector3.zero,
					preSolveRotation = Quaternion.identity
				});
			}
		}
		m_affectedNodes.Sort((NodeInfo a, NodeInfo b) => a.distanceFromEffector.CompareTo(b.distanceFromEffector));
	}

	private void SubscribeToIKSolver()
	{
		if (isBiped)
		{
			if (!(IK == null) && IK.solver != null)
			{
				IKSolverFullBodyBiped solver = IK.solver;
				solver.OnPreSolve = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreSolve, new IKSolver.UpdateDelegate(OnPreSolve));
				IKSolverFullBodyBiped solver2 = IK.solver;
				solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(OnPostUpdate));
			}
		}
		else if (!(m_fabrIk == null))
		{
			IKSolverFABRIK solver3 = m_fabrIk.solver;
			solver3.OnPreSolve = (IKSolver.UpdateDelegate)Delegate.Combine(solver3.OnPreSolve, new IKSolver.UpdateDelegate(OnPreSolve));
			IKSolverFABRIK solver4 = m_fabrIk.solver;
			solver4.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver4.OnPostUpdate, new IKSolver.UpdateDelegate(OnPostUpdate));
		}
	}

	private void UnsubscribeFromIKSolver()
	{
		if (isBiped)
		{
			if (!(IK == null) && IK.solver != null)
			{
				IKSolverFullBodyBiped solver = IK.solver;
				solver.OnPreSolve = (IKSolver.UpdateDelegate)Delegate.Remove(solver.OnPreSolve, new IKSolver.UpdateDelegate(OnPreSolve));
				IKSolverFullBodyBiped solver2 = IK.solver;
				solver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver2.OnPostUpdate, new IKSolver.UpdateDelegate(OnPostUpdate));
			}
		}
		else if (!(m_fabrIk == null))
		{
			IKSolverFABRIK solver3 = m_fabrIk.solver;
			solver3.OnPreSolve = (IKSolver.UpdateDelegate)Delegate.Remove(solver3.OnPreSolve, new IKSolver.UpdateDelegate(OnPreSolve));
			IKSolverFABRIK solver4 = m_fabrIk.solver;
			solver4.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(solver4.OnPostUpdate, new IKSolver.UpdateDelegate(OnPostUpdate));
		}
	}

	private void OnPreSolve()
	{
		if (!enableChildAttenuation || !shaking)
		{
			return;
		}
		for (int i = 0; i < ikTargets.Length; i++)
		{
			if (isBiped)
			{
				if (i < IK.solver.effectors.Length && IK.solver.effectors[i].positionWeight <= 0f)
				{
					continue;
				}
			}
			else if (m_fabrIk == null || m_fabrIk.solver.IKPositionWeight <= 0f)
			{
				continue;
			}
			Transform iKBoneTransform = GetIKBoneTransform(i);
			if (!(iKBoneTransform == null))
			{
				Vector3 position = ((includeBody && i == 0) ? (iKBoneTransform.position - m_frameOffset) : (iKBoneTransform.position + m_frameOffset));
				ikTargets[i].position = position;
			}
		}
		for (int j = 0; j < m_affectedNodes.Count; j++)
		{
			NodeInfo value = m_affectedNodes.get_Item(j);
			if (!(value.transform == null))
			{
				value.preSolvePosition = value.transform.position;
				value.preSolveRotation = value.transform.rotation;
				m_affectedNodes.set_Item(j, value);
			}
		}
	}

	public void OnPostUpdate()
	{
		if (!enableChildAttenuation || !shaking || m_affectedNodes.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_affectedNodes.Count; i++)
		{
			NodeInfo nodeInfo = m_affectedNodes.get_Item(i);
			if (!(nodeInfo.transform == null))
			{
				Vector3 position = nodeInfo.transform.position;
				Quaternion rotation = nodeInfo.transform.rotation;
				Vector3 vector = position - nodeInfo.preSolvePosition;
				float num = ((attenuationCurve != null) ? Mathf.Clamp01(attenuationCurve.Evaluate(nodeInfo.normalizedDepth)) : 1f);
				Vector3 position2 = nodeInfo.preSolvePosition + vector * num;
				Quaternion rotation2 = Quaternion.Slerp(nodeInfo.preSolveRotation, rotation, num);
				nodeInfo.transform.position = position2;
				nodeInfo.transform.rotation = rotation2;
			}
		}
	}

	public bool Contains(Collider _collider, out EBodyPart bodyPart)
	{
		bodyPart = EBodyPart.Body;
		if (triggerColliders.colliders == null)
		{
			return false;
		}
		int num = triggerColliders.colliders.IndexOf(_collider);
		if (num < 0)
		{
			return false;
		}
		bodyPart = triggerColliders.bodyParts.get_Item(num);
		return true;
	}

	private void Reset()
	{
		CollectColliders();
	}

	public void CollectColliders()
	{
		ref List<Collider> colliders = ref triggerColliders.colliders;
		if (colliders == null)
		{
			colliders = new List<Collider>();
		}
		ref List<EBodyPart> bodyParts = ref triggerColliders.bodyParts;
		if (bodyParts == null)
		{
			bodyParts = new List<EBodyPart>();
		}
		ref List<float> shakeTimes = ref triggerColliders.shakeTimes;
		if (shakeTimes == null)
		{
			shakeTimes = new List<float>();
		}
		shakeTimes = ref triggerColliders.shakeRanges;
		if (shakeTimes == null)
		{
			shakeTimes = new List<float>();
		}
		shakeTimes = ref triggerColliders.weights;
		if (shakeTimes == null)
		{
			shakeTimes = new List<float>();
		}
		Collider[] componentsInChildren = transform.GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			bool flag = false;
			for (int j = 0; j < triggerColliders.colliders.Count; j++)
			{
				if (collider == triggerColliders.colliders.get_Item(j))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				triggerColliders.colliders.Add(collider);
				triggerColliders.bodyParts.Add(EBodyPart.Body);
				triggerColliders.shakeTimes.Add(0.2f);
				triggerColliders.shakeRanges.Add(0.2f);
				triggerColliders.weights.Add(1f);
			}
		}
	}

	public void ReinitializeNodeTree()
	{
		m_treeDataInitialized = false;
		if (enableChildAttenuation && isBiped)
		{
			CollectAffectedNodes();
		}
	}
}
