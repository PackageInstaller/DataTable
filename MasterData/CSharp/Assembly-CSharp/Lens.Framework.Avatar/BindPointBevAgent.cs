using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Framework.Avatar;

public class BindPointBevAgent : IBevAgent, IAvatarAgent, IClass
{
	private Dictionary<int, ModifyBindPointControl> m_modifyControl;

	public IAvatar avatar { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnInit(IAvatar avatar)
	{
		this.avatar = avatar;
	}

	public void OnReset()
	{
		Cleanup();
		avatar = null;
	}

	public void OnModelUpdate()
	{
		if (m_modifyControl == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ModifyBindPointControl> item in m_modifyControl)
		{
			item.Value.Update(Time.deltaTime);
		}
	}

	public void Cleanup()
	{
		if (m_modifyControl == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ModifyBindPointControl> item in m_modifyControl)
		{
			ClassManager.Free(item.Value);
		}
		m_modifyControl.Clear();
		m_modifyControl = null;
	}

	public void ModifyBindPoint(ModifyBindBoneInfo info)
	{
		if (m_modifyControl == null)
		{
			m_modifyControl = new Dictionary<int, ModifyBindPointControl>();
		}
		Transform transform = avatar.agentProxy.Get<TransformBevAgent>().GetTransform(info.bindBoneName);
		if (!(transform == null))
		{
			int hashCode = info.bindBoneName.GetHashCode();
			bool isNew = false;
			if (!m_modifyControl.TryGetValue(hashCode, out var value))
			{
				value = ClassManager.Get<ModifyBindPointControl>();
				Transform transform2 = new GameObject("modify_" + transform.name).transform;
				transform2.SetParent(transform);
				transform2.localPosition = Vector3.zero;
				info.bindBone = transform2;
				m_modifyControl.Add(hashCode, value);
				isNew = true;
			}
			value.ModifyBindPoint(info, isNew);
		}
	}

	public void RemoveModifyBindPoint(int hashCode)
	{
		if (m_modifyControl != null && m_modifyControl.TryGetValue(hashCode, out var value))
		{
			value.state = ModifyBindPointControl.EUpdateState.ToNormal;
		}
	}

	public bool HasModifyPoint(string name)
	{
		if (m_modifyControl != null)
		{
			return m_modifyControl.ContainsKey(name.GetHashCode());
		}
		return false;
	}

	public Transform GetTransformContainModifyPoint(string name)
	{
		if (m_modifyControl != null && m_modifyControl.TryGetValue(name.GetHashCode(), out var value))
		{
			value.Update(0f);
			return value.bindPoint;
		}
		return avatar.agentProxy.Get<TransformBevAgent>().GetTransform(name);
	}
}
