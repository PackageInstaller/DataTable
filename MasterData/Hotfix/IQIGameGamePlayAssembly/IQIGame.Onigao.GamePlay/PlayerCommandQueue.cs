using System;
using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public sealed class PlayerCommandQueue
{
	private Queue<PlayerCommand> commands = new Queue<PlayerCommand>();

	public void Add(PlayerCommand command)
	{
		commands.Enqueue(command);
	}

	public PlayerCommand Next()
	{
		PlayerCommand result = default;
		if (commands.TryDequeue(ref result))
		{
			return result;
		}
		return null;
	}

	public void Clear()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<PlayerCommand> enumerator = commands.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Free();
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		commands.Clear();
	}
}
