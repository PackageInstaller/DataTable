using System.Collections.Generic;
using UnityEngine;

namespace BoBo.CharacterControllerFramework;

public class VaultClimbComponent : MonoBehaviour
{
	public class PredictPathNode
	{
		public Vector3 PredictLocation;

		public float PredictTime;

		public PredictPathNode()
		{
			PredictLocation = Vector3.zero;
			PredictTime = 0f;
		}

		public PredictPathNode(Vector3 InLoc, float InTime)
		{
			PredictLocation = InLoc;
			PredictTime = InTime;
		}
	}

	public delegate void OnRightAfterBeginVaultVaultingDelegate();

	public delegate void OnRightAfterEndVaultVaultingDelegate();

	protected List<PredictPathNode> PredictPathList = new List<PredictPathNode>();

	private Character m_Character;

	protected EClimbVaultChoiceType RecordChoiceType;

	[SerializeField]
	[Header("可翻越物体的检测通道(可能需要在外部代码中指定)")]
	protected int VaultableLayerMask;

	[SerializeField]
	[Header("地面的检测通道(可能需要在外部代码中指定)")]
	protected int GroundLayerMask;

	[SerializeField]
	[Header("水平检测距离（翻越）")]
	protected float HorizontalTraceDistance_Vault = 1.2f;

	[SerializeField]
	[Header("竖直检测距离（翻越）")]
	protected float VerticalTraceDistance_Vault = 2f;

	private float m_CurrentForwardTraceDistance;

	[SerializeField]
	[Header("最远能翻越的距离（约等于前方向上的障碍物的长度，根据动画调）")]
	protected float m_ForwardTraceDistance_MaxLimit = 1.251f;

	[SerializeField]
	[Header("可翻越障碍物的最大高度限制")]
	protected float VerticalHeightMaxLimit = 1.6f;

	private Vector3 m_CurrentForwardTraceVector;

	private Vector3 TraceHitImpactPoint_H_First;

	private Vector3 TraceHitImpactPoint_V;

	private Vector3 TraceHitImpactPoint_H_Last;

	private EVaultActionType m_VaultActionType;

	public bool bPlayerVaulting;

	protected float TargetVaultTime;

	public OnRightAfterBeginVaultVaultingDelegate OnRightAfterBeginVaultVaulting;

	public OnRightAfterEndVaultVaultingDelegate OnRightAfterEndVaultVaulting;

	private void Start()
	{
		m_Character = gameObject.GetComponent<Character>();
		VaultableLayerMask = LayerMask.GetMask("Default") | LayerMask.GetMask("Cover");
		GroundLayerMask = LayerMask.GetMask("Default") | LayerMask.GetMask("Cover");
	}

	private void Update()
	{
		if (bPlayerVaulting)
		{
			Vector3 outLoc = m_Character.m_capsule.transform.position;
			Quaternion outRot = m_Character.m_capsule.transform.rotation;
			TickVaultMovement(Time.deltaTime, ref outLoc, ref outRot);
			m_Character.m_capsule.transform.position = outLoc;
		}
	}

	public bool CheckPassObstacle()
	{
		if (GetBestPassObstacleBehavior() != EClimbVaultChoiceType.Choice_None)
		{
			OnBeginVaulting();
			return true;
		}
		return false;
	}

	public EClimbVaultChoiceType GetBestPassObstacleBehavior()
	{
		RecordChoiceType = EClimbVaultChoiceType.Choice_None;
		RecordChoiceType = GetClimbVaultChoice();
		return RecordChoiceType;
	}

	private EClimbVaultChoiceType GetClimbVaultChoice()
	{
		EClimbVaultChoiceType eClimbVaultChoiceType = EClimbVaultChoiceType.Choice_None;
		bool flag = CanVaultThroughTraceDetection();
		eClimbVaultChoiceType = (flag ? EClimbVaultChoiceType.Choice_Vault : EClimbVaultChoiceType.Choice_None);
		CheckAndCalculateKeyPoints(eClimbVaultChoiceType);
		if (!flag)
		{
			eClimbVaultChoiceType = EClimbVaultChoiceType.Choice_None;
		}
		return eClimbVaultChoiceType;
	}

