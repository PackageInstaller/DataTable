[BurstCompile]
public struct UpdatePillarsAlphaJob : IJob
{
	public NativeList<float3> CharacterPositions;

	public NativeList<float3> PillarPositions;

	public float CharacterRadiusSqr;

	public float CharacterRadius2Sqr;

	public float CharacterRadius;

	public float CharacterRadius2;

	public float AlphaPower;

	public float AlphaPower2;

	public NativeList<float> OutputAlpha;

	public void Execute()
	{
		OutputAlpha.Clear();
		int length = PillarPositions.Length;
		int length2 = CharacterPositions.Length;
		for (int i = 0; i < length; i++)
		{
			float3 float5 = PillarPositions[i];
			float num = float.MaxValue;
			bool flag = false;
			float x = float5.x;
			float z = float5.z;
			for (int j = 0; j < length2; j++)
			{
				float3 float6 = CharacterPositions[j];
				float num2 = float6.x - x;
				float num3 = float6.z - z;
				float num4 = num2 * num2 + num3 * num3;
				if (num4 < num)
				{
					num = num4;
					flag = true;
				}
			}
			float value;
			if (flag)
			{
				if (num < CharacterRadiusSqr)
				{
					value = Mathf.Pow(Mathf.Sqrt(num) / CharacterRadius, AlphaPower);
				}
				else if (num < CharacterRadius2Sqr)
				{
					float num5 = (Mathf.Sqrt(num) - CharacterRadius) / (CharacterRadius2 - CharacterRadius);
					value = Mathf.Pow(1f - num5, AlphaPower2);
				}
				else
				{
					value = 0f;
				}
			}
			else
			{
				value = 1f;
			}
			OutputAlpha.Add(in value);
		}
	}
}
