namespace VGame.Model
{
	public class CommandSequence : ICommandSequence, IDisposable
	{
		private readonly List<ICommand> _sequence = new List<ICommand>();

		private int _index;

		public bool Executed => ((_index < _sequence.Count) ? 1 : 0) == 0;

		public ICommand PeekNext()
		{
						goto __obf_state_1183_default;
			__obf_state_1183_2:
				if (_index < _sequence.Count)
				{
					goto __obf_state_1183_0;
				}
				goto IL_0022;
			__obf_state_1183_default:
				if (_index >= 0)
				{
					goto __obf_state_1183_2;
				}
				goto IL_0022;
			__obf_state_1183_0:
				{
					return _sequence[_index];
				}
			IL_0022:
				return null;


		}

		public void Register(ICommand command)
		{
			if (command == null)
			{
				return;
			}
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_index != 0)
					{
						return;
					}
					break;
				case 0:
					_sequence.Add(command);
					return;
				}
				num = 0;
			}
		}

		public void Deregister(ICommand command)
		{
			if (command == null)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_index != 0)
					{
						return;
					}
					break;
				case 1:
					_sequence.Remove(command);
					return;
				}
				num = 1;
			}
		}

		public void Execute()
		{
			int num = 3;
			ICommand command2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 5;
					break;
				default:
					if (_index < 0)
					{
						return;
					}
					num = 4;
					break;
				case 1:
					((ICommand)(command2)).Execute();
					goto case 2;
				case 4:
					if (_index < _sequence.Count)
					{
						num = 0;
						break;
					}
					return;
				case 0:
				{
					ICommand command = _sequence[_index];
					if (command == null)
					{
						command2 = command;
						num = 2;
					}
					else
					{
						command2 = command;
						num = 1;
					}
					break;
				}
				case 5:
					_index = ExprUtility.Add((_index), (1));
					return;
				}
			}
		}

		public void Dispose()
		{
			_sequence.Clear();
			_index = 0;
		}
	}
}
