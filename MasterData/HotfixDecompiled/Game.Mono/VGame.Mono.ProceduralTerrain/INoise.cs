namespace VGame.Mono.ProceduralTerrain
{
	public interface INoise
	{
		float Frequency { get; set; }

		float Amplitude { get; set; }

		Vector3 Offset { get; set; }

		float Sample1D(float x);

		float Sample2D(float x, float y);

		float InternalSample2D(float x, float y);

		float Sample3D(float x, float y, float z);

		void UpdateSeed(int seed);
	}
}
