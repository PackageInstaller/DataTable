using System;
using System.Collections.Generic;
using Runtime.Tools;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public sealed class HUDAttachmentDriver : HUDDriver<IHUDAttachmentMixin>, IDriverGlobalHook
{
	private readonly struct AttachmentSortEntry(Transform _root, float _distanceSqr)
	{
		public readonly Transform root = _root;

		public readonly float distanceSqr = _distanceSqr;
	}

	private Transform m_Root;

	private readonly List<AttachmentSortEntry> m_SortEntries = new List<AttachmentSortEntry>(256);

	private GameObjectPool<int, CanvasGroup> m_AttachmentRootPool;

	private static readonly ProfilerMarker kContainerTickMarker = new ProfilerMarker("IHUDAttachmentMixin.Tick");

	private static readonly ProfilerMarker kDispatcherTickMarker = new ProfilerMarker("IHUDAttachmentMixin.OnDispatcherTick");

	public override string Badge => "[A]";

	public override string GetBadge(IHUDAttachmentMixin _mixin)
	{
		List<HUDAttachmentElement> attachments = _mixin.m_Attachments;
		if (attachments == null || attachments.Count <= 0)
		{
			return "[A]";
		}
		return $"[A-{_mixin.m_Attachments.Count}]";
	}

	public override void Initialize(HUDDispatchContext _context, IHUDAttachmentMixin _mixin)
	{
		if (_mixin.m_Attachments == null)
		{
			List<HUDAttachmentElement> list = (_mixin.m_Attachments = new List<HUDAttachmentElement>());
		}
		CanvasGroup canvasGroup = m_AttachmentRootPool.Spawn((int)_mixin.m_ContainerId);
		canvasGroup.transform.localPosition = Vector3.zero;
		canvasGroup.transform.localRotation = Quaternion.identity;
		canvasGroup.transform.localScale = Vector3.one;
		Transform transform = _mixin.transform;
		canvasGroup.name = ((transform != null) ? ("HUDAttachment-" + transform.name + " (" + _mixin.GetType().Name + ")") : $"HUDAttachment-Invalid-{_mixin.m_ContainerId} ({_mixin.GetType().Name})");
		canvasGroup.gameObject.layer = 16;
		canvasGroup.alpha = _mixin.GetVisibility();
		canvasGroup.gameObject.SetActive(value: false);
		_mixin.m_AttachmentRoot = canvasGroup;
	}

	public override void Tick(HUDDispatchContext _context, IHUDAttachmentMixin _mixin, float _deltaTime)
	{
		using (kContainerTickMarker.Auto())
		{
			for (int i = 0; i < _mixin.m_Attachments.Count; i++)
			{
				HUDAttachmentElement hUDAttachmentElement = _mixin.m_Attachments.get_Item(i);
				if (hUDAttachmentElement != null)
				{
					try
					{
						hUDAttachmentElement.Tick(_deltaTime);
					}
					catch (Exception exception)
					{
						Debug.LogError(string.Format("[{0}] Control tick failed. Element:{1}", "IHUDAttachmentMixin", hUDAttachmentElement));
						Debug.LogException(exception);
						hUDAttachmentElement.RequestRecycle();
					}
				}
			}
			CanvasGroup attachmentRoot = _mixin.m_AttachmentRoot;
			attachmentRoot.alpha = _mixin.GetVisibility();
			Transform transform = _mixin.transform;
			if (transform != null)
			{
				attachmentRoot.transform.position = transform.position;
			}
			bool flag = _mixin.RefreshAttachmentsLayout(_context, _deltaTime);
			if (flag && !attachmentRoot.gameObject.activeSelf && transform != null)
			{
				attachmentRoot.name = "HUDAttachment-" + transform.name + " (" + _mixin.GetType().Name + ")";
			}
			if (attachmentRoot.gameObject.activeSelf != flag)
			{
				attachmentRoot.gameObject.SetActive(flag);
			}
		}
	}

	public override void Dispose(HUDDispatchContext _context, IHUDAttachmentMixin _mixin)
	{
		_mixin.ClearAttachments();
		_mixin.m_AttachmentRoot.gameObject.SetActive(value: false);
		m_AttachmentRootPool.TryRecycle((int)_mixin.m_ContainerId);
		_mixin.m_AttachmentRoot = null;
	}

	public void OnDispatcherCreated(HUDDispatchContext _context)
	{
		GameObject gameObject = new GameObject("Attachments");
		gameObject.transform.SetParent(_context.Root, worldPositionStays: false);
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		gameObject.layer = 16;
		gameObject.AddComponent<Canvas>().renderMode = RenderMode.WorldSpace;
		gameObject.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
		m_Root = gameObject.transform;
		GameObject gameObject2 = new GameObject("Template");
		gameObject2.transform.SetParent(m_Root, worldPositionStays: false);
		gameObject2.transform.localPosition = Vector3.zero;
		gameObject2.transform.localRotation = Quaternion.identity;
		gameObject2.transform.localScale = Vector3.one;
		gameObject2.layer = 16;
		CanvasGroup template = gameObject2.AddComponent<CanvasGroup>();
		m_AttachmentRootPool = new GameObjectPool<int, CanvasGroup>(template);
	}

	public void OnDispatcherDisposing(HUDDispatchContext _context)
	{
		m_AttachmentRootPool?.Dispose();
		m_AttachmentRootPool = null;
		m_SortEntries.Clear();
		if (!(m_Root == null))
		{
			UnityEngine.Object.Destroy(m_Root.gameObject);
			m_Root = null;
		}
	}

	public void OnDispatcherTick(HUDDispatchContext _context)
	{
		using (kDispatcherTickMarker.Auto())
		{
			if (m_AttachmentRootPool == null)
			{
				return;
			}
			m_SortEntries.Clear();
			Vector3 cameraPosition = _context.m_CameraPosition;
			foreach (CanvasGroup value in m_AttachmentRootPool.m_ActiveElements.Values)
			{
				Transform transform = value.transform;
				if (TryGetVisibleAttachmentDistance(transform, cameraPosition, out var _distanceSqr))
				{
					m_SortEntries.Add(new AttachmentSortEntry(transform, _distanceSqr));
				}
			}
			if (m_SortEntries.Count <= 1)
			{
				return;
			}
			m_SortEntries.Sort((AttachmentSortEntry a, AttachmentSortEntry b) =>
			{
				float distanceSqr = b.distanceSqr;
				return distanceSqr.CompareTo(a.distanceSqr);
			});
			for (int num = 0; num < m_SortEntries.Count; num++)
			{
				Transform root = m_SortEntries.get_Item(num).root;
				if (root.GetSiblingIndex() != num)
				{
					root.SetSiblingIndex(num);
				}
			}
		}
	}

	private static bool TryGetVisibleAttachmentDistance(Transform _root, Vector3 _cameraPosition, out float _distanceSqr)
	{
		_distanceSqr = 0f;
		if (!_root.gameObject.activeInHierarchy)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < _root.childCount; i++)
		{
			Transform child = _root.GetChild(i);
			if (child.gameObject.activeInHierarchy)
			{
				float sqrMagnitude = (child.position - _cameraPosition).sqrMagnitude;
				if (!flag || sqrMagnitude < _distanceSqr)
				{
					_distanceSqr = sqrMagnitude;
					flag = true;
				}
			}
		}
		return flag;
	}
}
