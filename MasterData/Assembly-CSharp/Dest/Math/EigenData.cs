namespace Dest.Math;

public class EigenData
{
	private int _size;

	private double[] _diagonal;

	private double[,] _matrix;

	public int Size => _size;

	internal EigenData(double[] _1, double[,] _1)
	{
		_size = _1.Length;
		_diagonal = _1;
		_matrix = _1;
	}

	public double GetEigenvalue(int _1)
	{
		return _diagonal[_1];
	}

	public Vector2D GetEigenvector2(int _1)
	{
		if (_size == 2)
		{
			Vector2D result = default;
			for (int i = 0; i < _size; i++)
			{
				result[i] = _matrix[i, _1];
			}
			return result;
		}
		return Vector2Dex.Zero;
	}

	public Vector3D GetEigenvector3(int _1)
	{
		if (_size == 3)
		{
			Vector3D result = default;
			for (int i = 0; i < _size; i++)
			{
				result[i] = _matrix[i, _1];
			}
			return result;
		}
		return Vector3Dex.Zero;
	}

	public double[] GetEigenvector(int _1)
	{
		double[] array = new double[_size];
		for (int i = 0; i < _size; i++)
		{
			array[i] = _matrix[i, _1];
		}
		return array;
	}

	public void GetEigenvector(int _1, double[] _1)
	{
		for (int i = 0; i < _size; i++)
		{
			_1[i] = _matrix[i, _1];
		}
	}
}
