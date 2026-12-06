using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvCommandTween : AdvCommandEffectBase, IAdvCommandEffect
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public AdvCommandTween _003C_003E4__this;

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

		internal void _003COnStartEffect_003Eb__0(AdvITweenPlayer x)
		{
			_003C_003E4__this.Player = null;
			_003C_003E4__this.OnComplete(thread);
		}
	}

	protected iTweenData tweenData;

	protected bool replace;

	private AdvITweenPlayer Player { get; set; }

	public AdvCommandTween(StringGridRow row, AdvSettingDataManager dataManager)
		: base(row)
	{
		InitTweenData();
		if (tweenData.Type == iTweenType.Stop)
		{
			WaitType = AdvCommandWaitType.Add;
		}
		if (!string.IsNullOrEmpty(tweenData.ErrorMsg))
		{
			Debug.LogError(ToErrorString(tweenData.ErrorMsg));
		}
		replace = ParseCellOptional(AdvColumnName.Arg8, defaultVal: false);
	}

	protected override void OnParse()
	{
		ParseEffectTarget(AdvColumnName.Arg1);
		if (!IsEmptyCell(AdvColumnName.WaitType))
		{
			ParseWait(AdvColumnName.WaitType);
		}
		else if (!IsEmptyCell(AdvColumnName.Arg6))
		{
			ParseWait(AdvColumnName.Arg6);
		}
		else
		{
			ParseWait(AdvColumnName.WaitType);
		}
	}

	protected virtual void InitTweenData()
	{
		string type = ParseCell<string>(AdvColumnName.Arg2);
		string arg = ParseCellOptional(AdvColumnName.Arg3, "");
		string easeType = ParseCellOptional(AdvColumnName.Arg4, "");
		string loopType = ParseCellOptional(AdvColumnName.Arg5, "");
		tweenData = new iTweenData(type, arg, easeType, loopType);
	}

	protected override void OnStartEffect(GameObject target, AdvEngine engine, AdvScenarioThread thread)
	{
		_003C_003Ec__DisplayClass9_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass9_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.thread = thread;
		if (replace)
		{
			AdvITweenPlayer[] components = target.GetComponents<AdvITweenPlayer>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Cancel();
			}
			components = target.GetComponentsInChildren<AdvITweenPlayer>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Cancel();
			}
		}
		if (!string.IsNullOrEmpty(tweenData.ErrorMsg))
		{
			Debug.LogError(tweenData.ErrorMsg);
			OnComplete(CS_0024_003C_003E8__locals6.thread);
			return;
		}
		Player = target.AddComponent<AdvITweenPlayer>();
		float skipSpeed = (engine.Page.CheckSkip() ? engine.Config.SkipSpped : 0f);
		Player.Init(tweenData, IsUnder2DSpace(target), engine.GraphicManager.PixelsToUnits, skipSpeed, engine.Time.Unscaled, (AdvITweenPlayer x) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.Player = null;
			CS_0024_003C_003E8__locals6._003C_003E4__this.OnComplete(CS_0024_003C_003E8__locals6.thread);
		});
		Player.Play();
		_ = Player.IsEndlessLoop;
	}

	private bool IsUnder2DSpace(GameObject target)
	{
		return targetType switch
		{
			AdvEffectManager.TargetType.MessageWindow => true, 
			AdvEffectManager.TargetType.Default => target.GetComponent<AdvGraphicObject>() != null, 
			_ => false, 
		};
	}

	public void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager)
	{
		if (Player == null)
		{
			Debug.LogError(" cant skip tween effect");
		}
		Player.SkipToEnd();
	}

	public void OnEffectFinalize()
	{
		Player = null;
	}
}
