namespace VGame.Mono.VFX
{
	public interface IShotSpawner
	{
		GameObject Spawn(int index);

		void Despawn(GameObject shot);
	}
}
