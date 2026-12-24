namespace FrameSync.SEvent
{
	public class SignalBase
	{
		protected int _methodCount;

		protected Delegate[] _methods;

		protected bool _needClean = false;

		public SignalBase(int capacity)
		{
			_methods = new Delegate[capacity];
			_methodCount = 0;
		}

		public SignalBase()
		{
			_methods = new Delegate[10];
			_methodCount = 0;
		}

		protected void AddListener(Delegate del, bool bInsertAtFirst)
		{
			if (bInsertAtFirst)
			{
				if (_methods[0] == del)
				{
					return;
				}
				Delegate[] array = ((_methodCount + 1 <= _methods.Length) ? new Delegate[_methods.Length] : new Delegate[_methods.Length * 2]);
				bool flag = false;
				int num = 0;
				array[num++] = del;
				for (int i = 0; i < _methodCount; i++)
				{
					if (_methods[i] == del)
					{
						flag = true;
					}
					else
					{
						array[num++] = _methods[i];
					}
				}
				if (!flag)
				{
					_methodCount++;
				}
				_methods = array;
				return;
			}
			for (int j = 0; j < _methodCount; j++)
			{
				if (_methods[j] == del)
				{
					return;
				}
			}
			if (_methodCount + 1 > _methods.Length)
			{
				Delegate[] array2 = new Delegate[_methods.Length * 2];
				Array.Copy(_methods, 0, array2, 0, _methodCount);
				_methods = array2;
			}
			_methods[_methodCount] = del;
			_methodCount++;
		}

		protected void RemoveListener(Delegate del)
		{
			int num = 0;
			int methodCount = _methodCount;
			for (int i = 0; i < methodCount; i++)
			{
				if (_methods[i] == del)
				{
					_needClean = true;
					_methods[i] = null;
					break;
				}
			}
		}

		public void RemoveAllListeners()
		{
			for (int i = 0; i < _methodCount; i++)
			{
				_methods[i] = null;
			}
			_methodCount = 0;
		}

		protected void TryClean()
		{
			if (!_needClean)
			{
				return;
			}
			_needClean = false;
			int num = _methodCount;
			while (num > 0)
			{
				num--;
				if ((object)_methods[num] == null)
				{
					_methodCount--;
					for (int i = num; i < _methodCount; i++)
					{
						_methods[num] = _methods[num + 1];
					}
				}
			}
		}

		public int GetListenerCount()
		{
			return _methodCount;
		}
	}
}
