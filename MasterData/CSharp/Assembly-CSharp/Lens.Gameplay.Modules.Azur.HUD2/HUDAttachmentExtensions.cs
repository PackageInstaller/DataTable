using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public static class HUDAttachmentExtensions
{
	public static T AddAttachment<T>(this IHUDAttachmentMixin _this, string _path, Action<T> _onLoadedAction, int _index = -1) where T : class, IHUDAttachmentControl
	{
		return _this.AddAttachment(_path, _onLoadedAction, _index);
	}

	public static bool HasAttachment(this IHUDAttachmentMixin _this, string _path)
	{
		for (int i = 0; i < (_this.m_Attachments?.Count ?? 0); i++)
		{
			HUDAttachmentElement hUDAttachmentElement = _this.m_Attachments.get_Item(i);
			if (hUDAttachmentElement != null && !hUDAttachmentElement.m_RecycleRequested && hUDAttachmentElement.Path == _path)
			{
				return true;
			}
		}
		return false;
	}

	public static T GetOrAddAttachment<T>(this IHUDAttachmentMixin _this, string _path, Action<T> _onLoadedAction = null, int _index = -1, Func<T, bool> _match = null) where T : class, IHUDAttachmentControl
	{
		List<HUDAttachmentElement> attachments = _this.m_Attachments;
		for (int i = 0; i < (attachments?.Count ?? 0); i++)
		{
			HUDAttachmentElement hUDAttachmentElement = attachments.get_Item(i);
			if (hUDAttachmentElement == null || hUDAttachmentElement.m_RecycleRequested || hUDAttachmentElement.Path != _path)
			{
				continue;
			}
			IHUDAttachmentControl control = hUDAttachmentElement.m_Control;
			T control2 = control as T;
			if (control2 == null || (_match != null && !_match(control2)))
			{
				continue;
			}
			if (_onLoadedAction != null)
			{
				hUDAttachmentElement.SetOnLoadedAction(() =>
				{
					_onLoadedAction(control2);
				});
			}
			return control2;
		}
		return _this.AddAttachment(_path, _onLoadedAction, _index);
	}

	public static void ClearAllAttachments(this IHUDAttachmentMixin _this)
	{
		_this.ClearAttachments();
	}

	public static void RequestRecycle(this IHUDAttachmentControl _control)
	{
		_control?.m_Element?.RequestRecycle();
	}

	public static void RecycleAttachment(this IHUDAttachmentMixin _this, string _path)
	{
		for (int i = 0; i < (_this.m_Attachments?.Count ?? 0); i++)
		{
			HUDAttachmentElement hUDAttachmentElement = _this.m_Attachments.get_Item(i);
			if (hUDAttachmentElement != null && !hUDAttachmentElement.m_RecycleRequested && !(hUDAttachmentElement.Path != _path))
			{
				hUDAttachmentElement.RequestRecycle();
				break;
			}
		}
	}
}
