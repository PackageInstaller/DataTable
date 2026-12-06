using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

public class DEffect_Float : MonoBehaviour
{
	public float U = 10f;

	public float D = 10f;

	public float L = 10f;

	public float R = 10f;

	public UIWidget uiWidget_panel;

	private Camera _camera;

	private UIWidget _uiWidget;

	private void Awake()
	{
		_uiWidget = GetComponent<UIWidget>();
		if (_uiWidget == null)
		{
			_uiWidget = gameObject.SafeAddComponent<UIWidget>();
		}
	}

	private void Start()
	{
		_camera = MonoSingleton<GUIRoot>.Get().UICamera;
	}

	private void OnDestroy()
	{
		_camera = null;
		_uiWidget = null;
	}

	public void Init()
	{
		_uiWidget.alpha = 0f;
	}

	public void Show()
	{
		_uiWidget.alpha = 1f;
	}

	public void CB_Close()
	{
		_uiWidget.alpha = 0f;
	}
}
