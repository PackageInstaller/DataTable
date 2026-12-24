namespace HybridCLR
{
	public class HotfixManifest
	{
		public List<HotfixAssembly> assemblies;

		public static HotfixManifest LoadFrom(string manifestXmlStr, Func<string, byte[]> assemblyBytesProvider)
		{
			HotfixManifest hotfixManifest = new HotfixManifest
			{
				assemblies = new List<HotfixAssembly>()
			};
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(manifestXmlStr);
			foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
			{
				if (!(childNode is XmlElement xmlElement))
				{
					continue;
				}
				if (xmlElement.Name != "assembly")
				{
					throw new Exception("node name should be 'assembly'");
				}
				string attribute = xmlElement.GetAttribute("fullname");
				if (string.IsNullOrEmpty(attribute))
				{
					throw new Exception("assembly name can't be empty");
				}
				HotfixAssembly hotfixAssembly = new HotfixAssembly
				{
					name = attribute,
					types = new List<HotfixType>(),
					assemblyBytes = assemblyBytesProvider(attribute)
				};
				hotfixManifest.assemblies.Add(hotfixAssembly);
				foreach (XmlNode childNode2 in xmlElement.ChildNodes)
				{
					if (!(childNode2 is XmlElement xmlElement2))
					{
						continue;
					}
					if (xmlElement2.Name != "type")
					{
						throw new Exception("type node name should be 'type'");
					}
					string attribute2 = xmlElement2.GetAttribute("fullname");
					if (string.IsNullOrEmpty(attribute2))
					{
						throw new Exception("type name can't be empty");
					}
					HotfixType hotfixType = new HotfixType
					{
						name = attribute2,
						methods = new List<HotfixMethod>()
					};
					hotfixAssembly.types.Add(hotfixType);
					foreach (XmlNode childNode3 in xmlElement2.ChildNodes)
					{
						if (childNode3 is XmlElement xmlElement3)
						{
							if (childNode3.Name != "method")
							{
								throw new Exception("method node name should be 'method'");
							}
							string attribute3 = xmlElement3.GetAttribute("name");
							string attribute4 = xmlElement3.GetAttribute("signature");
							if (string.IsNullOrEmpty(attribute3) && string.IsNullOrEmpty(attribute4))
							{
								throw new Exception("method name or signature can't both be empty");
							}
							if (!string.IsNullOrEmpty(attribute3) & !string.IsNullOrEmpty(attribute4))
							{
								throw new Exception("method name and signature can't both be set");
							}
							HotfixMethod item = new HotfixMethod
							{
								name = attribute3,
								signature = attribute4
							};
							hotfixType.methods.Add(item);
						}
					}
				}
			}
			return hotfixManifest;
		}
	}
}
