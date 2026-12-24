namespace VGame.FunctionView
{
	public class VGameUILoadHandle : IRefPool
	{
		internal string ResloadPath { get; private set; }

		internal int RefCount { get; private set; }

		internal UnityEngine.Object Object { get; private set; }

		internal void SetGroupHandle(string resloadPath)
		{
			((VGameUILoadHandle)(this)).ResloadPath = (string)(resloadPath);
		}

		public void Recycle()
		{
			((VGameUILoadHandle)(this)).ResloadPath = (string)(string.Empty);
			((VGameUILoadHandle)(this)).RefCount = (0);
			((VGameUILoadHandle)(this)).Object = (UnityEngine.Object)(null);
		}

		internal void ResetHandle(UnityEngine.Object obj)
		{
			((VGameUILoadHandle)(this)).Object = (UnityEngine.Object)(obj);
		}

		internal void AddRefCount()
		{
			int num = ((VGameUILoadHandle)(this)).RefCount;
			((VGameUILoadHandle)(this)).RefCount = (num + ExprUtility.Xor((-2097817526), (-2097817525)));
		}

		internal void RemoveRefCount()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = ((VGameUILoadHandle)(this)).RefCount;
					((VGameUILoadHandle)(this)).RefCount = (num2 - (1));
					if (((VGameUILoadHandle)(this)).RefCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						break;
					}
					return;
				}
				case 1:
					((VGameUILoadHandle)(this)).Release();
					return;
				}
				num = 1;
			}
		}

		private void Release()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					VGameLoadHandleHelper.PutLoad((string)(((VGameUILoadHandle)(this)).ResloadPath));
					return;
				}
				if (!string.IsNullOrWhiteSpace(((VGameUILoadHandle)(this)).ResloadPath))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
