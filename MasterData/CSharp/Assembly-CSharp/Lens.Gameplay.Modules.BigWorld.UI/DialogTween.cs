using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using DG.Tweening;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DialogTween : MonoBehaviour
{
	public class ItemTemplatePool
	{
		private List<DialogItem> m_templates;

		private List<DialogItem> m_items = new List<DialogItem>();

		public void Init(List<DialogItem> templates, Transform poolRoot)
		{
			if (templates != null)
			{
				m_templates = templates;
			}
		}

		public void Clear()
		{
			for (int i = 0; i < m_items.Count; i++)
			{
				ClassManager.Free(m_items.get_Item(i));
			}
			m_items.Clear();
		}

		public DialogItem Get(string templateName)
		{
			for (int i = 0; i < m_items.Count; i++)
			{
				DialogItem dialogItem = m_items.get_Item(i);
				if (dialogItem.dialogItemName == templateName)
				{
					m_items.RemoveAt(i);
					return dialogItem;
				}
			}
			if (m_templates != null)
			{
				for (int j = 0; j < m_templates.Count; j++)
				{
					DialogItem dialogItem2 = m_templates.get_Item(j);
					if (dialogItem2.dialogItemName == templateName)
					{
						return dialogItem2.Clone();
					}
				}
			}
			return null;
		}

		public void Free(DialogItem item)
		{
			item.item.SetActive(value: false);
			item.ResetState();
			m_items.Add(item);
		}
	}

	[Serializable]
	public class DialogItem : IClass
	{
		public enum EDialogState
		{
			None,
			AnimationIn,
			AnimationOut
		}

		private EDialogState m_state;

		public string dialogItemName;

		public GameObject item;

		private int m_duration;

		private int m_curTime;

		private string m_animationOut;

		private string m_animationInit;

		private string m_animationComplete;

		private int m_outTime;

		private Tween m_tween;

		private Vector3 m_curPosition;

		[HideInInspector]
		public EDialogState state => m_state;

		public int index { get; set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public DialogItem Clone()
		{
			DialogItem dialogItem = ClassManager.Get<DialogItem>();
			dialogItem.dialogItemName = dialogItemName;
			dialogItem.item = UnityEngine.Object.Instantiate(item);
			dialogItem.item.transform.SetParent(item.transform.parent);
			dialogItem.item.SetActive(value: false);
			return dialogItem;
		}

		public void ResetState()
		{
			m_state = EDialogState.None;
		}

		public void SetDuration(int duration)
		{
			m_duration = duration;
		}

		private void ResetTween()
		{
			if (m_tween != null && m_tween.active)
			{
				m_tween.Complete();
				m_tween.Kill();
				m_tween = null;
			}
		}

		public void SetOutTime(int outDuration)
		{
			m_outTime = outDuration;
		}

		public void SetAnimationOut(string animationOut)
		{
			m_animationOut = animationOut;
		}

		public void SetAnimationInit(string animationInit)
		{
			m_animationInit = animationInit;
		}

		public void SetAnimationComplete(string animationComplete)
		{
			m_animationComplete = animationComplete;
		}

		public void SetPosition(Vector3 position, RectTransform parent)
		{
			m_curPosition = position;
			item.transform.SetParent(parent);
			RectTransform rectTransform = item.transform as RectTransform;
			if (rectTransform != null)
			{
				rectTransform.anchoredPosition3D = position;
				rectTransform.localScale = Vector3.one;
				rectTransform.localRotation = Quaternion.identity;
			}
		}

		public void PlayIn(string animationIn)
		{
			if (m_state != EDialogState.AnimationIn)
			{
				m_curTime = 0;
				item.SetActive(value: true);
				m_state = EDialogState.AnimationIn;
				Animation component = item.GetComponent<Animation>();
				component.Play(m_animationInit);
				component.Play(animationIn);
			}
		}

		public void Complete()
		{
			Animation component = item.GetComponent<Animation>();
			if (m_state == EDialogState.AnimationOut)
			{
				item.SetActive(value: false);
			}
			else if (m_state == EDialogState.AnimationIn)
			{
				component.Play(m_animationComplete);
			}
			ResetTween();
		}

		public void PlayOut(string animation)
		{
			if (m_state != EDialogState.AnimationOut)
			{
				m_state = EDialogState.AnimationOut;
				m_curTime = 0;
				item.GetComponent<Animation>().Play(animation);
			}
		}

		public void Update(float deltaTime)
		{
			if (m_state == EDialogState.AnimationIn)
			{
				m_curTime += (int)(deltaTime * 1000f);
				if (m_duration > 0 && m_curTime >= m_duration)
				{
					PlayOut(m_animationOut);
				}
			}
			else if (m_state == EDialogState.AnimationOut)
			{
				m_curTime += (int)(deltaTime * 1000f);
				if (m_curTime >= m_outTime)
				{
					m_state = EDialogState.None;
					m_curTime = 0;
				}
			}
		}

		public void ToTargetPos(Vector3 position, int slowTime)
		{
			ResetTween();
			m_tween = DOTween.To(GetPosition, SetPosition, position, (float)slowTime / 1000f);
			m_tween.SetEase(Ease.OutCubic);
		}

		private Vector3 GetPosition()
		{
			return m_curPosition;
		}

		private void SetPosition(Vector3 pos)
		{
			m_curPosition = pos;
			if (item.transform is RectTransform rectTransform)
			{
				rectTransform.anchoredPosition3D = m_curPosition;
			}
		}

		public void OnReset()
		{
			UnityEngine.Object.Destroy(item);
			item = null;
			ResetTween();
		}
	}

	public RectTransform itemPoolroot;

	public RectTransform root;

	public List<DialogItem> dialogItemTemplates;

	public RectTransform view;

	public Vector2 cellSize;

	public Vector2 cellScale;

	public int maxCount = 2;

	public int delay;

	public string animation_in;

	public string animation_out;

	public string animation_init;

	public string animation_complete;

	public int dialogDuration = 2000;

	public int slowDuration = 200;

	public int outDuration = 200;

	private bool m_init;

	private ItemTemplatePool m_itemPool;

	private List<Vector3> m_itemPositions;

	private Queue<DialogItem> m_dialogQueue;

	private Queue<DialogItem> m_curDialogs;

	private bool isRunning;

	public Action allDialogsEnd;

	private int m_curTime;

	private void Awake()
	{
		m_itemPositions = new List<Vector3>(4);
		m_dialogQueue = new Queue<DialogItem>(4);
		m_curDialogs = new Queue<DialogItem>(4);
		m_itemPool = new ItemTemplatePool();
		m_itemPool.Init(dialogItemTemplates, itemPoolroot);
		InitPosition();
	}

	private void OnEnable()
	{
		Clear();
	}

	private void OnDisable()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<DialogItem> enumerator = m_curDialogs.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Complete();
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void Update()
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (m_curDialogs == null || m_dialogQueue == null)
		{
			return;
		}
		if (m_curDialogs.Count > 0 || m_dialogQueue.Count > 0)
		{
			isRunning = true;
		}
		else if (isRunning)
		{
			isRunning = false;
			allDialogsEnd?.Invoke();
		}
		if (m_dialogQueue.Count > 0)
		{
			m_curTime += (int)(Time.deltaTime * 1000f);
			if (m_curTime >= delay && m_curDialogs.Count < maxCount + 1)
			{
				DialogItem item = m_dialogQueue.Dequeue();
				OnAddDialog(item);
				m_curTime = 0;
			}
		}
		Enumerator<DialogItem> enumerator = m_curDialogs.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Update(Time.deltaTime);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		if (m_curDialogs.Count > 0 && m_curDialogs.Peek().state == DialogItem.EDialogState.None)
		{
			m_itemPool.Free(m_curDialogs.Dequeue());
		}
	}

	private void OnAddDialog(DialogItem item)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (item.item == null)
		{
			return;
		}
		item.SetAnimationInit(animation_init);
		item.SetAnimationComplete(animation_complete);
		item.SetAnimationOut(animation_out);
		item.SetDuration(dialogDuration);
		item.SetOutTime(outDuration);
		item.SetPosition(m_itemPositions.get_Item(0), root);
		item.PlayIn(animation_in);
		item.index = 0;
		Enumerator<DialogItem> enumerator;
		if (m_curDialogs.Count < maxCount)
		{
			enumerator = m_curDialogs.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					DialogItem current = enumerator.Current;
					current.index++;
					Vector3 position = m_itemPositions.get_Item(current.index);
					current.ToTargetPos(position, slowDuration);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			m_curDialogs.Enqueue(item);
			return;
		}
		m_curDialogs.Peek().PlayOut(animation_out);
		enumerator = m_curDialogs.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				DialogItem current2 = enumerator.Current;
				current2.index++;
				if (current2.index < maxCount)
				{
					Vector3 position2 = m_itemPositions.get_Item(current2.index);
					current2.ToTargetPos(position2, slowDuration);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_curDialogs.Enqueue(item);
	}

	private void InitPosition()
	{
		if (!m_init)
		{
			if (m_itemPositions == null)
			{
				m_itemPositions = new List<Vector3>();
			}
			for (int i = 0; i < maxCount; i++)
			{
				m_itemPositions.Add(new Vector3(0f, cellSize.y * cellScale.y * (float)i, 0f));
			}
			m_init = true;
		}
	}

	public GameObject AddDialog(string templateName)
	{
		DialogItem dialogItem = m_itemPool.Get(templateName);
		if (dialogItem == null || dialogItem.item == null)
		{
			return null;
		}
		m_dialogQueue.Enqueue(dialogItem);
		InitPosition();
		return dialogItem.item;
	}

	public void Clear()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (m_dialogQueue == null)
		{
			return;
		}
		Enumerator<DialogItem> enumerator = m_dialogQueue.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				DialogItem current = enumerator.Current;
				m_itemPool.Free(current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_dialogQueue.Clear();
		enumerator = m_curDialogs.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				DialogItem current2 = enumerator.Current;
				m_itemPool.Free(current2);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_curDialogs.Clear();
	}

	private void OnDestroy()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (m_dialogQueue == null)
		{
			return;
		}
		m_itemPositions.Clear();
		Enumerator<DialogItem> enumerator = m_dialogQueue.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				DialogItem current = enumerator.Current;
				current.OnReset();
				PoolManager.Instance.FastRecycle(current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_dialogQueue.Clear();
		enumerator = m_curDialogs.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				DialogItem current2 = enumerator.Current;
				current2.OnReset();
				PoolManager.Instance.FastRecycle(current2);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		m_curDialogs.Clear();
		m_itemPool.Clear();
		m_init = false;
	}
}
