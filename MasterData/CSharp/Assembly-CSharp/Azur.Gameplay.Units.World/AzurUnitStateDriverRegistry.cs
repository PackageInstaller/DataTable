using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Units.World;

public class AzurUnitStateDriverRegistry
{
	private static AzurUnitStateDriverRegistry s_Instance;

	private readonly Dictionary<EWorldObjectType, Func<WorldUnit, IAzurUnitStateDriverImpl>> _typeToFactory = new Dictionary<EWorldObjectType, Func<WorldUnit, IAzurUnitStateDriverImpl>>();

	public static AzurUnitStateDriverRegistry Instance => s_Instance ?? (s_Instance = new AzurUnitStateDriverRegistry());

	private AzurUnitStateDriverRegistry()
	{
		RegisterAll();
	}

	private void RegisterAll()
	{
		Register(EWorldObjectType.PuzzleChestItem, (WorldUnit unit) => ClassManager.Get<PuzzleChestAzurUnitStateDriverImpl>());
		Register(EWorldObjectType.RepairVehicleItem, (WorldUnit unit) => ClassManager.Get<ElevatorAzurUnitStateDriverImpl>());
	}

	public void Register(EWorldObjectType objectType, Func<WorldUnit, IAzurUnitStateDriverImpl> factory)
	{
		_typeToFactory.set_Item(objectType, factory);
	}

	public void Register(EWorldObjectType objectType, IAzurUnitStateDriverImpl impl)
	{
		_typeToFactory.set_Item(objectType, (Func<WorldUnit, IAzurUnitStateDriverImpl>)((WorldUnit _) => impl));
	}

	public void Unregister(EWorldObjectType objectType)
	{
		_typeToFactory.Remove(objectType);
	}

	public IAzurUnitStateDriverImpl Get(EWorldObjectType objectType, WorldUnit unit)
	{
		if (!_typeToFactory.TryGetValue(objectType, out var value))
		{
			return null;
		}
		return value(unit);
	}

	public void Clear()
	{
		_typeToFactory.Clear();
	}

	public void Recycle(IAzurUnitStateDriverImpl impl)
	{
		if (impl != null && impl != DefaultAzurUnitStateDriverImpl.Instance)
		{
			impl.OnReset();
			ClassManager.Free(impl);
		}
	}
}
