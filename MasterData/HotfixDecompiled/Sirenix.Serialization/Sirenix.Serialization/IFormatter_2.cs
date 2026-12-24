namespace Sirenix.Serialization
{
	public interface IFormatter<T> : IFormatter
	{
		void Serialize(T value, IDataWriter writer);

		new T Deserialize(IDataReader reader);
	}
}
