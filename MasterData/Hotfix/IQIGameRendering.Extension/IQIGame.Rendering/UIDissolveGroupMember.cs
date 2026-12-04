using UnityEngine;

namespace IQIGame.Rendering;

[ExecuteAlways]
[AddComponentMenu("")]
public sealed class UIDissolveGroupMember : UIEffectBase
{
	[SerializeField]
	[HideInInspector]
	private UIDissolveGroup _group;

	private UIDissolveEffect _localEffect;

	private bool _isRetiring;

	internal UIDissolveGroup Group => _group;

	internal bool IsRetiring => _isRetiring;

	internal bool IsTakingOver
	{
		get
		{
			if (!_isRetiring && isActiveAndEnabled && _group != null && _group.IsTakingOver)
			{
				return transform.IsChildOf(_group.transform);
			}
			return false;
		}
	}

	protected override string EffectKeyword => "IQI_UI_DISSOLVE";

	protected override bool IsEffectEnabled
	{
		get
		{
			if (IsTakingOver && _group.dissolveTexture != null)
			{
				return _group.HasValidRect;
			}
			return false;
		}
	}

	internal void Bind(UIDissolveGroup group)
	{
		UnbindLocalEffect();
		_group = group;
		hideFlags = HideFlags.HideInInspector | HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
		BindLocalEffect();
		enabled = group.isActiveAndEnabled;
		NotifyGraphic();
	}

	internal void BindLocalEffect()
	{
		UIDissolveEffect component = GetComponent<UIDissolveEffect>();
		if (_localEffect != component)
		{
			UnbindLocalEffect();
		}
		_localEffect = component;
		if (_localEffect != null)
		{
			_localEffect.BindGroupMember(this);
		}
	}

	internal void SetGroupEnabled(bool value)
	{
		enabled = value;
		NotifyGraphic();
	}

	internal void Retire()
	{
		_isRetiring = true;
		_group = null;
		UnbindLocalEffect();
		enabled = false;
		NotifyGraphic();
		if (Application.isPlaying)
		{
			Object.Destroy(this);
		}
		else
		{
			Object.DestroyImmediate(this);
		}
	}

	protected override void OnEnable()
	{
		if (_group != null && !_isRetiring)
		{
			BindLocalEffect();
		}
		base.OnEnable();
	}

	protected override void OnDestroy()
	{
		UnbindLocalEffect();
		_group = null;
		base.OnDestroy();
	}

	private void UnbindLocalEffect()
	{
		if (_localEffect != null)
		{
			_localEffect.UnbindGroupMember(this);
		}
		_localEffect = null;
	}

	private void NotifyGraphic()
	{
		RequestRefresh();
		if (graphic != null)
		{
			graphic.SetMaterialDirty();
		}
		RefreshEffectGroup();
	}

	protected override void ApplyEffectProperties(Material material)
	{
		_group.ApplyGroupProperties(material, graphic.rectTransform);
	}
}