	private bool CheckObstacleInfoAhead(float CheckHeight)
	{
		return false;
	}

	private bool CheckObstacleWithinVaultThickness()
	{
		return false;
	}

	private bool CanVaultThroughTraceDetection()
	{
		bool result = true;
		if (m_Character.GetCharacterMovement().IsFalling())
		{
			return false;
		}
		Vector3 actorLocation = m_Character.GetActorLocation();
		if (m_Character.bIsCrouched)
		{
			actorLocation.y += (m_Character.m_capsule.CDOHeight - m_Character.m_capsule.Height) * 0.5f;
		}
		Vector3 vector = actorLocation;
		vector.y -= 0.3f;
		Vector3 vector2 = vector + m_Character.GetActorForwardVector() * HorizontalTraceDistance_Vault;
		Vector3 point = vector + Vector3.up * 0.15f;
		Vector3 point2 = vector - Vector3.up * 0.15f;
		float radius = 0.15f;
		Physics.CapsuleCast(point, point2, radius, m_Character.GetActorForwardVector(), out var hitInfo, HorizontalTraceDistance_Vault, VaultableLayerMask, QueryTriggerInteraction.Ignore);
		if (!hitInfo.collider)
		{
			return false;
		}
		m_CurrentForwardTraceDistance = 0.2f;
		GameObject gameObject = hitInfo.collider.gameObject;
		_ = hitInfo.normal;
		TraceHitImpactPoint_H_First = hitInfo.point;
		Vector3.Distance(m_Character.GetActorLocation(), TraceHitImpactPoint_H_First);
		vector2 = gameObject.transform.position;
		vector = vector2;
		vector.y += VerticalTraceDistance_Vault;
		Physics.Linecast(vector, vector2, out var hitInfo2, VaultableLayerMask, QueryTriggerInteraction.Ignore);
		TraceHitImpactPoint_V = hitInfo2.point;
		if ((TraceHitImpactPoint_V - actorLocation).y + m_Character.m_capsule.CDOHeight * 0.5f + 0.04f > VerticalHeightMaxLimit)
		{
			return false;
		}
		RaycastHit refHit = default;
		VaultTraceDetection_VerticalRepeat(ref refHit);
		while ((bool)refHit.collider && m_CurrentForwardTraceDistance < m_ForwardTraceDistance_MaxLimit)
		{
			m_CurrentForwardTraceDistance += 0.25f;
			VaultTraceDetection_VerticalRepeat(ref refHit);
		}
		if (m_CurrentForwardTraceDistance >= m_ForwardTraceDistance_MaxLimit)
		{
			return false;
		}
		vector = (vector2 = TraceHitImpactPoint_H_First);
		UpdateCurrentForwardTraceVector();
		vector.x += m_CurrentForwardTraceVector.x;
		vector.z += m_CurrentForwardTraceVector.z;
		Physics.Linecast(vector, vector2, out var hitInfo3, VaultableLayerMask, QueryTriggerInteraction.Ignore);
		TraceHitImpactPoint_H_Last = hitInfo3.point;
		vector2 = TraceHitImpactPoint_H_First + m_Character.GetActorRightVector() * 0.3f + m_Character.GetActorForwardVector() * 0.15f;
		vector = vector2;
		vector.y += 2f;
		Physics.Linecast(vector, vector2, out var hitInfo4, VaultableLayerMask, QueryTriggerInteraction.Ignore);
		m_VaultActionType = EVaultActionType.Vault_None;
		if ((bool)hitInfo4.collider && hitInfo.collider.gameObject == gameObject)
		{
			m_VaultActionType = EVaultActionType.Vault_RightHand;
		}
		vector2 = TraceHitImpactPoint_H_First + m_Character.GetActorRightVector() * -0.3f + m_Character.GetActorForwardVector() * 0.15f;
		vector = vector2;
		vector.y += 2f;
		Physics.Linecast(vector, vector2, out var hitInfo5, VaultableLayerMask, QueryTriggerInteraction.Ignore);
		if ((bool)hitInfo5.collider && hitInfo.collider.gameObject == gameObject)
		{
			m_VaultActionType = EVaultActionType.Vault_LeftHand;
		}
		return result;
	}

