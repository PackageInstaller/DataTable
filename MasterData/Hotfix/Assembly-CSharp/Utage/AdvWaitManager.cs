using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

public class AdvWaitManager
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public Func<AdvCommandWaitType, bool> checkSkip;

		public _003C_003Ec__DisplayClass23_0()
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

		internal bool _003CSkipEffectSub_003Eb__0(AdvCommandWaitBase x)
		{
			return checkSkip(x.WaitType);
		}
	}

	private readonly List<AdvCommandWaitBase> notWaitCommandList = new List<AdvCommandWaitBase>();

	private readonly List<AdvCommandWaitBase> waitCommandList = new List<AdvCommandWaitBase>();

	private readonly List<AdvCommandWaitBase> removeCommandList = new List<AdvCommandWaitBase>();

	internal bool IsWaiting => waitCommandList.Count > 0;

	internal bool IsWaitingDefault
	{
		get
		{
			UpdateCheckWait();
			return waitCommandList.Exists((AdvCommandWaitBase x) => x.WaitType.IsWaitingCommandType());
		}
	}

	internal bool IsWaitingInputEffect
	{
		get
		{
			UpdateCheckWait();
			return waitCommandList.Exists((AdvCommandWaitBase x) => x.WaitType.IsWaitingInputType());
		}
	}

	internal bool IsWaitingPageEndEffect
	{
		get
		{
			UpdateCheckWait();
			return waitCommandList.Exists((AdvCommandWaitBase x) => x.WaitType.IsWaitingPageEndEffect());
		}
	}

	internal bool IsWaitingOnThread
	{
		get
		{
			UpdateCheckWait();
			return waitCommandList.Exists((AdvCommandWaitBase x) => x.WaitType.IsWaitingOnThreadType());
		}
	}

	internal void Clear()
	{
		ClearCommandList(notWaitCommandList);
		ClearCommandList(waitCommandList);
	}

	private void ClearCommandList(List<AdvCommandWaitBase> list)
	{
		foreach (AdvCommandWaitBase item in list)
		{
			FinalizeCommand(item);
		}
		list.Clear();
	}

	private void FinalizeCommand(AdvCommandWaitBase command)
	{
		if (command is IAdvCommandEffect advCommandEffect)
		{
			advCommandEffect.OnEffectFinalize();
		}
	}

	internal void StartCommand(AdvCommandWaitBase command)
	{
		AdvCommandWaitType waitType = command.WaitType;
		if (waitType == AdvCommandWaitType.NoWait)
		{
			notWaitCommandList.Add(command);
		}
		else
		{
			waitCommandList.Add(command);
		}
	}

	internal void CompleteCommand(AdvCommandWaitBase command)
	{
		FinalizeCommand(command);
		AdvCommandWaitType waitType = command.WaitType;
		if (waitType == AdvCommandWaitType.NoWait)
		{
			notWaitCommandList.Remove(command);
		}
		else
		{
			waitCommandList.Remove(command);
		}
	}

	private void UpdateCheckWait()
	{
		removeCommandList.Clear();
		foreach (AdvCommandWaitBase waitCommand in waitCommandList)
		{
			if (waitCommand is IAdvCommandUpdateWait advCommandUpdateWait && !advCommandUpdateWait.UpdateCheckWait())
			{
				removeCommandList.Add(waitCommand);
			}
		}
		if (removeCommandList.Count <= 0)
		{
			return;
		}
		foreach (AdvCommandWaitBase removeCommand in removeCommandList)
		{
			CompleteCommand(removeCommand);
		}
		removeCommandList.Clear();
	}

	public void SkipEffectCommand(AdvEngine engine)
	{
		SkipEffectSub(engine, (AdvCommandWaitType x) => x.IsSkippableCommand());
	}

	public void SkipEffectInput(AdvEngine engine)
	{
		SkipEffectSub(engine, (AdvCommandWaitType x) => x.IsSkippableInput());
	}

	public void SkipEffectPageEnd(AdvEngine engine, Type type = null, string name = "")
	{
		SkipEffectSub(engine, (AdvCommandWaitType x) => x.IsSkippable(), type, name);
	}

	public void SkipEffectCommandOnWaitThread(AdvEngine engine)
	{
		SkipEffectSub(engine, (AdvCommandWaitType x) => x.IsSkippableCommandOnWaitThread());
	}

	private void SkipEffectSub(AdvEngine engine, Func<AdvCommandWaitType, bool> checkSkip, Type type = null, string name = "")
	{
		_003C_003Ec__DisplayClass23_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass23_0();
		CS_0024_003C_003E8__locals3.checkSkip = checkSkip;
		if (!waitCommandList.Exists((AdvCommandWaitBase x) => CS_0024_003C_003E8__locals3.checkSkip(x.WaitType)))
		{
			return;
		}
		foreach (AdvCommandWaitBase item in new List<AdvCommandWaitBase>(waitCommandList))
		{
			if (!CS_0024_003C_003E8__locals3.checkSkip(item.WaitType) || (!string.IsNullOrEmpty(name) && (!(item is AdvCommandCharacter advCommandCharacter) || !(advCommandCharacter.Name == name)) && (!(item is AdvCommandBgBase advCommandBgBase) || !(advCommandBgBase.Name == name)) && (!(item is AdvCommandParticle advCommandParticle) || !(advCommandParticle.Name == name)) && (!(item is AdvCommandParticleOff advCommandParticleOff) || !(advCommandParticleOff.Name == name)) && (!(item is AdvCommandSprite advCommandSprite) || !(advCommandSprite.Name == name))))
			{
				continue;
			}
			if (item is IAdvCommandEffect advCommandEffect)
			{
				if (type != null)
				{
					if (type.IsInstanceOfType(advCommandEffect))
					{
						advCommandEffect.OnEffectSkip(engine, this);
					}
				}
				else
				{
					advCommandEffect.OnEffectSkip(engine, this);
				}
			}
			else
			{
				Debug.LogErrorFormat("command {0} is not skippable effect", item.Id);
			}
		}
	}
}
