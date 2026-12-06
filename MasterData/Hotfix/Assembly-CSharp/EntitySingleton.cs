using UnityEngine;

public class EntitySingleton<T> : Entity where T : EntitySingleton<T>
{
	protected static T BJNGHCLFJAL;

	public static T IMEHFOJFKKB => BJNGHCLFJAL;

	public static bool IIIIEDEGGIB => BJNGHCLFJAL != null;

	protected virtual void Awake()
	{
		if (BJNGHCLFJAL != null)
		{
			Debug.LogError("Singleton instantiate failed.");
			Object.Destroy(gameObject);
		}
		else
		{
			BJNGHCLFJAL = this as T;
		}
	}

	private void GDGJKAAONEA()
	{
		if (BJNGHCLFJAL == this)
		{
			BJNGHCLFJAL = null;
		}
	}
}
