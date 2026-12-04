namespace CustomGamePlay;

public struct DamageEffectParams
{
	public float DamageRadius;

	public int EffectIndex;

	public int SocketNameIndex;

	public int HitEffectIndex;

	public void OnReset()
	{
		DamageRadius = 0f;
		EffectIndex = 0;
		SocketNameIndex = 0;
		HitEffectIndex = 0;
	}
}
