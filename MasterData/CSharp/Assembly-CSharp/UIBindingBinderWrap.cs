using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public struct UIBindingBinderWrap<T> where T : UIEntity
{
	public BindDataComponent.BindData bindData;

	private T m_value;

	public T Value
	{
		get
		{
			return m_value;
		}
		set
		{
			BinderBase linker = UIBinding.GetLinker(bindData.binderType);
			if (bindData.linkId == 10200)
			{
				linker.SetSystemObject(bindData.obj, bindData.linkId, value);
			}
		}
	}

	public void Dispose()
	{
		if (m_value != null)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(m_value);
			m_value = null;
		}
	}

	public UIBindingBinderWrap(string NodeName, BindDataComponent bind, IUIEntity parent)
	{
		bind.GetBinder(NodeName, out bindData);
		GameObject gameObject = null;
		if (bindData.obj is UIBinding uIBinding)
		{
			gameObject = uIBinding.gameObject;
		}
		if (gameObject != null)
		{
			if (parent is UIEntity uIEntity)
			{
				m_value = uIEntity.AddModuleMulti<T, GameObject>(uIEntity, gameObject);
			}
			else
			{
				m_value = null;
			}
		}
		else
		{
			m_value = null;
			MJLog.LogError("{0}绑定为空,生成module绑定为空", bindData.obj.name, ELogModule.UIMgr);
		}
	}
}
