using System;
using System.Collections.Generic;
using Lens.Framework;
using Runtime;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public interface IHUDAttachmentMixin : IHUDMixin, IHUDContainer
{
	const string kDefault = "Program/HUD2/hud_state_default.prefab";

	static readonly ProfilerMarker kLayoutMarker;

	static readonly ProfilerMarker kResolveAnchorMarker;

	List<HUDAttachmentElement> m_Attachments { get; set; }

	CanvasGroup m_AttachmentRoot { get; set; }

	bool TryGetAnchorInfo(out HUDAnchorInfo _anchorInfo);

	private HUDAttachmentElement AddAttachment(string _path, IHUDAttachmentControl _control, int _index = -1)
	{
		HUDAttachmentElement hUDAttachmentElement = TryAddAttachment(_path, _control, _index);
		if (hUDAttachmentElement == null && !(_path == "Program/HUD2/hud_state_default.prefab"))
		{
			return AddDefaultAttachment(_index);
		}
		return hUDAttachmentElement;
	}

	T AddAttachment<T>(string _path, Action<T> _onLoadedAction, int _index = -1) where T : class, IHUDAttachmentControl
	{
		HUDAttachmentElement hUDAttachmentElement = AddAttachment(_path, ClassManager.Get<T>(), _index);
		if (hUDAttachmentElement != null && _onLoadedAction != null)
		{
			IHUDAttachmentControl control = hUDAttachmentElement.m_Control;
			T control2 = control as T;
			if (control2 != null)
			{
				hUDAttachmentElement.SetOnLoadedAction(() =>
				{
					_onLoadedAction(control2);
				});
			}
		}
		return hUDAttachmentElement?.m_Control as T;
	}

	private HUDAttachmentElement AddDefaultAttachment(int _index = -1)
	{
		return TryAddAttachment("Program/HUD2/hud_state_default.prefab", ClassManager.Get<AnimationClipControl>(), _index);
	}

	private HUDAttachmentElement TryAddAttachment(string _path, IHUDAttachmentControl _control = null, int _index = -1)
	{
		try
		{
			if (_control == null)
			{
				_control = ClassManager.Get<EmptyControl>();
			}
			return CreateAttachment(_path, _control, _index);
		}
		catch (Exception exception)
		{
			Debug.LogError("[IHUDAttachmentMixin] Add attachment failed. Path:" + _path);
			Debug.LogException(exception);
			FreeControl(_control);
			return null;
		}
	}

	private static void FreeControl(IHUDAttachmentControl _control)
	{
		if (_control != null)
		{
			ClassManager.Free(_control);
		}
	}

	private static HUDAttachmentElement FailCreateAttachment(string _message, IHUDAttachmentControl _control)
	{
		Debug.LogError("[IHUDAttachmentMixin] " + _message);
		FreeControl(_control);
		return null;
	}

	private static void RollbackCreateAttachment(HUDResourceHandle _loadHandle, HUDAttachmentElement _attachment, IHUDAttachmentControl _control)
	{
		_loadHandle?.Release();
		if (_control != null)
		{
			_control.m_Element = null;
			FreeControl(_control);
		}
		if (_attachment != null)
		{
			ClassManager.Free(_attachment);
		}
	}

	private HUDAttachmentElement CreateAttachment(string _path, IHUDAttachmentControl _control, int _index)
	{
		if (m_Attachments == null)
		{
			List<HUDAttachmentElement> list = (m_Attachments = new List<HUDAttachmentElement>());
		}
		HUDDispatchContext hUDContext = m_HUDContext;
		if (hUDContext == null || !hUDContext.Valid)
		{
			return FailCreateAttachment("CreateAttachment failed: HUD context not initialized. Path:" + _path, _control);
		}
		HUDResourceHandle hUDResourceHandle = hUDContext.Resources.Instantiate(_path, m_AttachmentRoot.transform);
		if (hUDResourceHandle == null || hUDResourceHandle.State == EHUDResourceHandleState.Failed)
		{
			hUDResourceHandle?.Release();
			return FailCreateAttachment("Instantiate failed: " + _path, _control);
		}
		HUDAttachmentElement hUDAttachmentElement = null;
		try
		{
			hUDAttachmentElement = ClassManager.Get<HUDAttachmentElement>();
			hUDAttachmentElement.Initialize(hUDResourceHandle, _control);
		}
		catch (Exception exception)
		{
			Debug.LogError(string.Format("[{0}] Attachment create failed. Path:{1} Element:{2}", "IHUDAttachmentMixin", _path, hUDAttachmentElement));
			Debug.LogException(exception);
			RollbackCreateAttachment(hUDResourceHandle, hUDAttachmentElement, _control);
			return null;
		}
		int index = ((_index < 0) ? m_Attachments.Count : Mathf.Min(_index, m_Attachments.Count));
		m_Attachments.Insert(index, hUDAttachmentElement);
		return hUDAttachmentElement;
	}

	bool RecycleAttachmentAt(int _index)
	{
		if (_index < 0 || _index >= m_Attachments.Count)
		{
			Debug.LogError(string.Format("[{0}] Invalid attachment index {1} on {2}", "IHUDAttachmentMixin", _index, this));
			return false;
		}
		HUDAttachmentElement hUDAttachmentElement = m_Attachments.get_Item(_index);
		m_Attachments.RemoveAt(_index);
		if (hUDAttachmentElement == null)
		{
			return true;
		}
		try
		{
			hUDAttachmentElement.Recycle();
		}
		finally
		{
			ClassManager.Free(hUDAttachmentElement);
		}
		return true;
	}

	[InspectorButton(false, "")]
	void ClearAttachments()
	{
		if (m_Attachments != null)
		{
			for (int num = m_Attachments.Count - 1; num >= 0; num--)
			{
				RecycleAttachmentAt(num);
			}
		}
	}

	bool RefreshAttachmentsLayout(HUDDispatchContext _context, float _deltaTime)
	{
		using (kLayoutMarker.Auto())
		{
			if (m_Attachments != null)
			{
				for (int num = m_Attachments.Count - 1; num >= 0; num--)
				{
					HUDAttachmentElement hUDAttachmentElement = m_Attachments.get_Item(num);
					if (hUDAttachmentElement == null)
					{
						RecycleAttachmentAt(num);
					}
					else if (hUDAttachmentElement.m_RecycleRequested)
					{
						bool num2 = hUDAttachmentElement.IsLoadFailed && hUDAttachmentElement.Path != "Program/HUD2/hud_state_default.prefab";
						RecycleAttachmentAt(num);
						if (num2)
						{
							AddDefaultAttachment(num);
						}
					}
				}
			}
			int num3;
			if (_context != null)
			{
				List<HUDAttachmentElement> attachments = m_Attachments;
				num3 = ((attachments != null && attachments.Count > 0) ? 1 : 0);
			}
			else
			{
				num3 = 0;
			}
			bool flag = (byte)num3 != 0;
			HUDAttachmentAnchorFrame hUDAttachmentAnchorFrame = HUDAttachmentAnchorFrame.kInvalid;
			if (flag)
			{
				hUDAttachmentAnchorFrame = ResolveAttachmentAnchorFrame(_context);
				flag = hUDAttachmentAnchorFrame.valid;
			}
			if (!flag)
			{
				if (m_Attachments != null)
				{
					for (int i = 0; i < m_Attachments.Count; i++)
					{
						m_Attachments.get_Item(i)?.ResetLayout();
					}
				}
				return false;
			}
			float num4 = 0f;
			int num5 = 0;
			bool flag2 = this.GetVisibility() > 0f;
			bool flag3 = false;
			for (int j = 0; j < m_Attachments.Count; j++)
			{
				HUDAttachmentElement hUDAttachmentElement2 = m_Attachments.get_Item(j);
				if (hUDAttachmentElement2 == null || hUDAttachmentElement2.m_RecycleRequested || !hUDAttachmentElement2.m_Instance)
				{
					continue;
				}
				HUDAnchorInfo _anchorData = HUDAnchorInfo.kInvalid;
				bool flag4 = hUDAttachmentElement2.IgnoreLayout(out _anchorData);
				if (!flag4)
				{
					if (hUDAttachmentElement2.m_Instance.transform.GetSiblingIndex() != num5)
					{
						hUDAttachmentElement2.m_Instance.transform.SetSiblingIndex(num5);
					}
					num5++;
				}
				bool flag5 = flag2;
				if (flag5)
				{
					try
					{
						flag5 = hUDAttachmentElement2.IsVisible();
					}
					catch (Exception exception)
					{
						Debug.LogError(string.Format("[{0}] Control visibility failed. Element:{1}", "IHUDAttachmentMixin", hUDAttachmentElement2));
						Debug.LogException(exception);
						hUDAttachmentElement2.RequestRecycle();
						flag5 = false;
					}
				}
				Vector3 targetOffset = Vector3.zero;
				HUDAttachmentAnchorFrame hUDAttachmentAnchorFrame2 = hUDAttachmentAnchorFrame;
				if (flag4 && !string.IsNullOrEmpty(_anchorData.boneName))
				{
					hUDAttachmentAnchorFrame2 = ResolveAttachmentAnchorFrame(_context, _anchorData.boneName);
					if (!hUDAttachmentAnchorFrame2.valid)
					{
						flag5 = false;
					}
				}
				flag3 |= flag5;
				float _height;
				if (flag4)
				{
					targetOffset = new Vector3(_anchorData.offset.x, _anchorData.offset.y, 0f);
				}
				else if (flag5 && hUDAttachmentElement2.TryGetLayoutHeight(out _height))
				{
					targetOffset = new Vector3(0f, num4, 0f);
					num4 += _height;
				}
				if (flag5)
				{
					Vector3 vector = hUDAttachmentElement2.TickLayoutOffset(targetOffset, _deltaTime);
					hUDAttachmentElement2.m_Instance.transform.SetPositionAndRotation(hUDAttachmentAnchorFrame2.position + hUDAttachmentAnchorFrame2.rotation * vector, hUDAttachmentAnchorFrame2.rotation);
				}
				else
				{
					hUDAttachmentElement2.ResetLayout();
				}
				if (hUDAttachmentElement2.m_Instance.activeSelf != flag5)
				{
					hUDAttachmentElement2.m_Instance.SetActive(flag5);
				}
			}
			for (int k = 0; k < m_Attachments.Count; k++)
			{
				HUDAttachmentElement hUDAttachmentElement3 = m_Attachments.get_Item(k);
				if (hUDAttachmentElement3 != null && !hUDAttachmentElement3.m_RecycleRequested && (bool)hUDAttachmentElement3.m_Instance && hUDAttachmentElement3.IgnoreLayout(out var _))
				{
					Transform transform = hUDAttachmentElement3.m_Instance.transform;
					if (transform.GetSiblingIndex() != num5)
					{
						transform.SetSiblingIndex(num5);
					}
					num5++;
				}
			}
			return flag3;
		}
	}

	HUDAttachmentAnchorFrame ResolveAttachmentAnchorFrame(HUDDispatchContext _context)
	{
		using (kResolveAnchorMarker.Auto())
		{
			if (!TryGetAnchorInfo(out var _anchorInfo))
			{
				return new HUDAttachmentAnchorFrame(_valid: false, Vector3.zero, Quaternion.identity);
			}
			Transform transform = this.ResolveBone(_anchorInfo.boneName);
			if (transform == null)
			{
				return new HUDAttachmentAnchorFrame(_valid: false, Vector3.zero, Quaternion.identity);
			}
			Vector3 vector = transform.position + new Vector3(_anchorInfo.offset.x, _anchorInfo.offset.y, 0f);
			Quaternion rotation = HUDUtility.LookRotation(_context.m_CameraPosition, vector, _context.m_Settings.lookRotationMode);
			return new HUDAttachmentAnchorFrame(_valid: true, vector, rotation);
		}
	}

	HUDAttachmentAnchorFrame ResolveAttachmentAnchorFrame(HUDDispatchContext _context, string _boneName)
	{
		using (kResolveAnchorMarker.Auto())
		{
			Transform transform = this.ResolveBone(_boneName);
			if (transform == null)
			{
				return HUDAttachmentAnchorFrame.kInvalid;
			}
			Vector3 position = transform.position;
			Quaternion rotation = HUDUtility.LookRotation(_context.m_CameraPosition, position, _context.m_Settings.lookRotationMode);
			return new HUDAttachmentAnchorFrame(_valid: true, position, rotation);
		}
	}

	static IHUDAttachmentMixin()
	{
		kLayoutMarker = new ProfilerMarker("IHUDAttachmentMixin.RefreshAttachmentsLayout");
		kResolveAnchorMarker = new ProfilerMarker("IHUDAttachmentMixin.ResolveAttachmentAnchorFrame");
	}
}