	private void VaultTraceDetection_VerticalRepeat(ref RaycastHit refHit)
	{
		UpdateCurrentForwardTraceVector();
		Vector3 traceHitImpactPoint_H_First = TraceHitImpactPoint_H_First;
		traceHitImpactPoint_H_First.x += m_CurrentForwardTraceVector.x;
		traceHitImpactPoint_H_First.z += m_CurrentForwardTraceVector.z;
		Vector3 start = traceHitImpactPoint_H_First;
		start.y += VerticalTraceDistance_Vault;
		Physics.Linecast(start, traceHitImpactPoint_H_First, out var hitInfo, VaultableLayerMask, QueryTriggerInteraction.Ignore);
		refHit = hitInfo;
	}

	private void UpdateCurrentForwardTraceVector()
	{
		m_CurrentForwardTraceVector = m_Character.GetActorForwardVector() * m_CurrentForwardTraceDistance;
	}

	public EVaultActionType GetVaultActionType()
	{
		return m_VaultActionType;
	}

	protected bool CheckAndCalculateKeyPoints(EClimbVaultChoiceType inChoiceType)
	{
		PredictPathList.Clear();
		PredictPathNode item = new PredictPathNode(m_Character.m_capsule.Position, 0f);
		PredictPathList.Add(item);
		PredictPathNode item2 = new PredictPathNode(TraceHitImpactPoint_V + Vector3.up * 0.1f, 0.3f);
		PredictPathList.Add(item2);
		PredictPathNode item3 = new PredictPathNode(TraceHitImpactPoint_V + Vector3.up * 0.1f + m_Character.GetActorForwardVector() * 0.5f, 0.5f);
		PredictPathList.Add(item3);
		Vector3 vector = TraceHitImpactPoint_H_Last + m_Character.GetActorForwardVector() * 1f;
		if (Physics.Linecast(vector + Vector3.up * m_Character.m_capsule.Height, vector + Vector3.up * -0.5f, out var hitInfo, GroundLayerMask, QueryTriggerInteraction.Ignore))
		{
			vector.y = hitInfo.point.y;
		}
		PredictPathNode item4 = new PredictPathNode(vector, 0.75f);
		PredictPathList.Add(item4);
		return true;
	}

	private bool OnBeginVaulting()
	{
		bPlayerVaulting = true;
		TargetVaultTime = 0f;
		OnRightAfterBeginVaultVaulting?.Invoke();
		return true;
	}

	private void OnEndVaulting()
	{
		if (bPlayerVaulting)
		{
			bPlayerVaulting = false;
		}
		OnRightAfterEndVaultVaulting?.Invoke();
	}

	public void TickVaultMovement(float deltaTime, ref Vector3 outLoc, ref Quaternion outRot)
	{
		if (!m_Character || !bPlayerVaulting || !(deltaTime > 0f))
		{
			return;
		}
		TargetVaultTime += deltaTime;
		float targetVaultTime = TargetVaultTime;
		bool flag = true;
		for (int i = 0; i < PredictPathList.Count; i++)
		{
			if (PredictPathList.get_Item(i).PredictTime > targetVaultTime)
			{
				flag = false;
				if (i > 0)
				{
					float t = (targetVaultTime - PredictPathList.get_Item(i - 1).PredictTime) / (PredictPathList.get_Item(i).PredictTime - PredictPathList.get_Item(i - 1).PredictTime);
					outLoc = Vector3.Lerp(PredictPathList.get_Item(i - 1).PredictLocation, PredictPathList.get_Item(i).PredictLocation, t);
				}
				else
				{
					outLoc = PredictPathList.get_Item(0).PredictLocation;
				}
				break;
			}
		}
		if (flag && PredictPathList.Count > 0)
		{
			outLoc = PredictPathList.get_Item(PredictPathList.Count - 1).PredictLocation;
		}
		if (flag)
		{
			OnEndVaulting();
		}
	}
}
