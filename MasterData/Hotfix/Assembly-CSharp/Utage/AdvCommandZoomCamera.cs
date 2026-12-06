using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvCommandZoomCamera : AdvCommandEffectBase, IAdvCommandEffect
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public AdvCommandZoomCamera _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass12_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_1
	{
		public float zoom0;

		public float zoomTo;

		public Vector2 center0;

		public Vector2 centerTo;

		public LetterBoxCamera camera;

		public _003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass12_1()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003COnStartEffect_003Eb__0(Timer x)
		{
			float curve = CS_0024_003C_003E8__locals1._003C_003E4__this.Timer.GetCurve(zoom0, zoomTo, CS_0024_003C_003E8__locals1._003C_003E4__this.easeType);
			Vector2 curve2 = CS_0024_003C_003E8__locals1._003C_003E4__this.Timer.GetCurve(center0, centerTo, CS_0024_003C_003E8__locals1._003C_003E4__this.easeType);
			camera.SetZoom2D(curve, curve2);
		}

		internal void _003COnStartEffect_003Eb__1(Timer x)
		{
			if (zoomTo == 1f)
			{
				camera.Zoom2DCenter = Vector2.zero;
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals1.thread);
		}
	}

	private bool isEmptyZoom;

	private float zoom;

	private bool isEmptyZoomCenter;

	private Vector2 zoomCenter;

	private float time;

	private float delay;

	private EaseType easeType;

	private Timer Timer { get; set; }

	public AdvCommandZoomCamera(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		targetType = AdvEffectManager.TargetType.Camera;
		isEmptyZoom = IsEmptyCell(AdvColumnName.Arg2);
		zoom = ParseCellOptional(AdvColumnName.Arg2, 1f);
		isEmptyZoomCenter = IsEmptyCell(AdvColumnName.Arg3) && IsEmptyCell(AdvColumnName.Arg4);
		zoomCenter.x = ParseCellOptional(AdvColumnName.Arg3, 0f);
		zoomCenter.y = ParseCellOptional(AdvColumnName.Arg4, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg5, EaseType.Linear);
		time = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	protected override void OnStartEffect(GameObject target, AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass12_0 obj = new _003C_003Ec__DisplayClass12_0();
		obj._003C_003E4__this = this;
		obj.thread = thread;
		if (target != null)
		{
			_003C_003Ec__DisplayClass12_1 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass12_1();
			CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1 = obj;
			CS_0024_003C_003E8__locals24.camera = target.GetComponentInChildren<LetterBoxCamera>();
			CS_0024_003C_003E8__locals24.zoom0 = CS_0024_003C_003E8__locals24.camera.Zoom2D;
			CS_0024_003C_003E8__locals24.zoomTo = (isEmptyZoom ? CS_0024_003C_003E8__locals24.zoom0 : zoom);
			CS_0024_003C_003E8__locals24.center0 = ((CS_0024_003C_003E8__locals24.zoom0 == 1f) ? zoomCenter : CS_0024_003C_003E8__locals24.camera.Zoom2DCenter);
			CS_0024_003C_003E8__locals24.centerTo = (isEmptyZoomCenter ? CS_0024_003C_003E8__locals24.center0 : zoomCenter);
			Timer = target.AddComponent<Timer>();
			Timer.AutoDestroy = true;
			Timer.StartTimer(engine.Page.ToSkippedTime(time), engine.Time.Unscaled, null, (Timer x) =>
			{
				float curve = CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.Timer.GetCurve(CS_0024_003C_003E8__locals24.zoom0, CS_0024_003C_003E8__locals24.zoomTo, CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.easeType);
				Vector2 curve2 = CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.Timer.GetCurve(CS_0024_003C_003E8__locals24.center0, CS_0024_003C_003E8__locals24.centerTo, CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.easeType);
				CS_0024_003C_003E8__locals24.camera.SetZoom2D(curve, curve2);
			}, (Timer x) =>
			{
				if (CS_0024_003C_003E8__locals24.zoomTo == 1f)
				{
					CS_0024_003C_003E8__locals24.camera.Zoom2DCenter = Vector2.zero;
				}
				CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals24.CS_0024_003C_003E8__locals1.thread);
			}, delay);
		}
		else
		{
			Debug.LogError(LanguageAdvErrorMsg.LocalizeTextFormat(AdvErrorMsg.NotFoundTweenGameObject, "SpriteCamera"));
			OnComplete(obj.thread);
		}
	}

	public void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager)
	{
		if (Timer != null)
		{
			Timer.SkipToEnd();
		}
	}

	public void OnEffectFinalize()
	{
		Timer = null;
	}
}
