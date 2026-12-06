using UnityEngine;

public class SonarParams : MonoBehaviour
{
	public enum AKPIFNIPCMP
	{
		Directional,
		Spherical
	}

	[SerializeField]
	private AKPIFNIPCMP _mode = AKPIFNIPCMP.Spherical;

	[SerializeField]
	private Vector3 _direction = Vector3.forward;

	[SerializeField]
	private Vector3 _origin = Vector3.zero;

	[SerializeField]
	private Color _waveColor = new Color(1f, 0.2f, 0.2f, 0f);

	[SerializeField]
	private float _waveAmplitude = 2f;

	[SerializeField]
	private float _waveExponent = 22f;

	[Range(0f, 100f)]
	[SerializeField]
	private float _waveWidth = 10f;

	[SerializeField]
	private float _waveSpeed = 10f;

	[SerializeField]
	private Color _addColor = Color.black;

	[SerializeField]
	private Color _rimColor = Color.black;

	[SerializeField]
	[Range(0f, 10f)]
	private float _rimPower = 5f;

	[SerializeField]
	private float _maxRange = 150f;

	public GameObject envRoot;

	public AKPIFNIPCMP GDOKHMHOCKH
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
		}
	}

	public Vector3 MAFGBGEHLBJ
	{
		get
		{
			return _direction;
		}
		set
		{
			_direction = value;
		}
	}

	public Vector3 FPCBBCBABEO
	{
		get
		{
			return _origin;
		}
		set
		{
			_origin = value;
		}
	}

	public Color AICDFAIAADM
	{
		get
		{
			return _waveColor;
		}
		set
		{
			_waveColor = value;
		}
	}

	public float DPKJLHPCODB
	{
		get
		{
			return _waveAmplitude;
		}
		set
		{
			_waveAmplitude = value;
		}
	}

	public float MMDFGIFOOKB
	{
		get
		{
			return _waveExponent;
		}
		set
		{
			_waveExponent = value;
		}
	}

	public float ACFGPGGDCAD
	{
		get
		{
			return _waveWidth;
		}
		set
		{
			_waveWidth = value;
		}
	}

	public float FOJGHHIGHAO
	{
		get
		{
			return _waveSpeed;
		}
		set
		{
			_waveSpeed = value;
		}
	}

	public Color HCEOPDOFAAB
	{
		get
		{
			return _addColor;
		}
		set
		{
			_addColor = value;
		}
	}

	public Color BJDAJFDDNFP
	{
		get
		{
			return _rimColor;
		}
		set
		{
			_rimColor = value;
		}
	}

	public float FIFEACFDDBB
	{
		get
		{
			return _rimPower;
		}
		set
		{
			_rimPower = value;
		}
	}

	public float MIOBHBFJFGC
	{
		get
		{
			return _maxRange;
		}
		set
		{
			_maxRange = value;
		}
	}
}
