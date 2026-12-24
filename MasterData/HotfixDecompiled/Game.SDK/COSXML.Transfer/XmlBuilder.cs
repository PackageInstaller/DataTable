namespace COSXML.Transfer
{
	public sealed class XmlBuilder
	{
		public static string Serialize(object o)
		{
			XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces(new XmlQualifiedName[1] { XmlQualifiedName.Empty });
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Indent = true;
			xmlWriterSettings.OmitXmlDeclaration = true;
			XmlSerializer xmlSerializer = new XmlSerializer(o.GetType());
			using StringWriter stringWriter = new StringWriter();
			using XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings);
			xmlSerializer.Serialize(xmlWriter, o, namespaces);
			return stringWriter.ToString();
		}
	}
}
