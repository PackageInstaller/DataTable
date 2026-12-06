using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

internal class AdvCommandSprite : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass1_0
	{
		public AdvCommandSprite _003C_003E4__this;

		public AdvScenarioThread thread;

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
			_003C_003E4__this.OnComplete(thread);
		}
	}

	protected AdvGraphicInfoList graphic;

	protected Vector2 targetPosition;

	protected string layerName;

	protected string spriteName;

	protected float fadeTime;

	protected float delay;

	protected EaseType easeType;

	public string Name => spriteName;

	public AdvCommandSprite(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		spriteName = ParseCell<string>(AdvColumnName.Arg1);
		string text = ParseCellOptional(AdvColumnName.Arg2, spriteName);
		if (!dataManager.TextureSetting.ContainsLabel(text))
		{
			Debug.LogError(ToErrorString(text + " is not contained in file setting"));
		}
		graphic = dataManager.TextureSetting.LabelToGraphic(text);
		AddLoadGraphic(graphic);
		layerName = ParseCellOptional(AdvColumnName.Arg3, "");
		if (string.IsNullOrEmpty(layerName))
		{
			layerName = dataManager.LayerSetting.FindDefaultLayer(AdvLayerSettingData.LayerType.Sprite).Name;
		}
		else if (!dataManager.LayerSetting.Contains(layerName))
		{
			Debug.LogError(ToErrorString(layerName + " is not contained in layer setting"));
		}
		targetPosition = Vector2.zero;
		if (TryParseCell<float>(AdvColumnName.Arg4, out var val))
		{
			targetPosition.x = val;
		}
		if (TryParseCell<float>(AdvColumnName.Arg5, out var val2))
		{
			targetPosition.y = val2;
		}
		fadeTime = ParseCellOptional(AdvColumnName.Arg6, 0.2f);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		easeType = ParseCellOptional(AdvColumnName.Arg8, EaseType.Linear);
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass1_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass1_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.thread = thread;
		AdvGraphicOperationArg arg = new AdvGraphicOperationArg(this, graphic.Main, fadeTime, delay, () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals5.thread);
		}, easeType, targetPosition);
		bool flag = engine.GraphicManager.DrawSpriteWithFade(layerName, spriteName, arg);
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindObject(spriteName);
		if (advGraphicObject != null)
		{
			if (!flag)
			{
				advGraphicObject.SetCommandPostion(this);
			}
			advGraphicObject.TargetObject.SetCommandArg(this, null);
		}
		else
		{
			OnComplete(CS_0024_003C_003E8__locals5.thread);
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		AdvGraphicObject advGraphicObject = engine.GraphicManager.FindObject(spriteName);
		if (advGraphicObject != null && advGraphicObject.FadeTimer != null && advGraphicObject.FadeTimer.IsPlaying)
		{
			advGraphicObject.SkipFade();
		}
	}
}
