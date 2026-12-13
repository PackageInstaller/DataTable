using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIEffects;

[Serializable]
public class ParameterTexture
{
	private Texture2D _texture;

	private bool _needUpload;

	private int _propertyId;

	private readonly string _propertyName;

	private readonly int _channels;

	private readonly int _instanceLimit;

	private readonly byte[] _data;

	private readonly Stack<int> _stack;

	private static List<Action> updates;

	public ParameterTexture(int _1, int _1, string _1)
	{
		_propertyName = _1;
		_channels = ((_1 - 1) / 4 + 1) * 4;
		_instanceLimit = ((_1 - 1) / 2 + 1) * 2;
		_data = new byte[_channels * _instanceLimit];
		_stack = new Stack<int>(_instanceLimit);
		for (int i = 1; i < _instanceLimit + 1; i++)
		{
			_stack.Push(i);
		}
	}

	public void Register(IParameterTexture _1)
	{
		Initialize();
		if (_1.parameterIndex <= 0 && 0 < _stack.Count)
		{
			_1.parameterIndex = _stack.Pop();
		}
	}

	public void Unregister(IParameterTexture _1)
	{
		if (0 < _1.parameterIndex)
		{
			_stack.Push(_1.parameterIndex);
			_1.parameterIndex = 0;
		}
	}

	public void SetData(IParameterTexture _1, int _1, byte _1)
	{
		int num = (_1.parameterIndex - 1) * _channels + _1;
		if (0 < _1.parameterIndex && _data[num] != _1)
		{
			_data[num] = _1;
			_needUpload = true;
		}
	}

	public void SetData(IParameterTexture _1, int _1, float _1)
	{
		SetData(_1, _1, (byte)(Mathf.Clamp01(_1) * 255f));
	}

	public void RegisterMaterial(Material _1)
	{
		if (_propertyId == 0)
		{
			_propertyId = Shader.PropertyToID(_propertyName);
		}
		if ((bool)_1)
		{
			_1.SetTexture(_propertyId, _texture);
		}
	}

	public float GetNormalizedIndex(IParameterTexture _1)
	{
		return ((float)_1.parameterIndex - 0.5f) / (float)_instanceLimit;
	}

	private void Initialize()
	{
		if (updates == null)
		{
			updates = new List<Action>();
			Canvas.willRenderCanvases += () =>
			{
				int count = updates.Count;
				for (int i = 0; i < count; i++)
				{
					updates.get_Item(i)();
				}
			};
		}
		if (!_texture)
		{
			bool linear = QualitySettings.activeColorSpace == ColorSpace.Linear;
			_texture = new Texture2D(_channels / 4, _instanceLimit, TextureFormat.RGBA32, mipChain: false, linear);
			_texture.filterMode = FilterMode.Point;
			_texture.wrapMode = TextureWrapMode.Clamp;
			updates.Add(UpdateParameterTexture);
			_needUpload = true;
		}
	}

	private void UpdateParameterTexture()
	{
		if (_needUpload && (bool)_texture)
		{
			_needUpload = false;
			_texture.LoadRawTextureData(_data);
			_texture.Apply(updateMipmaps: false, makeNoLongerReadable: false);
		}
	}
}
