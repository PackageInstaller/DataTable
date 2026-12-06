using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

internal class AdvCommandSetShader : AdvCommandWithDelayBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public AdvGraphicObject target;

		public AdvCommandSetShader _003C_003E4__this;

		public AdvScenarioThread thread;

		public _003C_003Ec__DisplayClass8_0()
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

		internal void _003COnStart_003Eb__0(Timer x)
		{
			Graphic componentInChildren = target.GetComponentInChildren<Graphic>();
			if (_003C_003E4__this.useDefaultValue > 0)
			{
				int useDefaultValue = _003C_003E4__this.useDefaultValue;
				if (useDefaultValue == 1)
				{
					componentInChildren.material.SetFloat("_MaskHeight", _003C_003E4__this.graphicInfo.Main.MaskHeight);
				}
			}
			else if (componentInChildren != null)
			{
				componentInChildren.material.SetFloat(_003C_003E4__this.shaderName, _003C_003E4__this.shaderValue);
			}
			_003C_003E4__this.OnComplete(thread);
		}
	}

	private readonly string targetName;

	private readonly string shaderName;

	private readonly float shaderValue;

	protected float delay;

	protected int useDefaultValue;

	private readonly AdvGraphicInfoList graphicInfo;

	public AdvCommandSetShader(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		targetName = ParseCell<string>(AdvColumnName.Arg1);
		shaderName = ParseCellOptional(AdvColumnName.Arg2, "");
		shaderValue = ParseCellOptional(AdvColumnName.Arg3, 0f);
		useDefaultValue = ParseCellOptional(AdvColumnName.Arg4, 0);
		delay = ParseCellOptional(AdvColumnName.Arg7, 0f);
		if (dataManager.TextureSetting.Dictionary.TryGetValue(targetName, out var value))
		{
			graphicInfo = value.Graphic;
		}
		else
		{
			graphicInfo = dataManager.CharacterSetting.GetCharacterData(targetName, null).Graphic;
		}
	}

	protected override void OnSkip(AdvEngine engine)
	{
		if (Timer != null)
		{
			Timer.SkipToEnd();
		}
	}

	protected override void OnStart(AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass8_0();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.thread = thread;
		CS_0024_003C_003E8__locals13.target = engine.GraphicManager.FindObject(targetName);
		if (CS_0024_003C_003E8__locals13.target == null)
		{
			Debug.LogError(targetName + " is not found");
			return;
		}
		Timer = CS_0024_003C_003E8__locals13.target.gameObject.AddComponent<Timer>();
		Timer.AutoDestroy = true;
		Timer.StartTimer(0f, Timer.Unscaled, null, null, (Timer x) =>
		{
			Graphic componentInChildren = CS_0024_003C_003E8__locals13.target.GetComponentInChildren<Graphic>();
			if (CS_0024_003C_003E8__locals13._003C_003E4__this.useDefaultValue > 0)
			{
				int num = CS_0024_003C_003E8__locals13._003C_003E4__this.useDefaultValue;
				if (num == 1)
				{
					componentInChildren.material.SetFloat("_MaskHeight", CS_0024_003C_003E8__locals13._003C_003E4__this.graphicInfo.Main.MaskHeight);
				}
			}
			else if (componentInChildren != null)
			{
				componentInChildren.material.SetFloat(CS_0024_003C_003E8__locals13._003C_003E4__this.shaderName, CS_0024_003C_003E8__locals13._003C_003E4__this.shaderValue);
			}
			CS_0024_003C_003E8__locals13._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals13.thread);
		}, delay);
	}
}
