using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Gameplay.Modules.Integrate;

public class SystemLocker : IClass
{
	private const string _lockPrefabPath = "Program/System/pre_systemLock.prefab";

	private const float _halfWidth = 12.5f;

	private const float _halfHeight = 18.5f;

	private int _systemId;

	private GameObject _preLock;

	private object _register;

	private object _obj;

	private Vector3 _originPos;

	private List<Action> _revertHandle;

	private Action<int, bool> _callback;

	private LuaFunction _luaCallback;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int SystemId
	{
		get
		{
			return _systemId;
		}
		set
		{
			_systemId = value;
		}
	}

	public SystemLocker(int systemId)
	{
		_systemId = systemId;
		if (_revertHandle == null)
		{
			_revertHandle = new List<Action>();
		}
	}

	public SystemLocker()
	{
	}

	public void OnReset()
	{
		_systemId = -1;
		_preLock = null;
		_obj = null;
		_revertHandle?.Clear();
		_originPos = Vector3.zero;
		_callback = null;
		if (_register != null && _register is LuaTable luaTable)
		{
			luaTable.Dispose();
		}
		_register = null;
		_luaCallback?.Dispose();
		_luaCallback = null;
	}

	public void Unlock()
	{
		TriggerCallback();
	}

	public void AddRevertHandle(Action handle)
	{
		_revertHandle.Add(handle);
	}

	public void SetCallback(Action<int, bool> callback, object register, object obj)
	{
		_callback = callback;
		_register = register;
		_obj = obj;
	}

	public void TriggerCallback()
	{
		if ((_luaCallback != null || _callback != null) && _obj != null && !_obj.IsNull())
		{
			_callback?.Invoke(_systemId, arg2: true);
			if (_register == null)
			{
				_luaCallback?.Action(_systemId, a2: true);
			}
			else
			{
				_luaCallback?.Action(_register, _systemId, a3: true);
			}
		}
	}

	public bool TryShowOrHide(RectTransform dependent, bool isUnlock)
	{
		return AzurWorld.IntegrateMgr.SystemUnlockModule.TryShowOrHide(_systemId, dependent, isUnlock);
	}

	public void GrayTransform()
	{
	}

	public void AddLockIcon(Transform dependTrans, SystemLockType lockType, Vector3 offset = default(Vector3))
	{
		if (_preLock == null)
		{
			_preLock = new GameObject("SystemLockIcon");
		}
		RectTransform component = dependTrans.GetComponent<RectTransform>();
		Vector3 position = (_originPos = component.position);
		Transform transform = _preLock.transform;
		transform.SetParent(component, worldPositionStays: false);
		float num = component.sizeDelta.x * 0.5f + 12.5f;
		float num2 = component.sizeDelta.y * 0.5f + 12.5f;
		switch (lockType)
		{
		case SystemLockType.Bottom:
			offset.y -= num2;
			position.y += num2 * 0.5f;
			break;
		case SystemLockType.Top:
			offset.y += num2;
			position.y -= num2 * 0.5f;
			break;
		case SystemLockType.Right:
			offset.x += num;
			position.x -= num * 0.5f;
			break;
		default:
			offset.x -= num;
			position.x += num * 0.5f;
			break;
		}
		component.position = position;
		transform.localPosition = offset;
	}

	public void RemoveLockIcon()
	{
		if (!(_preLock == null))
		{
			Transform parent = _preLock.transform.parent;
			BoundGameObject.Destroy(_preLock);
			_preLock = null;
			parent.SetPosition(_originPos.x, _originPos.y, _originPos.z);
		}
	}

	public void dispose()
	{
		MJLog.LogError("解锁系统：locker必须由manager回收");
	}

	public void onDestroy()
	{
		ClassManager.Free(this);
	}

	public void unlock()
	{
		Unlock();
	}

	public void addRevertHandle(Action handle)
	{
		AddRevertHandle(handle);
	}

	public void setCallback(LuaFunction luaFunc, LuaTable register, GameObject obj)
	{
		_luaCallback = luaFunc;
		_register = register;
		_obj = obj;
	}

	public void triggerCallBack()
	{
		TriggerCallback();
	}

	public bool tryShowOrHide(RectTransform dependent, bool isUnlock)
	{
		return TryShowOrHide(dependent, isUnlock);
	}

	public void grayTransform(bool isGray)
	{
		GrayTransform();
	}

	public void addLockIcon(Transform dependTrans, SystemLockType lockType, Vector3 offset = default(Vector3))
	{
		AddLockIcon(dependTrans, lockType, offset);
	}

	public void removeLockIcon()
	{
		RemoveLockIcon();
	}
}
