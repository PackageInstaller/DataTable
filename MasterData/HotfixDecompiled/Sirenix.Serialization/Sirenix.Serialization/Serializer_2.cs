namespace Sirenix.Serialization
{
	public abstract class Serializer<T> : Serializer
	{
		public override object ReadValueWeak(IDataReader reader)
		{
			return ReadValue(reader);
		}

		public override void WriteValueWeak(string name, object value, IDataWriter writer)
		{
			WriteValue(name, (T)value, writer);
		}

		public abstract T ReadValue(IDataReader reader);

		public void WriteValue(T value, IDataWriter writer)
		{
			WriteValue(null, value, writer);
		}

		public abstract void WriteValue(string name, T value, IDataWriter writer);

		[Conditional("UNITY_EDITOR")]
		protected static void FireOnSerializedType()
		{
		}
	}
}
