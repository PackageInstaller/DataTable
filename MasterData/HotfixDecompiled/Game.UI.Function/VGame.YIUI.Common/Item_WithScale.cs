namespace VGame.YIUI.Common
{
	public sealed class Item_WithScale : Item_WithScaleBase
	{
		private UIBase _origin;

		private System.Type _originType;

		private string _originResPath;

		public UIBase Origin => _origin;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void LoadOrigin<T>(string resPath, float scale, Action<T> onLoadComplete = null) where T : UIBase, IUIBasePoolable
		{
			if (_origin != null && _originType != null)
			{
				System.Type typeFromHandle = typeof(UIBasePoolManager<>);
				System.Type[] array = new System.Type[ExprUtility.Xor((-2097817526), (-2097817525))];
				array[0] = _originType;
				System.Type type2 = typeFromHandle.MakeGenericType(array);
				System.Type[] array2 = new System.Type[2];
				array2[ExprUtility.Multiply((-1691519837), (0))] = typeof(string);
				array2[1] = _originType;
				MethodInfo method = type2.GetMethod("Release", array2);
				if ((object)method != null)
				{
					object[] array3 = new object[2];
					array3[ExprUtility.Multiply((-1691519837), (0))] = _originResPath;
					array3[ExprUtility.Xor((-2097817526), (-2097817525))] = _origin;
					method.Invoke(null, array3);
				}
			}
			UIBasePool<T> uIBasePool = UIBasePoolManager<T>.GetUIBasePool(resPath, OwnerRectTransform, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 1, ExprUtility.Add((-2060908889), (2060908989)));
			_origin = uIBasePool.Get();
			((Transform)(_origin.OwnerRectTransform)).SetParent((Transform)(OwnerRectTransform), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			_originType = typeof(T);
			_originResPath = resPath;
			((Transform)(_origin.OwnerRectTransform)).localScale = (new Vector3(scale, scale, 1908845755));
			onLoadComplete?.Invoke(_origin as T);
		}
	}
}
