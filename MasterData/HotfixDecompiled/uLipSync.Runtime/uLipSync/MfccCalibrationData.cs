namespace uLipSync
{
	[Serializable]
	public struct MfccCalibrationData
	{
		public float[] array;

		public float this[int i] => array[i];

		public int length => array.Length;
	}
}
