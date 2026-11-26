using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;

namespace UnityEngine.Rendering.Azur;

public class VertexRenderVolume : RenderVolume
{
	private const string vertexTexName = "_VertexTex";

	private readonly int _VertexCoords = Shader.PropertyToID("_VertexCoords");

	private readonly int _VertexParams = Shader.PropertyToID("_VertexParams");

	private readonly int _VertexUsage = Shader.PropertyToID("_VertexUsage");

	private readonly int _VertexTex = Shader.PropertyToID("_VertexTex");

	public List<RenderField> renderFields = new List<RenderField>();

	private Dictionary<int, Dictionary<Material, List<RenderElement>>> _layerElementsMap = new Dictionary<int, Dictionary<Material, List<RenderElement>>>();

	private Dictionary<int, Dictionary<Material, MaterialPropertyBlock>> _layerMatMpbMap = new Dictionary<int, Dictionary<Material, MaterialPropertyBlock>>();

	private const int MAX_RENDER_ELEMENTS = 1023;

	private Matrix4x4[] _matrices = new Matrix4x4[1023];

	private float[] _raycastFades = new float[1023];

	private CommandBuffer _clearCmd;

	private HashSet<int> _layerIdsToClear = new HashSet<int>();

	private List<RenderElement> m_renderElements = new List<RenderElement>();

	private List<Vector4> m_coords;

	private MaterialPropertyBlock m_propertyBlock;

	private List<float> m_bufferUsage;

	public RenderTexture texObject;

	private Matrix4x4 projectionMatrix;

	private Matrix4x4 modelViewMatrix = new Matrix4x4(new Vector4(1f, 0f, 0f, 0f), new Vector4(0f, 0f, -1f, 0f), new Vector4(0f, -1f, 0f, 0f), new Vector4(0f, 0f, 0f, 1f));

	public List<RenderElement> referenceRenderElements
	{
		set
		{
			for (int i = 0; i < m_renderElements.Count; i++)
			{
				RenderElement renderElement = m_renderElements.get_Item(i);
				bool flag = false;
				for (int j = 0; j < value.Count; j++)
				{
					RenderElement renderElement2 = value.get_Item(j);
					if (renderElement == renderElement2)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					RemoveElement(renderElement);
				}
			}
			for (int k = 0; k < value.Count; k++)
			{
				RenderElement renderElement3 = value.get_Item(k);
				bool flag2 = false;
				for (int l = 0; l < m_renderElements.Count; l++)
				{
					if (m_renderElements.get_Item(l) == renderElement3)
					{
						flag2 = true;
					}
				}
				if (!flag2)
				{
					AddElement(renderElement3);
				}
			}
		}
	}

	public void OnEnable()
	{
		CreateRenderBuffer();
		_clearCmd = new CommandBuffer
		{
			name = "VertexRenderVolumeClear"
		};
	}

	public void OnDisable()
	{
		if (texObject != null)
		{
			texObject.Release();
			AssetManager.Instance.DestroyNewAsset(texObject);
			texObject = null;
		}
		if (_layerElementsMap != null && _layerElementsMap.Count > 0)
		{
			_layerElementsMap.Clear();
			_layerMatMpbMap.Clear();
		}
		_clearCmd.Dispose();
	}

