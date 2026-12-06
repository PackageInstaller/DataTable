using System;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIPanelDepthManager : IDisposable
{
	private class UIPanelData
	{
		public CombatUIType type;

		public ISceneComponent comp;

		public float PosZ { get; private set; }

		public int Depth
		{
			set
			{
				if (comp.Widgets == null || comp.Widgets.Count <= 0 || comp.BaseDepth == null || comp.BaseDepth.Count <= 0 || comp.Widgets.get_Item(0).depth == comp.BaseDepth.get_Item(0) + value)
				{
					return;
				}
				for (int i = 0; i < comp.Widgets.Count; i++)
				{
					if (i < comp.BaseDepth.Count)
					{
						comp.Widgets.get_Item(i).depth = comp.BaseDepth.get_Item(i) + value;
					}
					else
					{
						comp.Widgets.get_Item(i).depth = value;
					}
				}
			}
		}

		public UIPanelData(CombatUIType type, ISceneComponent comp)
		{
			this.type = type;
			this.comp = comp;
		}

		public void UpdatePostion(Camera camera, VecInt2 size)
		{
			if (!(camera == null) && !(comp.BindPoint == null) && !(comp.Transform == null))
			{
				Vector3 vector = camera.WorldToViewportPoint(comp.BindPoint.position);
				Vector3 localPosition = comp.Transform.localPosition;
				localPosition.x = (vector.x - 0.5f) * (float)size.x;
				localPosition.y = (vector.y - 0.5f) * (float)size.y;
				comp.Transform.localPosition = localPosition;
				PosZ = vector.z;
			}
		}

		public void UpdateScale()
		{
			if (!(comp.Transform == null))
			{
				float num = Mathf.Clamp(PosZ, UI_DIS_MIN, UI_DIS_MAX);
				float num2 = UI_SCALE_MAX - (UI_SCALE_MAX - UI_SCALE_MIN) * (num - UI_DIS_MIN) / (UI_DIS_MAX - UI_DIS_MIN);
				comp.Transform.localScale = Vector3.one * num2;
			}
		}

		public void Dispose()
		{
			comp = null;
		}
	}

	private static readonly float UI_SCALE_MIN = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SCENEUI_SCALE_MIN);

	private static readonly float UI_SCALE_MAX = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SCENEUI_SCALE_MAX);

	private static readonly float UI_DIS_MIN = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SCENEUI_SCALE_DISTANCE_MIN);

	private static readonly float UI_DIS_MAX = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_SCENEUI_SCALE_DISTANCE_MAX);

	private static readonly int UI_PANEL_START_DEPTH = 0;

	private static readonly int UI_PANEL_OFFSET_DEPTH = 20;

	private static readonly float POSZ_SORT_SENSITIVITY = 0.4f;

	private List<UIPanelData> _listData = new List<UIPanelData>();

	private Camera _camera;

	private VecInt2 _screenSize;

	public void Init()
	{
		_camera = MonoSingleton<GameMain>.Get().MainCamera;
		if (MonoSingleton<UIMgr>.Valid())
		{
			_screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
		}
	}

	public void Update()
	{
		for (int num = _listData.Count - 1; num >= 0; num--)
		{
			if (_listData.get_Item(num).comp == null || _listData.get_Item(num).comp.Transform == null || _listData.get_Item(num).comp.BindPoint == null)
			{
				_listData.get_Item(num).Dispose();
				_listData.RemoveAt(num);
			}
		}
		for (int i = 0; i < _listData.Count; i++)
		{
			_listData.get_Item(i).UpdatePostion(_camera, _screenSize);
			_listData.get_Item(i).UpdateScale();
		}
		_listData.Sort((UIPanelData x, UIPanelData y) => (x.PosZ + POSZ_SORT_SENSITIVITY < y.PosZ) ? 1 : (x.type - y.type));
		for (int num2 = 0; num2 < _listData.Count; num2++)
		{
			_listData.get_Item(num2).Depth = UI_PANEL_START_DEPTH + num2 * UI_PANEL_OFFSET_DEPTH;
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < _listData.Count; i++)
		{
			_listData.get_Item(i).Dispose();
		}
		_listData.Clear();
		_camera = null;
	}

	public void SignIn(CombatUIType type, ISceneComponent comp)
	{
		if (comp == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _listData.Count; i++)
		{
			if (_listData.get_Item(i).type == type && _listData.get_Item(i).comp == comp)
			{
				_listData.get_Item(i).UpdatePostion(_camera, _screenSize);
				_listData.get_Item(i).UpdateScale();
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			UIPanelData uIPanelData = new UIPanelData(type, comp);
			_listData.Add(uIPanelData);
			uIPanelData.UpdatePostion(_camera, _screenSize);
			uIPanelData.UpdateScale();
		}
	}
}
