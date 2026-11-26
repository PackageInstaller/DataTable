using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public abstract class FsmBaseData
{
	public long parentId;

	public long id;

	private static long counter = 0L;

	private static long lastTimestamp = -1L;

	public static long GenId()
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		if (num != lastTimestamp)
		{
			counter = 0L;
			lastTimestamp = num;
		}
		return num * 10000 + counter++;
	}

	public abstract FsmBaseData Paste(NewFsmConfig fsmConfig, long parentId);

	public abstract void Delete(NewFsmConfig fsmConfig);
}
