namespace Exceptionless.Serializer
{
	public class DefaultJsonSerializer : IJsonSerializer, IStorageSerializer
	{
		public virtual void Serialize<T>(T data, Stream outputStream)
		{
			using StreamWriter streamWriter = new StreamWriter(outputStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true), 1024, leaveOpen: true);
			streamWriter.Write(Json.Serialize(data));
		}

		public virtual T Deserialize<T>(Stream inputStream)
		{
			using StreamReader streamReader = new StreamReader(inputStream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, 1024, leaveOpen: true);
			return (T)Deserialize(streamReader.ReadToEnd(), typeof(T));
		}

		public virtual string Serialize(object model, string[] exclusions = null, int maxDepth = 10, bool continueOnSerializationError = true)
		{
			if (model == null)
			{
				return null;
			}
			return Json.Serialize(model);
		}

		public virtual object Deserialize(string json, Type type)
		{
			if (string.IsNullOrWhiteSpace(json))
			{
				return null;
			}
			return Json.Deserialize(json);
		}
	}
}
