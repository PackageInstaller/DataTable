using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public class CustomPropertyViewComponent : TComponent
{
	public UnitView unit;

	public readonly Dictionary<int, TAny> propertyHash = new Dictionary<int, TAny>(201);

	public T GetProperty<T>(ECustomProperty rType)
	{
		return GetProperty<T>((int)rType);
	}

	private T GetProperty<T>(int nKey)
	{
		if (propertyHash.TryGetValue(nKey, out var value))
		{
			return TAnyHelper.GetAny<T>(value);
		}
		return default;
	}

	public void SetProperty<T>(ECustomProperty rType, T rValue, ETAnyType rAnyType)
	{
		SetProperty((int)rType, rValue, rAnyType);
	}

	private void SetProperty<T>(int nKey, T rValue, ETAnyType rAnyType)
	{
		if (!TryGetPropertyAny(nKey, out var rAny))
		{
			rAny = AddProperty(nKey, rAnyType);
		}
		TAnyHelper.SetAny(rAny, rValue);
	}

	private TAny AddProperty(int nKey, ETAnyType rAnyType)
	{
		propertyHash.set_Item(nKey, TAnyHelper.NewAny(rAnyType));
		return propertyHash.get_Item(nKey);
	}

	private bool TryGetPropertyAny(int nKey, out TAny rAny)
	{
		return propertyHash.TryGetValue(nKey, out rAny);
	}

	protected override void OnDispose()
	{
		propertyHash.Clear();
	}

	public override void OnCreate(TEntity entity)
	{
		unit = entity as UnitView;
	}
}
