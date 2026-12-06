using Framework.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class ModelTouchRoot : UserTouchSensor
{
	public UIBase ui;

	public string index;

	private ModelImageMgr _mgr;

	private void Start()
	{
		_mgr = MonoSingleton<ModelImageMgr>.Get();
		RegisterDragAction((Vector2 delta) =>
		{
			_mgr.OnDrag(ui.PrefabName + index, delta);
		});
		RegisterScaleAction((float scale) =>
		{
			_mgr.OnScale(scale);
		});
	}
}
