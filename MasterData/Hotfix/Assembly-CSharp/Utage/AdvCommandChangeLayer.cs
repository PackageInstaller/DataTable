using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandChangeLayer : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public AdvCommandChangeLayer _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass6_0()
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
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private readonly string objectName;

	private readonly string layerName;

	private readonly AdvChangeLayerRepositionType repositionType;

	private readonly float fadeTime;

	private readonly float delay;

	public AdvCommandChangeLayer(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		objectName = ParseCell<string>(AdvColumnName.Arg1);
		repositionType = ParseCellOptional(AdvColumnName.Arg2, AdvChangeLayerRepositionType.KeepGlobal);
		layerName = ParseCell<string>(AdvColumnName.Arg3);
		if (!dataManager.LayerSetting.Contains(layerName))
		{
			Debug.LogError(row.ToErrorString("Not found " + layerName + " Please input Layer name"));
		}
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass6_0();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.thread = thread;
		engine.GraphicManager.ChangeLayer(objectName, layerName, repositionType, Vector2.zero, engine.Page.ToSkippedTime(fadeTime), delay, () =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals4.thread);
		});
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvGraphicLayer advGraphicLayer = engine.GraphicManager.FindLayer(layerName);
		if (!(advGraphicLayer != null))
		{
			return;
		}
		AdvGraphicObject advGraphicObject = advGraphicLayer.Find(objectName);
		if (advGraphicObject != null)
		{
			advGraphicObject.FadeTimer.SkipToEnd();
			return;
		}
		advGraphicObject = engine.GraphicManager.FindObject(objectName);
		if (advGraphicObject != null)
		{
			_ = advGraphicObject.Layer.name != layerName;
			advGraphicObject.FadeTimer.SkipToEnd();
		}
	}
}
