using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class GhostTransition : HotBehaviour
{
	public RawImage whiteBG;

	public RawImage Bg;

	private CallbackVoid _onFinish;

	private bool _playing;

	private float _tick;

	private float _speed = 1f;

	private RawImage _copyBg;

	private List<RawImage> _takerGhosts = new List<RawImage>();

	private void OnEnable()
	{
	}

	public void Play(float time, List<GameObject> taker, CallbackVoid finished)
	{
		_takerGhosts.Clear();
		_onFinish = finished;
		_speed = 1f / time;
		whiteBG.color = new Color(1f, 1f, 1f, 0f);
		_playing = true;
		_tick = 0f;
		Transform parent = Bg.transform.parent;
		_copyBg = GetGhost(Bg.gameObject, parent);
		for (int i = 0; i < taker.Count; i++)
		{
			_takerGhosts.Add(GetGhost(taker.get_Item(i), parent));
		}
		gameObject.SetActive(value: true);
	}

	private void OnFinish()
	{
		if (_onFinish != null)
		{
			_onFinish();
		}
		Clear();
	}

	private void Clear()
	{
		if (_copyBg != null)
		{
			HotBehaviour.Destroy(_copyBg.gameObject);
		}
		for (int i = 0; i < _takerGhosts.Count; i++)
		{
			HotBehaviour.Destroy(_takerGhosts.get_Item(i).gameObject);
		}
		_takerGhosts.Clear();
	}

	private void OnDisable()
	{
		Clear();
	}

	public override void Update()
	{
		if (_playing)
		{
			SetImageAlpha(whiteBG, _tick);
			SetImageAlpha(_copyBg, 1f - _tick);
			ScaleImage(_copyBg, 1f + _tick);
			for (int i = 0; i < _takerGhosts.Count; i++)
			{
				SetImageAlpha(_takerGhosts.get_Item(i), 1f - _tick);
				ScaleImage(_takerGhosts.get_Item(i), 1f + _tick);
			}
			_tick += Time.deltaTime * _speed;
			if (_tick > 1f)
			{
				_tick = 1f;
				_playing = false;
				OnFinish();
			}
		}
	}

	private void SetImageAlpha(RawImage img, float alpha)
	{
		Color color = img.color;
		img.color = new Color(color.r, color.g, color.b, alpha);
	}

	private void ScaleImage(RawImage img, float scale)
	{
		img.transform.localScale = Vector3.one * scale;
	}

	private RawImage GetGhost(GameObject go, Transform parent)
	{
		RawImage component = Object.Instantiate(go).GetComponent<RawImage>();
		component.transform.SetParent(parent);
		component.transform.position = go.transform.position;
		component.transform.localEulerAngles = Vector3.zero;
		component.gameObject.SetActive(value: true);
		return component;
	}
}
