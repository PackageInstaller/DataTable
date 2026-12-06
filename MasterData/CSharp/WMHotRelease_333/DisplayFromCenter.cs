using UnityEngine;
using UnityEngine.UI;

public class DisplayFromCenter : HotBehaviour
{
	public bool replay;

	public bool unscaledTime;

	public float duration;

	public float feather;

	private Material _mat;

	private bool _playing;

	private float _tick;

	private float _speed;

	private void Start()
	{
		Prepare();
		Play();
	}

	private void Prepare()
	{
		_mat = new Material(WMResources.Load<Shader>("Shaders/P05/UI/DisplayFromCenter.shader"));
		MaskableGraphic component = gameObject.GetComponent<MaskableGraphic>();
		component.material = _mat;
		Vector2 sizeDelta = GetComponent<RectTransform>().sizeDelta;
		_mat.SetFloat("_ScreenWidth", sizeDelta.x);
		_mat.SetFloat("_ScreenHeight", sizeDelta.y);
		_mat.SetFloat("_Feather", feather);
		_speed = ((duration != 0f) ? (1f / duration) : 1f);
		_tick = 0f - feather;
	}

	private void Play()
	{
		_playing = true;
	}

	public override void Update()
	{
		if (replay)
		{
			replay = false;
			Prepare();
			Play();
		}
		if (_playing)
		{
			_mat.SetFloat("_Factor", _tick);
			_tick += ((!unscaledTime) ? Time.deltaTime : Time.unscaledDeltaTime) * _speed;
			if (_tick > 1f)
			{
				_tick = 1f;
				_playing = false;
				_mat.SetFloat("_Factor", 1f);
				OnFinished();
			}
		}
	}

	private void OnFinished()
	{
		HotBehaviour.Destroy(_mat);
		gameObject.GetComponent<MaskableGraphic>().SetMaterialDirty();
	}
}
