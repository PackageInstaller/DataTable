using Unity.Mathematics;
using UnityEngine;

namespace VirtualTexture.Clipmap;

public class MonoClipDebugger : MonoBehaviour
{
	[Header("Clipmap 配置")]
	[SerializeField]
	private ClipConfigs _configs;

	[Header("调试贴图")]
	[SerializeField]
	private Texture2D _debugTexture;

	[SerializeField]
	private Vector2 _texWorldSize = new Vector2(256f, 256f);

	[Header("观察者")]
	[Tooltip("指定一个 Transform 作为 worldPos 来源，若未指定则使用自身 Transform")]
	[SerializeField]
	private Transform _followTarget;

	[Header("渲染")]
	[Tooltip("用于显示 Clipmap 采样结果的 MeshRenderer")]
	[SerializeField]
	private MeshRenderer _renderer;

	[Header("调试")]
	[Tooltip("启用文件日志输出（写入 logs/clipmap/ 目录）")]
	[SerializeField]
	private bool _enableFileLog = true;

	[Tooltip("启用 Console 日志输出")]
	[SerializeField]
	private bool _enableConsoleLog;

	[Tooltip("IT 更新模式：Rebuild=每帧全量重建, Incremental=事件驱动增量补丁, Auto=自动选择")]
	[SerializeField]
	private EClipITUpdateMode _itUpdateMode = EClipITUpdateMode.Auto;

	[Tooltip("启用 IT 清理调试：清理超出加载范围的 page IT 区域并重置状态（仅增量模式有效）")]
	[SerializeField]
	private bool _enableITClearDebug;

	[Tooltip("启用 IT 数据检查：每帧检查各 Mip 层九宫范围内 IT 数据的正确性")]
	[SerializeField]
	private bool _enableITCheck;

	[Tooltip("启用 Page & IT 一致性检查：检查 LoadRange 外 Page 状态及 IT 像素是否引用超出范围的 Page")]
	[SerializeField]
	private bool _enablePageITCheck;

	[Tooltip("Shader 调试模式：0=正常采样, 1=Indirection值, 2=Page内偏移, 3=PhysicalUV, 4=IT全貌, 5=IT像素坐标")]
	[SerializeField]
	private int _debugIndex;

	public int MipDebug = -1;

	public int DebugMip = -1;

	private ClipDebugObject _clipDebug;

	private Material _clipmapMaterial;

	private const string ClipmapParamsName = "_ClipmapParams";

	private const string ClipmapTileParamsName = "_ClipmapTileParams";

	private const string ClipmapOriginPosName = "_ClipmapOriginPos";

	private const string ClipmapIndirectionTexName = "_ClipmapIndirectionTex";

	private const string ClipmapPhysicalTexName = "_ClipmapPhysicalTex";

	private const string DebugIndexName = "_DebugIndex";

	private const string MipDebugName = "_DebugMip";

	private const string ClipmapCoverageMinName = "_ClipmapCoverageMin";

	private const string ClipmapCoverageMaxName = "_ClipmapCoverageMax";

	private void Start()
	{
		_clipDebug = new ClipDebugObject();
		_clipDebug.Init(_configs, _debugTexture, _texWorldSize);
		CreateAndBindMaterial();
	}

	private void Update()
	{
		using (ClipProfilerHelper.MonoDebuggerUpdate.Auto())
		{
			if (_clipDebug != null)
			{
				_clipDebug.Finalizer.DebugMip = DebugMip;
				_configs.ITUpdateMode = _itUpdateMode;
				if (_clipDebug.Logger != null)
				{
					_clipDebug.Logger.EnableFileLog = _enableFileLog;
					_clipDebug.Logger.EnableConsoleLog = _enableConsoleLog;
				}
				if (_clipmapMaterial != null)
				{
					_clipmapMaterial.SetInt("_DebugIndex", _debugIndex);
					_clipmapMaterial.SetInt("_DebugMip", MipDebug);
				}
				Transform transform = ((_followTarget != null) ? _followTarget : base.transform);
				_clipDebug.Update(transform.position);
				UpdateCoverageParams(transform.position);
			}
		}
	}

	private void OnDestroy()
	{
		_clipDebug?.Dispose();
		_clipDebug = null;
		if (_clipmapMaterial != null)
		{
			Object.Destroy(_clipmapMaterial);
			_clipmapMaterial = null;
		}
	}

	private void CreateAndBindMaterial()
	{
		using (ClipProfilerHelper.MonoDebuggerCreateMaterial.Auto())
		{
			if (!(_renderer == null) && _clipDebug?.Datas != null)
			{
				Shader shader = Shader.Find("Custom/ClipSample");
				if (shader == null)
				{
					Debug.LogError("[MonoClipDebugger] Cannot find shader 'Custom/ClipSample'");
					return;
				}
				_clipmapMaterial = new Material(shader);
				_clipmapMaterial.name = "ClipSample Material";
				ClipDatas datas = _clipDebug.Datas;
				_clipmapMaterial.SetTexture("_ClipmapIndirectionTex", datas.PageDatas.IndirectionTexture);
				_clipmapMaterial.SetTexture("_ClipmapPhysicalTex", datas.PhysicalTextures[0]);
				int width = datas.PageDatas.IndirectionTexture.width;
				_clipmapMaterial.SetVector("_ClipmapParams", new Vector4(_configs.PageWorldSize, _configs.MaxMip, width, _configs.PhysicalTextureSize));
				int num = _configs.PhysicalTextureSize / _configs.PagePhysicalSize;
				_clipmapMaterial.SetVector("_ClipmapTileParams", new Vector4(num, num * num, 1f / (float)num, _configs.PagePhysicalSize));
				float3 originPos = _configs.terrainConfigs.OriginPos;
				_clipmapMaterial.SetVector("_ClipmapOriginPos", new Vector4(originPos.x, originPos.y, originPos.z, 0f));
				_renderer.material = _clipmapMaterial;
			}
		}
	}

	private void UpdateCoverageParams(Vector3 worldPos)
	{
		using (ClipProfilerHelper.MonoDebuggerUpdateCoverage.Auto())
		{
			if (!(_clipmapMaterial == null) && _configs != null && _clipDebug?.Datas != null)
			{
				int maxMip = _configs.MaxMip;
				int loadRange = _configs.GetLoadRange(maxMip);
				int num = _configs.PageWorldSize << maxMip;
				int width = _clipDebug.Datas.PageDatas.IndirectionTexture.width;
				float3 originPos = _configs.terrainConfigs.OriginPos;
				float num2 = worldPos.x - originPos.x;
				float num3 = worldPos.z - originPos.z;
				int num4 = (int)Mathf.Floor(num2 / (float)num);
				int num5 = (int)Mathf.Floor(num3 / (float)num);
				int num6 = 1 << maxMip;
				float a = (num4 - loadRange) * num6;
				float a2 = (num5 - loadRange) * num6;
				float a3 = (num4 + loadRange + 1) * num6;
				float a4 = (num5 + loadRange + 1) * num6;
				a = PosModF(a, width);
				a2 = PosModF(a2, width);
				a3 = PosModF(a3, width);
				a4 = PosModF(a4, width);
				_clipmapMaterial.SetVector("_ClipmapCoverageMin", new Vector4(a, a2, 0f, 0f));
				_clipmapMaterial.SetVector("_ClipmapCoverageMax", new Vector4(a3, a4, 0f, 0f));
			}
		}
	}

	private static float PosModF(float a, float b)
	{
		float num = a % b;
		if (!(num < 0f))
		{
			return num;
		}
		return num + b;
	}
}
