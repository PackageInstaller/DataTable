using System;

namespace GameLogic.WorldModule;

public abstract class DungeonContext_endCondition : IDisposable
{
	public int ConditionType;

	protected int _paramY;

	protected string _paramZ;

	protected int _paramIntZ = -1;

	public string ParamZ => _paramZ;

	public abstract void Dispose();

	public abstract bool IsTrue();

	public virtual void Init(int in_paramY, string in_paramZ)
	{
		_paramY = in_paramY;
		_paramZ = in_paramZ;
	}

	protected int getParamIntZ()
	{
		if (_paramIntZ < 0)
		{
			_paramIntZ = 0;
			int.TryParse(_paramZ, out _paramIntZ);
		}
		return _paramIntZ;
	}
}
