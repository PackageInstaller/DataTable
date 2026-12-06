using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal abstract class AdvCommandBgBase : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public AdvCommandBgBase _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass9_0()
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

		internal void _003CDoCommandBgSub_003Eb__0()
		{
			_003C_003E4__this.OnComplete(thread);
		}
	}

	protected string label;

	protected AdvGraphicInfoList graphic;

	protected string layerName;

	protected float fadeTime;

	protected float delay;

	protected EaseType easeType;

	public string Name => label;

	protected AdvCommandBgBase(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		label = ParseCell<string>(AdvColumnName.Arg1);
		if (!dataManager.TextureSetting.ContainsLabel(label))
		{
			Debug.LogError(ToErrorString(label + " is not contained in file setting"));
		}
		graphic = dataManager.TextureSetting.LabelToGraphic(label);
		AddLoadGraphic(graphic);
		layerName = ParseCellOptional(AdvColumnName.Arg3, "");
		if (!string.IsNullOrEmpty(layerName) && !dataManager.LayerSetting.Contains(layerName, AdvLayerSettingData.LayerType.Bg))
		{
			Debug.LogError(ToErrorString(layerName + " is not contained in layer setting"));
		}
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg8, EaseType.Linear);
	}

	protected virtual AdvGraphicOperationArg DoCommandBgSub(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.thread = thread;
		AdvGraphicOperationArg advGraphicOperationArg = new AdvGraphicOperationArg(this, graphic?.Main, fadeTime, delay, () =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals8.thread);
		}, easeType);
		if (engine.GraphicManager.BgManager == null)
		{
			OnComplete(CS_0024_003C_003E8__locals8.thread);
		}
		else
		{
			if (string.IsNullOrEmpty(layerName))
			{
				if (!engine.GraphicManager.BgManager.FindObject(label))
				{
					engine.GraphicManager.BgManager.DrawToDefault(advGraphicOperationArg.Graphic?.Key, advGraphicOperationArg);
				}
				else
				{
					OnComplete(CS_0024_003C_003E8__locals8.thread);
				}
			}
			else if (!engine.GraphicManager.BgManager.IsContians(layerName, label))
			{
				engine.GraphicManager.BgManager.Draw(layerName, advGraphicOperationArg.Graphic?.Key, advGraphicOperationArg);
			}
			else
			{
				OnComplete(CS_0024_003C_003E8__locals8.thread);
			}
			AdvGraphicObject advGraphicObject = engine.GraphicManager.BgManager.FindObject(label);
			if (advGraphicObject != null)
			{
				advGraphicObject.SetCommandPostion(this);
				advGraphicObject.TargetObject.SetCommandArg(this, null);
			}
			else
			{
				OnComplete(CS_0024_003C_003E8__locals8.thread);
			}
		}
		return advGraphicOperationArg;
	}
}
