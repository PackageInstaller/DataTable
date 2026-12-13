using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Resource;
using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[DisallowMultipleComponent]
public abstract class BaseMaterialEffect : BaseMeshEffect, IParameterTexture, IMaterialModifier
{
	protected static readonly Hash128 k_InvalidHash = default;

	protected static readonly List<UIVertex> s_TempVerts = new List<UIVertex>();

	private static readonly StringBuilder s_StringBuilder = new StringBuilder();

	private Hash128 _effectMaterialHash;

	public int parameterIndex { get; set; }

	public virtual ParameterTexture paramTex => null;

	public void SetMaterialDirty()
	{
		connector.SetMaterialDirty(graphic);
		foreach (UISyncEffect syncEffect in syncEffects)
		{
			syncEffect.SetMaterialDirty();
		}
	}

	public virtual Hash128 GetMaterialHash(Material _1)
	{
		return k_InvalidHash;
	}

	public Material GetModifiedMaterial(Material _1)
	{
		return GetModifiedMaterial(_1, graphic);
	}

	public virtual Material GetModifiedMaterial(Material _1, Graphic _1)
	{
		if (!isActiveAndEnabled)
		{
			return _1;
		}
		Hash128 effectMaterialHash = _effectMaterialHash;
		_effectMaterialHash = GetMaterialHash(_1);
		Material result = _1;
		if (_effectMaterialHash.isValid)
		{
			result = MaterialCache.Register(_1, _effectMaterialHash, ModifyMaterial, _1);
		}
		MaterialCache.Unregister(effectMaterialHash);
		return result;
	}

	public virtual void ModifyMaterial(Material _1, Graphic _1)
	{
		if (isActiveAndEnabled && paramTex != null)
		{
			paramTex.RegisterMaterial(_1);
		}
	}

	protected void SetShaderVariants(Material _1, params object[] _1)
	{
		string[] array = (_1.shaderKeywords = (from obj in _1
			where 0 < (int)obj
			select obj.ToString().ToUpper()).Concat(_1.shaderKeywords).Distinct().ToArray());
		s_StringBuilder.Length = 0;
		s_StringBuilder.Append(Path.GetFileName(_1.shader.name));
		string[] array3 = array;
		foreach (string value in array3)
		{
			s_StringBuilder.Append("-");
			s_StringBuilder.Append(value);
		}
		_1.name = s_StringBuilder.ToString();
	}

	protected Shader GetShader(string _1)
	{
		string text = "Assets/GameProject/RuntimeAssets/Shader_ABS/UIshader/UIEffect/" + _1;
		if (ResourceManager.Instance != null)
		{
			return ResourceManager.Instance.LoadAssetSync<Shader>(text);
		}
		return null;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (paramTex != null)
		{
			paramTex.Register(this);
		}
		SetMaterialDirty();
		SetEffectParamsDirty();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		SetMaterialDirty();
		if (paramTex != null)
		{
			paramTex.Unregister(this);
		}
		MaterialCache.Unregister(_effectMaterialHash);
		_effectMaterialHash = k_InvalidHash;
	}
}
