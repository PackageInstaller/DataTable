using System;
using Lens.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using YooAsset;

namespace AzurEngine.Streaming.BRG.BrgDebug;

public class DebugToolUIRuntime : MonoBehaviour
{
	private enum QualityLevel
	{
		Low,
		Medium,
		High,
		Ultra
	}

	private const string FontPath = "UI/Font/a00.otf";

	[SerializeField]
	private UIDocument uiDocument;

	private GraphicRaycaster[] _raycasters;

	private AssetHandle _fontHandle;

	private VisualElement _runtimeRoot;

	public PanelSettings panelSettings;

	private void Awake()
	{
		if (uiDocument == null)
		{
			uiDocument = GetComponent<UIDocument>();
		}
		if (uiDocument == null)
		{
			uiDocument = gameObject.AddComponent<UIDocument>();
			if (uiDocument.panelSettings == null)
			{
				uiDocument.panelSettings = panelSettings;
			}
		}
		_runtimeRoot = DebugToolUI.Instance.CreateUI(inEditorWindow: false);
		TryApplyFont(_runtimeRoot);
		uiDocument.rootVisualElement.Clear();
		uiDocument.rootVisualElement.Add(_runtimeRoot);
		DebugToolUI.Instance.RegisterLeftLabel("引擎大世界调试工具面板");
		DebugToolUI.Instance.RegisterLeftLabel("版本: 1.0.0");
		_raycasters = UnityEngine.Object.FindObjectsOfType<GraphicRaycaster>();
		DebugToolUI.Instance.OnVisibilityChanged += OnDebugUIVisibilityChanged;
	}

	private void OnDestroy()
	{
		DebugToolUI.Instance.OnVisibilityChanged -= OnDebugUIVisibilityChanged;
		if (_runtimeRoot != null)
		{
			DebugToolUI.Instance.ReleaseUI(_runtimeRoot);
			_runtimeRoot = null;
		}
		try
		{
			_fontHandle?.Release();
			_fontHandle = null;
		}
		catch (Exception)
		{
		}
	}

	private void TryApplyFont(VisualElement root)
	{
		if (root == null || _fontHandle != null)
		{
			return;
		}
		try
		{
			AssetHandle assetHandle = AzurAssets.LoadAssetSync<Font>("UI/Font/a00.otf");
			Font font = assetHandle?.AssetObject as Font;
			if (font != null)
			{
				_fontHandle = assetHandle;
				root.style.unityFontDefinition = FontDefinition.FromFont(font);
			}
			else
			{
				assetHandle?.Release();
				Debug.LogError("DebugToolUIRuntime: font not loaded at UI/Font/a00.otf; using default.");
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("DebugToolUIRuntime: skip font loading at UI/Font/a00.otf: " + ex.Message);
		}
	}

	private void OnDebugUIVisibilityChanged(bool visible)
	{
		GraphicRaycaster[] raycasters = _raycasters;
		for (int i = 0; i < raycasters.Length; i++)
		{
			raycasters[i].enabled = !visible;
		}
	}

	private void Update()
	{
		DebugToolUI.Instance.Update();
	}

	private void OnEnable()
	{
		if (_runtimeRoot == null)
		{
			_runtimeRoot = DebugToolUI.Instance.GetRootElement();
		}
		if (_runtimeRoot != null && !uiDocument.rootVisualElement.Contains(_runtimeRoot))
		{
			uiDocument.rootVisualElement.Add(_runtimeRoot);
		}
	}

	private void SetupDebugControls()
	{
		bool postProcessingEnabled = false;
		DebugToolUI.Instance.RegisterToggle("渲染", "后处理", "启用后处理", () => postProcessingEnabled, (bool value) =>
		{
			postProcessingEnabled = value;
		});
		bool bloomEnabled = false;
		DebugToolUI.Instance.RegisterToggle("渲染", "后处理", "启用泛光", () => bloomEnabled, (bool value) =>
		{
			bloomEnabled = value;
		});
		DebugToolUI.Instance.RegisterButton("游戏", "场景控制", "重新加载场景", () =>
		{
		});
		DebugToolUI.Instance.RegisterButton("游戏", "场景控制", "返回主菜单", () =>
		{
		});
		DebugToolUI.Instance.RegisterSlideBar("音量控制", "主音量", continuous: true, (float value) =>
		{
		}, "音频");
		DebugToolUI.Instance.RegisterSlideBar("音量控制", "音效音量", continuous: true, (float value) =>
		{
		}, "音频");
		DebugToolUI.Instance.RegisterSlideBar("音量控制", "音乐音量", continuous: true, (float value) =>
		{
		}, "音频");
		DebugToolUI.Instance.RegisterEnum<QualityLevel>("画质设置", "画质等级", () => QualitySettings.GetQualityLevel(), (int value) =>
		{
			QualitySettings.SetQualityLevel(value);
		}, "图形");
	}
}
