using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using VirtualTexture;

public class VTGenRVTDemo : MonoBehaviour
{
	[Header("Configs")]
	public DebugRVTConfigs Configs = new DebugRVTConfigs();

	public Shader RVTShader;

	[Header("Triggers")]
	public bool TriggerPage;

	public int PageNum = 10;

	private int _pageCounter;

	public bool TriggerGenRVT;

	public Texture2D RVT;

	private RVTFinalizer _finalizer;

	private NativeArray<VTPageData> _pageDataArray;

	private int _nextPageIndex;

	private void OnEnable()
	{
		Init();
	}

	private void OnDisable()
	{
		if (_pageDataArray.IsCreated)
		{
			_pageDataArray.Dispose();
		}
	}

	private void Update()
	{
		if (TriggerPage)
		{
			TriggerPage = false;
			NewPages();
		}
		if (_finalizer != null)
		{
			_finalizer.Update(executeImmediately: false);
		}
	}

	private void Init()
	{
		RVTConfigs rVTConfigs = new RVTConfigs();
		rVTConfigs.RTSize = new int2(Configs.PTSize, Configs.PTSize);
		rVTConfigs.MaxMip = 3;
		VTConfigs vTConfigs = new VTConfigs();
		vTConfigs.PCFormats = new GraphicsFormat[2]
		{
			GraphicsFormat.RGBA_BC7_SRGB,
			GraphicsFormat.RGBA_BC7_UNorm
		};
		_finalizer = new RVTFinalizer(vTConfigs, rVTConfigs);
		_pageDataArray = new NativeArray<VTPageData>(Configs.PTTileNum * Configs.PTTileNum, Allocator.Persistent);
		RVT = new Texture2D(Configs.PTSize, Configs.PTSize, TextureFormat.ARGB32, 0, linear: true);
	}

	private void NewPages()
	{
		for (int i = 0; i < PageNum; i++)
		{
			int x = _pageCounter % Configs.PTTileNum;
			int y = _pageCounter / Configs.PTTileNum;
			int num = _nextPageIndex++;
			VTPageData value = new VTPageData
			{
				index = num,
				mip = 0,
				mortonID = (int)MortonCode.Encode((uint)x, (uint)y)
			};
			value.SetOtCoord(x, y);
			_pageDataArray.set_Item(num, value);
			_finalizer.Request(num);
			_pageCounter++;
		}
	}

	private void OnRVT(int pageIndex, Texture[] textures, CommandBuffer cmd)
	{
		if (pageIndex >= 0 && pageIndex < _pageDataArray.Length)
		{
			VTPageData vTPageData = _pageDataArray.get_Item(pageIndex);
			cmd.CopyTexture(textures[0], 0, 0, 0, 0, Configs.RealTileSize, Configs.RealTileSize, RVT, 0, 0, vTPageData.otCoordX * Configs.RealTileSize, vTPageData.otCoordY * Configs.RealTileSize);
		}
	}
}
