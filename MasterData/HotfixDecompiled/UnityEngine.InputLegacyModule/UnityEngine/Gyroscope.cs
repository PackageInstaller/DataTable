namespace UnityEngine
{
	[NativeHeader("Runtime/Input/GetInput.h")]
	public class Gyroscope
	{
		private int m_GyroIndex;

		internal Gyroscope(int index)
		{
			m_GyroIndex = index;
		}
	}
}
