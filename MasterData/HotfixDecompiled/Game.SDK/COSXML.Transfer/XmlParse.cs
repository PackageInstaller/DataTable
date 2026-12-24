namespace COSXML.Transfer
{
	public sealed class XmlParse
	{
		public static T Deserialize<T>(Stream inStream)
		{
			using (inStream)
			{
				using XmlTextReader xmlTextReader = new XmlTextReader(inStream);
				xmlTextReader.Namespaces = false;
				return (T)new XmlSerializer(typeof(T)).Deserialize(xmlTextReader);
			}
		}
	}
}
