namespace VGame.ModelView
{
	[ComponentOf(typeof(Unit))]
	public class InputComponent : Entity, IAwake, IDestroy, IUpdate
	{
		public struct SOperateInfo
		{
			public int OperateTeamId;

			public EPlayerInputOperateType OperateType;
		}

		[StaticField]
		public static InputComponent Instance;

		public PlayerInput _playerInput;

		public VGameInputSystem InputSystem;

		public List<List<int>> CombineButtons = new List<List<int>>();

		public SkillInputConf skillInputConf;

		internal Vector2 _rawMove;

		internal bool _rawJump;

		internal bool _rawSprint;

		[UnityEngine.Header("Character Input Values")]
		public Vector2 move;

		public Vector2 look;

		public bool jump;

		public bool sprint;

		public uint interact;

		public bool cycleCamMode;

		public bool cycleCamModeRev;

		public bool camLockPitch;

		public bool camLockYaw;

		public bool camLockFOV;

		public bool[] btnState = new bool[ExprUtility.Multiply((-875938825), (1760768908))];

		[UnityEngine.Header("Movement Settings")]
		public bool analogMovement;

		[UnityEngine.Header("Mouse Cursor Settings")]
		public bool cursorLocked = (byte)(1) != 0;

		public bool cursorInputForLook = (byte)(1) != 0;

		internal bool isUI;

		public bool processing;

		internal InputSystemUIInputModule _ui;

		public Action<InputComponent, InputAction.CallbackContext, int, float, float> OnUIInput;

		public Action<InputAction.CallbackContext> OnInput;

		public Action ControlChange;

		public bool BlockPlayerInput;

		public Dictionary<int, Action<int>> OperateTypeHandler = new Dictionary<int, Action<int>>();

		public SOperateInfo CurrentOperateInfo;

		public int PlayerInputTeamId;

		public int EnemyInputTeamId;

		public bool keyListenRegistered;

		public Action<Evt_OnTap> onTap;

		public Action<Evt_OnBeginHold> onBeginHold;

		public Action<Evt_OnEndHold> onEndHold;

		public Action<Evt_OnAllTeamMemberTap> onAllMemberTap;

		public Action<Evt_OnEnemyTap> onEnemyTap;

		public Action<Evt_OnEnemyBeginHold> onEnemyBeginHold;

		public Action<Evt_OnEnemyEndHold> onEnemyEndHold;

		public Vector2 RawMove
		{
			get
			{
				return _rawMove;
			}
			set
			{
				_rawMove = value;
			}
		}

		public bool RawJump
		{
			get
			{
				return _rawJump;
			}
			set
			{
				_rawJump = value;
			}
		}

		public bool RawSprint
		{
			get
			{
				return _rawSprint;
			}
			set
			{
				_rawSprint = value;
			}
		}

		public bool IsUI
		{
			get
			{
				return isUI;
			}
			set
			{
				isUI = value;
			}
		}

		public InputSystemUIInputModule ui
		{
			get
			{
								goto __obf_state_1058_default;
				__obf_state_1058_default:
					if ((UnityEngine.Object)(_ui) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1058_1;
					}
					goto IL_0060;
				__obf_state_1058_1:
					_ui = ((GameObject)(GameObject.Find((string)("EventSystem")))).GetComponent<InputSystemUIInputModule>();
					goto IL_0060;
				__obf_state_1058_2:
					{
						return _ui;
					}
				IL_0060:
					goto __obf_state_1058_2;


			}
		}

		public bool IsCurrentDeviceMouse => ((PlayerInput)(_playerInput)).currentControlScheme == "KeyboardMouse";
	}
}
