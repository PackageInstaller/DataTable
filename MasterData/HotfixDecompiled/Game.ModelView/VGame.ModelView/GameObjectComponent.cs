namespace VGame.ModelView
{
	public class GameObjectComponent : Entity, IAwake<int>, IDestroy, IUpdate
	{
		public int OwnerLogicID;

		public readonly Dictionary<string, Transform> _dummys = new Dictionary<string, Transform>();

		public bool bSetPos;

		public Vector3 pos;

		public bool bSetRot;

		public Quaternion rot;

		public bool bSetScale;

		public Vector3 scale;

		public Dictionary<string, bool> childObjShowState = new Dictionary<string, bool>();

		public GameObject GameObject { get; set; }

		public GameObject GameObject_View { get; set; }

		public GameObject PBCamLookRoot { get; set; }

		public GameObject CamLookRoot { get; set; }

		public GameObject FixedCamLookRoot { get; set; }

		public bool bSetGameObject { get; set; }

		public CharacterController CharacterController { get; set; }

		public bool bTransformHeld { get; set; }

		public Action OnTransformApplied { get; set; }
	}
}
