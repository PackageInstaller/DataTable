using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

public class FogOfWarCtrl : HotBehaviour
{
	[SerializeField]
	private RenderTexture _rt;

	[SerializeField]
	private Material _mat;

	[SerializeField]
	private int _blocksAxialMax;

	[SerializeField]
	private Vector2 _origin = Vector2.zero;

	private List<GridVector> _blocksExplore = new List<GridVector>();

	private List<GridVector> _blocksExploreLast = new List<GridVector>();

	private int _blockPixelWidth;

	private CommandBuffer _clearBuffer;

	private const int BORDER_PIXEL = 1;

	private const int OUT_EXPAND = 0;

	private FogOfWarPost _fogOfWarPost;

	private void Awake()
	{
		_clearBuffer = new CommandBuffer();
		Initialize();
		ClearRT();
		_fogOfWarPost = GetComponent<FogOfWarPost>();
		_fogOfWarPost.cam = Camera.main;
		_fogOfWarPost.blockWidth = _blockPixelWidth;
	}

	private void Start()
	{
		_fogOfWarPost.SetFogEnable(value: true);
	}

	private void OnDestroy()
	{
		ClearBlocksInfo();
		ClearRT();
		_fogOfWarPost.SetFogEnable(value: false);
	}

	private void OnValidate()
	{
		if (_blocksAxialMax < 0)
		{
			_blocksAxialMax = 1;
		}
		else if (_blocksAxialMax % 2 == 0)
		{
			_blocksAxialMax++;
		}
	}

	public void SetFogEnable(bool value)
	{
		_fogOfWarPost.SetFogEnable(value);
	}

	private void Initialize()
	{
		_blockPixelWidth = (_rt.width - 2) / _blocksAxialMax;
	}

	private void ClearRT()
	{
		Graphics.SetRenderTarget(_rt);
		_clearBuffer.Clear();
		_clearBuffer.ClearRenderTarget(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 0f));
		Graphics.ExecuteCommandBuffer(_clearBuffer);
	}

	private void ClearBlocksInfo()
	{
		_blocksExploreLast.Clear();
	}

	private void SaveBlocksInfo()
	{
		_blocksExploreLast.Clear();
		_blocksExploreLast = new List<GridVector>(_blocksExplore);
	}

	private void DrawRT()
	{
		Graphics.SetRenderTarget(_rt);
		GL.PushMatrix();
		GL.LoadPixelMatrix(0f, _rt.width, _rt.height, 0f);
		DrawBlocks(_blocksExploreLast, 0);
		DrawBlocks(_blocksExplore, 1);
		GL.PopMatrix();
	}

	private void DrawBlocks(List<GridVector> blocks, int pass)
	{
		foreach (GridVector block in blocks)
		{
			int num = block.x + (int)_origin.x;
			int num2 = -block.y + (int)_origin.y;
			Graphics.DrawTexture(new Rect(num * _blockPixelWidth + (int)((float)_rt.width * 0.5f) - (int)((float)_blockPixelWidth * 0.5f), num2 * _blockPixelWidth + (int)((float)_rt.height * 0.5f) - (int)((float)_blockPixelWidth * 0.5f), _blockPixelWidth, _blockPixelWidth), RuntimeUtilities.whiteTexture, _mat, pass);
		}
	}

	private void DoFade()
	{
		DOTween.To((float value) =>
		{
			_fogOfWarPost.fadeProgress = value;
		}, 0f, 1f, 0.5f).SetEase(Ease.OutQuad);
	}

	public void SetOrigin(Vector2 vec, Vector2 offset)
	{
		_origin = new Vector2(0f - vec.x, vec.y);
		if (_fogOfWarPost != null)
		{
			_fogOfWarPost.origin = vec;
			_fogOfWarPost.offset = offset;
		}
	}

	public void SetFogColor(Color color)
	{
		_fogOfWarPost.fogColor = color;
	}

	public void SetFog(List<GridVector> blocks)
	{
		_blocksExplore = new List<GridVector>(blocks);
		ClearRT();
		DrawRT();
		SaveBlocksInfo();
		DoFade();
	}

	public void TestCallback1()
	{
		SetFog(_blocksExplore);
	}

	public void TestCallback2()
	{
		ClearBlocksInfo();
		ClearRT();
	}
}
