namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public struct fsResult
	{
		private static readonly string[] EmptyStringArray = new string[0];

		private bool _success;

		private List<string> _messages;

		public static fsResult Success = new fsResult
		{
			_success = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
		};

		public bool Failed => (_success ? 1 : 0) == 0;

		public bool Succeeded => _success;

		public bool HasWarnings
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((IEnumerable<string>)(_messages)).Any();
					case 0:
						return (byte)(0) != 0;
					}
					num = ((_messages == null) ? 0 : 1);
				}
			}
		}

		public unsafe Exception AsException
		{
			get
			{
								goto __obf_state_260_default;
				__obf_state_260_3:
					throw new Exception("Only a failed result can be converted to an exception");
				__obf_state_260_2:
					if (!((IEnumerable<string>)(((fsResult*)((nint)Unsafe.AsPointer(ref this)))->RawMessages)).Any())
					{
						goto __obf_state_260_3;
					}
					goto IL_0026;
				__obf_state_260_default:
					if (!((fsResult*)((nint)Unsafe.AsPointer(ref this)))->Failed)
					{
						goto __obf_state_260_2;
					}
					goto IL_0026;
				__obf_state_260_1:
					{
						return new Exception(((fsResult*)((nint)Unsafe.AsPointer(ref this)))->FormattedMessages);
					}
				IL_0026:
					goto __obf_state_260_1;


			}
		}

		public IEnumerable<string> RawMessages
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _messages;
					}
					if (_messages != null)
					{
						num = 0;
						continue;
					}
					return EmptyStringArray;
				}
			}
		}

		public unsafe string FormattedMessages => ZString.Join((string)(",\n"), (((IEnumerable<string>)(((fsResult*)((nint)Unsafe.AsPointer(ref this)))->RawMessages)).ToArray()));

		public static fsResult Warn(string warning)
		{
			return new fsResult
			{
				_success = ((byte)(1) != 0),
				_messages = new List<string> { warning }
			};
		}

		public static fsResult Fail(string warning)
		{
			return new fsResult
			{
				_success = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
				_messages = new List<string> { warning }
			};
		}

		public void AddMessage(string message)
		{
						goto __obf_state_261_default;
			__obf_state_261_2:
				_messages = new List<string>();
				goto IL_002f;
			__obf_state_261_default:
				if (_messages == null)
				{
					goto __obf_state_261_2;
				}
				goto IL_002f;
			__obf_state_261_1:
				{
					_messages.Add(message);
					return;
				}
			IL_002f:
				goto __obf_state_261_1;


		}

		public void AddMessages(fsResult result)
		{
						goto __obf_state_262_default;
			__obf_state_262_default:
				if (result._messages == null)
				{
					return;
				}
				goto __obf_state_262_3;
			__obf_state_262_2:
				_messages = new List<string>();
				goto IL_0046;
			__obf_state_262_3:
				if (_messages == null)
				{
					goto __obf_state_262_2;
				}
				goto IL_0046;
			__obf_state_262_1:
				{
					_messages.AddRange(result._messages);
					return;
				}
			IL_0046:
				goto __obf_state_262_1;


		}

		private fsResult Merge(fsResult other)
		{
			int num = 6;
			ref fsResult reference2 = default;
			ref fsResult reference3 = default;
			int success = default;
			while (true)
			{
				ref fsResult reference;
				int num2;
				switch (num)
				{
				default:
					if (_success)
					{
						reference2 = ref this;
						num = 3;
					}
					else
					{
						reference2 = ref this;
						num = 0;
					}
					break;
				case 5:
					reference3._success = (byte)success != 0;
					if (other._messages != null)
					{
						num = 4;
						break;
					}
					goto IL_002e;
				case 0:
					reference = ref reference2;
					num2 = 0;
					goto IL_00da;
				case 2:
					_messages = new List<string>(other._messages);
					goto IL_002e;
				case 7:
					_messages.AddRange(other._messages);
					goto IL_002e;
				case 4:
					num = ((_messages == null) ? 2 : 7);
					break;
				case 3:
					reference = ref reference2;
					num2 = (other._success ? 1 : 0);
					goto IL_00da;
				case 1:
					{
						return this;
					}
					IL_002e:
					num = 1;
					break;
					IL_00da:
					success = num2;
					reference3 = ref reference;
					num = 5;
					break;
				}
			}
		}

		public unsafe static fsResult operator +(fsResult a, fsResult b)
		{
			return ((fsResult*)((nint)(&a)))->Merge((b));
		}

		public unsafe fsResult AssertSuccess()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					throw ((fsResult*)((nint)Unsafe.AsPointer(ref this)))->AsException;
				case 1:
					return this;
				}
				num = (((fsResult*)((nint)Unsafe.AsPointer(ref this)))->Failed ? 2 : 1);
			}
		}

		public unsafe fsResult AssertSuccessWithoutWarnings()
		{
						goto __obf_state_263_default;
			__obf_state_263_1:
				if (((IEnumerable<string>)(((fsResult*)((nint)Unsafe.AsPointer(ref this)))->RawMessages)).Any())
				{
					goto IL_0047;
				}
				goto __obf_state_263_2;
			__obf_state_263_0:
				throw ((fsResult*)((nint)Unsafe.AsPointer(ref this)))->AsException;
			__obf_state_263_default:
				if (!((fsResult*)((nint)Unsafe.AsPointer(ref this)))->Failed)
				{
					goto __obf_state_263_1;
				}
				goto IL_0047;
			__obf_state_263_2:
				{
					return this;
				}
			IL_0047:
				goto __obf_state_263_0;


		}

		public unsafe override string ToString()
		{
			return ((fsResult*)((nint)Unsafe.AsPointer(ref this)))->FormattedMessages;
		}
	}
}
