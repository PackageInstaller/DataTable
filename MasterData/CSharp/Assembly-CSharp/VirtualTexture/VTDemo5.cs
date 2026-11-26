using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture;

public class VTDemo5 : MonoBehaviour
{
	public VTConfigs Configs = new VTConfigs();

	public VTObject _vtObj;

	public RVTFinalizer _rvtFinalizer;

	private VTTextureObject _texObj;

	[Header("RVT Finalizer")]
	public DebugRVTConfigs RvtConfigs = new DebugRVTConfigs();

	public Shader RVTDebugShader;

	public Texture RVTMainTex;

	[Header("RVT s")]
	public List<DebugRVTConfigs> DebugRvtConfigs = new List<DebugRVTConfigs>();

	private List<VTTextureObject> _texObjs = new List<VTTextureObject>();

	private List<RVTFinalizer> _rvts = new List<RVTFinalizer>();

	[Header("RVT Debug Infos")]
	public Texture[] EncodeTextures;

	public int TickNum = 1;

	public int TargetMip = -1;

	[Header("Triggers")]
	public bool Tick;

	[Header("Unload")]
	public int OtIndex = -1;

	public bool Unload;

	[Header("DebugOutput")]
	public Material DemoMat;

	[Header("Textures")]
	public Texture[] Textures;

	public RenderTexture IndirectionTex;

	private void OnEnable()
	{
		InitVT();
	}

	private void Update()
	{
		if (Unload)
		{
			Unload = false;
			TickUnload();
		}
		if (Tick)
		{
			Tick = false;
			for (int i = 0; i < TickNum; i++)
			{
				TickOnce();
			}
		}
		if (_vtObj != null)
		{
			_vtObj.Update();
		}
	}

	private void InitVT()
	{
		InitRVT();
		_vtObj = new VTObject();
		_vtObj.Init(Configs);
		InitOT();
		InitDebugRVTs();
		Texture[] textures = _vtObj.PhysicalTable.Textures;
		Textures = textures;
		IndirectionTex = _vtObj.IndirectionTable.Rt;
		if (null != DemoMat)
		{
			DemoMat.SetTexture("_VTIndirectTex", IndirectionTex);
			DemoMat.SetTexture("_VTDiffuse", Textures[0]);
			DemoMat.SetVector("_TileNums", new Vector4(_rvtFinalizer.Configs.TileNum.x, Configs.IndirectionSize, Configs.PhysicalSize / Configs.TileSizeWithBoarder, 1f));
			DemoMat.SetVector("_BoarderParam", new Vector4(Configs.TileSize, Configs.TileSizeWithBoarder, Configs.BoarderSize, Configs.PhysicalSize));
		}
	}

	public void BindVT(Material mat)
	{
		mat.SetTexture("_VTIndirectTex", IndirectionTex);
		mat.SetTexture("_VTDiffuse", Textures[0]);
	}

	private void InitRVT()
	{
		RVTConfigs rVTConfigs = new RVTConfigs();
		rVTConfigs.RTSize = new int2(Configs.TileSizeWithBoarder, Configs.TileSizeWithBoarder);
		rVTConfigs.TexSize = new int2(RvtConfigs.TexSize, RvtConfigs.TexSize);
		rVTConfigs.MaxMip = Configs.MaxMip;
		rVTConfigs.PCCompressShader = RvtConfigs.CompressShader;
		_rvtFinalizer = new RVTFinalizer(Configs, rVTConfigs);
		VTTextureObjectConfigs vTTextureObjectConfigs = new VTTextureObjectConfigs();
		vTTextureObjectConfigs.RTSize = new int2(Configs.TileSizeWithBoarder, Configs.TileSizeWithBoarder);
		vTTextureObjectConfigs.TexSize = new int2(RvtConfigs.TexSize, RvtConfigs.TexSize);
		_texObj = new VTTextureObject(Configs, vTTextureObjectConfigs, _rvtFinalizer);
		foreach (Material feedbackMaterial in RvtConfigs.FeedbackMaterials)
		{
			_texObj.RegistFeedbackMaterial(feedbackMaterial);
		}
		foreach (Renderer feedbackRenderer in RvtConfigs.FeedbackRenderers)
		{
			_texObj.RegistFeedbackMaterial(feedbackRenderer.material);
		}
		Texture[] encoderBuffers = _rvtFinalizer.EncoderBuffers;
		EncodeTextures = encoderBuffers;
	}

	private void InitOT()
	{
		_texObj.BindToVT(_vtObj);
	}

	private void InitDebugRVTs()
	{
	}

	private void TickOnce()
	{
		VTTextureObject vTTextureObject = _texObj;
		if (OtIndex == -2)
		{
			vTTextureObject = _texObjs.get_Item(UnityEngine.Random.Range(0, _texObjs.Count));
		}
		else if (OtIndex >= 0)
		{
			vTTextureObject = _texObjs.get_Item(OtIndex);
		}
		int num = ((TargetMip < 0) ? UnityEngine.Random.Range(0, vTTextureObject.MaxValidOffsetIndex) : TargetMip);
		int2 tileNum = vTTextureObject.Configs.TileNum;
		int num2 = tileNum.x * tileNum.y >> num >> num;
		MortonCode.Decode((uint)UnityEngine.Random.Range(vTTextureObject.Offsets[num], vTTextureObject.Offsets[num] + num2), out var _, out var _);
	}

	private void TickUnload()
	{
		int index = ((OtIndex < 0) ? UnityEngine.Random.Range(0, _texObjs.Count) : OtIndex);
		_texObjs.get_Item(index).UnbindFromVT(_vtObj);
	}
}
