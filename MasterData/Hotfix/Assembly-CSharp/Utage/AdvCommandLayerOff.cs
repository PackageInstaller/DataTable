using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandLayerOff : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public AdvScenarioThread thread;

		public AdvEngine engine;

		public AdvCommandLayerOff _003C_003E4__this;

		public _003C_003Ec__DisplayClass1_0()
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

		internal void _003COnStart_003Eb__0()
		{
			thread.WaitManager.SkipEffectPageEnd(engine, typeof(AdvCommandBgBase));
		}

		internal void _003COnStart_003Eb__1()
		{
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private string name;

	private float fadeTime;

	private float delay;

	private EaseType easeType;

	public AdvCommandLayerOff(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		name = ParseCell<string>(AdvColumnName.Arg1);
		if (!dataManager.LayerSetting.Contains(name))
		{
			Debug.LogError(row.ToErrorString("Not found " + name + " Please input Layer name"));
		}
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg8, EaseType.Linear);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals9.thread = thread;
		CS_0024_003C_003E8__locals9.engine = engine;
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		AdvGraphicLayer advGraphicLayer = CS_0024_003C_003E8__locals9.engine.GraphicManager.FindLayer(name);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.FadeOutAll(CS_0024_003C_003E8__locals9.engine.Page.ToSkippedTime(fadeTime), delay, () =>
			{
				CS_0024_003C_003E8__locals9.thread.WaitManager.SkipEffectPageEnd(CS_0024_003C_003E8__locals9.engine, typeof(AdvCommandBgBase));
			}, () =>
			{
				CS_0024_003C_003E8__locals9._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals9.thread);
			}, easeType);
		}
		else
		{
			Debug.LogError("Not found " + name + " Please input Layer name");
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvGraphicLayer advGraphicLayer = engine.GraphicManager.FindLayer(name);
		if (advGraphicLayer != null)
		{
			advGraphicLayer.SkipAllFade();
		}
		else
		{
			Debug.LogError("Not found " + name + " Please input Layer name");
		}
	}
}
