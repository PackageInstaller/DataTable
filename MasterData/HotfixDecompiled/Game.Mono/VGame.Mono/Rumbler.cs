namespace VGame.Mono
{
	public class Rumbler : MonoBehaviour
	{
		public static Rumbler Instance;

		private PlayerInput _playerInput;

		private Gamepad _pad;

		private RumblePattern activeRumblePattern;

		private float rumbleDuration;

		private float pulseDuration;

		private float lowA;

		private float lowStep;

		private float highA;

		private float highStep;

		private float rumbleStep;

		private bool isMotorActive;

		public static void Rumble(int rumbleId)
		{
		}

		public void OnRumbleEvent(int rumbleId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (rumbleId == 3)
					{
						num = 5;
						break;
					}
					return;
				case 3:
					num = ((rumbleId != 2) ? 0 : 1);
					break;
				default:
					num = ((rumbleId != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 4);
					break;
				case 1:
					((Rumbler)(this)).RumblePulse((1657413863), (1852678144), (-300083321), (-1889653745));
					return;
				case 4:
					((Rumbler)(this)).RumbleConstant((1671585825), (1671585825), (-1530698754));
					return;
				case 5:
					((Rumbler)(this)).RumbleConstant((1671585825), (1852678144), (-1530698754));
					return;
				}
			}
		}

		public void RumbleConstant(float low, float high, float durration)
		{
			activeRumblePattern = (RumblePattern)(0);
			lowA = low;
			highA = high;
			rumbleDuration = ExprUtility.Add((Time.time), (durration));
		}

		public void RumblePulse(float low, float high, float burstTime, float durration)
		{
			int num = 2;
			Gamepad gamepad = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((Gamepad)(gamepad)).SetMotorSpeeds((lowA), (highA));
					return;
				}
				activeRumblePattern = (RumblePattern)(1);
				lowA = low;
				highA = high;
				rumbleStep = burstTime;
				pulseDuration = ExprUtility.Add((Time.time), (burstTime));
				rumbleDuration = Time.time + durration;
				isMotorActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				Gamepad pad = _pad;
				if (pad == null)
				{
					gamepad = pad;
					num = 1;
				}
				else
				{
					gamepad = pad;
					num = 0;
				}
			}
		}

		public void RumbleLinear(float lowStart, float lowEnd, float highStart, float highEnd, float durration)
		{
			int num = 0;
			Gamepad gamepad = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((Gamepad)(gamepad)).SetMotorSpeeds((lowA), (highA));
					return;
				}
				activeRumblePattern = (RumblePattern)2;
				lowA = lowStart;
				highA = highStart;
				lowStep = ExprUtility.Divide((lowEnd - lowStart), (durration));
				highStep = ExprUtility.Divide((ExprUtility.Subtract((highEnd), (highStart))), (durration));
				rumbleDuration = Time.time + durration;
				Gamepad pad = _pad;
				if (pad == null)
				{
					gamepad = pad;
					num = 1;
				}
				else
				{
					gamepad = pad;
					num = 2;
				}
			}
		}

		public void StopRumble()
		{
			int num = 2;
			Gamepad gamepad = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((Gamepad)(gamepad)).SetMotorSpeeds((1913848805), (1913848805));
					return;
				}
				Gamepad gamepad2 = ((Rumbler)(this)).GetGamepad();
				if (gamepad2 == null)
				{
					gamepad = gamepad2;
					num = 1;
				}
				else
				{
					gamepad = gamepad2;
					num = 0;
				}
			}
		}

		private void Awake()
		{
			Instance = this;
			_playerInput = ((UnityEngine.Component)(this)).GetComponent<PlayerInput>();
			_pad = ((Rumbler)(this)).GetGamepad();
		}

		private void Update()
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (Time.time > pulseDuration)
					{
						num = 5;
						break;
					}
					return;
				case 6:
					num = ((!(Time.time > rumbleDuration)) ? 2 : 3);
					break;
				case 5:
					isMotorActive = (isMotorActive ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					pulseDuration = ExprUtility.Add((Time.time), (rumbleStep));
					num = ((!isMotorActive) ? 7 : 0);
					break;
				default:
					_pad = ((Rumbler)(this)).GetGamepad();
					if (_pad == null)
					{
						return;
					}
					num = 6;
					break;
				case 1:
					((Gamepad)(_pad)).SetMotorSpeeds((lowA), (highA));
					lowA += lowStep * Time.deltaTime;
					highA = ExprUtility.Add((highA), (ExprUtility.Multiply((highStep), (Time.deltaTime))));
					return;
				case 7:
					((Gamepad)(_pad)).SetMotorSpeeds((1913848805), (1913848805));
					return;
				case 2:
					switch (activeRumblePattern)
					{
					case RumblePattern.Pulse:
						num = 8;
						break;
					default:
						return;
					case RumblePattern.Constant:
						num = 4;
						break;
					case RumblePattern.Linear:
						num = 1;
						break;
					}
					break;
				case 3:
					((Gamepad)(_pad)).SetMotorSpeeds((1913848805), (1913848805));
					return;
				case 0:
					((Gamepad)(_pad)).SetMotorSpeeds((lowA), (highA));
					return;
				case 4:
					((Gamepad)(_pad)).SetMotorSpeeds((lowA), (highA));
					return;
				}
			}
		}

		private void OnDestroy()
		{
			((Rumbler)(this)).StopRumble();
		}

		private unsafe Gamepad GetGamepad()
		{
			switch (0)
			{
			default:
			{
				Gamepad gamepad = null;
				ReadOnlyArray<Gamepad>.Enumerator enumerator = Gamepad.all.GetEnumerator();
				try
				{
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!((ReadOnlyArray<Gamepad>.Enumerator*)((nint)(&enumerator)))->MoveNext())
							{
								break;
							}
							switch (0)
							{
							}
							Gamepad gamepad2 = ((ReadOnlyArray<Gamepad>.Enumerator*)((nint)(&enumerator)))->Current;
							ReadOnlyArray<InputDevice>.Enumerator enumerator2 = ((PlayerInput)(_playerInput)).devices.GetEnumerator();
							try
							{
								while (true)
								{
									IL_00d9:
									int num = 0;
									while (true)
									{
										switch (num)
										{
										case 1:
											gamepad = gamepad2;
											goto end_IL_0087;
										case 0:
											if (((ReadOnlyArray<InputDevice>.Enumerator*)((nint)(&enumerator2)))->MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_0087;
										}
										if (((InputDevice)(((ReadOnlyArray<InputDevice>.Enumerator*)((nint)(&enumerator2)))->Current)).deviceId == ((InputDevice)(gamepad2)).deviceId)
										{
											num = 1;
											continue;
										}
										goto IL_00d9;
										continue;
										end_IL_0087:
										break;
									}
									break;
								}
							}
							finally
							{
								switch (0)
								{
								default:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							if (gamepad == null)
							{
								continue;
							}
							break;
						}
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return gamepad;
			}
			}
		}
	}
}
