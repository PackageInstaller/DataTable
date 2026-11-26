namespace Lens.Gameplay.Modules.BigWorld;

public class CommonValueTransmitArgs : BaseTransmitArgs
{
	private int _intVal;

	private float _floatVal;

	private double _doubleVal;

	private bool _boolVal;

	public void SetInt(int val)
	{
		_intVal = val;
	}

	public int GetInt()
	{
		return _intVal;
	}

	public void SetFloat(float val)
	{
		_floatVal = val;
	}

	public float GetFloat()
	{
		return _floatVal;
	}

	public void SetDouble(double val)
	{
		_doubleVal = val;
	}

	public double GetDouble()
	{
		return _doubleVal;
	}

	public void SetBool(bool val)
	{
		_boolVal = val;
	}

	public bool GetBool()
	{
		return _boolVal;
	}

	public override void OnReset()
	{
		base.OnReset();
		_intVal = 0;
		_floatVal = 0f;
		_doubleVal = 0.0;
		_boolVal = false;
	}
}
