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

	public virtual Hash128 GetMaterialHash(Material p1)
	{
		return k_InvalidHash;
	}

	public Material GetModifiedMaterial(Material p1)
	{
		return GetModifiedMaterial(p1, graphic);
	}

	public virtual Material GetModifiedMaterial(Material p1, Graphic p2)
	{
		if (!isActiveAndEnabled)
		{
			return p1;
		}
		Hash128 effectMaterialHash = _effectMaterialHash;
		_effectMaterialHash = GetMaterialHash(p1);
		Material result = p1;
		if (_effectMaterialHash.isValid)
		{
			result = MaterialCache.Register(p1, _effectMaterialHash, ModifyMaterial, p2);
		}
		MaterialCache.Unregister(effectMaterialHash);
		return result;
	}

	public virtual void ModifyMaterial(Material p1, Graphic p2)
	{
		if (isActiveAndEnabled && paramTex != null)
		{
			paramTex.RegisterMaterial(p1);
		}
	}

	protected void SetShaderVariants(Material p1, params object[] p2)
	{
		string[] array = (p1.shaderKeywords = (from obj in p2
			where 0 < (int)obj
			select obj.ToString().ToUpper()).Concat(p1.shaderKeywords).Distinct().ToArray());
		s_StringBuilder.Length = 0;
		s_StringBuilder.Append(Path.GetFileName(p1.shader.name));
		string[] array3 = array;
		foreach (string value in array3)
		{
			s_StringBuilder.Append("-");
			s_StringBuilder.Append(value);
		}
		p1.name = s_StringBuilder.ToString();
	}

	protected Shader GetShader(string p1)
	{
		string p2 = "Assets/GameProject/RuntimeAssets/Shader_ABS/UIshader/UIEffect/" + p1;
		if (ResourceManager.Instance != null)
		{
			return ResourceManager.Instance.LoadAssetSync<Shader>(p2);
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
