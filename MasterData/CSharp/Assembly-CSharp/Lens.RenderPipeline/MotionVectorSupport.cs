using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.RenderPipeline;

public class MotionVectorSupport : MonoBehaviour
{
	public class RendererMaterialsPair
	{
		public Renderer renderer;

		public List<Material> materials;

		public Matrix4x4 currMatrixM;

		public Matrix4x4 prevMatrixM;
	}

	public List<RendererMaterialsPair> rms;

	private static readonly int _LastMatrixM = Shader.PropertyToID("_LastMatrixM");

	private Matrix4x4 _currMatrixM;

	private Matrix4x4 _lastMatrixM;

	private bool _isFirstFrame;

	private void OnEnable()
	{
		List<Renderer> list = new List<Renderer>();
		list = GetComponentsInChildren<Renderer>().ToList();
		if (list.Count == 0)
		{
			Debug.LogError("Failed to find renderers in children!");
		}
		rms = new List<RendererMaterialsPair>();
		for (int i = 0; i < list.Count; i++)
		{
			List<Material> list2 = new List<Material>();
			list.get_Item(i).GetMaterials(list2);
			RendererMaterialsPair rendererMaterialsPair = new RendererMaterialsPair();
			rendererMaterialsPair.renderer = list.get_Item(i);
			rendererMaterialsPair.materials = list2;
			rendererMaterialsPair.currMatrixM = list.get_Item(i).localToWorldMatrix;
			rendererMaterialsPair.prevMatrixM = list.get_Item(i).localToWorldMatrix;
			rms.Add(rendererMaterialsPair);
		}
		RenderPipelineManager.beginCameraRendering += BeginCameraRendering;
	}

	private void OnDisable()
	{
		RenderPipelineManager.beginCameraRendering -= BeginCameraRendering;
	}

	private void BeginCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		for (int i = 0; i < rms.Count; i++)
		{
			rms.get_Item(i).prevMatrixM = rms.get_Item(i).currMatrixM;
			rms.get_Item(i).currMatrixM = rms.get_Item(i).renderer.localToWorldMatrix;
			for (int j = 0; j < rms.get_Item(i).materials.Count; j++)
			{
				rms.get_Item(i).materials.get_Item(j).SetMatrix(_LastMatrixM, rms.get_Item(i).prevMatrixM);
			}
		}
	}
}
