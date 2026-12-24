namespace VGame.ModelView
{
	public class ShowcaseCamAnimState
	{
		public CameraAnimationCruve Cruve;

		public float Time;

		public float Length;

		public bool Loop;

		public Func<bool> CanStart;

		public Vector3 RefPos;

		public Quaternion RefRot;

		public float LocalFocusOffsetZ;
	}
}
