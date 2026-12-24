namespace VGame.YIUI.BattleJumpText
{
	public class MultipleBindableProperty<T, K>
	{
		private bool hashValue1;

		private bool hashValue2;

		private BindableProperty<T> value1 = new BindableProperty<T>();

		private BindableProperty<K> value2 = new BindableProperty<K>();

		private Action<T, K> mOnValueChanged = (T v, K k) =>
		{
		};

		public MultipleBindableProperty()
		{
			value1.Register(OnValue1Change);
			value2.Register(OnValue2Change);
		}

		private void Dispatch()
		{
			if (hashValue1 && hashValue2)
			{
				mOnValueChanged(value1.Value, value2.Value);
				hashValue1 = (byte)(0) != 0;
				hashValue2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
		}

		private void OnValue1Change(T value1)
		{
			hashValue1 = (byte)(1) != 0;
			Dispatch();
		}

		private void OnValue2Change(K value2)
		{
			hashValue2 = (byte)(1) != 0;
			Dispatch();
		}

		public void SetValue(T newValue)
		{
			value1.SetValueAndForceNotify(newValue);
		}

		public void SetValue(K newValue)
		{
			value2.SetValueAndForceNotify(newValue);
		}

		public void Register(Action<T, K> onValueChanged)
		{
			mOnValueChanged = (Action<T, K>)Delegate.Combine(mOnValueChanged, onValueChanged);
		}

		public void RegisterWithInitValue(Action<T, K> onValueChanged)
		{
			if (value1.Value != null && value2.Value != null)
			{
				onValueChanged(value1.Value, value2.Value);
			}
			Register(onValueChanged);
		}

		public void UnRegister(Action<T, K> onValueChanged)
		{
			mOnValueChanged = (Action<T, K>)Delegate.Remove(mOnValueChanged, onValueChanged);
		}
	}
}
