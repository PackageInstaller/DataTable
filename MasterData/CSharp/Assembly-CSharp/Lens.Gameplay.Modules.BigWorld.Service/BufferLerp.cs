using Azur.Gameplay.Core.Misc;
using CircularBuffer;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Service;

public class BufferLerp : BaseLerp
{
	internal class Snapshot : IClass
	{
		public Vector3 position;

		public Quaternion rotation;

		public Vector3 velocity;

		public ulong timestamp;

		public (Vector3, Vector2, bool) moveParams;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			position = Vector3.zero;
			rotation = Quaternion.identity;
			velocity = Vector3.zero;
			timestamp = 0uL;
			moveParams = default;
		}
	}

	public int timeOffset = 100;

	public float positionBlendSpeed = 15f;

	public float rotationBlendSpeed = 15f;

	public float minYOffset = 0.5f;

	private CircularBuffer<Snapshot> m_snapshots = new CircularBuffer<Snapshot>(10);

	private Vector3 m_rawTargetPosition;

	private Quaternion m_rawTargetRotation;

	private (Vector3, Vector2, bool) m_targetParams;

	private const float YOFFSET_INIT = 1000f;

	private float m_lastYOffset = 1000f;

	private Vector3 m_lastPos;

	private int m_lastFrame;

	private Vector3 m_reconciliationOffset = Vector3.zero;

	public float reconciliationSpeed = 7.5f;

	public float predictingBlendSpeed = 5f;

	public float predictingThreload = 0.25f;

	public Vector3 m_correctionVelocity = Vector3.zero;

	public float correctionSmoothTime = 0.2f;

	private ulong m_serverTimeMs => (ulong)TimeUtility.NowMillisecond;

	public override void Reset()
	{
		if (!m_snapshots.IsEmpty)
		{
			for (int num = m_snapshots.Size - 1; num >= 0; num--)
			{
				ClassManager.Free(m_snapshots[num]);
			}
			m_snapshots.Clear();
			m_rawTargetPosition = Vector3.zero;
			m_rawTargetRotation = Quaternion.identity;
			m_targetParams = default;
			m_lastYOffset = 1000f;
			m_lastPos = Vector3.zero;
			m_reconciliationOffset = Vector3.zero;
		}
	}

	public override void Sync(Transform transform, in Vector3 position, in Quaternion rotation, in Vector3 velocity, ulong timestamped, in (Vector3, Vector2, bool) moveParams)
	{
		Snapshot snapshot = null;
		snapshot = ((!m_snapshots.IsFull) ? ClassManager.Get<Snapshot>() : m_snapshots.Front());
		snapshot.position = position;
		snapshot.rotation = rotation;
		snapshot.velocity = velocity;
		snapshot.timestamp = timestamped;
		snapshot.moveParams = moveParams;
		m_snapshots.PushBack(snapshot);
	}

	private ulong CalculateTimeOffset()
	{
		return (ulong)timeOffset;
	}

	private int PreUpdateCalculation()
	{
		if (m_snapshots.IsEmpty)
		{
			return 0;
		}
		ulong num = m_serverTimeMs - CalculateTimeOffset();
		Snapshot snapshot = null;
		Snapshot snapshot2 = null;
		int num2 = 0;
		for (int num3 = m_snapshots.Size - 1; num3 >= 0; num3--)
		{
			if (m_snapshots[num3].timestamp <= num)
			{
				num2 = num3;
				snapshot = m_snapshots[num3];
				break;
			}
		}
		if (snapshot != null && num2 < m_snapshots.Size - 1)
		{
			Snapshot snapshot3 = m_snapshots[num2 + 1];
			if (snapshot3.timestamp > num)
			{
				snapshot2 = snapshot3;
			}
		}
		if (snapshot == null)
		{
			snapshot = m_snapshots.Front();
			snapshot2 = null;
		}
		else if (snapshot2 == null)
		{
			snapshot = m_snapshots.Back();
		}
		bool flag = false;
		if (snapshot2 == null)
		{
			flag = true;
			float num4 = Mathf.Clamp((float)(num - snapshot.timestamp) / 1000f, 0f, maxExtrapolationTime);
			m_rawTargetRotation = snapshot.rotation;
			Vector3 vector = snapshot.velocity * num4;
			m_rawTargetPosition = snapshot.position + vector;
			m_targetParams = snapshot.moveParams;
			float num5 = snapshot.position.y - m_rawTargetPosition.y;
			if (num5 > minYOffset)
			{
				if (num5 >= m_lastYOffset && (m_lastPos - snapshot.position).sqrMagnitude < 0.0001f)
				{
					m_rawTargetPosition.y = snapshot.position.y;
				}
				else if (Time.frameCount - m_lastFrame >= 2)
				{
					if (Physics.Raycast(snapshot.position + Vector3.up * 0.01f, Vector3.down, out var _, num5 + 0.01f, AsyncCapsulecastManager.groundLayerMask))
					{
						m_rawTargetPosition.y = snapshot.position.y;
						m_lastYOffset = num5;
						m_lastPos = snapshot.position;
						m_lastFrame = Time.frameCount;
					}
					else
					{
						m_lastFrame = Time.frameCount;
					}
				}
			}
		}
		else
		{
			m_lastYOffset = 1000f;
			float t = 0f;
			if (snapshot2.timestamp != snapshot.timestamp)
			{
				ulong num6 = snapshot2.timestamp - snapshot.timestamp;
				t = Mathf.Clamp01((float)(num - snapshot.timestamp) / (float)num6);
			}
			m_rawTargetPosition = Vector3.Lerp(snapshot.position, snapshot2.position, t);
			m_rawTargetRotation = Quaternion.Slerp(snapshot.rotation, snapshot2.rotation, t);
			m_targetParams = snapshot.moveParams;
		}
		if (!flag)
		{
			return -1;
		}
		return 1;
	}

	public override void Update(AliveEntity entity)
	{
		int num = PreUpdateCalculation();
		if (num == 0)
		{
			return;
		}
		Transform rawTransform = entity.transform.GetRawTransform();
		if (m_reconciliationOffset.sqrMagnitude > 0.0001f)
		{
			m_reconciliationOffset = Vector3.Lerp(m_reconciliationOffset, Vector3.zero, reconciliationSpeed * Time.deltaTime);
			if (m_reconciliationOffset.sqrMagnitude < 0.001f)
			{
				m_reconciliationOffset = Vector3.zero;
			}
		}
		float sqrMagnitude = (rawTransform.position - (m_rawTargetPosition + m_reconciliationOffset)).sqrMagnitude;
		Vector3 position;
		Quaternion rotation;
		if (sqrMagnitude > maxPositionErrorSqr || sqrMagnitude < minPositionErrorSqr)
		{
			if (sqrMagnitude > maxPositionErrorSqr)
			{
				m_reconciliationOffset = Vector3.zero;
			}
			position = m_rawTargetPosition;
			rotation = m_rawTargetRotation;
		}
		else
		{
			Vector3 b = m_rawTargetPosition + m_reconciliationOffset;
			position = Vector3.Lerp(rawTransform.position, b, positionBlendSpeed * Time.deltaTime);
			rotation = Quaternion.Slerp(rawTransform.rotation, m_rawTargetRotation, rotationBlendSpeed * Time.deltaTime);
		}
		rawTransform.SetPositionAndRotation(position, rotation);
		onMoveParamChanged?.Invoke(m_targetParams.Item1, m_targetParams.Item2, m_targetParams.Item3);
		UpdatePath(num == 1, rawTransform.position);
	}

	private void UpdatePath(bool isExtrapolation, Vector3 transPos)
	{
	}

	public void UpdatePredict(AliveEntity entity, Vector3 startPos)
	{
		int num = PreUpdateCalculation();
		Vector3 position = entity.transform.position;
		Vector3 rawTargetPosition = m_rawTargetPosition;
		Vector3 lhs = position - startPos;
		Vector3 rhs = rawTargetPosition - startPos;
		float sqrMagnitude = lhs.sqrMagnitude;
		if (Vector3.Dot(lhs, rhs) > 0f || sqrMagnitude < 0.001f)
		{
			if (rhs.sqrMagnitude > sqrMagnitude + predictingThreload)
			{
				Vector3 position2 = Vector3.SmoothDamp(position, rawTargetPosition, ref m_correctionVelocity, correctionSmoothTime);
				entity.transform.position = position2;
			}
			else
			{
				m_correctionVelocity = Vector3.zero;
			}
		}
		else
		{
			m_correctionVelocity = Vector3.zero;
		}
		UpdatePath(num == 1, entity.transform.position);
	}

	public void StartReconciliation(Vector3 currentLocalPosition)
	{
		PreUpdateCalculation();
		m_reconciliationOffset = currentLocalPosition - m_rawTargetPosition;
		m_reconciliationOffset.y = 0f;
	}
}