	public void Update()
	{
		_ = Camera.main;
		if (m_coords == null || m_coords.Count <= 0)
		{
			m_coords = new List<Vector4>();
			for (int i = 0; i < 10; i++)
			{
				m_coords.Add(Vector4.zero);
			}
		}
		if (texObject == null || texObject.width != textureWidth || texObject.height != textureHeight)
		{
			CreateRenderBuffer();
		}
		Shader.SetGlobalTexture(_VertexTex, texObject);
		if (m_bufferUsage == null || m_bufferUsage.Count <= 0)
		{
			m_bufferUsage = new List<float>();
			for (int j = 0; j < 10; j++)
			{
				m_bufferUsage.Add(0f);
			}
		}
		else
		{
			for (int k = 0; k < m_bufferUsage.Count; k++)
			{
				m_bufferUsage.set_Item(k, 0f);
			}
		}
		_layerIdsToClear.Clear();
		for (int l = 0; l < renderFields.Count; l++)
		{
			RenderField renderField = renderFields.get_Item(l);
			for (int m = renderField.minLayer; m <= renderField.maxLayer; m++)
			{
				_layerIdsToClear.Add(m);
			}
		}
		Vector4 globalVector = Shader.GetGlobalVector(_VertexParams);
		_clearCmd.Clear();
		foreach (int item in _layerIdsToClear)
		{
			_clearCmd.SetRenderTarget(texObject, 0, CubemapFace.Unknown, item);
			_clearCmd.ClearRenderTarget(clearDepth: false, clearColor: true, globalVector);
		}
		Graphics.ExecuteCommandBuffer(_clearCmd);
		for (int n = 0; n < renderFields.Count; n++)
		{
			RenderField renderField2 = renderFields.get_Item(n);
			if (renderField2.commandBuffers == null)
			{
				continue;
			}
			for (int num = 0; num < renderField2.commandBuffers.Length; num++)
			{
				int key = renderField2.minLayer + num;
				renderField2.commandBuffers[num].Clear();
				if (!_layerElementsMap.TryGetValue(key, out var value))
				{
					continue;
				}
				foreach (KeyValuePair<Material, List<RenderElement>> item2 in value)
				{
					Material key2 = item2.Key;
					key2.enableInstancing = true;
					List<RenderElement> value2 = item2.Value;
					MaterialPropertyBlock materialPropertyBlock = _layerMatMpbMap.get_Item(key).get_Item(key2);
					if (value2.Count > 0)
					{
						for (int num2 = 0; num2 < value2.Count; num2++)
						{
							RenderElement renderElement = value2.get_Item(num2);
							_raycastFades[num2] = renderElement.elementFadeValue;
							_matrices[num2] = renderElement.elementRenderer.localToWorldMatrix;
							m_bufferUsage.set_Item(renderElement.layer, 1f);
						}
						materialPropertyBlock.SetFloatArray("_RaycastFadeValue", _raycastFades);
						renderField2.commandBuffers[num].DrawMeshInstanced(value2.get_Item(0).elementMesh, 0, key2, 0, _matrices, value2.Count, materialPropertyBlock);
					}
				}
			}
			Shader.SetGlobalFloatArray(_VertexUsage, m_bufferUsage);
			GL.PushMatrix();
			RenderTexture active = RenderTexture.active;
			Vector3 position = renderField2.transform.position;
			Vector3 lossyScale = renderField2.transform.lossyScale;
			GL.modelview = modelViewMatrix;
			projectionMatrix = Matrix4x4.Ortho((0f - lossyScale.x) / 2f + position.x, lossyScale.x / 2f + position.x, lossyScale.z / 2f - position.z, (0f - lossyScale.z) / 2f - position.z, (0f - lossyScale.y) / 2f + position.y, lossyScale.y / 2f + position.y);
			float x = 1f / lossyScale.x;
			float y = 1f / lossyScale.z;
			float num3 = 1f / lossyScale.x * position.x - 0.5f;
			float num4 = 1f / lossyScale.z * position.z - 0.5f;
			Vector4 value3 = new Vector4(x, y, 0f - num3, 0f - num4);
			for (int num5 = renderField2.minLayer; num5 <= renderField2.maxLayer; num5++)
			{
				m_coords.set_Item(num5, value3);
			}
			GL.LoadProjectionMatrix(projectionMatrix);
			int num6 = renderField2.maxLayer - renderField2.minLayer + 1;
			for (int num7 = 0; num7 < num6; num7++)
			{
				Graphics.SetRenderTarget(texObject, 0, CubemapFace.Unknown, renderField2.minLayer + num7);
				Graphics.ExecuteCommandBuffer(renderField2.commandBuffers[num7]);
			}
			RenderTexture.active = active;
			GL.PopMatrix();
		}
		Shader.SetGlobalVectorArray(_VertexCoords, m_coords);
	}

	private void CreateRenderBuffer()
	{
		if (texObject != null)
		{
			texObject.Release();
			AssetManager.Instance.DestroyNewAsset(texObject);
		}
		int width = Mathf.Max(Mathf.RoundToInt(textureWidth), 32);
		int height = Mathf.Max(Mathf.RoundToInt(textureHeight), 32);
		texObject = AssetManager.Instance.NewRenderTexture("VertexRenderVolume", width, height, 0, texureFormat, 0);
		if (useRenderTextureArray)
		{
			texObject.dimension = TextureDimension.Tex2DArray;
		}
		else
		{
			texObject.dimension = TextureDimension.Tex2D;
		}
		texObject.volumeDepth = 10;
		texObject.name = "_VertexTex";
		texObject.wrapMode = TextureWrapMode.Clamp;
	}

	public void AddElement(RenderElement element)
	{
		if (!m_renderElements.Contains(element))
		{
			m_renderElements.Add(element);
		}
		if (_layerElementsMap.TryGetValue(element.layer, out var value))
		{
			if (value.TryGetValue(element.elementMaterial, out var value2))
			{
				value2.Add(element);
				element.propertyBlock = _layerMatMpbMap.get_Item(element.layer).get_Item(element.elementMaterial);
				return;
			}
			value2 = new List<RenderElement>();
			value2.Add(element);
			value.Add(element.elementMaterial, value2);
			MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
			_layerMatMpbMap.get_Item(element.layer).Add(element.elementMaterial, materialPropertyBlock);
			element.propertyBlock = materialPropertyBlock;
		}
		else
		{
			value = new Dictionary<Material, List<RenderElement>>();
			_layerElementsMap.Add(element.layer, value);
			List<RenderElement> list = new List<RenderElement>();
			list.Add(element);
			value.Add(element.elementMaterial, list);
			MaterialPropertyBlock materialPropertyBlock2 = new MaterialPropertyBlock();
			Dictionary<Material, MaterialPropertyBlock> dictionary = new Dictionary<Material, MaterialPropertyBlock>();
			dictionary.Add(element.elementMaterial, materialPropertyBlock2);
			_layerMatMpbMap.Add(element.layer, dictionary);
			element.propertyBlock = materialPropertyBlock2;
		}
	}

	public void RemoveElement(RenderElement element)
	{
		if (m_renderElements.Contains(element))
		{
			m_renderElements.Remove(element);
		}
		if (!_layerElementsMap.TryGetValue(element.layer, out var value))
		{
			return;
		}
		if (value.TryGetValue(element.elementMaterial, out var value2))
		{
			value2.Remove(element);
			if (value2.Count == 0)
			{
				value.Remove(element.elementMaterial);
				_layerMatMpbMap.get_Item(element.layer).Remove(element.elementMaterial);
			}
		}
		if (value.Count == 0)
		{
			_layerElementsMap.Remove(element.layer);
			_layerMatMpbMap.Remove(element.layer);
		}
	}
}
