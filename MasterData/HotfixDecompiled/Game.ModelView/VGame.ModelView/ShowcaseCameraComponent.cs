namespace VGame.ModelView
{
	[ComponentOf(typeof(CameraComponent))]
	public class ShowcaseCameraComponent : Entity, IAwake
	{
		public bool IsSingleCamera;

		public bool SingleAnimationLocked;

		public bool BattleHandoffPending;

		public bool BattleHandoffReady;

		public int BattleHandoffFirstRegID;

		public float BattleHandoffDeadline;

		public int OriginMainMask;

		public bool OriginMainBrainEnabled;

		public float OriginMainFov;

		public Camera MainCamera;

		public Rect OriginMainRect;

		public bool OriginMainOrthographic;

		public float OriginMainOrthoSize;

		public ShowcaseCamAnimState MainAnim;
	}
}
