using System.Collections.Generic;
using Lens.Framework.Utility;
using UnityEngine;

[ExecuteInEditMode]
public class CharacterRipple : MonoBehaviour
{
	public class ListNode
	{
		public Vector4 val;

		public ListNode next;

		public ListNode(Vector4 val = default(Vector4), ListNode next = null)
		{
			this.val = val;
			this.next = next;
		}
	}

	public class CircularLinkedList
	{
		private ListNode head;

		private ListNode tail;

		private int length;

		private int maxLength;

		public CircularLinkedList(int maxLength)
		{
			head = null;
			tail = null;
			length = 0;
			this.maxLength = maxLength;
		}

		public void UpdateValue(Vector4 val)
		{
			if (head == null)
			{
				head = new ListNode(val);
				head.next = head;
				length++;
				return;
			}
			ListNode next = head;
			while (next.next != head)
			{
				next = next.next;
			}
			next.next = new ListNode(val, head);
			head = next.next;
		}

		public void Add(Vector4 val)
		{
			ListNode listNode = new ListNode(val);
			if (head == null)
			{
				head = listNode;
				tail = listNode;
				listNode.next = listNode;
			}
			else
			{
				listNode.next = head;
				tail.next = listNode;
				head = listNode;
				if (length >= maxLength)
				{
					tail = listNode;
				}
			}
			if (length < maxLength)
			{
				length++;
			}
		}

		public Vector4[] ConvertToArray()
		{
			List<Vector4> list = new List<Vector4>();
			ListNode next = head;
			for (int i = 0; i < maxLength; i++)
			{
				list.Add(next.val);
				next = next.next;
			}
			list.Reverse();
			return list.ToArray();
		}
	}

	public bool isEnabled;

	private static readonly int frameInterval = 16;

	private static readonly float displacementLimit = 0.12f;

	private static readonly int rippleCount = 12;

	private ComputeBuffer m_charRippleBuffer;

	private int m_counter;

	private Vector3 m_prevPos;

	private float m_lastSinceTime;

	private CircularLinkedList m_posList = new CircularLinkedList(rippleCount);

	private int _CharacterRippleBufferCount { get; } = Shader.PropertyToID("_CharacterRippleBufferCount");

	private int _CharacterRippleBuffer { get; } = Shader.PropertyToID("_CharacterRippleBuffer");

	private int _CharacterRippleCurrentPos { get; } = Shader.PropertyToID("_CharacterRippleCurrentPos");

	private int _CharacterRippleTime { get; } = Shader.PropertyToID("_CharacterRippleTime");

	private void OnEnable()
	{
		float timeSinceLevelLoad = Time.timeSinceLevelLoad;
		for (int i = 0; i < rippleCount; i++)
		{
			m_posList.Add(new Vector4(transform.position.x, transform.position.y, transform.position.z, timeSinceLevelLoad));
		}
		m_charRippleBuffer = new ComputeBuffer(rippleCount, 16, ComputeBufferType.Structured);
		m_charRippleBuffer.SetData(m_posList.ConvertToArray());
		m_prevPos = transform.position;
		m_lastSinceTime = timeSinceLevelLoad + 5f;
		m_counter = frameInterval - 1;
		Shader.SetGlobalFloat(_CharacterRippleTime, m_lastSinceTime);
		Shader.SetGlobalVector(_CharacterRippleCurrentPos, transform.position);
		Shader.SetGlobalInt(_CharacterRippleBufferCount, rippleCount);
		Shader.SetGlobalBuffer(_CharacterRippleBuffer, m_charRippleBuffer);
	}

	private void OnDisable()
	{
		Shader.SetGlobalFloat(_CharacterRippleTime, Time.timeSinceLevelLoad);
		Shader.SetGlobalVector(_CharacterRippleCurrentPos, transform.position);
		m_charRippleBuffer.Dispose();
		m_prevPos = transform.position;
		m_prevPos.y += 100f;
	}

	private void Update()
	{
		if (!isEnabled)
		{
			return;
		}
		Shader.SetGlobalFloat(_CharacterRippleTime, Time.timeSinceLevelLoad);
		Shader.SetGlobalVector(_CharacterRippleCurrentPos, transform.position);
		if ((transform.position.xz() - m_prevPos.xz()).magnitude > displacementLimit)
		{
			m_counter += 2;
		}
		if (m_counter >= frameInterval)
		{
			m_counter = 0;
			for (int i = 1; i <= 2; i++)
			{
				Vector3 vector = Vector3.Lerp(m_prevPos, transform.position, 0.5f * (float)i);
				float w = Mathf.Lerp(m_lastSinceTime, Time.timeSinceLevelLoad, 0.5f * (float)i);
				m_posList.UpdateValue(new Vector4(vector.x, vector.y, vector.z, w));
			}
			m_charRippleBuffer.SetData(m_posList.ConvertToArray());
			Shader.SetGlobalBuffer(_CharacterRippleBuffer, m_charRippleBuffer);
			m_prevPos = transform.position;
			m_lastSinceTime = Time.timeSinceLevelLoad;
		}
	}
}
