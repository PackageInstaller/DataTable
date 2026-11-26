using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld;

public class EntityInput<T> : ValueInput<T>
{
	private Action<EntityHandle> callback;

	private EntityHandle _value;

	private EntityHandle _defaultValue;

	public new EntityHandle value
	{
		get
		{
			EntityHandle entityHandle = _value;
			entityHandle = ((getter == null) ? parent.graph.entity : getter());
			if (callback != null)
			{
				callback(entityHandle);
			}
			return entityHandle;
		}
	}

	public override object defaultValue
	{
		get
		{
			return _defaultValue;
		}
		set
		{
			_defaultValue = (EntityHandle)value;
		}
	}

	public override object serializedValue
	{
		get
		{
			return _value;
		}
		set
		{
			_value = (EntityHandle)value;
		}
	}

	public override bool isDefaultValue => ObjectUtils.AnyEquals(serializedValue, defaultValue);

	public override Type type => typeof(EntityHandle);

	public new event ValueHandler<EntityHandle> getter;

	public EntityInput(FlowNode parent, string name, string ID)
		: base(parent, name, ID)
	{
	}

	public EntityInput<T> SetDefaultAndSerializedValue(EntityHandle v)
	{
		_defaultValue = v;
		_value = v;
		return this;
	}

	public new EntityHandle GetValue()
	{
		return value;
	}

	public override object GetObjectValue()
	{
		return value;
	}

	public override void BindTo(ValueOutput source)
	{
		if (source is ValueOutput<EntityHandle>)
		{
			getter = (source as ValueOutput<EntityHandle>).getter;
		}
		else
		{
			getter = Lens.Gameplay.Modules.BigWorld.FlowCanvas.TypeConverter.GetConverterFuncFromTo<EntityHandle>(source.type, typeof(EntityHandle), source.GetObjectValue);
		}
	}

	public void Append(Action<EntityHandle> callback)
	{
		this.callback = (Action<EntityHandle>)Delegate.Combine(this.callback, callback);
	}

	public override void UnBind()
	{
		getter = null;
		callback = null;
	}

	public static explicit operator EntityHandle(EntityInput<T> port)
	{
		return port.value;
	}
}
