using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class MeshTransition : HotBehaviour
{
	public bool UnscaledTime;

	public bool transferIn;

	public bool transferOut;

	private const float MaxFactor = 1f;

	private const float MinFactor = 0f;

	private Material _mat;

	private float _tick;

	private bool _playing;

	private bool _in;

	private Graphic _ui;

	private CallbackVoid _onFinish;

	private float _speed;

	private void OnEnable()
	{
	}

	private void InitMat(bool isTransferIn)
	{
		if (_mat == null)
		{
			_ui = transform.Find("transitionUI").GetComponent<RawImage>();
			_mat = new Material(WMResources.Load<Shader>("Shaders/P05/Transition/Transition Dir Tile.shader"));
			_ui.material = _mat;
		}
		_mat.SetColor("_Color", new Color(0f, 0f, 0f, 1f));
		_mat.SetFloat("_TileSize", 30f);
		_mat.SetFloat("_Angle", (!isTransferIn) ? 180 : 0);
		_tick = ((!isTransferIn) ? (-0.47f) : 1f);
		_mat.SetFloat("_Factor", (!isTransferIn) ? (-1f) : 1.42f);
		_ui.gameObject.SetActive(value: true);
	}

	public void Play(bool isTransferIn, float time, CallbackVoid finished)
	{
		InitMat(isTransferIn);
		_in = isTransferIn;
		_playing = true;
		_speed = 1f / time;
		_onFinish = finished;
		gameObject.SetActive(value: true);
	}

	private void OnFinish(bool isTransferIn)
	{
		if (_onFinish != null)
		{
			_onFinish();
		}
	}

	public override void Update()
	{
		if (!_playing)
		{
			return;
		}
		_mat.SetFloat("_Factor", _tick);
		if (_in)
		{
			_tick -= ((!UnscaledTime) ? Time.deltaTime : Time.unscaledDeltaTime) * _speed;
			if (_tick < 0f)
			{
				_tick = 0f;
				_playing = false;
				OnFinish(isTransferIn: true);
			}
		}
		else
		{
			_tick += ((!UnscaledTime) ? Time.deltaTime : Time.unscaledDeltaTime) * _speed;
			if (_tick > 1f)
			{
				_tick = 1f;
				_playing = false;
				OnFinish(isTransferIn: false);
			}
		}
	}
}
