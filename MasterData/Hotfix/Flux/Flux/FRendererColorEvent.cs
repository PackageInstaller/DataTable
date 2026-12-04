using UnityEngine;

namespace Flux;

public class FRendererColorEvent : FRendererEvent
{
	[SerializeField]
	private FTweenColor _tween;

	private Renderer _renderer;

	private Color _spriteRendererColor;

	protected override void OnInit()
	{
		base.OnInit();
		_renderer = ((FRendererTrack)_track).Renderer;
		if (_renderer is SpriteRenderer)
		{
			_spriteRendererColor = ((SpriteRenderer)_renderer).color;
		}
	}

	protected override void SetDefaultValues()
	{
		if (PropertyName == null)
		{
			PropertyName = "_Color";
		}
		if (_tween == null)
		{
			_tween = new FTweenColor(new Color(1f, 1f, 1f, 0f), Color.white);
		}
	}

	protected override void ApplyProperty(float t)
	{
		if ((bool)_renderer)
		{
			Color value = _tween.GetValue(t);
			if (_renderer is SpriteRenderer)
			{
				((SpriteRenderer)_renderer).color = value;
			}
			else if (_renderer is ParticleSystemRenderer)
			{
				_renderer.sharedMaterial.SetColor(PropertyName, value);
			}
			else
			{
				_matPropertyBlock.SetColor(PropertyName, value);
			}
		}
	}

	protected override void OnStop()
	{
		if (_renderer is SpriteRenderer)
		{
			((SpriteRenderer)_renderer).color = _spriteRendererColor;
		}
		else
		{
			ApplyProperty(0f);
		}
	}
}
