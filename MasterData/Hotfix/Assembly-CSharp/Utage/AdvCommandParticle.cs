using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandParticle : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public AdvCommandParticle _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass10_0()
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

	protected string label;

	protected string layerName;

	protected AdvGraphicInfo graphic;

	protected AdvGraphicOperationArg graphicOperationArg;

	protected float fadeTime;

	protected float delay;

	protected EaseType easeType;

	public string Name => label;

	public AdvCommandParticle(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		label = ParseCell<string>(AdvColumnName.Arg1);
		string text = ParseCellOptional(AdvColumnName.Arg2, label);
		if (!dataManager.ParticleSetting.Dictionary.ContainsKey(text))
		{
			Debug.LogError(ToErrorString(text + " is not contained in file setting"));
		}
		graphic = dataManager.ParticleSetting.LabelToGraphic(text);
		AddLoadGraphic(graphic);
		layerName = ParseCellOptional(AdvColumnName.Arg3, "");
		if (!string.IsNullOrEmpty(layerName) && !dataManager.LayerSetting.Contains(layerName))
		{
			Debug.LogError(ToErrorString(layerName + " is not contained in layer setting"));
		}
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg8, EaseType.Linear);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass10_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.thread = thread;
		string name = layerName;
		if (string.IsNullOrEmpty(name))
		{
			name = engine.GraphicManager.SpriteManager.DefaultLayer.name;
		}
		graphicOperationArg = new AdvGraphicOperationArg(this, graphic, fadeTime, delay, () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals5.thread);
		}, easeType);
		engine.GraphicManager.DrawObject(name, label, graphicOperationArg);
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindLayer(name).Find(label);
		if (advGraphicObject != null)
		{
			advGraphicObject.TargetObject.SetCommandArg(this, null);
		}
		else
		{
			OnComplete(CS_0024_003C_003E8__locals5.thread);
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		string name = layerName;
		if (string.IsNullOrEmpty(name))
		{
			name = engine.GraphicManager.SpriteManager.DefaultLayer.name;
		}
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindLayer(name).Find(label);
		if (advGraphicObject != null && advGraphicObject.FadeTimer != null && advGraphicObject.FadeTimer.IsPlaying)
		{
			advGraphicObject.SkipFade();
		}
	}
}
