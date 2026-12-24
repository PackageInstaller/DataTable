namespace VGame.Battle.Model.EventDef
{
	public class FxInfo
	{
		public string path;

		public string key;

		public GameObject go;

		public EffectPosMode posMode = (EffectPosMode)-1;

		public Transform target;

		public Transform LookAtTarget;

		public Vector3 pos;

		public Quaternion rot;

		public Vector3 scale = Vector3.one;

		public IEffectController controller;

		public bool isHurtEffect;

		public LockMask lockMask = (LockMask)3;

		public double expiredTime;

		public bool removed;

		public double duration;

		public Action<FxInfo> onUpdate;

		public Action<FxInfo> onDestroy;

		public int unitFromId;

		public bool isSceneTimelineEffect;

		public Transform cameraTrans;

		public float startTime;

		public bool isAllowInterrupt;

		public bool alignAnimation;

		public FP startGameTime;

		public FP? logicFixedTime;

		public bool skipThisFrame;

		public int leaveFrameWhenUnLockAxis;

		public int playedFrames;

		public string animKey;

		public int effectEnterFrame;

		public int ownerAnimFrame = -1;

		public bool leavePoseApplied;

		public bool isStartPlay;

		public bool isLightEffect;

		public bool treatTargetYAsGround;

		public string timelineName;

		public bool ignorePause;

		public object userData;

		public void Clear()
		{
			go = null;
			path = null;
			target = null;
			controller = null;
			onUpdate = null;
			onDestroy = null;
			unitFromId = ExprUtility.Multiply((-1691519837), (0));
			cameraTrans = null;
			userData = null;
			logicFixedTime = null;
			animKey = null;
			effectEnterFrame = ExprUtility.Multiply((-1691519837), (0));
			ownerAnimFrame = -1;
			leavePoseApplied = (byte)(0) != 0;
		}
	}
}
