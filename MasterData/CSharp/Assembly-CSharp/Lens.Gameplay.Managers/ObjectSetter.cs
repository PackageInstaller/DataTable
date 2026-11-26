using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Managers;

public class ObjectSetter<T, TVal, TLayer> : Setter<TVal, TLayer>, ITokenSetter, ISetter, IClass where T : Object
{
	public T target { get; private set; }

	public int propertyId { get; private set; }

	public long tokenId { get; private set; }

	public override bool isValid
	{
		get
		{
			if (base.isValid)
			{
				return target;
			}
			return false;
		}
	}

	public void Initialize(T target, int propertyId, long tokenId, IConflictResolver<TVal, TLayer> resolver = null)
	{
		this.target = target;
		this.propertyId = propertyId;
		this.tokenId = tokenId;
		if (resolver != null)
		{
			this.resolver = resolver;
		}
	}

	public override void OnValueChanged(SetterData<TVal, TLayer> cur, SetterData<TVal, TLayer> pre)
	{
		if ((bool)target)
		{
			base.OnValueChanged(cur, pre);
			SetterStorage.TryLinkerApply(target, propertyId, value);
		}
	}

	public void BindTarget(T target)
	{
		this.target = target;
		Invoke();
	}

	public override void OnReset()
	{
		base.OnReset();
		target = null;
		propertyId = 0;
		tokenId = 0L;
	}
}
