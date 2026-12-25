namespace Dest.Math;

public class EigenData
{
	private int _size;

	private double[] _diagonal;

	private double[,] _matrix;

	public int Size => _size;

	internal EigenData(double[] p1, double[,] p2)
	{
		_size = p1.Length;
		_diagonal = p1;
		_matrix = p2;
	}

	public double GetEigenvalue(int p1)
	{
		return _diagonal[p1];
	}

	public Vector2D GetEigenvector2(int p1)
	{
		if (_size == 2)
		{
			Vector2D result = default;
			for (int i = 0; i < _size; i++)
			{
				result[i] = _matrix[i, p1];
			}
			return result;
		}
		return Vector2Dex.Zero;
	}

	public Vector3D GetEigenvector3(int p1)
	{
		if (_size == 3)
		{
			Vector3D result = default;
			for (int i = 0; i < _size; i++)
			{
				result[i] = _matrix[i, p1];
			}
			return result;
		}
		return Vector3Dex.Zero;
	}

	public double[] GetEigenvector(int p1)
	{
		double[] array = new double[_size];
		for (int i = 0; i < _size; i++)
		{
			array[i] = _matrix[i, p1];
		}
		return array;
	}

	public void GetEigenvector(int p1, double[] p2)
	{
		for (int i = 0; i < _size; i++)
		{
			p2[i] = _matrix[i, p1];
		}
	}
}
