using System;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class ModuleMask : IComparable<ModuleMask>
{
	private ModuleFlag modules;

	public ModuleFlag Flags => modules;

	public int CompareTo(ModuleMask other)
	{
		if (other == null)
		{
			return 1;
		}
		int num = ModuleCount();
		int value = other.ModuleCount();
		int num2 = num.CompareTo(value);
		if (num2 != 0)
		{
			return num2;
		}
		uint num3 = (uint)modules;
		return num3.CompareTo((uint)other.modules);
	}

	public int ModuleCount()
	{
		int num = 0;
		for (uint num2 = (uint)modules; num2 != 0; num2 &= num2 - 1)
		{
			num++;
		}
		return num;
	}

	public bool HasModule(ModuleFlag m)
	{
		return (modules & m) == m;
	}

	public void AddModule(ModuleFlag m)
	{
		modules |= m;
	}

	public void RemoveModule(ModuleFlag m)
	{
		modules &= ~m;
	}

	public string GetModulesDesc()
	{
		return modules.ToString();
	}

	public void Clear()
	{
		modules = ModuleFlag.None;
	}
}
