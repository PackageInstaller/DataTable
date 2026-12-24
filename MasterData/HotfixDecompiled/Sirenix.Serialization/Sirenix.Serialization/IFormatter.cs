namespace Sirenix.Serialization
{
	public interface IFormatter
	{
		Type SerializedType { get; }

		void Serialize(object value, IDataWriter writer);

		object Deserialize(IDataReader reader);
	}
}
